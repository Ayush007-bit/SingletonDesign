class GameSettings
{
    private ResourceManager manager;

    public GameSettings()
    {
        manager = ResourceManager.GetInstance();
    }

    public void LoadBackground()
    {
        manager.ShowTexture("background");
    }
}