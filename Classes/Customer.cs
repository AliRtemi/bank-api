namespace WebApplication1.Classes;

public class Customer
{
    public Guid Id { get; set; }
    public string FullName {  get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber {  get; set; } = string.Empty;
    public decimal AccountBalance {  get; set; }
    public DateTimeOffset CreatedAt {  get; set; }
    public List<Account> Accounts { get; set; } = [];
}
