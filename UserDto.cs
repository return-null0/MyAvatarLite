using System.Text.Json.Serialization;

namespace MyAvatarLite
{
    public record UserDto(
        [property: JsonPropertyName("id")] int Id,
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("email")] string Email,
        [property: JsonPropertyName("company")] CompanyDto Company
    );

    public record CompanyDto(
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("catchPhrase")] string CatchPhrase
    );
}