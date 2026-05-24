using TechnicalExamination.Domain.Base;

namespace TechnicalExamination.Domain.Users;

public interface IUserRepository : IGenericRepository<User>
{
    public Task VerifyPhoneNumberAsync(int userId);
    public Task<User?> GetUserByUserNameAsync(string userName);
    public Task ChangeUserNameAsync(int userId, string newUserName);
}