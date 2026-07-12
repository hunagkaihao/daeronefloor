using Lion.AbpPro.Extension.Customs.Http;
using Nito.AsyncEx;
using Serilog;
using SysControllerNewApi;
using SysControllerNewApi.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using WarehouseManagement.AllocWall.Dto;

namespace WarehouseManagement.AllocWall
{
    /// <summary>
    /// 分拨墙控制器帮助类（单例）
    /// 注：对连接的控制器通道不做管理
    /// 作用：
    /// 1、启动连接监听
    /// 2、连接或断开的控制器通道信息抛出
    /// 3、操作员拍灯信息抛出
    /// 4、提供亮灯和灭灯接口
    /// </summary>
    public class AllocWallHelper
    {
        private Api _api;
        private string _listeningIP;
        private int _listeningPort;
        private object _locker;
        private List<AllocWallChannel> _lstChannel;

        //收到通道连接事件
        private void NewChannelConnected(int id, int workMode, string ipAddress, int port)
        {
            for (int i = 0; i < _lstChannel.Count; i++)
            {
                if (ipAddress == _lstChannel[i].ControllerIP && port == _lstChannel[i].ChannelPort)
                {
                    _lstChannel[i].IsAvailable = 1;
                    _lstChannel[i].ChannelID = id;
                    break;
                }
            }
        }

        //收到通道断开事件
        private void ChannelDisconnected(int id, int workMode, string ipAddress, int port)
        {
            for (int i = 0; i < _lstChannel.Count; i++)
            {
                if (ipAddress == _lstChannel[i].ControllerIP && port == _lstChannel[i].ChannelPort)
                {
                    _lstChannel[i].IsAvailable = 0;
                    _lstChannel[i].ChannelID = -1;
                    break;
                }
            }
        }

        //拍灯事件（6位标签）
        public delegate void TAL600_PushButtonEventHandler(int id, byte interAddress, int light, int number, byte led1, byte led2, byte led3);
        private TAL600_PushButtonEventHandler _TAL600_PushButtonEventHandler;
        public event TAL600_PushButtonEventHandler _TAL600_PushButtonEvent
        {
            add
            {
                _TAL600_PushButtonEventHandler += value;
            }
            remove
            {
                _TAL600_PushButtonEventHandler -= value;
            }
        }
        private void ButtonPushed_TAL600(int id, byte interAddress, int light, int number, byte led1, byte led2, byte led3)
        {
            AllocWallChannel channel = null;
            for (int i = 0; i < _lstChannel.Count; i++)
            {
                if (id == _lstChannel[i].ChannelID)
                {
                    channel = _lstChannel.ElementAt(i);
                    break;
                }
            }
            if (channel == null)  //没有定义此通道
            {
                return;
            }
            if (channel.IsAvailable == 0)   //此通道当前不可用
            {
                return;
            }
            Instance._api.UpdateTagScreen(id, interAddress, LightMode.TurnOff, 0);  //熄灭指示灯和标签
            _TAL600_PushButtonEventHandler?.Invoke(id, interAddress, light, number, led1, led2, led3);  //逻辑处理
            try
            {
                Log.Information("调用分拨墙拍灯开始");
                Log.Information("输入参数:" + id.ToString() + "-" + interAddress.ToString() + "-" + number.ToString());
                ButtonPushedDto input = new ButtonPushedDto();
                input.LightPos = interAddress;
                input.ControllerIP = input.ControllerIP;
                input.ChannelPort = input.ChannelPort;

                //查询AGV任务状态接口
                var response =
                HttpClientHelper.PostAsync<ButtonPushedDto, ButtonPushedOutDto>("TTWMS",
                $"http://localhost:5009/AllocWall/buttonPushed", input);
                Log.Information("调用分拨墙拍灯结束");
            }
            catch (Exception e)
            {

                Log.Warning("调用分拨墙拍灯回调报错，错误信息：" + e.Message);

            }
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
                Log.Information("输入参数:" + id.ToString() + "-" + interAddress.ToString() + "-" + number.ToString());
                ButtonPushedDto input = new ButtonPushedDto();
                input.LightPos = interAddress;
               
                //查询AGV任务状态接口
                var response =
      await HttpClientHelper.PostAsync<ButtonPushedDto, ButtonPushedOutDto>("TTWMS",
      $"http://localhost:5009/AllocWall/buttonPushed", input);
                Log.Information("调用分拨墙拍灯结束");
            }
            catch (Exception e)
            {

                Log.Warning("调用分拨墙拍灯回调报错，错误信息：" + e.Message);

            }

        }
        private AllocWallHelper() 
        {
            _api = new Api();
            _locker = new object();
            _lstChannel = new List<AllocWallChannel>();

            _api.OnConnnected += NewChannelConnected;
            _api.OnDisConnected += ChannelDisconnected;
            _api.OnPushButton_TAL600 += ButtonPushed_TAL600;
            
            //在实例创建时监听不利于逻辑控制
            //IPAddress iPAddress = IPAddress.Parse(_listeningIP);
            //_api.StartListen(iPAddress, _listeningPort);
        }

