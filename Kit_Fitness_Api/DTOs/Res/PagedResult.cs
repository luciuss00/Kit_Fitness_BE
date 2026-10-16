namespace Kit_Fitness_Api.DTOs.Res
{
    public class PagedResult<T>
    {
        public int Limit { get; set; }
        public long? NextId { get; set; }
        public bool HasMore { get; set; }
        public List<T> Items { get; set; } = new List<T>();
    }
}
