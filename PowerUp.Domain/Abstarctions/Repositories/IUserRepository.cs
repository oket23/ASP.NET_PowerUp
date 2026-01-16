using PowerUp.Domain.Models.Users;
using PowerUp.Domain.Requests.Users;
using PowerUp.Domain.Responses;

namespace PowerUp.Domain.Abstarctions.Repositories;

public interface IUserRepository
{
    void Add(User user);
    void Update(User user);
    void Delete(User user);
    Task<ResponseList<User>> GetAll(UserRequest request, CancellationToken cancellationToken);
    ValueTask<User?> GetById(int id, CancellationToken cancellationToken);
    Task<User?> GetByEmail(string email, CancellationToken cancellationToken);
    Task<bool> IsEmailExist(string email, CancellationToken cancellationToken);
}