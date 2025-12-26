namespace UniversityManagement.Common.Data
{
    public interface IDbContextFactory<T>
    {
        T GetContext();
    }
}
