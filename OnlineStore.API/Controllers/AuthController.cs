using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using OnlineStore.API.Authentication;
using OnlineStore.API.Models.DTOs;
using OnlineStore.API.Repositories;
using System.Net.Http.Headers;

namespace OnlineStore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly ITokenRepository tokenRepository;
        private readonly JwtTokenService jwtTokenService;
        private readonly HttpClient _httpClient;

        public AuthController(UserManager<IdentityUser> userManager, ITokenRepository tokenRepository, JwtTokenService jwtTokenService, HttpClient httpClient)
        {
            this.userManager = userManager;
            this.tokenRepository = tokenRepository;
            this.jwtTokenService = jwtTokenService;
            _httpClient = httpClient;
        }

        [HttpPost]
        [Route("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto registerRequestDto)
        {
            var identityUser = new IdentityUser
            {
                UserName = registerRequestDto.Username,     
                Email = registerRequestDto.Username       
            };
            var identityResult = await userManager.CreateAsync(identityUser, registerRequestDto.Password);
            if (identityResult.Succeeded)
            {
                if (registerRequestDto.Roles != null && registerRequestDto.Roles.Any())
                {
                    identityResult = await userManager.AddToRolesAsync(identityUser, registerRequestDto.Roles); // AddToRolesAsync() is basically adding role information related to that user into another table in the Identity database.
                    if (identityResult.Succeeded)
                    {
                        return Ok(new { Message = "User registered successfully with roles." });
                    }
                }
            }
            return BadRequest("Something went wrong while adding roles.");
        }

        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequestDto)
        {
            // check if the login request dto already exists in the database or not using FindByEmailAsync
            var user = await userManager.FindByEmailAsync(loginRequestDto.Username);
            if (user != null)
            {
                var isPasswordCorrect = await userManager.CheckPasswordAsync(user, loginRequestDto.Password);
                if (isPasswordCorrect)
                {
                    var token = jwtTokenService.GenerateToken(user.Id, user.Email);
                    var request = new HttpRequestMessage(HttpMethod.Post, "https://localhost:7144/api/JwtValidations/validate");
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    var response = await _httpClient.SendAsync(request);
                    var result = await response.Content.ReadAsStringAsync();
                    return Ok(new
                    {
                        Message = "Person has been logged in",
                        Token = token,
                        Result = result
                    });
                }
                else
                {
                    return BadRequest("The Password is incorrect");
                }
            }
            else
            {
                return BadRequest("Invalid User Name or Password.");
            }
        }
    }
}
