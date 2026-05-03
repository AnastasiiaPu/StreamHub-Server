using AutoMapper;
using Microsoft.EntityFrameworkCore;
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
    public class FavoriteService : IFavoriteService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public FavoriteService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task AddToFavoritesAsync(Guid userId, Guid channelId)
        {
            var userRepo = _unitOfWork.Repository<User>();
            // We need Include to check existing favorites
            var user = await ((DbSet<User>)userRepo.GetType().GetField("_dbSet", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(userRepo)!)
                .Include(u => u.FavoriteChannels)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) throw new NotFoundException(nameof(User), userId);

            if (user.FavoriteChannels.Any(c => c.Id == channelId))
            {
                return; // Already in favorites
            }

            var channel = await _unitOfWork.Repository<Channel>().GetByIdAsync(channelId);
            if (channel == null) throw new NotFoundException(nameof(Channel), channelId);

            user.FavoriteChannels.Add(channel);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task RemoveFromFavoritesAsync(Guid userId, Guid channelId)
        {
            var userRepo = _unitOfWork.Repository<User>();
            var user = await ((DbSet<User>)userRepo.GetType().GetField("_dbSet", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(userRepo)!)
                .Include(u => u.FavoriteChannels)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) throw new NotFoundException(nameof(User), userId);

            var channel = user.FavoriteChannels.FirstOrDefault(c => c.Id == channelId);
            if (channel != null)
            {
                user.FavoriteChannels.Remove(channel);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<ChannelDto>> GetUserFavoritesAsync(Guid userId)
        {
            var userRepo = _unitOfWork.Repository<User>();
            var user = await ((DbSet<User>)userRepo.GetType().GetField("_dbSet", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(userRepo)!)
                .AsNoTracking()
                .Include(u => u.FavoriteChannels)
                    .ThenInclude(c => c.Category)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) throw new NotFoundException(nameof(User), userId);

            return _mapper.Map<IEnumerable<ChannelDto>>(user.FavoriteChannels);
        }
    }
}
