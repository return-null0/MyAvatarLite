using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyAvatarLite
{
    // The "Task" return type indicates this is an async operation
    public interface IUserService
    {
        Task<UserDto> GetUserByIdAsync(int id);
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
    }
}