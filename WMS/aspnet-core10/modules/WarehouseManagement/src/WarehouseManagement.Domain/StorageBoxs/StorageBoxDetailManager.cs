using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using WarehouseManagement.StorageBoxs.Aggregates;

namespace WarehouseManagement.StorageBoxs
{
    public class StorageBoxDetailManager : StorageBoxDetailDomainService
    {
        private readonly IStorageBoxDetailRepository _storageBoxDetailRepository;
        //private readonly IDistributedCache<StorageBoxDetail> _cache;//设置缓存

        //    public StorageBoxDetailManager(
        //IStorageBoxDetailRepository StorageBoxDetailRepository,
        //IDistributedCache<StorageBoxDetailDto> cache)
        //    {
        //        _StorageBoxDetailRepository = StorageBoxDetailRepository;
        //        _cache = cache;
        //    }

        public StorageBoxDetailManager(
            IStorageBoxDetailRepository storageBoxDetailRepository)
        {
            _storageBoxDetailRepository = storageBoxDetailRepository;
        }



    }
}
