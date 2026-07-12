using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Uow;
using WarehouseManagement.StockTasks;
using WarehouseManagement.Cells;
using WarehouseManagement.StorageBoxs;
using WarehouseManagement.Goodss;

namespace WarehouseManagement.ReceiveRestApis
{
    public class ReceiveRestApiManager : ReceiveRestApiDomainService
    {
        private readonly IReceiveRestApiRepository _receiveRestApiRepository;        
        //private readonly IDistributedCache<Check> _cache;//设置缓存

        //    public CheckManager(
        //ICheckRepository CheckRepository,
        //IDistributedCache<CheckDto> cache)
        //    {
        //        _CheckRepository = CheckRepository;
        //        _cache = cache;
        //    }

        public ReceiveRestApiManager(
            IReceiveRestApiRepository receiveRestApiRepository)
        {
            _receiveRestApiRepository = receiveRestApiRepository;
        }
        #region 增删改
        /// <summary>
        /// 创建容器类型
        /// </summary>
        /// <param name="code"></param>
        /// <param name="displayText"></param>
        /// <param name="description"></param>
        public async Task<ReceiveRestApi> CreateAsync(string reqCode, string msgFrom, string reqTyp,
            string reqMsg, string rcptStatus, string data)
        {
            var entity = new ReceiveRestApi(reqCode,msgFrom, reqTyp, reqMsg, rcptStatus, data);
            return await _receiveRestApiRepository.InsertAsync(entity);
        }


        public async Task<ReceiveRestApi> UpdateAsync(Guid id, string reqCode, string msgFrom, string reqTyp,
            string reqMsg, string rcptStatus, string data)
        {
            var entity = await _receiveRestApiRepository.FindByIdAsync(id);
            if (entity == null)
                throw new UserFriendlyException(message: "记录不存在");
            entity.Update(reqCode,msgFrom, reqTyp, reqMsg, rcptStatus, data);
            return await _receiveRestApiRepository.UpdateAsync(entity);
        }
        public async Task DeleteAsync(Guid ctnrId)
        {
            var entity = await _receiveRestApiRepository.FindByIdAsync(ctnrId);
            if (entity == null)
                throw new UserFriendlyException(message: "记录不存在");
            await _receiveRestApiRepository.DeleteAsync(entity);
        }
        #endregion
    }
}
