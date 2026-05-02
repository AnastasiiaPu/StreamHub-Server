using StreamHub.Application.DTOs.Channel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StreamHub.Application.Common.Interfaces
{
    public interface IChannelService
    {
        Task<IEnumerable<ChannelDto>> GetAllChannelsAsync(Guid? categoryId = null, string? searchTerm = null);
        Task<ChannelDto> GetChannelByIdAsync(Guid id);
        Task<ChannelDto> CreateChannelAsync(CreateChannelDto createChannelDto);
        Task UpdateChannelAsync(Guid id, UpdateChannelDto updateChannelDto);
        Task DeleteChannelAsync(Guid id);
    }
}
