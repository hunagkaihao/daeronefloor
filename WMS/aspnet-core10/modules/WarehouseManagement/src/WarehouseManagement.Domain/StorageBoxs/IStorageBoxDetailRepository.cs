using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using WarehouseManagement.StorageBoxs.Aggregates;

namespace WarehouseManagement.StorageBoxs
{
    public interface IStorageBoxDetailRepository : IRepository<StorageBoxDetail, int>
    {
        Task<List<StorageBoxDetail>> GetAllStorageBoxDetailsAsync(CancellationToken cancellationToken = default);
    }
}
