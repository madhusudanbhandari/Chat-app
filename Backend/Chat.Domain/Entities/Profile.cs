namespace Chat.Domain.Entities;

public class UserProfile
{
    public int Id{get;set;}
    public string FullName{get;set;}=string.Empty;
    public string Email{get;set;}=string.Empty;
    public string Photo{get;set;}=string.Empty;
    
    public bool isVerified{get;set;}
    public int UserId{get;set;}
    public User? User{get;set;}
}