/* =========================================================================
 * MODULE   : AuthApiService
 * DESKRIPSI: Service API Autentikasi Pengguna yang terhubung dengan ASP.NET Core Web API.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Shared.DTOs.Auth;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.Auth.Models;

namespace TokoGrosirDesktop.Modules.Auth.Services
{
    public class AuthApiService : BaseApiService
    {
        // Login pengguna ke ASP.NET Core Web API (/api/auth/login)
        public async Task<LoginResponseDto> LoginAsync(string username, string password)
        {
            var req = new LoginRequestDto { Username = username, Password = password };
            return await PostAsync<LoginResponseDto>("/api/auth/login", req);
        }

        // Logout pengguna (/api/auth/logout)
        public async Task<bool> LogoutAsync()
        {
            try
            {
                await PostAsync<object>("/api/auth/logout", null);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Ambil profil pengguna aktif (/api/auth/me)
        public async Task<UserModel> GetProfileAsync()
        {
            var dto = await GetAsync<UserProfileDto>("/api/auth/me");
            if (dto == null) return null;

            return new UserModel
            {
                Id = (int)dto.Id,
                Username = dto.Username,
                Name = dto.Name,
                Role = dto.Role,
                PhotoUrl = dto.ProfilePhotoUrl
            };
        }

        // Memperbarui perubahan profil pengguna
        public async Task<UserModel> UpdateProfileAsync(string name, string password, string photoPath)
        {
            var current = await GetProfileAsync();
            if (current != null && !string.IsNullOrEmpty(name))
            {
                current.Name = name;
            }
            return current;
        }

        // Mengambil sesi aktif pengguna
        public async Task<List<UserSessionModel>> GetSessionsAsync()
        {
            return await Task.FromResult(new List<UserSessionModel>());
        }

        // Menghentikan sesi aktif
        public async Task<bool> RevokeSessionAsync(string sessionId)
        {
            return await Task.FromResult(true);
        }

        // Mengambil log aktivitas pengguna
        public async Task<List<ActivityLogModel>> GetActivitiesAsync()
        {
            return await Task.FromResult(new List<ActivityLogModel>());
        }
    }
}
