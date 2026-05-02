using StreamHub.Domain.Entities;
using System.Threading.Tasks;

namespace StreamHub.Application.Common.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
