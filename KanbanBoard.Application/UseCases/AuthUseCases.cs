using KanbanBoard.Application.DTOs;
using KanbanBoard.Application.Interfaces;
using KanbanBoard.Domain.Entities;

namespace KanbanBoard.Application.UseCases
{
    public class AuthUseCases
    {
        private readonly IUserRepository _userRepository;

        public AuthUseCases(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User?> RegisterAsync(RegisterDto dto)
        {
            var exists = await _userRepository.ExistsAsync(dto.Email);
            if (exists) return null;

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            return await _userRepository.CreateAsync(user);
        }

        public async Task<User?> LoginAsync(LoginDto dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);
            if (user == null) return null;

            var valid = BCrypt.Net.BCrypt.Verify(dto.Password, user.Password);
            if (!valid) return null;

            return user;
        }
    }
}