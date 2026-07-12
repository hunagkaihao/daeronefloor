using System;
using System.Collections.Generic;
using System.Drawing;
using System.Formats.Asn1;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Lion.AbpPro.Extension.Customs.Http;
using Nito.AsyncEx;
using Serilog;
using SysControllerNewApi;
using SysControllerNewApi.Model;
using WarehouseManagement.AllocWall.Dto;

namespace WarehouseManagement.AllocWall
{
    public class AllocWallManager : AllocWallDomainService
    {
        private readonly IAllocWallTaskRepository _allocWallTaskRepository;
        private readonly IHttpClientFactory _httpClientFactory;
        public AllocWallManager(IAllocWallTaskRepository allocWallTaskRepository,IHttpClientFactory httpClientFactory)
        {
            _allocWallTaskRepository = allocWallTaskRepository;
            _httpClientFactory = httpClientFactory;
            //AllocWallHelper.Instance._TAL600_PushButtonEvent += ButtonPushed;
        }

        /// <summary>
        /// 获取指定IP和端口的通道
        /// </summary>
        /// <param name="controllerIP">控制器IP</param>
        /// <param name="channelPort">端口（4001/4002/4003）</param>
        /// <returns></returns>
        public async Task<AllocWallChannel> GetChannelByIPAndPortAsync(string controllerIP, int channelPort)
        {
            return await Task.Run(() => { 
                return AllocWallHelper.Instance.GetChannelByIPAndPort(controllerIP, channelPort);
            });
        }

        /// <summary>
        /// 获取所有的通道定义
        /// </summary>
        /// <returns></returns>
        public async Task<List<AllocWallChannel>> GetAllChannelsAsync()
        {
            return await Task.Run(() => { 
                return AllocWallHelper.Instance.GetAllChannels();
            });
        }

        /// <summary>
        /// 用户拍灯后，熄灭灯，信息来自AllowWallHelper，本类实例是没有被创建的
        /// </summary>
        /// <param name="id">被拍灯的通道ID</param>
        /// <param name="interAddress">被拍灯地址</param>
        /// <param name="lightColor">被拍灯色</param>
        /// <param name="number">被拍标签数据</param>
        /// <returns></returns>
        public async void ButtonPushed(int id, byte interAddress, int lightColor, int number, byte led1, byte led2, byte led3)
        {
            try
            {
                Log.Information("调用分拨墙拍灯开始");
                Log.Information("输入参数:" + id.ToString() + "-" + interAddress.ToString()+"-"+number.ToString()) ;
                ButtonPushedDto input = new ButtonPushedDto();
                input.LightPos = interAddress;
                //查询AGV任务状态接口
                var response =
      await _httpClientFactory.PostAsync<ButtonPushedDto, ButtonPushedOutDto>("TTWMS",
      $"http://localhost:5000/AllocWall/buttonPushed", input);
                Log.Information("调用分拨墙拍灯结束");
            }
            catch (Exception e)
            {

                Log.Warning("调用分拨墙拍灯回调报错，错误信息：" + e.Message);

            }

        }

        public async  Task<ButtonPushedOutDto> WallButtonPushed(ButtonPushedDto input)
        {
            Log.Information("调用分拨墙URL调用");
            try
            {
                //添加逻辑操作
                var wallTasks = await _allocWallTaskRepository.GetListAsync(f => f.LightPosition == input.LightPos & f.IsTurnOn == true);
                //wallTasks= wallTasks.FindAll(f => f.IsTurnOff == false);
                Log.Information("调用分拨墙拍灯Step2，位置：" + input.LightPos.ToString()+"任务数量："+ wallTasks.Count);
                //foreach (var item in wallTasks)
                //{
                //    //item.IsTurnOff = true;
                //    await _allocWallTaskRepository.DeleteAsync(item);
                //}

                await _allocWallTaskRepository.DeleteManyAsync(wallTasks,true);
                var waitWallTasks = await _allocWallTaskRepository.GetListAsync(f => f.LightPosition == input.LightPos);
                waitWallTasks = waitWallTasks.FindAll(f => f.IsTurnOn == false);
                if (waitWallTasks.Count > 0)
                {
                    var turnLightTask = waitWallTasks.OrderByDescending(t => t.CreationTime).FirstOrDefault();
                    await TurnOnLight(turnLightTask.ControllerIP, Convert.ToInt32(turnLightTask.ChannelPort), turnLightTask.LightPosition, turnLightTask.LightColor,
                        turnLightTask.IdNumL3, turnLightTask.IdNumH3);

                }
                return new ButtonPushedOutDto() { Flag = true };
            }
            catch (Exception e)
            {

                Log.Warning("调用分拨墙URL调用报错，错误信息：" + e.Message);
                throw;
            }

            
        }
            /// <summary>
            /// 点亮分拨墙指示灯
            /// </summary>
            /// <param name="lightPosition">指示灯位置</param>
            /// <param name="color">指示灯颜色</param>
            /// <param name="idNumL3">低3位标签数据</param>
            /// <param name="idNumH3">高3位标签数据</param>
            /// <returns>true：成功   false：失败</returns>
            public async Task<bool> TurnOnLight(string controllerIP, int channelPort, byte lightPosition, LightColor color, int idNumL3, int idNumH3)
        {
            return await Task.Run(async ()=>{
                if (!await IsExistLightTask(lightPosition))
                {
                    string errInfo = "";
                    bool bResult = AllocWallHelper.Instance.TurnOnLight_TAL600(controllerIP, channelPort, lightPosition, color, idNumL3, idNumH3, out errInfo);
                    var walltask = new AllocWallTask(lightPosition, color, idNumL3, idNumH3, errInfo, true, false, controllerIP, channelPort.ToString());
                    var walltask1 = await _allocWallTaskRepository.InsertAsync(walltask);
                    return bResult;
                }
                else
                {
                    var walltask = new AllocWallTask(lightPosition, color, idNumL3, idNumH3, "已存在亮灯任务", false, false, controllerIP, channelPort.ToString());
                    var walltask1 = await _allocWallTaskRepository.InsertAsync(walltask);
                    return false;
                }
            });
        }
                
        /// <summary>
        /// 熄灭分拨墙指示灯
        /// </summary>
        /// <param name="lightPosition">被熄灭的指示灯位置</param>
        /// <returns>true：成功   false：失败</returns>
        public async Task<bool> TurnOffLight(string controllerIP, int channelPort, byte lightPosition)
        {
            return await Task.Run(() =>
            {
                string errInfo = "";
                bool bResult = AllocWallHelper.Instance.TurnOffLight(controllerIP, channelPort, lightPosition, out errInfo);
                return bResult;
            });            
        }

        public async Task<bool> IsExistLightTask(byte lightPosition)
        {
            //var wallTasks = await _allocWallTaskRepository.GetListAsync(f => f.LightPosition == lightPosition & f.IsTurnOn == true& f.IsTurnOff == false);
            //不能使用两个BOOL 判断  会报错 不能使用f.IsTurnOff == false 也会报错
            var wallTasks = await _allocWallTaskRepository.GetListAsync(f => f.LightPosition == lightPosition & f.IsTurnOn == true);
             //wallTasks = wallTasks.FindAll(f=>f.IsTurnOff==false & f.IsTurnOn == false);
            if (wallTasks.Count > 0)
            {
                return true;
            }
            else
            { 
                return false;
            }
        }
    }
}
