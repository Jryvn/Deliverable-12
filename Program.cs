using System;
using System.ComponentModel;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;
using Microsoft.VisualBasic;

namespace Deliverable_12;
class PokemonGroup
{
  public int count {get; set;}
  public string? next {get; set;} 
  public string? previous {get; set;}
  public List<Pokemon>? results {get; set;}
}

class Pokemon
{
  public string? name {get; set;}
  public string? url {get; set;}
}

class Program
{
  public static async Task Main(string[] args)
  {
    using (HttpClient client = new HttpClient())
    {
      try
      {
        string url = "https://pokeapi.co/api/v2/pokemon";
        HttpResponseMessage response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();
        string responseBody = await response.Content.ReadAsStringAsync();

        PokemonGroup? group = JsonSerializer.Deserialize<PokemonGroup>(responseBody);
        if (group != null && group.results != null)
        {
          foreach (Pokemon pokemon in group.results)
          {
            Console.WriteLine($"{pokemon.name}: {pokemon.url}");
          }
        }
      }
      catch (HttpRequestException e)
      {
        Console.WriteLine($"Request error: {e.Message}");
      }
    }
  }
}