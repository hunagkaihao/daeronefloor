using Lion.AbpPro.BookManagement.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace Lion.AbpPro.BookManagement.Permissions;

public class BookManagementPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(BookManagementPermissions.GroupName, L("Permission:BookManagement"));
        var abpIdentityGroup = context.GetGroup("AbpIdentity");

        var bookManagement = abpIdentityGroup.AddPermission(BookManagementPermissions.BookManagement.Default,
            L("Permission:BookManagement"));
        bookManagement.AddChild(BookManagementPermissions.BookManagement.Create, L("Permission:Create"));
        bookManagement.AddChild(BookManagementPermissions.BookManagement.Update, L("Permission:Update"));
        bookManagement.AddChild(BookManagementPermissions.BookManagement.Delete, L("Permission:Delete"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<BookManagementResource>(name);
    }
}
