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
            { "1F01310350101", "1F01320350101", "1F01330350101", "1F01340350101", 
                               "1F01350350101", "1F01360350101", "1F01370350101" };

        /// <summary>巷道4：1F0138(外) ~ 1F0144(内)</summary>
        public static readonly string[] Lane4Codes =
            { "1F01380350101", "1F01390350101", "1F01400350101", "1F01410350101",
                               "1F01420350101", "1F01430350101", "1F01440350101" };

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
