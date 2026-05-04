using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StreamHub.Application.Common.Interfaces;
using StreamHub.Application.DTOs.Channel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StreamHub.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChannelsController : ControllerBase
    {
        private readonly IChannelService _channelService;

        public ChannelsController(IChannelService channelService)
        {
            _channelService = channelService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ChannelDto>>> GetChannels([FromQuery] Guid? categoryId, [FromQuery] string? searchTerm)
        {
            var channels = await _channelService.GetAllChannelsAsync(categoryId, searchTerm);
            return Ok(channels);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ChannelDto>> GetChannel(Guid id)
        {
            var channel = await _channelService.GetChannelByIdAsync(id);
            return Ok(channel);
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<ChannelDto>> CreateChannel([FromForm] CreateChannelDto createChannelDto)
        {
            var channel = await _channelService.CreateChannelAsync(createChannelDto);
            return CreatedAtAction(nameof(GetChannel), new { id = channel.Id }, channel);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> UpdateChannel(Guid id, [FromForm] UpdateChannelDto updateChannelDto)
        {
            await _channelService.UpdateChannelAsync(id, updateChannelDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeleteChannel(Guid id)
        {
            await _channelService.DeleteChannelAsync(id);
            return NoContent();
        }
    }
}
