using Kit_Fitness_Api.DTOs.Res.Menu;

namespace Kit_Fitness_Api.DTOs.Res.UserActiveMenu;

public class UserActiveMenuResponse
{
    public long Id { get; set; }
    public bool IsActive { get; set; }
    public DateTime StartDate { get; set; }
    public MenuDetailResponse? Menu { get; set; }
}
