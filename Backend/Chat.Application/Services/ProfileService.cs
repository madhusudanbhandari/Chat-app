using System.Net.NetworkInformation;
using System.Security.Cryptography.X509Certificates;
using Chat.Application.Dtos;
using Chat.Application.Interface;
using Chat.Domain.Entities;

namespace Chat.Application.Service;

public class ProfileService : IProfileService
{
    private readonly IProfileRepository _profileRepository;
    private readonly IUserRepository _userRepository;
   
    public ProfileService(IProfileRepository profileRepository,IUserRepository userRepository)
    {
        _profileRepository=profileRepository;
        _userRepository=userRepository;
    }

    public async Task<ViewProfileDto> SetProfile(int userId,SetProfileDto dto)
    {
        var user=await _userRepository.GetUserByEmail(dto.Email);

        if(user==null)
            throw new Exception("Cannot find the user");
            
        if(user.Id!=userId)
            throw new Exception("You cannot set the profile of other user");
        
        var profile=new UserProfile
        {
            FullName=dto.FullName,
            Email=dto.Email,
            Photo=dto.Photo,
            isVerified=dto.isVerified,
            UserId=dto.UserId

        };

        await _profileRepository.AddProfile(profile);
        await _profileRepository.SaveChangesAsync();

        return new ViewProfileDto
        {
            Id=profile.Id,
            FullName=dto.FullName,
            Email=dto.Email,
            Photo=dto.Photo,
            isVerified=dto.isVerified,
            UserId=dto.UserId
        };
    }

    public async Task<ViewProfileDto?> ViewMyProfile(int id)
    {
        var myProfile=await _profileRepository.GetProfileById(id);

        if(myProfile==null)
            throw new Exception("Cannot find the profile");

        
        return new ViewProfileDto
        {
            Id=myProfile.Id,
            FullName=myProfile.FullName,
            Email=myProfile.Email,
            Photo=myProfile.Photo,
            isVerified=myProfile.isVerified,
            UserId=myProfile.UserId
        };
    }

    public async Task<ViewProfileDto?> UpdateMyProfile(int id,UpdateProfileDto dto)
    {
        var profile=await _profileRepository.GetProfileById(id);

        if(profile==null)
            throw new Exception("Cannot find the profile");

        profile.FullName=dto.FullName;
        profile.Email=dto.Email;
        profile.Photo=dto.Photo;
        profile.isVerified=dto.isVerified;

        await _profileRepository.SaveChangesAsync();

        return new ViewProfileDto
        {
            Id=profile.Id,
            FullName=dto.FullName,
            Email=dto.Email,
            Photo=dto.Photo,
            isVerified=dto.isVerified,
            
        };
    }



}