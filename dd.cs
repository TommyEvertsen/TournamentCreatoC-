using System;
using System.Text.Json;

public static class DebugExtensions
{
    public static void DD(this object obj)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        Console.WriteLine(JsonSerializer.Serialize(obj, options));
      
    }
}