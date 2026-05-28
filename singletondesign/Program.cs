using System;

class Program
{
    static void Main(string[] args)
    {
        Player player = new Player();

        Enemy enemy = new Enemy();

        GameSettings settings = new GameSettings();

        player.LoadPlayer();

        enemy.LoadEnemy();

        settings.LoadBackground();
    }
}