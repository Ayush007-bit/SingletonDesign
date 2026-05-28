class Enemy
{
    private ResourceManager manager;

    public Enemy()
    {
        manager = ResourceManager.GetInstance();
    }

    public void LoadEnemy()
    {
        manager.ShowTexture("enemy");
    }
}