using CodeCraft.DTO;
using CodeCraft.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CodeCraft.Controllers.LoginPages
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IConfiguration configuration;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            IConfiguration configuration)
        {
            this.userManager = userManager;
            this.configuration = configuration;
        }



        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDTO registerDTO)
        {
            // 1. Check validation
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid data",
                    Errors = ModelState
                        .Where(x => x.Value.Errors.Count > 0)
                        .ToDictionary(
                            x => x.Key,
                            x => x.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                        )
                });
            }

            // 2. Check email
            var existingUser = await userManager.FindByEmailAsync(registerDTO.Email);

            if (existingUser != null)
            {
                return Conflict(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Email already exists"
                });
            }

            // 3. Create user
            var user = new ApplicationUser
            {
                UserName = registerDTO.Email,
                Email = registerDTO.Email,
                FullName = registerDTO.FullName
            };

            var result = await userManager.CreateAsync(user, registerDTO.Password);

            // 4. Check Identity result
            if (!result.Succeeded)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = string.Join(", ", result.Errors.Select(e => e.Description))
                });
            }

            // 5. Return success
            return StatusCode(201, new ApiResponse<RegisterDTO>
            {
                Success = true,
                Message = "Account created successfully",
                Data = new RegisterDTO
                {
                    
                    //Password = user.PasswordHash,
                    FullName = user.FullName!,
                    Email = user.Email!

                }
            });
        }






        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO loginDTO)
        {
            // 1. Check validation
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid data"
                });
            }

            // 2. Find user
            var user = await userManager.FindByEmailAsync(loginDTO.Email);

            if (user == null)
            {
                return Unauthorized(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid email or password"
                });
            }

            // 3. Check password
            bool passwordCorrect = await userManager.CheckPasswordAsync(
                user,
                loginDTO.Password
            );

            if (!passwordCorrect)
            {
                return Unauthorized(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid email or password"
                });
            }

            // 4. Create Claims
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id),
        new Claim(ClaimTypes.Email, user.Email!),
        new Claim(ClaimTypes.Name, user.FullName!)
    };

            // 5. Create Secret Key
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["JWT:SecritKey"]!)
            );

            // 6. Create Signing Credentials
            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            // 7. Set Token Expiration
            var expiration = DateTime.UtcNow.AddHours(1);

            // 8. Generate Token
            var token = new JwtSecurityToken(
                issuer: configuration["JWT:ValidIss"],
                audience: configuration["JWT:ValidAud"],
                claims: claims,
                expires: expiration,
                signingCredentials: credentials
            );

            // 9. Convert Token to String
            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            // 10. Return Response
            return Ok(new ApiResponse<LoginResponseDTO>
            {
                Success = true,
                Message = "Login successful",
                Data = new LoginResponseDTO
                {
                    Token = tokenString,
                    Expiration = expiration,
                    Email = user.Email!,
                    FullName = user.FullName!,
                    id = user.Id
                }
            });
        }


    }
}


