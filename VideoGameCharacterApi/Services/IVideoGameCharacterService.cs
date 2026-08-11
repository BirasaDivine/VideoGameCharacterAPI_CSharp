using VideoGameCharacterApi.Models;

namespace VideoGameCharacterApi.Services;

public interface IVideoGameCharacterService
{
    Task<List<Character>> GetAllCharactersAsync();
    Task<List<Character?>> GetCharacterByIdAsync(int Id);
    Task<List<Character>> AddCharacterAsync(CancellationToken character);
    Task<List<bool>> UpdateCharacterAsync(int id , Character character);
    Task<List<bool>> DeleteCharacterAsync(int id);
    
    
}