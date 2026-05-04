using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StreamHub.Application.Common.Interfaces;
using StreamHub.Application.DTOs.Channel;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace StreamHub.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FavoritesController : ControllerBase
    {
        private readonly IFavoriteService _favoriteService;

        public FavoritesController(IFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ChannelDto>>> GetFavorites()
        {
            var userId = GetUserId();
            var favorites = await _favoriteService.GetUserFavoritesAsync(userId);
            return Ok(favorites);
        }

        [HttpPost("{channelId}")]
        public async Task<IActionResult> AddToFavorites(Guid channelId)
        {
            var userId = GetUserId();
            await _favoriteService.AddToFavoritesAsync(userId, channelId);
            return NoContent();
        }

        [HttpDelete("{channelId}")]
        public async Task<IActionResult> RemoveFromFavorites(Guid channelId)
        {
            var userId = GetUserId();
            await _favoriteService.RemoveFromFavoritesAsync(userId, channelId);
            return NoContent();
        }

        private Guid GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                // sub claim is often used by JWT
                userIdClaim = User.FindFirst("sub");
            }

            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
            {
                throw new UnauthorizedAccessException("User ID not found in token.");
            }

            return userId;
        }
    }
}
