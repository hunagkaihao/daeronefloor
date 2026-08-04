using System;
using System.Collections.Generic;
using System.Linq;

namespace Ecs.Main.Services
{
    /// <summary>
    /// 巷道（滑道3/4）点位结构：编码按 外→内 顺序排列。
    /// 用于「巷道内层库位创建任务前，其所有外侧库位必须已无货(NoHave)」的顺序校验。
    /// </summary>
    public static class SlideLaneConfig
    {
        /// <summary>巷道3：1F0131(外) ~ 1F0137(内)</summary>
        public static readonly string[] Lane3Codes =
            { "1F0131", "1F0132", "1F0133", "1F0134", "1F0135", "1F0136", "1F0137" };

        /// <summary>巷道4：1F0138(外) ~ 1F0144(内)</summary>
        public static readonly string[] Lane4Codes =
            { "1F0138", "1F0139", "1F0140", "1F0141", "1F0142", "1F0143", "1F0144" };

        private static readonly string[][] Lanes = { Lane3Codes, Lane4Codes };

        /// <summary>
        /// 返回目标库位所在巷道中的所有外侧（更靠近入口）库位编码；
        /// 非巷道点位或未知编码返回空数组。
        /// </summary>
        public static IReadOnlyList<string> GetOuterCodes(string locationCode)
        {
            if (string.IsNullOrWhiteSpace(locationCode))
            {
                return Array.Empty<string>();
            }

            foreach (var lane in Lanes)
            {
                int idx = Array.IndexOf(lane, locationCode.Trim());
                if (idx >= 0)
                {
                    return lane.Take(idx).ToArray();
                }
            }

            return Array.Empty<string>();
        }
    }
}
