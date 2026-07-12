using Ecs.Domain.Alloting.Models;
using Ecs.Domain.DaerSsx.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecs.Domain.Alloting
{
    public class CashValue
    {
        public string parVal { get; set; } = string.Empty;
    }
    public class AllotResult
    {
        public bool success { get; set; }
        public string errMsg { get; set; } = string.Empty;
    }

    public class ResponseDto
    {
        public bool success { get; set; }
        public string msg { get; set; } = string.Empty;
    }

    public interface IAllotingService
    {
        /// <summary>
        /// 分拣面值指定  plc将指定托盘送入分支
        /// </summary>
        /// <param name="allotMoneyType">分拣位置 1 2 3 4</param>
        /// <param name="parVal">分拣面值 100、50、20、10、5</param>
        /// <returns>true：告诉plc成功，false：告诉plc失败</returns>
        public AllotResult AllotMoneyType(int allotPosition, string parVal);

        /// <summary>
        ///异步 分拣面值指定  plc将指定托盘送入分支
        /// </summary>
        /// <param name="allotMoneyType">分拣位置 1 2 3 4</param>
        /// <param name="parVal">分拣面值 100、50、20、10、5</param>
        /// <returns>true：告诉plc成功，false：告诉plc失败</returns>
        public  Task<AllotResult> AllotMoneyTypeAsync(int allotPosition, string parVal);

        /// <summary>
        /// 托盘分拣完成 plc将指定托盘送出分支
        /// </summary>
        /// <param name="allotMoneyType">分拣位置 1 2 3 4</param>
        /// <returns>true：告诉plc成功，false：告诉plc失败</returns>
        public Task<AllotResult> AllocFinished(int allotPosition);


        /// <summary>
        ///  补充现金   调用hik中枢接口 将空托盘运输到输送线下层，同时向海康中枢系统请求补充与空托盘相应的现金面值
        /// </summary>
        /// <param name="parVal"></param>
        /// <returns>true：调用hik中枢接口成功，false：调用hik中枢接口失败</returns>
        public Task<ResponseDto> MoneyAddRequest(CashValue parVal);


        /// <summary>
        /// 现金已补充  收回接驳口
        /// </summary>
        /// <returns>true：告诉plc成功，false：告诉plc失败 </returns>
        public bool MoneyIsAdded();

        /// <summary>
        ///  空托盘搬离请求 调用hik中枢接口 空托盘数量已经达到存储上限时，将空托盘运输到CTU接驳口，并向海康中枢系统请求搬离空托盘
        /// </summary>
        /// <returns>true：调用hik中枢接口成功，false：调用hik中枢接口失败</returns>
        public bool EmptyTrayAwayReq();



        /// <summary>
        ///  空托盘已搬离反馈 空托盘已被CTU搬离输送线  通知plc将接驳口收回
        /// </summary>
        /// <returns>true：告诉plc成功，false：告诉plc失败</returns>
        public bool EmptyTrayIsAway();


        /// <summary>
        ///  配款全部完成   输送设备开始将下层的所有空托盘运输到输送线上层，等待人为搬离
        /// </summary>
        /// <returns>true：告诉plc成功，false：告诉plc失败</returns>
        public bool AllotFinishedAll();

        /// <summary>
        /// 包裹下料通知  D调用hik中枢接口 将RFID标签信息发送给海康中枢系统，告知中枢该包裹即将进入料车
        /// </summary>
        /// <param name="packageCodes">包裹RFID标签</param>
        /// <returns>true：调用hik中枢接口成功，false：调用hik中枢接口失败</returns>
        public bool PackagesIntoVehicle(List<string> packageCodes);

        /// <summary>
        ///  暂停下料  对料车进行更换 输送设备暂停包裹送入笼车 停止皮带线的运转
        /// </summary>
        /// <returns>true：告诉plc成功，false：告诉plc失败 </returns>
        public Task<AllotResult> VehicleDisabled();

        /// <summary>
        /// 恢复下料  料车更换后，通知图塔输送设备料车恢复送料，图塔输送设备恢复皮带线运转。
        /// </summary>
        /// <returns>true：告诉plc成功，false：告诉plc失败</returns>
        public Task<AllotResult> VehicleEnabled();

        /// <summary>
        /// 托盘已空  海康中枢系统告诉图塔输送设备此拣选分支托盘为空，图塔输送设备将此托盘标记为空托盘
        /// </summary>
        /// <param name="emptyTrayPos">空托盘所在位置</param>
        /// <returns>true：告诉plc成功，false：告诉plc失败</returns>
        public Task<AllotResult> TrayIsEmpty(int emptyTrayPos);

        /// <summary>
        ///读取callcash表指定分支的的币种需求
        /// </summary>
        /// <param name="allotPosition">指定分支</param>
        /// <returns>返回那条分支的数据</returns>
        public CallCash? ReadMoneytpyeforCallCashs(int allotPosition);

        /// <summary>
        ///异步读取callcash表指定分支的的币种需求
        /// </summary>
        /// <param name="allotPosition">指定分支</param>
        /// <returns>返回那条分支的数据</returns>
        public Task<CallCash?>  ReadMoneytpyeforCallCashsAsync(int allotPosition);

        /// <summary>
        /// 查询EmpTray表的托盘码
        /// </summary>
        /// <param name="TrayCode">托盘码</param>
        /// <returns></returns>
        public List<EmptyTray>? QueryTrayCodeForEmpTray (string TrayCode);

        /// <summary>
        /// 删除EmpTray表的托盘码
        /// </summary>
        /// <param name="TrayCode"></param>
        /// <returns></returns>
        public bool DeleteTrayCodeForEmpTray(string TrayCode);

        public bool UpdateTrayCodeForExisting(int allotPosition, string TrayCode);
        public Task<bool> UpdateTrayCodeForExistingAsync(int allotPosition, string TrayCode);

    }
}
