using Microsoft.AspNetCore.Http;
using System;

namespace StreamHub.Application.DTOs.Channel
{
    public class ChannelDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string LogoUrl { get; set; } = string.Empty;
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public bool IsPremium { get; set; }
        public string StreamUrl { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class CreateChannelDto
    {
        public string Name { get; set; } = string.Empty;
        public Guid CategoryId { get; set; }
        public bool IsPremium { get; set; }
        public string StreamUrl { get; set; } = string.Empty;
        public IFormFile? Logo { get; set; }
    }

    public class UpdateChannelDto : CreateChannelDto
    {
    }
}
