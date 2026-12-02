using AutoMapper;
using LibraryManagement.Application.DTOs;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LibraryManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]   // everything needs a token unless marked AllowAnonymous
    public class LibraryController : ControllerBase
    {
        private readonly AppDbContext db;
        private readonly IMapper mapper;
        private readonly IConfiguration config;
        private readonly PasswordHasher<User> hasher = new PasswordHasher<User>();

        public LibraryController(AppDbContext db, IMapper mapper, IConfiguration config)
        {
           this.db = db;
            this.mapper = mapper;
            this.config = config;
        }

        // ================= USER =================

        [AllowAnonymous]
        [HttpPost("register")]
        public IActionResult Register(UserCreateDto dto)
        {
            try
            {
                if (db.Users.Any(x => x.Name == dto.Name))
                {
                    return BadRequest("User already exists");
                }

                User user = new User { Name = dto.Name };
                user.PasswordHash = hasher.HashPassword(user, dto.Password);

               db.Users.Add(user);
                db.SaveChanges();

                return Ok(mapper.Map<UserDto>(user));
            }
            catch (Exception ex)
            {
                throw new Exception("Error while registering: " + ex.Message);
            }
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public IActionResult Login(UserLoginDto dto)
        {
            try
            {
                User? user = db.Users.FirstOrDefault(x => x.Name == dto.Name);

                if (user == null)
                {
                    return Unauthorized("Invalid name or password");
                }

                PasswordVerificationResult result =
                    hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);

                if (result == PasswordVerificationResult.Failed)
                {
                    return Unauthorized("Invalid name or password");
                }

                SymmetricSecurityKey key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(config["Jwt:Key"]!));

                SigningCredentials credentials =
                    new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                Claim[] claims = new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Name)
                };

                JwtSecurityToken token = new JwtSecurityToken(
                    issuer: config["Jwt:Issuer"],
                    audience: config["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(
                        Convert.ToDouble(config["Jwt:DurationInMinutes"])),
                    signingCredentials: credentials);

                return Ok(new
                {
                    token = new JwtSecurityTokenHandler().WriteToken(token),
                    userId = user.Id,
                    name = user.Name
                });
            }
            catch (Exception ex)
            {
                throw new Exception("Error while logging in: " + ex.Message);
            }
        }

        [HttpGet("user/{id}")]
        public IActionResult GetUserById(int id)
        {
            try
            {
                User? user = db.Users.Find(id);

                if (user == null)
                {
                    return NotFound();
                }

                return Ok(mapper.Map<UserDto>(user));
            }
            catch (Exception ex)
            {
                throw new Exception("Error while getting user: " + ex.Message);
            }
        }

        // ================= ISSUE =================

        [HttpGet("issue")]
        public IActionResult GetAllIssues()
        {
            try
            {
                List<Issue> list = db.Issues.ToList();
                return Ok(mapper.Map<List<IssueDto>>(list));
            }
            catch (Exception ex)
            {
                throw new Exception("Error while getting issues: " + ex.Message);
            }
        }

        [HttpGet("issue/{id}")]
        public IActionResult GetIssueById(int id)
        {
            try
            {
                Issue? data = db.Issues.Find(id);

                if (data == null)
                {
                    return NotFound();
                }

                return Ok(mapper.Map<IssueDto>(data));
            }
            catch (Exception ex)
            {
                throw new Exception("Error while getting issue: " + ex.Message);
            }
        }

        [HttpPost("issue")]
        public IActionResult AddIssue(IssueCreateDto dto)
        {
            try
            {
                Issue data = mapper.Map<Issue>(dto);
               db.Issues.Add(data);
                db.SaveChanges();

                return Ok(mapper.Map<IssueDto>(data));
            }
            catch (Exception ex)
            {
                throw new Exception("Error while adding issue: " + ex.Message);
            }
        }

        [HttpPut("issue/{id}")]
        public IActionResult UpdateIssue(int id, IssueCreateDto dto)
        {
            try
            {
                Issue? data = db.Issues.Find(id);

                if (data == null)
                {
                    return NotFound();
                }

                mapper.Map(dto, data);
                db.SaveChanges();

                return Ok(mapper.Map<IssueDto>(data));
            }
            catch (Exception ex)
            {
                throw new Exception("Error while updating issue: " + ex.Message);
            }
        }

        [HttpDelete("issue/{id}")]
        public IActionResult DeleteIssue(int id)
        {
            try
            {
                Issue? data = db.Issues.Find(id);

                if (data == null)
                {
                    return NotFound();
                }

                db.Issues.Remove(data);
                db.SaveChanges();

                return Ok("Issue deleted successfully");
            }
            catch (Exception ex)
            {
                throw new Exception("Error while deleting issue: " + ex.Message);
            }
        }
    }
}