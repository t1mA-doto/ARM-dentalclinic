using ARM.Data;
using ARM.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ARM.Core.Services
{
    internal class UserServices
    {
        private readonly AppDbContext _context;
        private User? _currentUser;
        public UserServices(AppDbContext context)
        {
            _context = context;
        }
        public string GetUserName()
        {
            return _currentUser?.FullName ?? "Гость";
        }
        public async Task<User?> AuthenticateAsync(string login, string password)
        {
            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Login == login && u.Password == password);
                if (user != null && user.IsActive == true)
                {
                    _currentUser = user;
                }
                return user;
            }
            catch (Exception ex) {
                System.Diagnostics.Debug.WriteLine($"Ошибка авторизации: {ex.Message}");
                return null;
            }
        }
        public void Logout()
        {
            _currentUser = null;
        }
    }
}
