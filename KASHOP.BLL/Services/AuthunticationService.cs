using KASHOP.BLL.Common;
using KASHOP.DAL;
using KASHOP.DAL.Dto;
using KASHOP.DAL.Models;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace KASHOP.BLL.Services
{
    public class AuthunticationService : IAuthunticationService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;
        private readonly IConfiguration _confg;

        public AuthunticationService(UserManager<ApplicationUser> userManager, IEmailSender emailSender, IConfiguration confg
            )
        {
            _userManager = userManager;
            _emailSender = emailSender;
            _confg = confg;
        }
        public async Task<Result<bool>> RegisterAsync(RegisterRequest request)
        {
            try
            {
                var user = request.Adapt<ApplicationUser>();
                var result = await _userManager.CreateAsync(user, request.Password);
                if (!result.Succeeded) return new Result<bool>
                {
                    Success = false,
                    Message = "Failed to register user",
                    Data = false,
                    Errors = result.Errors.Select(e => e.Description).ToList()

                };
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                token = Uri.EscapeDataString(token);
                var emailURL = $"https://localhost:7166/api/Account/ConfirmEmail?token={token}&userId={user.Id}";
                await _emailSender.SendEmailAsync(request.Email, "confirm email", "<div><h2>welcome to KAShop app</h2>" +
                    $"<a href='{emailURL}'> confirm</a>" +

                    "<div>");
                return new Result<bool>
                {
                    Success = true,
                    Message = "registeration sucsesfully ",
                    Data = true,
                };

            }
            catch (Exception ex) {

                return new Result<bool>
                {
                    Success = false,
                    Message = ex.InnerException.Message,
                    Data = false,


                };
        }

        }

        public async Task<Result<bool>> ConfirmEmail(ConfirmationRequest request)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(request.UserId);
                if (user is null) {

                    return new Result<bool> {

                        Success = false,
                        Message = "user not found",
                        Data = false,
                    };
                }
                request.Token = Uri.UnescapeDataString(request.Token);
                var result = await _userManager.ConfirmEmailAsync(user, request.Token);

                return new Result<bool>
                {
                    Success = result.Succeeded,
                    Message = result.Succeeded ? "success" : "failed to confirm emial",
                    Data = result.Succeeded,

                };
            }
            catch (Exception ex) {

                return new Result<bool>
                {
                    Success = false,
                    Message = ex.InnerException?.Message,
                    Data = false,
                };
            } 
            }

        private async Task<string> GenrateToken(ApplicationUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var userClaims = new List<Claim>() {

                new Claim(ClaimTypes.NameIdentifier,user.Id),
                new Claim(ClaimTypes.Name,user.UserName),
                new Claim(ClaimTypes.Email,user.Email),
                new Claim(ClaimTypes.Role,string.Join(",",roles))


            };

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_confg["ApiSettings:SecretKey"]));

            var creds = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _confg["ApiSettings:issuer"],
                audience: _confg["ApiSettings:audience"],
                claims: userClaims,
                expires: DateTime.UtcNow.AddDays(20),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(request.Email);
                if (user == null) return new Result<LoginResponse>
                {
                    Success = false,
                    Message = "Invalid Email ",
                };
                if (!await _userManager.IsEmailConfirmedAsync(user))
                {

                    return new Result<LoginResponse>
                    {
                        Success = false,
                        Message = "Email Not Confirmed"
                    };
                }
                var isPasswordValid = await _userManager.CheckPasswordAsync(user, request.Password);
                if (!isPasswordValid) return new Result<LoginResponse>
                {
                    Success = false,
                    Message = "Invalid Password"
                };

                return new Result<LoginResponse>
                {
                    Success =true ,
                    Message = "Success",
                    Data = new LoginResponse
                    {
                        AccessToken = await GenrateToken(user),
                    }
                };

            }
            catch (Exception ex)
            {
                return new Result<LoginResponse>
                {
                    Success = false,
                    Message = ex.InnerException.Message,
                };
            }

        }
    }
}
