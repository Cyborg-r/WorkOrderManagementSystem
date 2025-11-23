using MongoDB.Driver;
using WorkOrderManagementSystem.Models;
using WorkOrderManagementSystem.Models.DTOs;
using BCrypt.Net;

namespace WorkOrderManagementSystem.Services;

public class AuthService
{
    private readonly MongoDbService _mongoDb;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuthService(MongoDbService mongoDb, IHttpContextAccessor httpContextAccessor)
    {
        _mongoDb = mongoDb;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<User?> LoginAsync(LoginDto loginDto)
    {
        var user = await _mongoDb.Users.Find(u => u.Username == loginDto.Username && u.IsActive).FirstOrDefaultAsync();
        
        if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
        {
            return null;
        }

        return user;
    }

    public async Task<bool> RegisterAsync(User user, string password)
    {
        var existingUser = await _mongoDb.Users.Find(u => u.Username == user.Username || u.Email == user.Email).FirstOrDefaultAsync();
        
        if (existingUser != null)
        {
            return false;
        }

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
        user.CreatedAt = DateTime.UtcNow;
        
        await _mongoDb.Users.InsertOneAsync(user);
        return true;
    }

    public async Task<User?> GetUserByIdAsync(string userId)
    {
        return await _mongoDb.Users.Find(u => u.Id == userId).FirstOrDefaultAsync();
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        return await _mongoDb.Users.Find(_ => true).ToListAsync();
    }

    public async Task<bool> UpdateUserAsync(User user)
    {
        var result = await _mongoDb.Users.ReplaceOneAsync(u => u.Id == user.Id, user);
        return result.ModifiedCount > 0;
    }

    public async Task<bool> DeleteUserAsync(string userId)
    {
        var update = Builders<User>.Update.Set(u => u.IsActive, false);
        var result = await _mongoDb.Users.UpdateOneAsync(u => u.Id == userId, update);
        return result.ModifiedCount > 0;
    }

    public async Task InitializeDefaultAdminAsync()
    {
        var adminExists = await _mongoDb.Users.Find(u => u.Username == "admin").FirstOrDefaultAsync();
        
        if (adminExists == null)
        {
            var admin = new User
            {
                Username = "admin",
                Email = "admin@repairshop.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                Role = "Admin",
                FullName = "System Administrator",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            
            await _mongoDb.Users.InsertOneAsync(admin);
        }
    }
}


