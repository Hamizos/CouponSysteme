namespace CouponSysteme.Data
{
    public class DiscountCode
    {
        public int Id { get; set; }
        public string Code { get; set; } = default!;
        public bool IsUsed { get; set; }
    }
}
