using AutoMapper;
using StreamHub.Application.Common.Interfaces;
using StreamHub.Application.DTOs.Channel;
using StreamHub.Domain.Entities;
using StreamHub.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StreamHub.Application.Services
{
    public class ChannelService : IChannelService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IFileStorageService _fileStorage;

        public ChannelService(IUnitOfWork unitOfWork, IMapper mapper, IFileStorageService fileStorage)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _fileStorage = fileStorage;
        }

        public async Task<IEnumerable<ChannelDto>> GetAllChannelsAsync(Guid? categoryId = null, string? searchTerm = null)
        {
            var channels = await _unitOfWork.Repository<Channel>().GetAllAsync();
            
            // Note: In a real app, filtering should be done at the repository level with IQueryable
            var query = channels.AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(c => c.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(c => c.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
            }

            return _mapper.Map<IEnumerable<ChannelDto>>(query.ToList());
        }

        public async Task<ChannelDto> GetChannelByIdAsync(Guid id)
        {
            var channel = await _unitOfWork.Repository<Channel>().GetByIdAsync(id);
            if (channel == null) throw new NotFoundException(nameof(Channel), id);
            return _mapper.Map<ChannelDto>(channel);
        }

        public async Task<ChannelDto> CreateChannelAsync(CreateChannelDto createChannelDto)
        {
            var category = await _unitOfWork.Repository<Category>().GetByIdAsync(createChannelDto.CategoryId);
            if (category == null) throw new BadRequestException("Invalid Category ID.");

            var channel = _mapper.Map<Channel>(createChannelDto);

            if (createChannelDto.Logo != null)
            {
                using var stream = createChannelDto.Logo.OpenReadStream();
                channel.LogoUrl = await _fileStorage.SaveFileAsync(stream, createChannelDto.Logo.FileName, "logos");
            }

            await _unitOfWork.Repository<Channel>().AddAsync(channel);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<ChannelDto>(channel);
        }

        public async Task UpdateChannelAsync(Guid id, UpdateChannelDto updateChannelDto)
        {
            var repo = _unitOfWork.Repository<Channel>();
            var channel = await repo.GetByIdAsync(id);
            if (channel == null) throw new NotFoundException(nameof(Channel), id);

            var category = await _unitOfWork.Repository<Category>().GetByIdAsync(updateChannelDto.CategoryId);
            if (category == null) throw new BadRequestException("Invalid Category ID.");

            _mapper.Map(updateChannelDto, channel);

            if (updateChannelDto.Logo != null)
            {
                if (!string.IsNullOrEmpty(channel.LogoUrl))
                {
                    await _fileStorage.DeleteFileAsync(channel.LogoUrl);
                }

                using var stream = updateChannelDto.Logo.OpenReadStream();
                channel.LogoUrl = await _fileStorage.SaveFileAsync(stream, updateChannelDto.Logo.FileName, "logos");
            }

            repo.Update(channel);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteChannelAsync(Guid id)
        {
            var repo = _unitOfWork.Repository<Channel>();
            var channel = await repo.GetByIdAsync(id);
            if (channel == null) throw new NotFoundException(nameof(Channel), id);

            if (!string.IsNullOrEmpty(channel.LogoUrl))
            {
                await _fileStorage.DeleteFileAsync(channel.LogoUrl);
            }

            repo.Remove(channel);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
