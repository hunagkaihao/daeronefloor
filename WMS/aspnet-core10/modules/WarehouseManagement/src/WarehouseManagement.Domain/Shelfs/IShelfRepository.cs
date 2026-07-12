using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using WarehouseManagement.Shelfs.Aggregates;

namespace WarehouseManagement.Shelfs
{
    public interface IShelfRepository : IRepository<Shelf, int>
    {
        Task<Shelf> FindByIdAsync(
            int id,
            bool includeDetails = true,
            CancellationToken cancellationToken = default);

        Task<Shelf> FindByBarcodeAsync(
            string name,
            bool includeDetails = true,
            CancellationToken cancellationToken = default);

        Task<List<Shelf>> GetPagingListAsync(
            string filter = null,
            int maxResultCount = 10,
            int skipCount = 0,
            bool includeDetails = false,
            CancellationToken cancellationToken = default);

        Task<long> GetPagingCountAsync(string filter = null,
            CancellationToken cancellationToken = default);
        /// <summary>
        /// 通过cellCodes获取货架清单
        /// </summary>
        /// <param name="cellCodes"></param>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<List<Shelf>> FindByCellCodesAsync(
    string cellCodes,
    bool includeDetails = true,
    CancellationToken cancellationToken = default);
    }
}
