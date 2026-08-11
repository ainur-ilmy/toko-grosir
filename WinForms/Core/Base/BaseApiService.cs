/* =========================================================================
 * MODULE   : BaseApiService
 * DESKRIPSI: Base HTTP API Service helper untuk pengiriman request ke Web API ASP.NET Core (snake_case).
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Shared.Common;
using TokoGrosirDesktop.Core.Exceptions;
using TokoGrosirDesktop.Core.Http;
using TokoGrosirDesktop.Core.Session;

namespace TokoGrosirDesktop.Core.Base
{
    public abstract class BaseApiService
    {
        protected HttpClient Client => ApiClientFactory.GetClient();
        protected string BaseUrl => SessionManager.BaseUrl;

        protected static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            PropertyNameCaseInsensitive = true,
            NumberHandling = JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString
        };

        protected async Task<T> GetAsync<T>(string endpoint)
        {
            try
            {
                var url = endpoint.StartsWith("/") ? $"{BaseUrl}{endpoint}" : $"{BaseUrl}/{endpoint}";
                var response = await Client.GetAsync(url);
                return await HandleResponseAsync<T>(response);
            }
            catch (Exception ex)
            {
                var details = ex.InnerException != null ? $"\nDetail: {ex.InnerException.Message}" : "";
                throw new Exception($"[HTTP GET Error]: {ex.Message}{details}", ex);
            }
        }

        protected async Task<T> PostAsync<T>(string endpoint, object payload)
        {
            try
            {
                var url = endpoint.StartsWith("/") ? $"{BaseUrl}{endpoint}" : $"{BaseUrl}/{endpoint}";
                var json = JsonSerializer.Serialize(payload, JsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await Client.PostAsync(url, content);
                return await HandleResponseAsync<T>(response);
            }
            catch (Exception ex)
            {
                var details = ex.InnerException != null ? $"\nDetail: {ex.InnerException.Message}" : "";
                throw new Exception($"[HTTP POST Error]: {ex.Message}{details}", ex);
            }
        }

        protected async Task<T> PutAsync<T>(string endpoint, object payload)
        {
            try
            {
                var url = endpoint.StartsWith("/") ? $"{BaseUrl}{endpoint}" : $"{BaseUrl}/{endpoint}";
                var json = JsonSerializer.Serialize(payload, JsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await Client.PutAsync(url, content);
                return await HandleResponseAsync<T>(response);
            }
            catch (Exception ex)
            {
                var details = ex.InnerException != null ? $"\nDetail: {ex.InnerException.Message}" : "";
                throw new Exception($"[HTTP PUT Error]: {ex.Message}{details}", ex);
            }
        }

        protected async Task<T> DeleteAsync<T>(string endpoint)
        {
            try
            {
                var url = endpoint.StartsWith("/") ? $"{BaseUrl}{endpoint}" : $"{BaseUrl}/{endpoint}";
                var response = await Client.DeleteAsync(url);
                return await HandleResponseAsync<T>(response);
            }
            catch (Exception ex)
            {
                var details = ex.InnerException != null ? $"\nDetail: {ex.InnerException.Message}" : "";
                throw new Exception($"[HTTP DELETE Error]: {ex.Message}{details}", ex);
            }
        }

        protected async Task<T> HandleResponseAsync<T>(HttpResponseMessage response)
        {
            var content = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                var successObj = JsonSerializer.Deserialize<Shared.Common.ApiResponse<T>>(content, JsonOptions);
                return successObj != null ? successObj.Data : default;
            }

            string errorMessage = null;
            try
            {
                using var doc = JsonDocument.Parse(content);
                var root = doc.RootElement;

                if (root.TryGetProperty("message", out var msgElem) && msgElem.ValueKind == JsonValueKind.String)
                {
                    errorMessage = msgElem.GetString();
                }

                if (root.TryGetProperty("errors", out var errElem))
                {
                    var errorsList = new List<string>();
                    if (errElem.ValueKind == JsonValueKind.Object)
                    {
                        foreach (var prop in errElem.EnumerateObject())
                        {
                            if (prop.Value.ValueKind == JsonValueKind.Array)
                            {
                                foreach (var item in prop.Value.EnumerateArray())
                                {
                                    errorsList.Add(item.GetString());
                                }
                            }
                            else if (prop.Value.ValueKind == JsonValueKind.String)
                            {
                                errorsList.Add(prop.Value.GetString());
                            }
                        }
                    }
                    else if (errElem.ValueKind == JsonValueKind.String)
                    {
                        errorsList.Add(errElem.GetString());
                    }

                    if (errorsList.Count > 0)
                    {
                        string detailedErrors = string.Join("\n• ", errorsList);
                        errorMessage = !string.IsNullOrEmpty(errorMessage)
                            ? $"{errorMessage}:\n• {detailedErrors}"
                            : $"• {detailedErrors}";
                    }
                }
            }
            catch { }

            if (string.IsNullOrEmpty(errorMessage))
            {
                errorMessage = $"HTTP Error {(int)response.StatusCode}: {response.ReasonPhrase}";
            }

            throw new ApiException(errorMessage, response.StatusCode, content);
        }
    }
}
