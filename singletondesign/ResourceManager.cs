using System;
using System.Collections.Generic;

class ResourceManager
{
    private static ResourceManager instance =
        new ResourceManager();

    private Dictionary<string, string> textures;

    private ResourceManager()
    {
        Console.WriteLine("Resource Manager Initialized");

        textures = new Dictionary<string, string>();

        LoadTextures();
    }

    public static ResourceManager GetInstance()
    {
        return instance;
    }

    private void LoadTextures()
    {
        textures["player"] = "player.png";
        textures["enemy"] = "enemy.png";
        textures["background"] = "background.jpg";

        Console.WriteLine("Game Textures Loaded");
    }

    public void ShowTexture(string name)
    {
        if (textures.ContainsKey(name))
        {
            Console.WriteLine(
                name + " texture: " + textures[name]);
        }
        else
        {
            Console.WriteLine("Texture not found");
        }
    }
}