        //单例实现
        private static readonly AllocWallHelper _instance;
        //private readonly IHttpClientFactory _httpClientFactory;

        static AllocWallHelper() 
        {
            _instance = new AllocWallHelper();
        }
        public static AllocWallHelper Instance
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// 启动，开始监听
        /// </summary>
        public void Start(string listeningIP, int listeningPort, List<string> clientIPs)
        {
            //所有允许接入的客户端
            foreach(string clientIP in clientIPs)
            {
                int[] ports = new int[3] {4001, 4002, 4003};  //每个客户端包含3个固定通道
                foreach (int port in ports)
                {
                    AllocWallChannel channel = new AllocWallChannel();
                    channel.ChannelID = -1;
                    channel.ControllerIP = clientIP;
                    channel.IsAvailable = 0;
                    channel.ChannelPort = port;
                    _lstChannel.Add(channel);
                }
            }
            //开始监听
            _listeningIP = listeningIP;
            _listeningPort = listeningPort;
            IPAddress iPAddress = IPAddress.Parse(_listeningIP);
            _api.StartListen(iPAddress, _listeningPort);
        }

        /// <summary>
        /// 对指定位置亮灯，指定灯色以及显示标识数（此功能针对3位标签）
        /// </summary>
        /// <param name="lightPosition">亮灯的库位</param>
        /// <param name="color">亮灯后的颜色</param>
        /// <param name="idNum">亮灯携带的标识数(0-999)</param>
        /// <param name="errInfo">错误信息，若无错误，为空</param>
        /// <returns>true:点亮成功  false:点亮失败</returns>        
        public bool TurnOnLight(string controllerIP, int channelPort, byte lightPosition, LightColor color, int idNum, out string errInfo)
        {
            lock (_locker)
            {
                AllocWallChannel channel = null;
                for (int i = 0; i < _lstChannel.Count; i++)
                {
                    if (controllerIP == _lstChannel[i].ControllerIP && channelPort == _lstChannel[i].ChannelPort)
                    {
                        channel = _lstChannel.ElementAt(i);
                        break;
                    }
                }
                if (channel == null)  //没有此分拨墙控制器通道
                {
                    errInfo = "没有定义此分拨墙控制器通道";
                    return false;
                }

                if (channel.IsAvailable == 0)  //此分拨墙控制器通道不可用
                {
                    errInfo = "此分拨墙控制器通道不可用";
                    return false;
                }

                if (idNum > 999 || idNum < 0)
                {
                    errInfo = $"标识数{idNum}超过范围0-999，点亮{lightPosition}号灯失败";
                    return false;
                }

                bool bResult = Instance._api.UpdateTagScreen(channel.ChannelID, lightPosition, (LightMode)color, (ushort)idNum);
                errInfo = bResult ? "" : $"点亮{lightPosition}号灯失败";
                return bResult;
            }
        }

