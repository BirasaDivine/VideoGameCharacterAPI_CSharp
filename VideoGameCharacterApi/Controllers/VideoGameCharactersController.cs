using Microsoft.AspNetCore.Mvc;
using VideoGameCharacterApi.Models;
namespace VideoGameCharacterApi.Controllers;



[Route("api/[controller]")]
[ApiController]
public class VideoGameCharactersController : ControllerBase
{
    static List<Character> characters = new List<Character>
    {
        new Models.Character{Id=1 , Name= "Mario" , Game= "Super Mario Bros" , Role="Protagonist"},
        new Models.Character{Id=2 , Name= "Link" , Game= "The Legend of Zelda" , Role="Protagonist"},
    };
    [HttpGet]
    public async Task<ActionResult<List<Character>>> GetCharacters() => await Task.FromResult(Ok(characters));
}
