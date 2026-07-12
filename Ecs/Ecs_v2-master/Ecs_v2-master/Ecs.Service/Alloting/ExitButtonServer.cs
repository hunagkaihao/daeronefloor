using Ecs.Domain.Alloting;
using Ecs.Domain.DaerSsx;
using Ecs.Domain.Plcs;
using Ecs.Domain.Plcs.Tags;
using Ecs.Domain.Stations;
using Ecs.EfCore.Repositories;
using Microsoft.EntityFrameworkCore;
using Shared.Logger.ILogger;
using Shared.Logger.ILogger.Enumeration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Threading.Tasks;

namespace Ecs.Service.Alloting
{
    public  class ExitButtonServer
    {
        private readonly string plcName = "Plc1";
        private readonly ILog _Logger;
        private readonly IPlcService _plcService;
        private readonly IAllotingService _allotingService;
        private readonly IStationService _StationService;
        public ExitButtonServer(ILog Logger, IPlcService plcService, IAllotingService allotingService, IStationService stationService)
        {
            _Logger = Logger;
            _plcService = plcService;
            _allotingService = allotingService;
            _StationService=stationService;
        }

        public async Task RunAsync()
        {
            await Task.Run(async () =>
            {

                while (true)
                {


                    try
                    {
                        //判断plc的 四个按钮 点位是否发生改变   有改变的话 即调用 分拣完成的接口
                        if (_plcService.IsPlcTagValueChange(plcName, "LLExitButton"))
                        {
                            AllotResult rst = await _allotingService.AllocFinished(1);
                            if (rst != null && rst.success == true)
                            {
                                _StationService.NotifyStation($"AllocFinished{1}");
                                _Logger.WriteLog($"ExitButtonJob.RunAsync：plc的LLExitButton点位发生变化,调用AllocFinished(1)成功", LogGrade.INFO, GetType().FullName);
                            }
                            else
                            {
                                _Logger.WriteLog($"ExitButtonJob.RunAsync：plc的LLExitButton点位发生变化,调用AllocFinished(1)失败", LogGrade.INFO, GetType().FullName);
                            }
                        }
                        if (_plcService.IsPlcTagValueChange(plcName, "LRExitButton"))
                        {
                            AllotResult rst = await _allotingService.AllocFinished(2);
                            if (rst != null && rst.success == true)
                            {
                                _StationService.NotifyStation($"AllocFinished{2}");
                                _Logger.WriteLog($"ExitButtonJob.RunAsync：plc的LRExitButton点位发生变化,调用AllocFinished(2)成功", LogGrade.INFO, GetType().FullName);
                            }
                            else
                            {
                                _Logger.WriteLog($"ExitButtonJob.RunAsync：plc的LRExitButton点位发生变化,调用AllocFinished(2)失败", LogGrade.INFO, GetType().FullName);
                            }
                        }
                        if (_plcService.IsPlcTagValueChange(plcName, "RLExitButton"))
                        {
                            AllotResult rst = await _allotingService.AllocFinished(3);
                            if (rst != null && rst.success == true)
                            {
                                _StationService.NotifyStation($"AllocFinished{3}");
                                _Logger.WriteLog($"ExitButtonJob.RunAsync：plc的RLExitButton点位发生变化,调用AllocFinished(3)成功", LogGrade.INFO, GetType().FullName);
                            }
                            else
                            {

                                _Logger.WriteLog($"ExitButtonJob.RunAsync：plc的RLExitButton点位发生变化,调用AllocFinished(3)失败", LogGrade.INFO, GetType().FullName);
                            }
                        }
                        if (_plcService.IsPlcTagValueChange(plcName, "RRExitButton"))
                        {
                            AllotResult rst = await _allotingService.AllocFinished(4);
                            if (rst != null && rst.success == true)
                            {
                                _StationService.NotifyStation($"AllocFinished{4}");
                                _Logger.WriteLog($"ExitButtonJob.RunAsync：plc的RRExitButton点位发生变化,调用AllocFinished(4)成功", LogGrade.INFO, GetType().FullName);
                            }
                            else
                            {
                                _Logger.WriteLog($"ExitButtonJob.RunAsync：plc的RRExitButton点位发生变化,调用AllocFinished(4)失败", LogGrade.INFO, GetType().FullName);
                            }
                        }
                    }


                    catch (Exception ex)
                    {
                        _Logger.Error($"监听退出按钮出现异常：{ex.Message}", GetType().FullName);

                    }
                }


            });


        }

        private async Task<bool> CheckIfPalletIsEmpty(string trayCode)
        {
            try
            {
                using (var context = new EcsDbContext())
                {
                    var dbSet = context.EmptyTrays ?? throw new Exception("数据集EmptyTrays不存在");
                    var emptyTrays = await dbSet.AsNoTracking().Where(t => t.TrayCode == trayCode).ToListAsync().ConfigureAwait(false);
                    return emptyTrays.Any();
                }
            }
            catch (Exception ex)
            {
                _Logger.Error($"在检查托盘是否为空时出现异常：{ex.Message}", GetType().FullName);
                return false; // 返回 false 表示托盘为非空
            }
        }


    }
}
