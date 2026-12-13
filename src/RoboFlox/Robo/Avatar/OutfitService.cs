using System.Net.Http.Headers;
using System.Text.Json.Nodes;

namespace RoboFlox.Robo.Avatar
{
    public class OutfitInfo
    {
        public long Id { get; init; }
        public string Name { get; init; } = "";
        public string? ThumbnailUrl { get; set; }
    }

    public class WearResult
    {
        public bool Success { get; init; }
        public int SkippedItems { get; init; }
    }

    /// <summary>
    /// Lists the signed-in user's saved outfits and puts one on, using Roblox's
    /// documented avatar, users and thumbnails web APIs with the login already on this PC.
    /// Every request goes through CookiesManager, which only talks to Roblox's own domain.
    /// </summary>
    public static class OutfitService
    {
        private const string LOG_IDENT = "OutfitService";
        private static string? _csrfToken;

        public static Task<AuthenticatedUser?> GetUser() => App.Cookies.GetAuthenticated();

        public static async Task<List<OutfitInfo>> GetOutfits(long userId, int max = 100)
        {
            var outfits = new List<OutfitInfo>();
            string? token = null;

            do
            {
                string path = $"v2/avatar/users/{userId}/outfits?itemsPerPage=50&isEditable=true";
                if (!string.IsNullOrEmpty(token))
                    path += "&paginationToken=" + Uri.EscapeDataString(token);

                JsonNode page = await GetJson(UrlBuilder.BuildApiUrl("avatar", path));

                foreach (JsonNode? item in page["data"]?.AsArray() ?? new JsonArray())
                {
                    if (item?["id"] is null)
                        continue;

                    outfits.Add(new OutfitInfo
                    {
                        Id = item["id"]!.GetValue<long>(),
                        Name = item["name"]?.GetValue<string>() ?? ""
                    });
                }

                token = page["paginationToken"]?.GetValue<string>();
            }
            while (!string.IsNullOrEmpty(token) && outfits.Count < max);

            return outfits;
        }

        /// <summary>
        /// Fills in ThumbnailUrl for each outfit. Thumbnails Roblox is still rendering are retried a couple of times.
        /// </summary>
        public static async Task LoadThumbnails(IList<OutfitInfo> outfits)
        {
            for (int attempt = 0; attempt < 3; attempt++)
            {
                var missing = outfits.Where(x => x.ThumbnailUrl is null).ToList();
                if (missing.Count == 0)
                    return;

                if (attempt > 0)
                    await Task.Delay(1500);

                foreach (var chunk in missing.Chunk(50))
                {
                    string ids = string.Join(",", chunk.Select(x => x.Id));
                    Uri url = UrlBuilder.BuildApiUrl("thumbnails", $"v1/users/outfits?userOutfitIds={ids}&size=150x150&format=Png&isCircular=false");

                    try
                    {
                        JsonNode result = await GetJson(url);

                        foreach (JsonNode? entry in result["data"]?.AsArray() ?? new JsonArray())
                        {
                            if (entry?["state"]?.GetValue<string>() != "Completed")
                                continue;

                            long id = entry["targetId"]!.GetValue<long>();
                            var outfit = chunk.FirstOrDefault(x => x.Id == id);
                            if (outfit is not null)
                                outfit.ThumbnailUrl = entry["imageUrl"]?.GetValue<string>();
                        }
                    }
                    catch (Exception ex)
                    {
                        App.Logger.WriteException(LOG_IDENT, ex);
                    }
                }
            }
        }

        public static async Task<string?> GetHeadshot(long userId)
        {
            try
            {
                Uri url = UrlBuilder.BuildApiUrl("thumbnails", $"v1/users/avatar-headshot?userIds={userId}&size=150x150&format=Png&isCircular=false");
                JsonNode result = await GetJson(url);
                return result["data"]?[0]?["imageUrl"]?.GetValue<string>();
            }
            catch (Exception ex)
            {
                App.Logger.WriteException(LOG_IDENT, ex);
                return null;
            }
        }

        /// <summary>
        /// Puts a saved outfit on the signed-in user's avatar: body type, skin colours, proportions and items.
        /// This changes the avatar on the Roblox account itself.
        /// </summary>
        public static async Task<WearResult> Wear(long outfitId)
        {
            JsonNode details = await GetJson(UrlBuilder.BuildApiUrl("avatar", $"v4/outfits/{outfitId}/details"));
            JsonNode model = details["outfitModel"] ?? throw new InvalidDataException("Outfit has no contents");

            // R6 or R15
            int? avatarType = model["playerAvatarType"] switch
            {
                JsonValue v when v.TryGetValue(out int number) => number,
                JsonValue v when v.TryGetValue(out string? text) => text == "R6" ? 1 : text == "R15" ? 3 : null,
                _ => null
            };

            if (avatarType is 1 or 3)
                await PostJson("avatar", "v1/avatar/set-player-avatar-type", new JsonObject { ["playerAvatarType"] = avatarType });

            // skin colours, as hex values
            if (model["bodyColors"] is JsonObject colors)
            {
                var body = new JsonObject();
                foreach (string part in new[] { "headColor", "torsoColor", "rightArmColor", "leftArmColor", "rightLegColor", "leftLegColor" })
                {
                    if (colors[part]?.GetValue<string>() is string hex && !string.IsNullOrEmpty(hex))
                        body[part + "3"] = hex;
                }

                if (body.Count > 0)
                    await PostJson("avatar", "v2/avatar/set-body-colors", body);
            }

            // proportions
            if (model["scale"] is JsonObject scale)
                await PostJson("avatar", "v1/avatar/set-scales", JsonNode.Parse(scale.ToJsonString())!);

            // items, keeping each one's placement data (layered clothing order, accessory position...)
            var assets = new JsonArray();
            foreach (JsonNode? asset in model["assets"]?.AsArray() ?? new JsonArray())
            {
                if (asset?["id"] is null)
                    continue;

                var wear = new JsonObject { ["id"] = asset["id"]!.GetValue<long>() };
                if (asset["meta"] is JsonNode meta)
                    wear["meta"] = JsonNode.Parse(meta.ToJsonString());

                assets.Add(wear);
            }

            JsonNode response = await PostJson("avatar", "v2/avatar/set-wearing-assets", new JsonObject { ["assets"] = assets });

            int skipped = response["invalidAssetIds"]?.AsArray().Count ?? 0;
            bool success = response["success"]?.GetValue<bool>() ?? skipped == 0;

            App.Logger.WriteLine(LOG_IDENT, $"Wore outfit {outfitId} (success: {success}, skipped: {skipped})");

            return new WearResult { Success = success, SkippedItems = skipped };
        }

