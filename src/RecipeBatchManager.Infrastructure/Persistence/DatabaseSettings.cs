namespace RecipeBatchManager.Infrastructure.Persistence;

/// <summary>
/// Where the database lives. Used by the app at runtime and by the dotnet ef tool.
/// </summary>
public static class DatabaseSettings
{
    public const string LocalConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=RecipeBatchManager;Trusted_Connection=True;";
}