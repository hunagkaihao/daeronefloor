using Ecs.Domain.Alloting;
using Ecs.Domain.Alloting.Models;
using Ecs.Domain.DaerSsx;
using Ecs.Domain.DaerSsx.Models;
using Ecs.Domain.Mjjs;
using Ecs.Domain.Plcs;
using Ecs.Domain.Plcs.Tags;
using Ecs.EfCore.Repositories;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Shared.Config;
using Shared.HttpHelp;
using Shared.Logger.ILogger;
using Shared.Logger.ILogger.Enumeration;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Threading;
using System.Threading.Tasks;


namespace Ecs.Service.Alloting
{
    public class AllotingService : IAllotingService
    {

        private readonly IPlcService _plcService;
        private readonly ILog _Logger;
        private readonly string plcName = "Plc1";
        public AllotingService(IPlcService plcService, ILog logger)
        {
            _plcService = plcService;
            _Logger = logger;
        }

        public  AllotResult AllotMoneyType(int allotPosition, string parVal)
        {

            if (allotPosition <= 0 || allotPosition > 4)
            {
                AllotResult msg = new AllotResult()
                {
                    success = false,
                    errMsg = $"分拣位置错误，当前选择分拣的位置为第{allotPosition}个分拣位，正确的分拣位应为1、2、3、4。"
                };
                return msg;
            }
            if (parVal != "100" && parVal != "50" && parVal != "20" && parVal != "10" && parVal != "5" && parVal != "0")
            {
                AllotResult msg = new AllotResult()
                {
                    success = false,
                    errMsg = $"非法分拣面值，当前选择的分拣面值为{parVal},正确的分拣面值应为100、50、20、10、5、0"
                };
                return msg;
            }

            //向表callcash 加入或更新点位信息
            try
            {
                using (var context = new EcsDbContext())
                {
                    var dbSet = context.CallCashs ?? throw new Exception("数据集CallCashs不存在");

                    var callcash = dbSet.FirstOrDefault(t => t.Post == allotPosition);

                    //如果表中没有当前位置 就新加一条数据
                    if (callcash == null)
                    {
                        // 创建新的 CallCash 对象
                        var newCallCash = new CallCash
                        {
                            // 设置新数据的属性
                            Post = allotPosition,
                            Money = parVal,
                        };
                        dbSet.Add(newCallCash);
                        context.SaveChangesAsync();

                        return new AllotResult() { success = true, errMsg = $"" };

                    }

                    
                    //如果表中已经有当前位置的数据，就更新信息
                    // 更新当前分支点位的面值
                    callcash.Money = parVal;
                    // 保存更改到数据库
                    context.SaveChanges();
                    return new AllotResult() { success = true, errMsg = $"" };


                }
            }
            catch (Exception ex)
            {
                _Logger.Error($"An error occurred in AllotMoneyType: {ex.Message}", GetType().FullName);
                AllotResult msg = new AllotResult()
                {
                    success = false,
                    errMsg = $"An error occurred: {ex.Message}"
                };
                return msg;
            }



        }

        public async Task<AllotResult> AllotMoneyTypeAsync(int allotPosition, string parVal)
        {

            if (allotPosition <= 0 || allotPosition > 4)
            {
                AllotResult msg = new AllotResult()
                {
                    success = false,
                    errMsg = $"分拣位置错误，当前选择分拣的位置为第{allotPosition}个分拣位，正确的分拣位应为1、2、3、4。"
                };
                return msg;
            }
            if (parVal != "100" && parVal != "50" && parVal != "20" && parVal != "10" && parVal != "5" && parVal != "0")
            {
                AllotResult msg = new AllotResult()
                {
                    success = false,
                    errMsg = $"非法分拣面值，当前选择的分拣面值为{parVal},正确的分拣面值应为100、50、20、10、5、0"
                };
                return msg;
            }

            //向表callcash 加入或更新点位信息
            try
            {
                using (var context = new EcsDbContext())
                {
                    var dbSet = context.CallCashs ?? throw new Exception("数据集CallCashs不存在");

                    var callcashs = await dbSet.AsNoTracking().Where(t => t.Post == allotPosition).ToListAsync().ConfigureAwait(false);

                    //如果表中没有当前位置 就新加一条数据
                    if (!callcashs.Any())
                    {
                        // 创建新的 CallCash 对象
                        var newCallCash = new CallCash
                        {
                            // 设置新数据的属性
                            Post = allotPosition,
                            Money = parVal,
                        };
                        dbSet.Add(newCallCash);
                        await context.SaveChangesAsync().ConfigureAwait(false);

                        return new AllotResult() { success = true, errMsg = $"" };

                    }

                    var callcash = await dbSet.FirstOrDefaultAsync(t => t.Post == allotPosition).ConfigureAwait(false);
                    //如果表中已经有当前位置的数据，就更新信息
                    if (callcash != null)
                    {
                        // 更新当前分支点位的面值
                        callcash.Money = parVal;
                        // 保存更改到数据库
                        await context.SaveChangesAsync().ConfigureAwait(false);
                    }
                    return new AllotResult() { success = true, errMsg = $"" };


                }
            }
            catch(Exception  ex)
            {
                _Logger.Error($"An error occurred in AllotMoneyType: {ex.Message}", GetType().FullName);
                AllotResult msg = new AllotResult()
                {
                    success = false,
                    errMsg = $"An error occurred: {ex.Message}"
                };
                return msg;
            }

           

        }

