/* =========================================================================
 * MODULE   : SessionManager
 * DESKRIPSI: Manajer Sesi Login Pengguna dan Token Autentikasi JWT.
 * ========================================================================= */
namespace TokoGrosirDesktop.Core.Session
{
    public static class SessionManager
    {
        public static long UserId { get; set; } = 0;
        public static string Username { get; set; } = "";
        public static string Name { get; set; } = "";
        public static string Role { get; set; } = "";
        public static string Token { get; set; } = "";
        public static string BaseUrl { get; set; } = "http://localhost:5133";

        public static bool IsLoggedIn => !string.IsNullOrEmpty(Token);

        public static void Clear()
        {
            UserId = 0;
            Username = "";
            Name = "";
            Role = "";
            Token = "";
        }
    }
}
