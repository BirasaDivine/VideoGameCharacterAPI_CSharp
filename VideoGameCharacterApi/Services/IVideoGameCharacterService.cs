using VideoGameCharacterApi.Models;

namespace VideoGameCharacterApi.Services;

public interface IVideoGameCharacterService
{
    Task<List<Character>> GetAllCharactersAsync();
    Task <Character?> GetCharacterByIdAsync(int Id);
    Task <Character> AddCharacterAsync(Character character);
    Task <bool> UpdateCharacterAsync(int id , Character character);
    Task<bool> DeleteCharacterAsync(int id);
    
    
}