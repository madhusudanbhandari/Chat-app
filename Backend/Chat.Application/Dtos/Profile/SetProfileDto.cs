namespace Chat.Application.Dtos;

public class SetProfileDto
{
    public string FullName{get;set;}=string.Empty;
    public string Email{get;set;}=string.Empty;
    public string Photo{get;set;}=string.Empty;
    public bool isVerified{get;set;}
    public int UserId{get;set;}
}