        /// <summary>
        /// 对指定位置亮灯，指定灯色以及显示标识数（此功能针对6位标签）
        /// </summary>
        /// <param name="channelId">分拨墙控制器通道Id</param>
        /// <param name="lightPosition">亮灯的库位</param>
        /// <param name="color">亮灯后的颜色</param>
        /// <param name="idNumL3">亮灯携带的低3位标识数(0-999)</param>
        /// <param name="idNumH3">亮灯携带的高3位标识数(0-999)</param>
        /// <param name="errInfo">错误信息，若无错误，为空</param>
        /// <returns>true:点亮成功  false:点亮失败</returns>
        public bool TurnOnLight_TAL600(string controllerIP, int channelPort, byte lightPosition, LightColor color, int idNumL3, int idNumH3, out string errInfo)
        {
            lock (_locker)
            {
                AllocWallChannel channel = null;
                for (int i = 0; i < _lstChannel.Count; i++)
                {
                    if (controllerIP == _lstChannel[i].ControllerIP && channelPort == _lstChannel[i].ChannelPort)
                    {
                        channel = _lstChannel.ElementAt(i);
                        break;
                    }
                }
                if (channel == null)  //没有此分拨墙控制器通道
                {
                    errInfo = "没有定义此分拨墙控制器通道";
                    return false;
                }

                if (channel.IsAvailable == 0)  //此分拨墙控制器通道不可用
                {
                    errInfo = "此分拨墙控制器通道不可用";
                    return false;
                }

                if (idNumL3 > 999 || idNumL3 < 0)
                {
                    errInfo = $"低3位标识数{idNumL3}超过范围0-999，点亮{lightPosition}号灯失败";
                    return false;
                }

                if (idNumH3 > 999 || idNumH3 < 0)
                {
                    errInfo = $"高3位标识数{idNumH3}超过范围0-999，点亮{lightPosition}号灯失败";
                    return false;
                }

                byte h1 = 19;  //高3位中的最低位   19代表该位LED不亮
                byte h2 = 19;  //高3位中的中间位   19代表该位LED不亮
                byte h3 = 19;  //高3位中的最高位   19代表该位LED不亮
                string strIdNumH3 = Convert.ToString(idNumH3);
                if (strIdNumH3.Length == 1)
                {
                    h1 = byte.Parse(strIdNumH3);
                }
                else if (strIdNumH3.Length == 2)
                {
                    h1 = byte.Parse(strIdNumH3.Substring(1, 1));
                    h2 = byte.Parse(strIdNumH3.Substring(0, 1));
                }
                else if (strIdNumH3.Length == 3)
                {
                    h1 = byte.Parse(strIdNumH3.Substring(2, 1));
                    h2 = byte.Parse(strIdNumH3.Substring(1, 1));
                    h3 = byte.Parse(strIdNumH3.Substring(0, 1));
                }

                bool bResult = Instance._api.UpdateTagScreen_TAL600(channel.ChannelID, lightPosition, (LightMode)color, (ushort)idNumL3, LightMode.Green, h1, LightMode.Green, h2, LightMode.Green, h3);
                errInfo = bResult ? "" : $"点亮{lightPosition}号灯失败";
                return bResult;
            }
        }

        /// <summary>
        /// 对指定位置灭灯
        /// </summary>
        /// <param name="lightPosition">灭灯的库位</param>
        /// <param name="errInfo">错误信息，若无错误，为空</param>
        /// <returns>true:灭灯成功  false:灭灯失败</returns>
        public bool TurnOffLight(string controllerIP, int channelPort, byte lightPosition, out string errInfo)
        {
            lock (_locker)
            {
                AllocWallChannel channel = null;
                for (int i = 0; i < _lstChannel.Count; i++)
                {
                    if (controllerIP == _lstChannel[i].ControllerIP && channelPort == _lstChannel[i].ChannelPort)
                    {
                        channel = _lstChannel.ElementAt(i);
                        break;
                    }
                }
                if (channel == null)  //没有此分拨墙控制器通道
                {
                    errInfo = "没有定义此分拨墙控制器通道";
                    return false;
                }

                if (channel.IsAvailable == 0)  //默认的分拨墙控制器通道不可用
                {
                    errInfo = "此分拨墙控制器通道不可用";
                    return false;
                }

                bool bResult = Instance._api.UpdateTagScreen(channel.ChannelID, lightPosition, LightMode.TurnOff, 0);
                errInfo = bResult ? "" : $"熄灭{lightPosition}号灯失败";
                return bResult;
            }
        }

        /// <summary>
        /// 获取指定控制器IP和通道端口的通道信息
        /// </summary>
        /// <param name="controllerIP">控制器I</param>
        /// <param name="channelPort">通道端口</param>
        /// <returns>未找到，返回null</returns>
        public AllocWallChannel GetChannelByIPAndPort(string controllerIP, int channelPort)
        {
            AllocWallChannel channel = null;
            for (int i = 0; i < _lstChannel.Count; i++)
            {
                if (controllerIP == _lstChannel[i].ControllerIP && channelPort == _lstChannel[i].ChannelPort)
                {
                    channel = _lstChannel.ElementAt(i);
                    break;
                }
            }
            return channel;
        }

        /// <summary>
        /// 获取所有的通道信息
        /// </summary>
        /// <returns>无通道信息，则返回值Count为0</returns>
        public List<AllocWallChannel> GetAllChannels()
        {
            List<AllocWallChannel> channels = new List<AllocWallChannel>();
            foreach (var channel in _lstChannel)
            {
                channels.Add(channel);
            }
            return channels;
        }
    }
}