        public async Task<AllotResult> AllocFinished(int allotPosition)
        {

            string postype = "";
            switch (allotPosition)
            {

                case 1:
                    postype = "LLPosPickOver";
                    break;
                case 2:
                    postype = "LRPosPickOver";
                    break;
                case 3:
                    postype = "RLPosPickOver";
                    break;
                case 4:
                    postype = "RRPosPickOver";
                    break;
            }


            if (allotPosition <= 0 || allotPosition > 4)
            {
                AllotResult msg = new AllotResult()
                {
                    success = false,
                    errMsg = $"分拣位置错误，当前选择分拣的位置为第{allotPosition}个分拣位，正确的分拣位应为1、2、3、4"
                };
                return msg;
            }

            try
            {

                using (var context = new EcsDbContext())
                {
                    var dbSet = context.ExistingTrays ?? throw new Exception("数据集ExistingTrays不存在");

                    //判断exitingtray的分支点位 是否存在托盘
                    var existingtrays = await dbSet.FirstOrDefaultAsync(t => t.Post == allotPosition).ConfigureAwait(false);


                    if (existingtrays == null)
                    {
                        return new AllotResult() { success = false, errMsg = $"当前{allotPosition}号分支没有料箱 " };
                    }

                    //判断表中已经有当前位置的托盘码是非为null 
                    if (existingtrays.TrayCode == "")
                    {
                        return new AllotResult() { success = false, errMsg = $"当前{allotPosition}号分支没有料箱 " };
                    }
                }

                //向plc写入 变量 allotPosition  
                bool ret1 = await _plcService.WritePlcTagAsync(plcName, postype, "1");

                if (!ret1)
                {
                    return new AllotResult(){success = false,errMsg = $"Write {plcName}.{postype} with value 1 failed"};
                }

                return new AllotResult(){success = true, errMsg = ""};
            }
            catch (Exception ex)
            {

                _Logger.Error($"{ex.Message}", GetType().FullName);
                return new AllotResult(){success = false,errMsg = $"An error occurred: {ex.Message}"};
            }
        }



        public async Task<ResponseDto> MoneyAddRequest(CashValue cashvalue)
        {

            List<WebApiAddr> addrs = Settings.ConfigData.WebApi_MoneyAddRequest;
            if (addrs.Count < 1)
            {
                _Logger.WriteLog($"未定义补充现金的接口参数", LogGrade.INFO, GetType().FullName);
                ResponseDto msg = new ResponseDto()
                {
                    success = false,
                    msg = "未定义补充现金的接口参数。"
                };
                return msg;
            }

            foreach (WebApiAddr addr in addrs)
            {
                try
                {

                    ResponseDto? resp = await RestApi.PostAsync<ResponseDto>(addr.BaseUrl, addr.CallBackPath, cashvalue);

                    if (resp == null)
                    {
                        return new ResponseDto(){ success = false,msg = "返回值为空"};
                    }

                    return resp;
                }
                catch (Exception ex)
                {
                    _Logger.Error($"uri：{addr.BaseUrl}，CallBackPath：{addr.CallBackPath}，POST失败，{ex.Message}", GetType().FullName);
                }
            }

            ResponseDto respd = new ResponseDto()
            {
                success = false,
                msg = "所有地址请求失败"
            };
            return respd;

        }





        public bool MoneyIsAdded()
        {
            throw new NotImplementedException();
        }


        public bool EmptyTrayAwayReq()
        {
            throw new NotImplementedException();
        }
        public bool EmptyTrayIsAway()
        {
            throw new NotImplementedException();
        }

        public bool AllotFinishedAll()
        {
            throw new NotImplementedException();
        }

        public bool PackagesIntoVehicle(List<string> packageCodes)
        {
            throw new NotImplementedException();
        }

