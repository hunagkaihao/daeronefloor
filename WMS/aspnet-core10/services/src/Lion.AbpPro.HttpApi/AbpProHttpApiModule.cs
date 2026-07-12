using Lion.AbpPro.DataDictionaryManagement;
using Lion.AbpPro.FileManagement;
using Localization.Resources.AbpUi;
using Lion.AbpPro.Localization;
using Lion.AbpPro.NotificationManagement;
using Volo.Abp.Account;
using Volo.Abp.FeatureManagement;
using Volo.Abp.Identity;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Volo.Abp.PermissionManagement.HttpApi;
using Volo.Abp.SettingManagement;
using Volo.Abp.TenantManagement;
using Lion.AbpPro.BookManagement;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.Json;
using WarehouseManagement;

namespace Lion.AbpPro
{
    [DependsOn(
        typeof(AbpProApplicationContractsModule),
        typeof(AbpAccountHttpApiModule),
        typeof(AbpIdentityHttpApiModule),
        typeof(AbpPermissionManagementHttpApiModule),
        typeof(AbpTenantManagementHttpApiModule),
        typeof(AbpFeatureManagementHttpApiModule),
        typeof(AbpSettingManagementHttpApiModule),
        typeof(DataDictionaryManagementHttpApiModule),
        typeof(NotificationManagementHttpApiModule),
        typeof(FileManagementHttpApiModule)
        )]
    [DependsOn(typeof(BookManagementHttpApiModule))]
    [DependsOn(typeof(WarehouseManagementHttpApiModule))]
    public class AbpProHttpApiModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            ConfigureLocalization();
        }

        private void ConfigureLocalization()
        {
            Configure<AbpLocalizationOptions>(options =>
            {
                options.Resources
                    .Get<AbpProResource>()
                    .AddBaseTypes(
                        typeof(AbpUiResource)
                    );
            });
            ////leixd  ����ʱ���ʽ  ��֤���ɹ�
            //Configure<MvcNewtonsoftJsonOptions>(options =>
            //{
            //    options.SerializerSettings.DateFormatString = "r";//������ΪDateTime����Ч
            //});
            //Configure<AbpJsonOptions>(options => options.DefaultDateTimeFormat = "r");
        }
    }
}
