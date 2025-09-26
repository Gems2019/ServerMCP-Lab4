using System;

namespace ServerMCP.Models;

public class Beverage
{
    public int BeverageId { get; set; }
    public string? Name { get; set; }
    public string? Type { get; set; }
    public string? MainIngredient { get; set; }
    public string? Origin { get; set; }

    public int? CaloriesPerServing { get; set; }

    public void DisplayInfo()
    {

        Console.WriteLine($"{Name} is a {Type} from {Origin}, made primarily from {MainIngredient}. It contains approximately {CaloriesPerServing} calories per serving.");
    }
}
