using System;
using System.Net.Http;
using System.Net.Http.Json; // Extension methods for easy JSON handling
using System.Threading.Tasks;
using System.Collections.Generic;

namespace MyAvatarLite
{
    public class UserService : IUserService
    {
        private readonly HttpClient _httpClient;

        // Constructor Injection
        public UserService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<UserDto> GetUserByIdAsync(int id)
        {
            try 
            {
                return await _httpClient.GetFromJsonAsync<UserDto>($"users/{id}");
            }
            catch (HttpRequestException ex)
            {
                // Log error here
                Console.WriteLine($"Network error fetching user: {ex.Message}");
                return null;
            }
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<UserDto>>("users");
        }
    }
}