        public async Task<AllotResult> VehicleDisabled()
        {
            string postype = "BeltConveyorRun";
            string tagvalue = "2";

            try
            {
                //向plc写入 变量   

                bool ret1 = await _plcService.WritePlcTagAsync(plcName, postype, tagvalue);
                if (!ret1)
                {
                    return new AllotResult()
                    {
                        success = false,
                        errMsg = $"Write {plcName}.{postype} with value {tagvalue}  failed"
                    };
                    
                }

                AllotResult msg = new AllotResult()
                {
                    success = true,
                    errMsg = ""
                };
                return msg;

            }
            catch (Exception ex)
            {

                _Logger.Error($"{ex.Message}", GetType().FullName);
                AllotResult msg = new AllotResult()
                {
                    success = false,
                    errMsg = $"An error occurred: {ex.Message}"
                };
                return msg;
            }

        }

        public async Task<AllotResult> VehicleEnabled()
        {
            string postype = "BeltConveyorRun";
            string tagvalue = "1";


            try
            {
                //向plc写入 变量   
                bool ret1 = await _plcService.WritePlcTagAsync(plcName, postype, tagvalue);

                if (!ret1)
                {
                    return new AllotResult()
                    {
                        success = false,
                        errMsg = $"Write {plcName}.{postype} with value {tagvalue} failed"
                    };
                }

                AllotResult msg = new AllotResult()
                {
                    success = true,
                    errMsg = ""
                };
                return msg;
            }
            catch (Exception ex)
            {
                _Logger.Error($"{ex.Message}",  GetType().FullName);
                AllotResult msg = new AllotResult()
                {
                    success = false,
                    errMsg = $"An error occurred: {ex.Message}"
                };
                return msg;
            }

        }

        public async Task<AllotResult> TrayIsEmpty(int emptyTrayPos)
        {


            if (emptyTrayPos <= 0 || emptyTrayPos > 4)
            {
                return new AllotResult()
                {
                    success = false,
                    errMsg = $"分拣位置错误，当前选择分拣的位置为第{emptyTrayPos}个分拣位，正确的分拣位应为1、2、3、4。"
                };
            }

            try
            {
                
                using (var context = new EcsDbContext())
                {
                    var dbSet = context.ExistingTrays ?? throw new Exception("数据集ExistingTrays不存在");

                    //判断exitingtray的分支点位 是否存在托盘
                    var existingtrays = await dbSet.FirstOrDefaultAsync(t => t.Post == emptyTrayPos).ConfigureAwait(false);

                    
                    if (existingtrays == null)
                    {
                        return new AllotResult() { success = false, errMsg = $"当前{emptyTrayPos}号分支没有料箱 " };
                    }

                    //判断表中已经有当前位置的托盘码是非为null 
                    if (existingtrays.TrayCode == "")
                    {
                        return new AllotResult() { success = false, errMsg = $"当前{emptyTrayPos}号分支没有料箱 " };
                    }


                    //将托盘码保存到emptytrays表中

                    var dbSet1 = context.EmptyTrays ?? throw new Exception("数据集EmptyTrays不存在");

                    var emptytrays = await dbSet1.AsNoTracking().Where(t => t.TrayCode == existingtrays.TrayCode).ToListAsync().ConfigureAwait(false);
                    if (emptytrays.Any())
                    {
                        return new AllotResult() { success = false, errMsg = $"已存在托盘码为{existingtrays.TrayCode}的托盘信息，重复添加" };
                    }

                    EmptyTray et = new EmptyTray() { TrayCode = existingtrays.TrayCode };
                    await dbSet1.AddAsync(et).ConfigureAwait(false);
                    await context.SaveChangesAsync().ConfigureAwait(false);

                    return new AllotResult() { success = true, errMsg = $"将托盘码{existingtrays.TrayCode}设置为空托盘成功" };

                }
            }
            catch (Exception ex)
            {
                _Logger.Error(ex.Message, GetType().FullName);
            }

            /*
            try
            {
                //从plc中读取postype点位的托盘码
                PlcTagValue? tv = await _plcService.ReadPlcTagAsync(plcName, postype);

                if (tv != null && !string.IsNullOrEmpty(tv.Value))
                {
                    //将从PLC读取的变量保存到emptytrays表中
                    using (var context = new EcsDbContext())
                    {
                        var dbSet = context.EmptyTrays ?? throw new Exception("数据集EmptyTrays不存在");

                        var emptytrays = await dbSet.AsNoTracking().Where(t => t.TrayCode == tv.Value).ToListAsync().ConfigureAwait(false);
                        if (emptytrays.Any())
                        {
                            throw new Exception($"已存在RfidCode为{tv.Value}的托盘信息，重复添加");
                        }
                            

                        EmptyTray et = new EmptyTray() { TrayCode = tv.Value };
                        await dbSet.AddAsync(et).ConfigureAwait(false);
                        await context.SaveChangesAsync().ConfigureAwait(false);

                    }

                    return new AllotResult()
                    {
                        success = true,
                        errMsg = ""
                    };
                }
                
            }
            catch (Exception ex)
            {
                mLogger.Error(ex.Message, GetType().FullName);
            }

            */

            AllotResult msg = new AllotResult(){success = false,errMsg = $"设{emptyTrayPos}号分支的托盘为空托盘失败"};
            return msg;
        }

