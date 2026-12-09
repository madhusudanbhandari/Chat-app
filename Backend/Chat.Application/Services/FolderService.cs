using AutoMapper;
using Chat.Application.Dtos;
using Chat.Application.Interface;
using Chat.Domain.Entities;

namespace Chat.Application.Service;

public class FolderService : IFolderService
{
    private readonly IFolderRepository _folderRepository;
    private readonly IMapper _mapper;
    public FolderService(IFolderRepository folderRepository,IMapper mapper)
    {
        _folderRepository=folderRepository;
        _mapper=mapper;
    }

    public async Task<ViewFolderDto> AddFolder(int userId,AddFolderDto dto)
    {
        var folder=new Folder
        {
            FolderName=dto.FolderName,
            OwnerId=userId,
            CreatedAt=DateTime.UtcNow,
            UpdatedAt=dto.UpdatedAt
        };

        await _folderRepository.AddFolder(folder);
        await _folderRepository.SaveChangesAsync();

        return _mapper.Map<ViewFolderDto>(folder);
        
    }

    public async Task<ViewFolderDto?> ViewFolder(int id, int ownerId)
    {
        var folder=await _folderRepository.ViewFolderById(id, ownerId);

        if(folder==null)    
            throw new Exception("Cannot find the folder");

        return _mapper.Map<ViewFolderDto>(folder);
    }

    public async Task<List<ViewFolderDto>> ViewAllFolders(int userId)
    {
        var folders=await _folderRepository.ViewAllFoldersByUserId(userId);

        return _mapper.Map<List<ViewFolderDto>>(folders);
    }

    public async Task<ViewFolderDto?> UpdateFolder(int userId,int id,UpdateFolderDto dto)
    {
        var folder=await _folderRepository.ViewFolderById(id, userId);

        if(folder==null)
            throw new Exception("cannot find the folder");

        var folderOwner=folder.OwnerId;
        if (userId != folderOwner)
        {
            throw new Exception("you cannot update others folders");
        }
        
        folder.FolderName=dto.FolderName;
        folder.UpdatedAt=dto.UpdatedAt;

        await _folderRepository.SaveChangesAsync();

        return _mapper.Map<ViewFolderDto>(folder);

    }

    public async Task<string?> DeleteFolder(int userId,int folderId)
    {
        var folder=await _folderRepository.ViewFolderById(folderId, userId);

        if(folder==null)
            throw new Exception("cannot find the folder");

        if(folder.OwnerId!=userId)
            throw new Exception("You donot own this folder");

        await _folderRepository.DeleteFolder(folderId);

        await _folderRepository.SaveChangesAsync();

        return "Deleted Successfully";


    }

}