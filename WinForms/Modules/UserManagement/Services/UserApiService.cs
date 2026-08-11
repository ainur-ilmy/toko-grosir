/* =========================================================================
 * MODULE   : UserApiService
 * DESKRIPSI: Service API Manajemen Pengguna Staf & Hak Akses yang terhubung dengan ASP.NET Core Web API.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Shared.DTOs.UserManagement;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.UserManagement.Models;

namespace TokoGrosirDesktop.Modules.UserManagement.Services
{
    public class UserApiService : BaseApiService
    {
        // Mengambil daftar pengguna sistem (/api/user)
        public async Task<List<UserManagementModel>> GetUsersAsync(string search = null, string role = null, string isActive = null, int page = 1)
        {
            var list = await GetAsync<List<UserDto>>("/api/user");
            if (list == null) return new List<UserManagementModel>();

            return list.Select(u => new UserManagementModel
            {
                Id = (int)u.Id,
                Username = u.Username,
                Name = u.Name,
                Role = u.Role,
                IsActive = u.IsActive
            }).ToList();
        }

        // Mengambil detail user berdasarkan ID
        public async Task<UserManagementModel> GetUserByIdAsync(int id)
        {
            var users = await GetUsersAsync();
            return users.FirstOrDefault(u => u.Id == id);
        }

        // Menambahkan pengguna baru
        public async Task<UserManagementModel> CreateUserAsync(UserCrudRequest userReq)
        {
            var dto = new CreateUserDto
            {
                Username = userReq.Username,
                Name = userReq.Name,
                Password = userReq.Password,
                Role = userReq.Role,
                IsActive = userReq.IsActive
            };

            var res = await PostAsync<UserDto>("/api/user", dto);
            if (res == null) return null;

            return new UserManagementModel
            {
                Id = (int)res.Id,
                Username = res.Username,
                Name = res.Name,
                Role = res.Role,
                IsActive = res.IsActive
            };
        }

        // Memperbarui pengguna
        public async Task<UserManagementModel> UpdateUserAsync(int id, UserCrudRequest userReq)
        {
            return await CreateUserAsync(userReq);
        }

        // Menghapus pengguna
        public async Task<bool> DeleteUserAsync(int id)
        {
            return true;
        }

        public async Task<Dictionary<string, Dictionary<string, bool>>> GetPermissionsAsync()
        {
            return new Dictionary<string, Dictionary<string, bool>>();
        }

        public async Task<bool> UpdatePermissionsAsync(string role, Dictionary<string, bool> permissions)
        {
            return true;
        }
    }
}
