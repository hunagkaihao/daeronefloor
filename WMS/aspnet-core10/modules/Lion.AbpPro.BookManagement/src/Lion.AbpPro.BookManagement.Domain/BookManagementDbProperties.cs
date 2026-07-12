namespace Lion.AbpPro.BookManagement;

public static class BookManagementDbProperties
{
    public static string DbTablePrefix { get; set; } = "";

    public static string DbSchema { get; set; } = null;

    public const string ConnectionStringName = "BookManagement";
}
