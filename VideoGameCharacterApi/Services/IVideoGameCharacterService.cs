using VideoGameCharacterApi.Models;

namespace VideoGameCharacterApi.Services;

public interface IVideoGameCharacterService
{
    Task<List<Character>> GetAllCharactersAsync();
    Task<List<Character>> GetCharacterByIdAsync();
    Task<List<Character>> AddCharacterAsync();
    Task<List<bool>> UpdateCharacterAsync();
    Task<List<bool>> DeleteCharacterAsync();
    
    
}