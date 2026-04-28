using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using TwinCAT.Ads;
using WpfApp1.Models;


namespace WpfApp1.Services.ADS
{
    public class AdsService : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        static public string AMSNETID = "192.168.2.1.1.1";//目标的AMSnetid
        static public int PORT = 851;//目标的端口号
        static public AdsClient client = new AdsClient();//创建一个AdsClient对象



        #region 辅助方法
        // 定义一个静态辅助类，用于批量同步对象属性值
        public static class PropertySyncHelper
        {
            /// <summary>
            /// 批量同步源对象到目标对象的同名同类型属性
            /// </summary>
            /// <param name="source">源对象（普通类/INPC类均可）</param>
            /// <param name="target">目标对象（普通类/INPC类均可）</param>
            public static void SyncProperties(object source, object target)
            {
                if (source == null || target == null)
                    throw new ArgumentNullException("源对象或目标对象不能为空");

                // 获取源对象和目标对象的属性列表（仅公共实例属性）
                PropertyInfo[] sourceProperties = source.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                PropertyInfo[] targetProperties = target.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

                Type sourceType = source.GetType();
                foreach (FieldInfo sourceField in sourceType.GetFields(BindingFlags.Public | BindingFlags.Instance))
                {
                    PropertyInfo targetProp = targetProperties.FirstOrDefault(p =>
                      p.Name == sourceField.Name);
                    if (targetProp != null)
                    {
                        object value = sourceField.GetValue(source);
                        targetProp.SetValue(target, value);
                    }
                }
            }
        }
        #endregion



        #region ADS通讯变量句柄
        static public uint ADM_In_Handle;
        static public uint ADM_Out_Handle;
        #endregion



        #region 用于接收PLC返回的数据的结构体变量
        static public ObservableCollection<AdsStruct.SystemState_ADS> Current_ADM_In { get; set; }
        //static public ObservableCollection<AdsStruct.ADM_Out> Current_ADM_Out { get; set; }
        #endregion



        #region 结构体PLC通讯类
        static public ObservableCollection<SystemState_ADS> Com_ADM_In { get; set; }
        static public ObservableCollection<ADM_Out_ADS> Com_ADM_Out { get; set; }
        #endregion



        #region 定义一个结构体，与PLC中定义的结构体一一对应，用于ADS通讯时的数据传输
        //输入输出、报警变量
        public class SystemState_ADS
        {
            #region DI输入
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT1_Main_ValueSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT1_Bath_ValueSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT1_Ccr_ValueSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT1_DiRinse_ValueSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT1_SacAspirator_ValueSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT1_SacInlet_ValueSensor;           
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT1_Chuck1_OpenSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT1_Chuck1_CloseSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT1_Chuck2_OpenSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT1_Chuck2_CloseSensor;

            [MarshalAs(UnmanagedType.I1)]
            public bool PLT2_Main_ValueSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT2_Bath_ValueSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT2_Ccr_ValueSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT2_DiRinse_ValueSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT2_SacAspirator_ValueSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT2_SacInlet_ValueSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT2_Chuck1_OpenSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT2_Chuck1_CloseSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT2_Chuck2_OpenSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT2_Chuck2_CloseSensor;

            [MarshalAs(UnmanagedType.I1)]
            public bool PLT3_Main_ValueSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT3_Bath_ValueSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT3_Ccr_ValueSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT3_DiRinse_ValueSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT3_SacAspirator_ValueSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT3_SacInlet_ValueSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT3_Chuck1_OpenSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT3_Chuck1_CloseSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT3_Chuck2_OpenSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT3_Chuck2_CloseSensor;

            [MarshalAs(UnmanagedType.I1)]
            public bool PLT4_Main_ValueSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT4_Bath_ValueSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT4_Ccr_ValueSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT4_DiRinse_ValueSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT4_SacAspirator_ValueSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT4_SacInlet_ValueSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT4_Chuck1_OpenSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT4_Chuck1_CloseSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT4_Chuck2_OpenSensor;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT4_Chuck2_CloseSensor;

            #endregion

            #region DO输出
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT1_Main_Value;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT1_Bath_Value;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT1_Ccr_Value;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT1_DiRinse_Value;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT1_SacAspirator_Value;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT1_SacInlet_Value;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT1_Chuck1_Open;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT1_Chuck1_Close;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT1_Chuck2_Open;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT1_Chuck2_Close;

            [MarshalAs(UnmanagedType.I1)]
            public bool PLT2_Main_Value;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT2_Bath_Value;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT2_Ccr_Value;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT2_DiRinse_Value;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT2_SacAspirator_Value;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT2_SacInlet_Value;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT2_Chuck1_Open;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT2_Chuck1_Close;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT2_Chuck2_Open;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT2_Chuck2_Close;

            [MarshalAs(UnmanagedType.I1)]
            public bool PLT3_Main_Value;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT3_Bath_Value;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT3_Ccr_Value;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT3_DiRinse_Value;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT3_SacAspirator_Value;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT3_SacInlet_Value;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT3_Chuck1_Open;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT3_Chuck1_Close;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT3_Chuck2_Open;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT3_Chuck2_Close;

