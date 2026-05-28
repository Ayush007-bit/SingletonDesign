class Player
{
    private ResourceManager manager;

    public Player()
    {
        manager = ResourceManager.GetInstance();
    }

    public void LoadPlayer()
    {
        manager.ShowTexture("player");
    }
}