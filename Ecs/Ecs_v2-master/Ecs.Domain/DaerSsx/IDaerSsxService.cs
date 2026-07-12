using Ecs.Domain.Alloting.Models;
using Ecs.Domain.DaerSsx.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecs.Domain.DaerSsx
{


    public interface IDaerSsxService
    {
        
        Task<OutBoxTask?> GetOutBoxTaskByIdAsync(int? id);


        Task<string> AddOutBoxTaskAsync(string supplierCode, int boxCount);




        Task<List<OutBoxTask>> GetPendingOutBoxTasksAsync();

        Task<List<BoxRecord>> GetPendingBoxRecordsAsync();
        Task<List<BoxRecord>> GetBoxRecordsByTaskIdAsync(int taskId);

        Task<List<BoxRecord>> GetAllBoxRecordsByTaskIdAsync();

        Task<bool> UpdateBoxRecordAsync(int boxRecordId, string? boxNumber);

        Task<bool> SetcompletedByIdAsync(int id);
        
        Task<bool> SetASNCodeAsync(string code);

        /// <summary>
        /// 按 ASN 调 ERP，将返回的 data 逐行追加落库（不整单删除）；若某行与库中已存在明细四键相同（入库单号+订单号+存货编码+批次）则本批全部拒绝。URL 从配置读取。
        /// </summary>
        /// <returns>是否成功、写入行数（失败时为 0）、失败原因说明。</returns>
        Task<(bool Success, int RowCount, string? Message)> SyncPuAsnListDetailsAsync(string ccode);

        /// <summary>
        /// 解析 ERP PuAsnList 完整返回 JSON；落库逻辑与 SyncPuAsnListDetailsAsync 一致；ccode 取自 data[0].ccode。
        /// </summary>
        Task<(bool Success, int RowCount, string? Message)> SavePuAsnListDetailsFromErpResponseJsonAsync(string responseJson);

        /// <summary>
        /// 分页查询 ASN 明细；文本条件为模糊；startTime/endTime 按 CreatedAt筛选；传空则不过滤。
        /// </summary>
        Task<PuAsnListDetailPageResult> GetPuAsnListDetailsPageAsync(PuAsnListDetailsPageQuery query);

        /// <summary>
        /// 按存货编码、批次在 PuAsnListDetails 中查找状态非「已完成」的最早一条，将本框数量累加到 OverQuantity，并更新为「入库中」或「已完成」。
        /// </summary>
        /// <returns>更新后的明细；completedNow 为 true 时表示本次累计后已达 IpoQuantity，应触发 ERP 推送；未找到匹配行时 UpdatedDetail 为 null 且 ErrorMessage 为 null。</returns>
        Task<(PuAsnListDetail? UpdatedDetail, bool CompletedNow, string? ErrorMessage)> AccumulatePuAsnListDetailAsync(
            string cInvCode,
            string? cBatch,
            decimal boxQuantity,
            CancellationToken cancellationToken = default);

        Task<IntoStrogeDto> GetIntoStrogeInfoAsync();//获取入库详细
    }
}
