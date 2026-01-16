using PowerUp.Application.Services.Auth.Jwt;
using PowerUp.Domain.Abstarctions;
using PowerUp.Domain.Abstarctions.Repositories;
using PowerUp.Domain.Enums;
using PowerUp.Domain.Enums.User;
using PowerUp.Domain.Models.Users;
using PowerUp.Shared.Hash;

namespace PowerUp.Application.Services.Auth;

public class AuthService
{
    private readonly IJwtGenerator _generator;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AuthService(IJwtGenerator generator, IUserRepository userRepository, IUnitOfWork unitOfWork)
    {
        _generator = generator;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<AuthResponse> Login(LoginUserRequest request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmail(request.Email, cancellationToken);

        if (user == null)
        {
           throw new ArgumentException($"User with email {request.Email} not found");
        }

        if (!HasherUtil.VerifyPassword(request.Password, user.PasswordHash))
        {
            throw new ArgumentException($"User with email {request.Email} does not match password");
        }
        
        return new AuthResponse
        {
            Token = _generator.GenerateToken(request.Email, user.Role),
            User = user
        };
    }

    public async Task<AuthResponse> Register(RegisterUserRequest request, CancellationToken cancellationToken)
    {
        var isEmailExist = await _userRepository.IsEmailExist(request.Email, cancellationToken);
        
        if (isEmailExist)
        {
            throw new ArgumentException($"User with email {request.Email} already exists");
        }

        var user = new User
        {
            Email = request.Email,
            PasswordHash = HasherUtil.HashPassword(request.Password),
            DateOfBirth = request.DateOfBirth,
            NickName = request.NickName,
            CreatedAt = DateTime.UtcNow,
            Gender = request.Gender,
            Role = UserRole.User
        };
        
        _userRepository.Add(user);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return new AuthResponse
        {
            Token = _generator.GenerateToken(request.Email, UserRole.User),
            User = user
        };
    }
}