        /// <summary>
        /// Saves what the signed-in user is wearing right now as a new outfit on their account.
        /// </summary>
        public static async Task SaveCurrentAsOutfit(string? name)
        {
            JsonNode avatar = await GetJson(UrlBuilder.BuildApiUrl("avatar", "v2/avatar/avatar"));

            var model = new JsonObject();

            if (!string.IsNullOrWhiteSpace(name))
                model["name"] = name.Trim();

            if (avatar["bodyColor3s"] is JsonObject colors)
            {
                var body = new JsonObject();
                foreach (string part in new[] { "headColor", "torsoColor", "rightArmColor", "leftArmColor", "rightLegColor", "leftLegColor" })
                {
                    if (colors[part + "3"]?.GetValue<string>() is string hex && !string.IsNullOrEmpty(hex))
                        body[part] = hex;
                }
                model["bodyColors"] = body;
            }

            var assets = new JsonArray();
            foreach (JsonNode? asset in avatar["assets"]?.AsArray() ?? new JsonArray())
            {
                if (asset?["id"] is null)
                    continue;

                var wear = new JsonObject { ["id"] = asset["id"]!.GetValue<long>() };
                if (asset["meta"] is JsonNode meta)
                    wear["meta"] = JsonNode.Parse(meta.ToJsonString());

                assets.Add(wear);
            }
            model["assets"] = assets;

            if (avatar["scales"] is JsonObject scales)
                model["scale"] = JsonNode.Parse(scales.ToJsonString());

            if (avatar["playerAvatarType"] is JsonValue type)
            {
                if (type.TryGetValue(out int number))
                    model["playerAvatarType"] = number;
                else if (type.TryGetValue(out string? text) && (text == "R6" || text == "R15"))
                    model["playerAvatarType"] = text == "R6" ? 1 : 3;
            }

            var request = new JsonObject { ["outfitDefinition"] = new JsonObject { ["updateOutfitModel"] = model } };
            JsonNode response = await PostJson("avatar", "v4/outfits/create", request);

            App.Logger.WriteLine(LOG_IDENT, $"Saved current look as an outfit (success: {response["success"]?.ToJsonString() ?? "?"})");
        }

        private static async Task<JsonNode> GetJson(Uri url)
        {
            var response = await App.Cookies.AuthGet(url);
            response.EnsureSuccessStatusCode();
            return JsonNode.Parse(await response.Content.ReadAsStringAsync()) ?? new JsonObject();
        }

        /// <summary>
        /// Roblox asks for an anti-forgery token on changes: the first try returns 403 with the token in a header,
        /// and the request is sent again with it.
        /// </summary>
        private static async Task<JsonNode> PostJson(string service, string path, JsonNode body)
        {
            Uri url = UrlBuilder.BuildApiUrl(service, path);
            string json = body.ToJsonString();

            for (int attempt = 0; attempt < 2; attempt++)
            {
                var request = new HttpRequestMessage(HttpMethod.Post, url)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                };

                if (_csrfToken is not null)
                    request.Headers.Add("X-CSRF-TOKEN", _csrfToken);

                var response = await App.Cookies.AuthRequest(request);

                if (response.StatusCode == HttpStatusCode.Forbidden && response.Headers.TryGetValues("x-csrf-token", out var values))
                {
                    string? token = values.FirstOrDefault();
                    if (!string.IsNullOrEmpty(token) && token != _csrfToken)
                    {
                        _csrfToken = token;
                        continue;
                    }
                }

                if (!response.IsSuccessStatusCode)
                {
                    string error = await response.Content.ReadAsStringAsync();
                    App.Logger.WriteLine(LOG_IDENT, $"POST {path} failed ({(int)response.StatusCode}): {error}");
                    response.EnsureSuccessStatusCode();
                }

                string text = await response.Content.ReadAsStringAsync();
                return string.IsNullOrWhiteSpace(text) ? new JsonObject() : JsonNode.Parse(text) ?? new JsonObject();
            }

            throw new HttpRequestException("Roblox refused the request (security token)");
        }
    }
}
