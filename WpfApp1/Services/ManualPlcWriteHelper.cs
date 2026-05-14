using System;
using System.Windows;
using static WpfApp1.Services.ADS.AdsService;

namespace WpfApp1.Services.ADS
{
    /// <summary>
    /// 与 <see cref="Pages.ManualPage"/> 一致的手动结构体写入：<see cref="Com_Manual"/>[0] + <c>WriteAny(Manual_Handle, …)</c>。
    /// </summary>
    public static class ManualPlcWriteHelper
    {
        public static bool CanWriteManual()
        {
            return MainWindow.isConnected
                   && Com_Manual != null
                   && Com_Manual.Count > 0;
        }

        /// <returns>未执行写入或成功时为 true；仅在实际 WriteAny 抛错时为 false。</returns>
        public static bool TryWriteManualToPlc(out Exception caughtEx, bool showMessageOnFailure)
        {
            caughtEx = null;
            if (!CanWriteManual())
                return true;
            try
            {
                client.WriteAny(Manual_Handle, Com_Manual[0]);
                return true;
            }
            catch (Exception ex)
            {
                caughtEx = ex;
                if (showMessageOnFailure)
                    MessageBox.Show("写入手动结构体失败: " + ex.Message, "ADS", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
        }

        public static void SetValveSwitch(AdsService.Manual_ADS m, int plt, string vkey, bool on)
        {
            switch (plt)
            {
                case 1:
                    switch (vkey)
                    {
                        case "Main": m.PLT1_Main_Value_ManualSwitch = on; break;
                        case "Bath": m.PLT1_Bath_Value_ManualSwitch = on; break;
                        case "Ccr": m.PLT1_Ccr_Value_ManualSwitch = on; break;
                        case "DiRinse": m.PLT1_DiRinse_Value_ManualSwitch = on; break;
                        case "SacAspirator": m.PLT1_SacAspirator_Value_ManualSwitch = on; break;
                        case "SacInlet": m.PLT1_SacInlet_Value_ManualSwitch = on; break;
                    }
                    break;
                case 2:
                    switch (vkey)
                    {
                        case "Main": m.PLT2_Main_Value_ManualSwitch = on; break;
                        case "Bath": m.PLT2_Bath_Value_ManualSwitch = on; break;
                        case "Ccr": m.PLT2_Ccr_Value_ManualSwitch = on; break;
                        case "DiRinse": m.PLT2_DiRinse_Value_ManualSwitch = on; break;
                        case "SacAspirator": m.PLT2_SacAspirator_Value_ManualSwitch = on; break;
                        case "SacInlet": m.PLT2_SacInlet_Value_ManualSwitch = on; break;
                    }
                    break;
                case 3:
                    switch (vkey)
                    {
                        case "Main": m.PLT3_Main_Value_ManualSwitch = on; break;
                        case "Bath": m.PLT3_Bath_Value_ManualSwitch = on; break;
                        case "Ccr": m.PLT3_Ccr_Value_ManualSwitch = on; break;
                        case "DiRinse": m.PLT3_DiRinse_Value_ManualSwitch = on; break;
                        case "SacAspirator": m.PLT3_SacAspirator_Value_ManualSwitch = on; break;
                        case "SacInlet": m.PLT3_SacInlet_Value_ManualSwitch = on; break;
                    }
                    break;
                case 4:
                    switch (vkey)
                    {
                        case "Main": m.PLT4_Main_Value_ManualSwitch = on; break;
                        case "Bath": m.PLT4_Bath_Value_ManualSwitch = on; break;
                        case "Ccr": m.PLT4_Ccr_Value_ManualSwitch = on; break;
                        case "DiRinse": m.PLT4_DiRinse_Value_ManualSwitch = on; break;
                        case "SacAspirator": m.PLT4_SacAspirator_Value_ManualSwitch = on; break;
                        case "SacInlet": m.PLT4_SacInlet_Value_ManualSwitch = on; break;
                    }
                    break;
            }
        }
    }
}
