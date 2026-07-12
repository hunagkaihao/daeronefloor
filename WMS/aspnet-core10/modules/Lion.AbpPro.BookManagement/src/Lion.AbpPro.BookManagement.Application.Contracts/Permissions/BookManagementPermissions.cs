using Volo.Abp.Reflection;

namespace Lion.AbpPro.BookManagement.Permissions;

public class BookManagementPermissions
{
    public const string GroupName = "System";
    public static class BookManagement
    {
        public const string Default = GroupName + ".BookManagement";
        public const string Create = Default + ".Create";
        public const string Update = Default + ".Update";
        public const string Delete = Default + ".Delete";
    }
    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(BookManagementPermissions));
    }
}