        public  CallCash? ReadMoneytpyeforCallCashs(int allotPosition)
        {

            //读取callcash表指定分拣位的面额需求
            try
            {
                using (var context = new EcsDbContext())
                {
                    var dbSet = context.CallCashs ?? throw new Exception("数据集CallCashs不存在");

                    var callcash =  dbSet.FirstOrDefault(t => t.Post == allotPosition);

                    return callcash;

                }
            }
            catch(Exception ex)
            {
                _Logger.Error(ex.Message, GetType().FullName);
                return null;
            }

        }


        public async  Task<CallCash?> ReadMoneytpyeforCallCashsAsync(int allotPosition)
        {
            //读取callcash表指定分拣位的面额需求
            try
            {
                using (var context = new EcsDbContext())
                {
                    var dbSet = context.CallCashs ?? throw new Exception("数据集CallCashs不存在");

                    var callcash =await  dbSet.FirstOrDefaultAsync(t => t.Post == allotPosition);

                    return callcash;

                }
            }
            catch (Exception ex)
            {
                _Logger.Error(ex.Message, GetType().FullName);
                return null;
            }
        }

        public  List<EmptyTray>? QueryTrayCodeForEmpTray(string TrayCode)
        {

            try
            {
                using (var context = new EcsDbContext())
                {
                    var dbSet = context.EmptyTrays ?? throw new Exception("数据集EmptyTrays不存在");

                    var emptytrays =  dbSet.AsNoTracking().Where(t => t.TrayCode == TrayCode).ToList();

                    return emptytrays;
                }

            }
            catch(Exception ex)
            {
                _Logger.Error(ex.Message, GetType().FullName);
                return null;
            }
        
        }

        public bool UpdateTrayCodeForExisting(int allotPosition, string TrayCode)
        {
            try
            {
                using (var context = new EcsDbContext())
                {
                    var dbSet = context.ExistingTrays ?? throw new Exception("数据集ExistingTrays不存在");

                    var existingtrays = dbSet.FirstOrDefault(t => t.Post == allotPosition);
                    if (existingtrays != null)
                    {
                        existingtrays.TrayCode = TrayCode;

                        context.Update(existingtrays);
                        context.SaveChanges();
                        return true;
                    }
                    return false;
                }

            }
            catch (Exception ex)
            {
                _Logger.Error(ex.Message, GetType().FullName);
                return false;
            }
        }

        public async Task<bool> UpdateTrayCodeForExistingAsync(int allotPosition, string TrayCode)
        {
            try
            {
                using (var context = new EcsDbContext())
                {
                    var dbSet = context.ExistingTrays ?? throw new Exception("数据集ExistingTrays不存在");

                    var existingtrays = dbSet.FirstOrDefault(t => t.Post == allotPosition);
                    if (existingtrays != null)
                    {
                        existingtrays.TrayCode = TrayCode;

                        context.Update(existingtrays);
                        await context.SaveChangesAsync();
                        return true;
                    }
                    return false ;
                }

            }
            catch (Exception ex)
            {
                _Logger.Error(ex.Message, GetType().FullName);
                return false;
            }
        }

        public bool DeleteTrayCodeForEmpTray(string TrayCode)
        {
            try
            {
                using (var context = new EcsDbContext())
                {
                    var dbSet = context.EmptyTrays ?? throw new Exception("数据集EmptyTrays不存在");

                    var emptyTray = dbSet.FirstOrDefault(t => t.TrayCode == TrayCode);
                    if (emptyTray != null)
                    {
                        dbSet.Remove(emptyTray);
                        context.SaveChanges();
                        return true;
                    }
                    return false;
                }

            }
            catch (Exception ex)
            {
                _Logger.Error(ex.Message, GetType().FullName);
                return false;
            }
        }
    }
}
