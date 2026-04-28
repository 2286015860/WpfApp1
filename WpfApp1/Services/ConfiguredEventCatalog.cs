using System;
using System.Collections.Generic;
using WpfApp1.Models;

namespace WpfApp1.Services
{
    /// <summary>
    /// 可选事件清单（主数据）——直接在代码中维护。
    /// 数据库不保存该清单，仅保存流程步骤配置。
    /// </summary>
    public static class ConfiguredEventCatalog
    {
        /// <summary>
        /// 返回当前可选事件列表。需要增删事件时，直接修改这里即可。
        /// </summary>
        public static IReadOnlyList<ConfiguredEvent> GetAll()
        {
            return new List<ConfiguredEvent>
            {
                // Id 建议固定，避免你改动列表后旧配置找不到对应事件
                new ConfiguredEvent
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Code = "EVT_CFG_001",
                    Name = "上料完成",
                    IsEnabled = true
                },
                new ConfiguredEvent
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-222222222222"),
                    Code = "EVT_CFG_002",
                    Name = "夹具闭合",
                    IsEnabled = true
                },
                new ConfiguredEvent
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-333333333333"), 
                    Code = "EVT_CFG_003",
                    Name = "工艺启动",
                    IsEnabled = true
                },
                new ConfiguredEvent
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-444444444444"),
                    Code = "EVT_CFG_004",
                    Name = "工艺结束",
                    IsEnabled = true
                },
                new ConfiguredEvent
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-555555555555"),
                    Code = "EVT_CFG_005",
                    Name = "下料完成",
                    IsEnabled = true
                },
                new ConfiguredEvent
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-666666666666"),
                    Code = "EVT_CFG_006",
                    Name = "控制温度",
                    IsEnabled = true
                },
                new ConfiguredEvent
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-777777777777"),
                    Code = "EVT_CFG_007",
                    Name = "控制液位",
                    IsEnabled = true
                }
            };
        }
    }
}
