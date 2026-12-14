using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinAxis.EInvoice.Domain.Entities;
using BCrypt.Net;
using FinAxis.EInvoice.API.Repositories;
using FinAxis.EInvoice.API.Service;

namespace FinAxis.EInvoice.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _repository;
        private readonly JwtTokenService _jwtTokenService;

        public UserController(IUserRepository repository, JwtTokenService jwtTokenService)
        {
            _repository = repository;
            _jwtTokenService = jwtTokenService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _repository.GetAllAsync();
            return Ok(users.Select(u => u.ToDto()));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _repository.GetByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(user.ToDto());
        }

        [HttpGet("by-username/{username}")]
        public async Task<IActionResult> GetByUsername(string username)
        {
            var user = await _repository.GetByUsernameAsync(username);
            if (user == null) return NotFound();
            return Ok(user.ToDto());
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
        {
            var newUser = new User
            {
                TenantId = dto.TenantId,
                Username = dto.Username,
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = string.IsNullOrWhiteSpace(dto.Role) ? "User" : dto.Role,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var created = await _repository.AddAsync(newUser);
            return CreatedAtAction(nameof(GetById), new { id = created.UserId }, created.ToDto());
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUserDto dto)
        {
            if (id != dto.UserId) return BadRequest();

            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.FullName = dto.FullName;
            existing.Email = dto.Email;
            existing.Role = dto.Role;
            existing.IsActive = dto.IsActive;

            var updated = await _repository.UpdateAsync(existing);
            return Ok(updated!.ToDto());
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repository.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _repository.GetByUsernameAsync(dto.Username);
            if (user == null || !user.IsActive)
                return Unauthorized("Invalid credentials");

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return Unauthorized("Invalid credentials");

            var (token, expiresAt) = _jwtTokenService.GenerateToken(user);

            return Ok(new LoginResponseDto(
                token,
                expiresAt,
                user.UserId,
                user.Username,
                user.FullName,
                user.Role
            ));
        }
    }
}