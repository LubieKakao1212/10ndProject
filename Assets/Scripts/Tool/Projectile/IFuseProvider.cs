namespace Tool.Projectile
{
    public interface IFuseProvider
    {
        event System.Action<int> FuseChanged; 
    }
}