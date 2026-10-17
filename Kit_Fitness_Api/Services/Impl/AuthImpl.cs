using Kit_Fitness_Api.Data;
using Kit_Fitness_Api.DTOs.Req.Auth;
using Kit_Fitness_Api.DTOs.Res.Auth;
using Kit_Fitness_Api.DTOs.Res.User;
using Kit_Fitness_Api.Models;
using Kit_Fitness_Api.Models.Auth;
using Kit_Fitness_Api.Security;
using Kit_Fitness_Api.Services.IService;
using Microsoft.EntityFrameworkCore;

namespace Kit_Fitness_Api.Services.Impl
{
    public class AuthImpl : IAuthService
    {
        private readonly KitFitnessContext _context;
        private readonly JwtTokenProvider _jwtProvider;

        public AuthImpl(KitFitnessContext context, JwtTokenProvider jwtProvider)
        {
            _context = context;
            _jwtProvider = jwtProvider;
        }

        public async Task RegisterAsync(RegisterRequest req)
        {
            var exists = await _context.Accounts.AnyAsync(a => a.Email == req.Email);
            if (exists) throw new Exception("Email đã tồn tại");

            if (req.Password != req.ConfirmPassword) throw new Exception("Mật khẩu không khớp");

            var user = new User
            {
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                UserType = "FREE",
                IsDeleted = false
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var account = new Account
            {
                UserId = user.Id,
                Email = req.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Status = "ACTIVE",
                IsDeleted = false
            };

            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest req)
        {
            var account = await _context.Accounts.Include(a => a.User)
                .FirstOrDefaultAsync(a => a.Email == req.Email);
            if (account == null) throw new Exception("Tài khoản không tồn tại");
            if (!BCrypt.Net.BCrypt.Verify(req.Password, account.PasswordHash))
                throw new Exception("Mật khẩu không đúng");

            var accessToken = _jwtProvider.GenerateAccessToken(account);
            var refresh = _jwtProvider.GenerateRefreshToken(account.Id);
            _context.RefreshTokens.Add(refresh);
            await _context.SaveChangesAsync();

            var user = account.User;
            var userDto = new UserSummaryResponse
            {
                Id = user.Id,
                UserName = user.UserName,
                TargetCalories = user.TargetCalories,
                Height = user.Height,
                Weight = user.Weight,
                UserType = user.UserType,
                MealPerDay = user.MealPerDay,
                Age = user.Age,
                Gender = user.Gender,
                ActivityLevel = user.ActivityLevel,
                Goal = user.Goal,
                WeeklyRateKg = user.WeeklyRateKg,
                TargetWeightKg = user.TargetWeightKg,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
                IsDeleted = user.IsDeleted
            };

            return new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = refresh.Token,
                User = userDto
            };
        }

        public async Task ForgotPasswordAsync(ForgotPasswordRequest req)
        {
            var account = await _context.Accounts.FirstOrDefaultAsync(a => a.Email == req.Email);
            if (account == null) return; // do not reveal

            // Generate a simple token and store in ProviderId for demo purposes
            //var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
            //account.ProviderId = token;
            //await _context.SaveChangesAsync();

            // In production: send email with reset link containing token
        }

        public async Task ResetPasswordAsync(ResetPasswordRequest req, long accountId)
        {
            if (req.NewPassword != req.ConfirmNewPassword)
            {
                throw new Exception("Mật khẩu mới không khớp");
            }

            var account = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == accountId);
            if (account == null)
            {
                throw new Exception("Tài khoản không tồn tại");
            }

            // Verify old password
            if (!BCrypt.Net.BCrypt.Verify(req.OldPassword, account.PasswordHash))
            {
                throw new Exception("Mật khẩu cũ không đúng");
            }

            account.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.NewPassword);
            account.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        public async Task<AuthResponse> RefreshTokenAsync(string refreshToken)
        {
            var rt = await _context.RefreshTokens.Include(r => r.Account).ThenInclude(a => a.User)
                .FirstOrDefaultAsync(r => r.Token == refreshToken);
            if (rt == null || rt.Revoked || rt.ExpiresAt <= DateTime.UtcNow) throw new Exception("Invalid refresh token");

            // Revoke old token
            rt.Revoked = true;

            var account = rt.Account;
            var newAccess = _jwtProvider.GenerateAccessToken(account);
            var newRefresh = _jwtProvider.GenerateRefreshToken(account.Id);
            _context.RefreshTokens.Add(newRefresh);

            await _context.SaveChangesAsync();

            var user = account.User;
            var userDto = new UserSummaryResponse
            {
                Id = user.Id,
                UserName = user.UserName,
                TargetCalories = user.TargetCalories,
                Height = user.Height,
                Weight = user.Weight,
                UserType = user.UserType,
                MealPerDay = user.MealPerDay,
                Age = user.Age,
                Gender = user.Gender,
                ActivityLevel = user.ActivityLevel,
                Goal = user.Goal,
                WeeklyRateKg = user.WeeklyRateKg,
                TargetWeightKg = user.TargetWeightKg,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
                IsDeleted = user.IsDeleted
            };

            return new AuthResponse
            {
                AccessToken = newAccess,
                RefreshToken = newRefresh.Token,
                User = userDto
            };
        }
    }
}