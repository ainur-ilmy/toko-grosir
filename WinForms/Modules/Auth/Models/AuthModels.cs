/* =========================================================================
 * MODULE   : AuthModels
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Text.Json.Serialization;

namespace TokoGrosirDesktop.Modules.Auth.Models
{
    public class LoginRequest
    {
        [JsonPropertyName("username")]
        public string Username { get; set; }

        [JsonPropertyName("password")]
        public string Password { get; set; }
    }

    public class UserModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("username")]
        public string Username { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("role")]
        public string Role { get; set; }

        [JsonPropertyName("photo_url")]
        public string PhotoUrl { get; set; }
    }

    public class LoginData
    {
        [JsonPropertyName("token")]
        public string Token { get; set; }

        [JsonPropertyName("user")]
        public UserModel User { get; set; }
    }

    public class UserSessionModel
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("ip_address")]
        public string IpAddress { get; set; }

        [JsonPropertyName("user_agent")]
        public string UserAgent { get; set; }

        [JsonPropertyName("last_active")]
        public string LastActive { get; set; }

        [JsonPropertyName("is_current")]
        public bool IsCurrent { get; set; }
    }

    public class ActivityLogModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("activity")]
        public string Activity { get; set; }

        [JsonPropertyName("created_at")]
        public string CreatedAt { get; set; }
    }
}