            [MarshalAs(UnmanagedType.I1)]
            public bool PLT4_Main_Value;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT4_Bath_Value;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT4_Ccr_Value;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT4_DiRinse_Value;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT4_SacAspirator_Value;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT4_SacInlet_Value;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT4_Chuck1_Open;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT4_Chuck1_Close;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT4_Chuck2_Open;
            [MarshalAs(UnmanagedType.I1)]
            public bool PLT4_Chuck2_Close;
            #endregion

            #region AI模拟量输入
            [MarshalAs(UnmanagedType.R4)]
            public float PLT1_ChuckOverhang;
            [MarshalAs(UnmanagedType.R4)]
            public float PLT1_EpeakLevel;
            [MarshalAs(UnmanagedType.R4)]
            public float PLT1_SacInletFlow;
            [MarshalAs(UnmanagedType.R4)]
            public float PLT1_BathFlow;

            [MarshalAs(UnmanagedType.R4)]
            public float PLT2_ChuckOverhang;
            [MarshalAs(UnmanagedType.R4)]
            public float PLT2_EpeakLevel;
            [MarshalAs(UnmanagedType.R4)]
            public float PLT2_SacInletFlow;
            [MarshalAs(UnmanagedType.R4)]
            public float PLT2_BathFlow;

            [MarshalAs(UnmanagedType.R4)]
            public float PLT3_ChuckOverhang;
            [MarshalAs(UnmanagedType.R4)]
            public float PLT3_EpeakLevel;
            [MarshalAs(UnmanagedType.R4)]
            public float PLT3_SacInletFlow;
            [MarshalAs(UnmanagedType.R4)]
            public float PLT3_BathFlow;

            [MarshalAs(UnmanagedType.R4)]
            public float PLT4_ChuckOverhang;
            [MarshalAs(UnmanagedType.R4)]
            public float PLT4_EpeakLevel;
            [MarshalAs(UnmanagedType.R4)]
            public float PLT4_SacInletFlow;
            [MarshalAs(UnmanagedType.R4)]
            public float PLT4_BathFlow;
            #endregion

            #region AO模拟量输出
            [MarshalAs(UnmanagedType.R4)]
            public float PLT1_BallValveOpening;
            [MarshalAs(UnmanagedType.R4)]
            public float PLT1_TemperatureControl;

            [MarshalAs(UnmanagedType.R4)]
            public float PLT2_BallValveOpening;
            [MarshalAs(UnmanagedType.R4)]
            public float PLT2_TemperatureControl;

            [MarshalAs(UnmanagedType.R4)]
            public float PLT3_BallValveOpening;
            [MarshalAs(UnmanagedType.R4)]
            public float PLT3_TemperatureControl;

            [MarshalAs(UnmanagedType.R4)]
            public float PLT4_BallValveOpening;
            [MarshalAs(UnmanagedType.R4)]
            public float PLT4_TemperatureControl;
            #endregion

            #region ErrorState报警状态

            #endregion
        }

        [StructLayout(LayoutKind.Sequential, Pack = 8)]
        public class ADM_Out_ADS
        {
            [MarshalAs(UnmanagedType.I1)]
            public bool DEGASSER_OVER_SIGNAL;
            [MarshalAs(UnmanagedType.I1)]
            public bool DEGASSER_HIGH_SIGNAL;
            [MarshalAs(UnmanagedType.I1)]
            public bool DEGASSER_LOW_SIGNAL;
            [MarshalAs(UnmanagedType.I1)]
            public bool APT_VAC_OVER_SIGNAL;
            [MarshalAs(UnmanagedType.I1)]
            public bool APT_VAC_HIGH_SIGNAL;
            [MarshalAs(UnmanagedType.I1)]
            public bool APT_VAC_LOW_SIGNAL;
            [MarshalAs(UnmanagedType.I1)]
            public bool APT1_2_VACUUM_OK;
            [MarshalAs(UnmanagedType.I1)]
            public bool APT3_4_VACUUM_OK;
            [MarshalAs(UnmanagedType.I1)]
            public bool APT1_2_NEED_VACUUM;
            [MarshalAs(UnmanagedType.I1)]
            public bool APT3_4_NEED_VACUUM;
            [MarshalAs(UnmanagedType.I1)]
            public bool DG_NEED_DRAIN;
            [MarshalAs(UnmanagedType.I1)]
            public bool SP_NEED_DRAIN;
            [MarshalAs(UnmanagedType.I1)]
            public bool ADM_OK;
            [MarshalAs(UnmanagedType.R4)]
            public float ADM_PRESSURE;
            [MarshalAs(UnmanagedType.R4)]
            public float DG_PRESSURE;
            [MarshalAs(UnmanagedType.I1)]
            public bool SEPARATOR_VACUUM_PUMP_STATUS;
            [MarshalAs(UnmanagedType.I1)]
            public bool DEGASSER_VACUUM_PUMP_STATUS;
            [MarshalAs(UnmanagedType.I1)]
            public bool Separator_Pump_Running;//Separator泵运行中
            [MarshalAs(UnmanagedType.I1)]
            public bool Degasser_Pump_Running;//Degasser泵运行中
        }
        #endregion


    }
}
