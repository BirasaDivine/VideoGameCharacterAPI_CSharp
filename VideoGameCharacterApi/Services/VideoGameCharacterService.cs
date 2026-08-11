using Microsoft.EntityFrameworkCore;
using VideoGameCharacterApi.Data;
using VideoGameCharacterApi.Models;

namespace VideoGameCharacterApi.Services;

public class VideoGameCharacterService(AppDbContext context) : IVideoGameCharacterService
{
    static List<Character> characters = new List<Character>
    {
        new Models.Character{Id=1 , Name= "Mario" , Game= "Super Mario Bros" , Role="Protagonist"},
        new Models.Character{Id=2 , Name= "Link" , Game= "The Legend of Zelda" , Role="Protagonist"},
    };
    public Task<Character> AddCharacterAsync(Character character)
    {
        throw new NotImplementedException();
    }
    public Task<bool> DeleteCharacterAsync(int id)
    {
        throw new NotImplementedException();
    }
    public async Task<List<Character>> GetAllCharactersAsync()
        => await context.Characters.ToListAsync();
    public async Task<Character?> GetCharacterByIdAsync(int id )
    {
         var result =  await context.Characters.FindAsync(id);
         return result;
    }
    public Task<bool> UpdateCharacterAsync(int id ,Character character)
    {
        throw new NotImplementedException();
    }
   
}