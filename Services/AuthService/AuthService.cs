using Microsoft.EntityFrameworkCore;
using TestProject.Auth;
using TestProject.DBContext;
using TestProject.Models;

namespace TestProject.Services.AuthService
{
    public class AuthService
    {
        private readonly AppDbContext context;
        private readonly AuthHelper helper;

        public AuthService(AppDbContext context, AuthHelper helper)
        {
            this.context = context;
            this.helper = helper;
        }

        public async Task<string> Login(string name)
        {
            User? user = await context.Users
                .FirstOrDefaultAsync(x => x.Name == name);
            if (user == null)
                return "Incorrect name";

            return helper.GenerateToken(user);
        }
    }
}