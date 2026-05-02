using StreamHub.Application.DTOs.Channel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StreamHub.Application.Common.Interfaces
{
    public interface IFavoriteService
    {
        Task AddToFavoritesAsync(Guid userId, Guid channelId);
        Task RemoveFromFavoritesAsync(Guid userId, Guid channelId);
        Task<IEnumerable<ChannelDto>> GetUserFavoritesAsync(Guid userId);
    }
}
