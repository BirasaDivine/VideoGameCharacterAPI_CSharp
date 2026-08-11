using Microsoft.EntityFrameworkCore;
using VideoGameCharacterApi.Data;
using VideoGameCharacterApi.Dtos;
using VideoGameCharacterApi.Models;

namespace VideoGameCharacterApi.Services;

public class VideoGameCharacterService(AppDbContext context) : IVideoGameCharacterService
{
    public Task<CharacterResponse> AddCharacterAsync(CreateCharacterRequest character)
    {
        var newCharacter = new Character
        {
            Name = character.Name,
            Game = character.Game,
            Role = character.Role,
        };
        context.Characters.Add(newCharacter);
        context.SaveChangesAsync();
        return Task.FromResult(new CharacterResponse
        {
            Name = newCharacter.Name,
            Game = newCharacter.Game,
            Role = newCharacter.Role,
        });
    }
    public Task<bool> DeleteCharacterAsync(int id)
    {
        var character = context.Characters.FirstOrDefault(c => c.Id == id);
        if (character is null)
            return Task.FromResult(false);
        context.Characters.Remove(character);
        context.SaveChanges();
        return Task.FromResult(true);
    }
    public async Task<List<CharacterResponse>> GetAllCharactersAsync()
        => await context.Characters.Select(c=> new CharacterResponse
        {
            Name = c.Name,
            Game = c.Game,
            Role = c.Role,
        }).ToListAsync();
    public async Task<CharacterResponse?> GetCharacterByIdAsync(int id )
    {
         var result =  await context.Characters
         .Where(c => c.Id ==id)
         .Select(c=> new CharacterResponse
         {
            Name = c.Name,
            Game = c.Game,
            Role = c.Role,
        })
        .FirstOrDefaultAsync();
         return result;
    }
    public Task<bool> UpdateCharacterAsync(int id ,UpdateCharacterRequest character)
    {
        var existingCharacter = context.Characters.FirstOrDefault(c => c.Id == id);
        if (existingCharacter is null)
            return Task.FromResult(false);
        existingCharacter.Name = character.Name;
        existingCharacter.Game = character.Game;
        existingCharacter.Role = character.Role;
        context.SaveChangesAsync();
        return Task.FromResult(true);
    }
   
}