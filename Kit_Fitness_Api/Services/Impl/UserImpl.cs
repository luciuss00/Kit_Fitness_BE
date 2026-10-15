using Kit_Fitness_Api.Data;
using Kit_Fitness_Api.DTOs.Req.User;
using Kit_Fitness_Api.DTOs.Res.User;
using Kit_Fitness_Api.Models;
using Kit_Fitness_Api.Services.IService;
using Microsoft.EntityFrameworkCore;

namespace Kit_Fitness_Api.Services.Impl
{
    public class UserImpl : IUserService
    {
        private readonly KitFitnessContext _context;

        public UserImpl(KitFitnessContext context)
        {
            _context = context;
        }

        public async Task<UserSummaryResponse?> GetByIdAsync(long id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);
            if (user == null) return null;
            return ToResponse(user);
        }

        public async Task<UserSummaryResponse> CreateAsync(UserCreateRequest request)
        {
            // Nếu người dùng không nhập TargetCalories, hệ thống tự động tính toán
            int calculatedCalories = request.TargetCalories ?? CalculateTargetCalories(
                request.Weight,
                request.Height,
                request.Age,
                request.Gender,
                request.ActivityLevel,
                request.Goal,
                request.WeeklyRateKg
            );

            var user = new User
            {
                UserName = request.UserName,
                TargetCalories = calculatedCalories,
                Height = request.Height,
                Weight = request.Weight,
                UserType = request.UserType ?? "USER",
                MealPerDay = request.MealPerDay,
                Age = request.Age,
                Gender = request.Gender,
                ActivityLevel = request.ActivityLevel,
                Goal = request.Goal,
                WeeklyRateKg = request.WeeklyRateKg,
                TargetWeightKg = request.TargetWeightKg,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return ToResponse(user);
        }

        public async Task<UserSummaryResponse?> UpdateAsync(long id, UserUpdateRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);
            if (user == null) return null;

            // Cập nhật các trường cơ bản trước để có dữ liệu mới nhất tính toán
            user.UserName = request.UserName ?? user.UserName;
            user.Height = request.Height ?? user.Height;
            user.Weight = request.Weight ?? user.Weight;
            user.UserType = request.UserType ?? user.UserType;
            user.MealPerDay = request.MealPerDay ?? user.MealPerDay;
            user.Age = request.Age ?? user.Age;
            user.Gender = request.Gender ?? user.Gender;
            user.ActivityLevel = request.ActivityLevel ?? user.ActivityLevel;
            user.Goal = request.Goal ?? user.Goal;
            user.WeeklyRateKg = request.WeeklyRateKg ?? user.WeeklyRateKg;
            user.TargetWeightKg = request.TargetWeightKg ?? user.TargetWeightKg;

            // Xử lý TargetCalories: 
            // - Nếu request có truyền lên TargetCalories rõ ràng -> Dùng giá trị đó.
            // - Nếu request KHÔNG truyền TargetCalories -> Tự động tính lại dựa trên các chỉ số vừa cập nhật (Weight, Age, Goal, ActivityLevel...).
            if (request.TargetCalories.HasValue)
            {
                user.TargetCalories = request.TargetCalories.Value;
            }
            else
            {
                user.TargetCalories = CalculateTargetCalories(
                    user.Weight,
                    user.Height,
                    user.Age,
                    user.Gender,
                    user.ActivityLevel,
                    user.Goal,
                    user.WeeklyRateKg
                );
            }

            user.UpdatedAt = DateTime.UtcNow;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return ToResponse(user);
        }

        /// <summary>
        /// Hàm helper tính toán Target Calories dựa trên công thức Mifflin-St Jeor và TDEE
        /// </summary>
        private static int CalculateTargetCalories(decimal? weight, decimal? height, int? age, string? gender, string? activityLevel, string? goal, double? weeklyRateKg)
        {
            decimal w = weight ?? 60.0m;
            decimal h = height ?? 170.0m;
            int ag = age ?? 25;
            string gen = gender?.ToUpper() ?? "MALE";
            string act = activityLevel?.ToUpper() ?? "SEDENTARY";
            string gl = goal?.ToUpper() ?? "MAINTAIN";
            double rate = weeklyRateKg ?? 0.5;

            decimal bmr;
            if (gen == "MALE")
                bmr = (10m * w) + (6.25m * h) - (5m * ag) + 5;
            else
                bmr = (10m * w) + (6.25m * h) - (5m * ag) - 161;

            double multiplier = act switch
            {
                "LIGHT" => 1.375,       // Tập nhẹ 1-3 buổi/tuần
                "MODERATE" => 1.55,     // Tập vừa 3-5 buổi/tuần
                "ACTIVE" => 1.725,      // Tập nhiều 6-7 buổi/tuần
                "VERY_ACTIVE" => 1.9,   // Vận động rất nặng / VĐV
                _ => 1.2                // SEDENTARY (Ít vận động)
            };
            double bmr1 = (double)bmr; // ép kiểu
            double tdee = bmr1 * multiplier;
            double targetCalories = tdee;
            double dailyAdjustment = rate * 1000;
            if (gl == "LOSE_WEIGHT")
            {
                targetCalories = tdee - dailyAdjustment;
                double minAllowedCalories = (gender == "FEMALE") ? 1200 : 1500;
                if (targetCalories < minAllowedCalories)
                {
                    targetCalories = minAllowedCalories;
                }
            }
            else if (gl == "GAIN_WEIGHT")
            {
                targetCalories = tdee + dailyAdjustment;
            }
            else
            {
                targetCalories = tdee;
            }

            return (int)Math.Round(targetCalories);
        }

        private static UserSummaryResponse ToResponse(User u)
        {
            return new UserSummaryResponse
            {
                Id = u.Id,
                UserName = u.UserName,
                TargetCalories = u.TargetCalories,
                Height = u.Height,
                Weight = u.Weight,
                UserType = u.UserType,
                MealPerDay = u.MealPerDay,
                Age = u.Age,
                Gender = u.Gender,
                ActivityLevel = u.ActivityLevel,
                Goal = u.Goal,
                WeeklyRateKg = u.WeeklyRateKg,
                TargetWeightKg = u.TargetWeightKg,
                CreatedAt = u.CreatedAt,
                UpdatedAt = u.UpdatedAt,
                IsDeleted = u.IsDeleted
            };
        }
    }
}