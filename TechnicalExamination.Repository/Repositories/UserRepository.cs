using Microsoft.EntityFrameworkCore;
using TechnicalExamination.Domain.Users;
using TechnicalExamination.Repository.DB;

namespace TechnicalExamination.Repository.Repositories;

public class UserRepository(AppDbContext dbContext) : GenericRepository<User>(dbContext), IUserRepository
{
    public async Task VerifyPhoneNumberAsync(int userId)
    {
        var user = await GetByIdAsync(userId);
        if (user is null)
            throw new ArgumentException($"User {userId} does not exist");
        user.IsVerified = true;
        DbContext.Users.Update(user);
        await DbContext.SaveChangesAsync();
    }

    public async Task<User?> GetUserByUserNameAsync(string userName)
    {
        var user =await DbContext.Users.FirstOrDefaultAsync(u => u.Username == userName);
        return user;
    }

    public async Task ChangeUserNameAsync(int userId, string newUserName)
    {
        var user = await GetUserByUserNameAsync(newUserName);
        if (user is not null)
            throw new ArgumentException($"User {newUserName} is already exist");
        
        user = await DbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null)
            throw new ArgumentException($"User {userId} does not exist");
        
        user.Username = newUserName;
        DbContext.Users.Update(user);
        await DbContext.SaveChangesAsync();
    }
}