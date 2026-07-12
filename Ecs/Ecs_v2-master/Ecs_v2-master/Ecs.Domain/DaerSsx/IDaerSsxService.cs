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

        Task<IntoStrogeDto> GetIntoStrogeInfoAsync();//获取入库详细
    }
}
