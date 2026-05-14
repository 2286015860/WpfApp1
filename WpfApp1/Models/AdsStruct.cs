using CommunityToolkit.Mvvm.ComponentModel;
using System.Runtime.InteropServices;

namespace WpfApp1.Models
{
    public partial class AdsStruct
    {
        #region 定义一个结构体，与PLC中定义的结构体一一对应，用于界面显示和数据绑定
        public partial class SystemState_WPF : ObservableObject
        {
            #region DI输入
            private bool _PLT1_Main_ValueSensor;
            public bool PLT1_Main_ValueSensor { get => _PLT1_Main_ValueSensor; set => SetProperty(ref _PLT1_Main_ValueSensor, value); }
            private bool _PLT1_Bath_ValueSensor;
            public bool PLT1_Bath_ValueSensor { get => _PLT1_Bath_ValueSensor; set => SetProperty(ref _PLT1_Bath_ValueSensor, value); }
            private bool _PLT1_Ccr_ValueSensor;
            public bool PLT1_Ccr_ValueSensor { get => _PLT1_Ccr_ValueSensor; set => SetProperty(ref _PLT1_Ccr_ValueSensor, value); }
            private bool _PLT1_DiRinse_ValueSensor;
            public bool PLT1_DiRinse_ValueSensor { get => _PLT1_DiRinse_ValueSensor; set => SetProperty(ref _PLT1_DiRinse_ValueSensor, value); }
            private bool _PLT1_SacAspirator_ValueSensor;
            public bool PLT1_SacAspirator_ValueSensor { get => _PLT1_SacAspirator_ValueSensor; set => SetProperty(ref _PLT1_SacAspirator_ValueSensor, value); }
            private bool _PLT1_SacInlet_ValueSensor;
            public bool PLT1_SacInlet_ValueSensor { get => _PLT1_SacInlet_ValueSensor; set => SetProperty(ref _PLT1_SacInlet_ValueSensor, value); }
            private bool _PLT1_Chuck1_OpenSensor;
            public bool PLT1_Chuck1_OpenSensor { get => _PLT1_Chuck1_OpenSensor; set => SetProperty(ref _PLT1_Chuck1_OpenSensor, value); }
            private bool _PLT1_Chuck1_CloseSensor;
            public bool PLT1_Chuck1_CloseSensor { get => _PLT1_Chuck1_CloseSensor; set => SetProperty(ref _PLT1_Chuck1_CloseSensor, value); }
            private bool _PLT1_Chuck2_OpenSensor;
            public bool PLT1_Chuck2_OpenSensor { get => _PLT1_Chuck2_OpenSensor; set => SetProperty(ref _PLT1_Chuck2_OpenSensor, value); }
            private bool _PLT1_Chuck2_CloseSensor;
            public bool PLT1_Chuck2_CloseSensor { get => _PLT1_Chuck2_CloseSensor; set => SetProperty(ref _PLT1_Chuck2_CloseSensor, value); }

            private bool _PLT2_Main_ValueSensor;
            public bool PLT2_Main_ValueSensor { get => _PLT2_Main_ValueSensor; set => SetProperty(ref _PLT2_Main_ValueSensor, value); }
            private bool _PLT2_Bath_ValueSensor;
            public bool PLT2_Bath_ValueSensor { get => _PLT2_Bath_ValueSensor; set => SetProperty(ref _PLT2_Bath_ValueSensor, value); }
            private bool _PLT2_Ccr_ValueSensor;
            public bool PLT2_Ccr_ValueSensor { get => _PLT2_Ccr_ValueSensor; set => SetProperty(ref _PLT2_Ccr_ValueSensor, value); }
            private bool _PLT2_DiRinse_ValueSensor;
            public bool PLT2_DiRinse_ValueSensor { get => _PLT2_DiRinse_ValueSensor; set => SetProperty(ref _PLT2_DiRinse_ValueSensor, value); }
            private bool _PLT2_SacAspirator_ValueSensor;
            public bool PLT2_SacAspirator_ValueSensor { get => _PLT2_SacAspirator_ValueSensor; set => SetProperty(ref _PLT2_SacAspirator_ValueSensor, value); }
            private bool _PLT2_SacInlet_ValueSensor;
            public bool PLT2_SacInlet_ValueSensor { get => _PLT2_SacInlet_ValueSensor; set => SetProperty(ref _PLT2_SacInlet_ValueSensor, value); }
            private bool _PLT2_Chuck1_OpenSensor;
            public bool PLT2_Chuck1_OpenSensor { get => _PLT2_Chuck1_OpenSensor; set => SetProperty(ref _PLT2_Chuck1_OpenSensor, value); }
            private bool _PLT2_Chuck1_CloseSensor;
            public bool PLT2_Chuck1_CloseSensor { get => _PLT2_Chuck1_CloseSensor; set => SetProperty(ref _PLT2_Chuck1_CloseSensor, value); }
            private bool _PLT2_Chuck2_OpenSensor;
            public bool PLT2_Chuck2_OpenSensor { get => _PLT2_Chuck2_OpenSensor; set => SetProperty(ref _PLT2_Chuck2_OpenSensor, value); }
            private bool _PLT2_Chuck2_CloseSensor;
            public bool PLT2_Chuck2_CloseSensor { get => _PLT2_Chuck2_CloseSensor; set => SetProperty(ref _PLT2_Chuck2_CloseSensor, value); }

            private bool _PLT3_Main_ValueSensor;
            public bool PLT3_Main_ValueSensor { get => _PLT3_Main_ValueSensor; set => SetProperty(ref _PLT3_Main_ValueSensor, value); }
            private bool _PLT3_Bath_ValueSensor;
            public bool PLT3_Bath_ValueSensor { get => _PLT3_Bath_ValueSensor; set => SetProperty(ref _PLT3_Bath_ValueSensor, value); }
            private bool _PLT3_Ccr_ValueSensor;
            public bool PLT3_Ccr_ValueSensor { get => _PLT3_Ccr_ValueSensor; set => SetProperty(ref _PLT3_Ccr_ValueSensor, value); }
            private bool _PLT3_DiRinse_ValueSensor;
            public bool PLT3_DiRinse_ValueSensor { get => _PLT3_DiRinse_ValueSensor; set => SetProperty(ref _PLT3_DiRinse_ValueSensor, value); }
            private bool _PLT3_SacAspirator_ValueSensor;
            public bool PLT3_SacAspirator_ValueSensor { get => _PLT3_SacAspirator_ValueSensor; set => SetProperty(ref _PLT3_SacAspirator_ValueSensor, value); }
            private bool _PLT3_SacInlet_ValueSensor;
            public bool PLT3_SacInlet_ValueSensor { get => _PLT3_SacInlet_ValueSensor; set => SetProperty(ref _PLT3_SacInlet_ValueSensor, value); }
            private bool _PLT3_Chuck1_OpenSensor;
            public bool PLT3_Chuck1_OpenSensor { get => _PLT3_Chuck1_OpenSensor; set => SetProperty(ref _PLT3_Chuck1_OpenSensor, value); }
            private bool _PLT3_Chuck1_CloseSensor;
            public bool PLT3_Chuck1_CloseSensor { get => _PLT3_Chuck1_CloseSensor; set => SetProperty(ref _PLT3_Chuck1_CloseSensor, value); }
            private bool _PLT3_Chuck2_OpenSensor;
            public bool PLT3_Chuck2_OpenSensor { get => _PLT3_Chuck2_OpenSensor; set => SetProperty(ref _PLT3_Chuck2_OpenSensor, value); }
            private bool _PLT3_Chuck2_CloseSensor;
            public bool PLT3_Chuck2_CloseSensor { get => _PLT3_Chuck2_CloseSensor; set => SetProperty(ref _PLT3_Chuck2_CloseSensor, value); }

            private bool _PLT4_Main_ValueSensor;
            public bool PLT4_Main_ValueSensor { get => _PLT4_Main_ValueSensor; set => SetProperty(ref _PLT4_Main_ValueSensor, value); }
            private bool _PLT4_Bath_ValueSensor;
            public bool PLT4_Bath_ValueSensor { get => _PLT4_Bath_ValueSensor; set => SetProperty(ref _PLT4_Bath_ValueSensor, value); }
            private bool _PLT4_Ccr_ValueSensor;
            public bool PLT4_Ccr_ValueSensor { get => _PLT4_Ccr_ValueSensor; set => SetProperty(ref _PLT4_Ccr_ValueSensor, value); }
            private bool _PLT4_DiRinse_ValueSensor;
            public bool PLT4_DiRinse_ValueSensor { get => _PLT4_DiRinse_ValueSensor; set => SetProperty(ref _PLT4_DiRinse_ValueSensor, value); }
            private bool _PLT4_SacAspirator_ValueSensor;
            public bool PLT4_SacAspirator_ValueSensor { get => _PLT4_SacAspirator_ValueSensor; set => SetProperty(ref _PLT4_SacAspirator_ValueSensor, value); }
            private bool _PLT4_SacInlet_ValueSensor;
            public bool PLT4_SacInlet_ValueSensor { get => _PLT4_SacInlet_ValueSensor; set => SetProperty(ref _PLT4_SacInlet_ValueSensor, value); }
            private bool _PLT4_Chuck1_OpenSensor;
            public bool PLT4_Chuck1_OpenSensor { get => _PLT4_Chuck1_OpenSensor; set => SetProperty(ref _PLT4_Chuck1_OpenSensor, value); }
            private bool _PLT4_Chuck1_CloseSensor;
            public bool PLT4_Chuck1_CloseSensor { get => _PLT4_Chuck1_CloseSensor; set => SetProperty(ref _PLT4_Chuck1_CloseSensor, value); }
            private bool _PLT4_Chuck2_OpenSensor;
            public bool PLT4_Chuck2_OpenSensor { get => _PLT4_Chuck2_OpenSensor; set => SetProperty(ref _PLT4_Chuck2_OpenSensor, value); }
            private bool _PLT4_Chuck2_CloseSensor;
            public bool PLT4_Chuck2_CloseSensor { get => _PLT4_Chuck2_CloseSensor; set => SetProperty(ref _PLT4_Chuck2_CloseSensor, value); }
            #endregion

            #region DO输出
            private bool _PLT1_Main_Value;
            public bool PLT1_Main_Value { get => _PLT1_Main_Value; set => SetProperty(ref _PLT1_Main_Value, value); }
            private bool _PLT1_Bath_Value;
            public bool PLT1_Bath_Value { get => _PLT1_Bath_Value; set => SetProperty(ref _PLT1_Bath_Value, value); }
            private bool _PLT1_Ccr_Value;
            public bool PLT1_Ccr_Value { get => _PLT1_Ccr_Value; set => SetProperty(ref _PLT1_Ccr_Value, value); }
            private bool _PLT1_DiRinse_Value;
            public bool PLT1_DiRinse_Value { get => _PLT1_DiRinse_Value; set => SetProperty(ref _PLT1_DiRinse_Value, value); }
            private bool _PLT1_SacAspirator_Value;
            public bool PLT1_SacAspirator_Value { get => _PLT1_SacAspirator_Value; set => SetProperty(ref _PLT1_SacAspirator_Value, value); }
            private bool _PLT1_SacInlet_Value;
            public bool PLT1_SacInlet_Value { get => _PLT1_SacInlet_Value; set => SetProperty(ref _PLT1_SacInlet_Value, value); }
            private bool _PLT1_Chuck1_Open;
            public bool PLT1_Chuck1_Open { get => _PLT1_Chuck1_Open; set => SetProperty(ref _PLT1_Chuck1_Open, value); }
            private bool _PLT1_Chuck1_Close;
            public bool PLT1_Chuck1_Close { get => _PLT1_Chuck1_Close; set => SetProperty(ref _PLT1_Chuck1_Close, value); }
            private bool _PLT1_Chuck2_Open;
            public bool PLT1_Chuck2_Open { get => _PLT1_Chuck2_Open; set => SetProperty(ref _PLT1_Chuck2_Open, value); }
            private bool _PLT1_Chuck2_Close;
            public bool PLT1_Chuck2_Close { get => _PLT1_Chuck2_Close; set => SetProperty(ref _PLT1_Chuck2_Close, value); }

            private bool _PLT2_Main_Value;
            public bool PLT2_Main_Value { get => _PLT2_Main_Value; set => SetProperty(ref _PLT2_Main_Value, value); }
            private bool _PLT2_Bath_Value;
            public bool PLT2_Bath_Value { get => _PLT2_Bath_Value; set => SetProperty(ref _PLT2_Bath_Value, value); }
            private bool _PLT2_Ccr_Value;
            public bool PLT2_Ccr_Value { get => _PLT2_Ccr_Value; set => SetProperty(ref _PLT2_Ccr_Value, value); }
            private bool _PLT2_DiRinse_Value;
            public bool PLT2_DiRinse_Value { get => _PLT2_DiRinse_Value; set => SetProperty(ref _PLT2_DiRinse_Value, value); }
            private bool _PLT2_SacAspirator_Value;
            public bool PLT2_SacAspirator_Value { get => _PLT2_SacAspirator_Value; set => SetProperty(ref _PLT2_SacAspirator_Value, value); }
            private bool _PLT2_SacInlet_Value;
            public bool PLT2_SacInlet_Value { get => _PLT2_SacInlet_Value; set => SetProperty(ref _PLT2_SacInlet_Value, value); }
            private bool _PLT2_Chuck1_Open;
            public bool PLT2_Chuck1_Open { get => _PLT2_Chuck1_Open; set => SetProperty(ref _PLT2_Chuck1_Open, value); }
            private bool _PLT2_Chuck1_Close;
            public bool PLT2_Chuck1_Close { get => _PLT2_Chuck1_Close; set => SetProperty(ref _PLT2_Chuck1_Close, value); }
            private bool _PLT2_Chuck2_Open;
            public bool PLT2_Chuck2_Open { get => _PLT2_Chuck2_Open; set => SetProperty(ref _PLT2_Chuck2_Open, value); }
            private bool _PLT2_Chuck2_Close;
            public bool PLT2_Chuck2_Close { get => _PLT2_Chuck2_Close; set => SetProperty(ref _PLT2_Chuck2_Close, value); }

            private bool _PLT3_Main_Value;
            public bool PLT3_Main_Value { get => _PLT3_Main_Value; set => SetProperty(ref _PLT3_Main_Value, value); }
            private bool _PLT3_Bath_Value;
            public bool PLT3_Bath_Value { get => _PLT3_Bath_Value; set => SetProperty(ref _PLT3_Bath_Value, value); }
            private bool _PLT3_Ccr_Value;
            public bool PLT3_Ccr_Value { get => _PLT3_Ccr_Value; set => SetProperty(ref _PLT3_Ccr_Value, value); }
            private bool _PLT3_DiRinse_Value;
            public bool PLT3_DiRinse_Value { get => _PLT3_DiRinse_Value; set => SetProperty(ref _PLT3_DiRinse_Value, value); }
            private bool _PLT3_SacAspirator_Value;
            public bool PLT3_SacAspirator_Value { get => _PLT3_SacAspirator_Value; set => SetProperty(ref _PLT3_SacAspirator_Value, value); }
            private bool _PLT3_SacInlet_Value;
            public bool PLT3_SacInlet_Value { get => _PLT3_SacInlet_Value; set => SetProperty(ref _PLT3_SacInlet_Value, value); }
            private bool _PLT3_Chuck1_Open;
            public bool PLT3_Chuck1_Open { get => _PLT3_Chuck1_Open; set => SetProperty(ref _PLT3_Chuck1_Open, value); }
            private bool _PLT3_Chuck1_Close;
            public bool PLT3_Chuck1_Close { get => _PLT3_Chuck1_Close; set => SetProperty(ref _PLT3_Chuck1_Close, value); }
            private bool _PLT3_Chuck2_Open;
            public bool PLT3_Chuck2_Open { get => _PLT3_Chuck2_Open; set => SetProperty(ref _PLT3_Chuck2_Open, value); }
            private bool _PLT3_Chuck2_Close;
            public bool PLT3_Chuck2_Close { get => _PLT3_Chuck2_Close; set => SetProperty(ref _PLT3_Chuck2_Close, value); }

            private bool _PLT4_Main_Value;
            public bool PLT4_Main_Value { get => _PLT4_Main_Value; set => SetProperty(ref _PLT4_Main_Value, value); }
            private bool _PLT4_Bath_Value;
            public bool PLT4_Bath_Value { get => _PLT4_Bath_Value; set => SetProperty(ref _PLT4_Bath_Value, value); }
            private bool _PLT4_Ccr_Value;
            public bool PLT4_Ccr_Value { get => _PLT4_Ccr_Value; set => SetProperty(ref _PLT4_Ccr_Value, value); }
            private bool _PLT4_DiRinse_Value;
            public bool PLT4_DiRinse_Value { get => _PLT4_DiRinse_Value; set => SetProperty(ref _PLT4_DiRinse_Value, value); }
            private bool _PLT4_SacAspirator_Value;
            public bool PLT4_SacAspirator_Value { get => _PLT4_SacAspirator_Value; set => SetProperty(ref _PLT4_SacAspirator_Value, value); }
            private bool _PLT4_SacInlet_Value;
            public bool PLT4_SacInlet_Value { get => _PLT4_SacInlet_Value; set => SetProperty(ref _PLT4_SacInlet_Value, value); }
            private bool _PLT4_Chuck1_Open;
            public bool PLT4_Chuck1_Open { get => _PLT4_Chuck1_Open; set => SetProperty(ref _PLT4_Chuck1_Open, value); }
            private bool _PLT4_Chuck1_Close;
            public bool PLT4_Chuck1_Close { get => _PLT4_Chuck1_Close; set => SetProperty(ref _PLT4_Chuck1_Close, value); }
            private bool _PLT4_Chuck2_Open;
            public bool PLT4_Chuck2_Open { get => _PLT4_Chuck2_Open; set => SetProperty(ref _PLT4_Chuck2_Open, value); }
            private bool _PLT4_Chuck2_Close;
            public bool PLT4_Chuck2_Close { get => _PLT4_Chuck2_Close; set => SetProperty(ref _PLT4_Chuck2_Close, value); }
            #endregion

            #region AI模拟量输入
            private float _PLT1_ChuckOverhang;
            public float PLT1_ChuckOverhang { get => _PLT1_ChuckOverhang; set => SetProperty(ref _PLT1_ChuckOverhang, value); }
            private float _PLT1_EpeakLevel;
            public float PLT1_EpeakLevel { get => _PLT1_EpeakLevel; set => SetProperty(ref _PLT1_EpeakLevel, value); }
            private float _PLT1_SacInletFlow;
            public float PLT1_SacInletFlow { get => _PLT1_SacInletFlow; set => SetProperty(ref _PLT1_SacInletFlow, value); }
            private float _PLT1_BathFlow;
            public float PLT1_BathFlow { get => _PLT1_BathFlow; set => SetProperty(ref _PLT1_BathFlow, value); }
            private float _PLT1_BathTemperatureSensor;
            public float PLT1_BathTemperatureSensor { get => _PLT1_BathTemperatureSensor; set => SetProperty(ref _PLT1_BathTemperatureSensor, value); }

            private float _PLT2_ChuckOverhang;
            public float PLT2_ChuckOverhang { get => _PLT2_ChuckOverhang; set => SetProperty(ref _PLT2_ChuckOverhang, value); }
            private float _PLT2_EpeakLevel;
            public float PLT2_EpeakLevel { get => _PLT2_EpeakLevel; set => SetProperty(ref _PLT2_EpeakLevel, value); }
            private float _PLT2_SacInletFlow;
            public float PLT2_SacInletFlow { get => _PLT2_SacInletFlow; set => SetProperty(ref _PLT2_SacInletFlow, value); }
            private float _PLT2_BathFlow;
            public float PLT2_BathFlow { get => _PLT2_BathFlow; set => SetProperty(ref _PLT2_BathFlow, value); }
            private float _PLT2_BathTemperatureSensor;
            public float PLT2_BathTemperatureSensor { get => _PLT2_BathTemperatureSensor; set => SetProperty(ref _PLT2_BathTemperatureSensor, value); }

            private float _PLT3_ChuckOverhang;
            public float PLT3_ChuckOverhang { get => _PLT3_ChuckOverhang; set => SetProperty(ref _PLT3_ChuckOverhang, value); }
            private float _PLT3_EpeakLevel;
            public float PLT3_EpeakLevel { get => _PLT3_EpeakLevel; set => SetProperty(ref _PLT3_EpeakLevel, value); }
            private float _PLT3_SacInletFlow;
            public float PLT3_SacInletFlow { get => _PLT3_SacInletFlow; set => SetProperty(ref _PLT3_SacInletFlow, value); }
            private float _PLT3_BathFlow;
            public float PLT3_BathFlow { get => _PLT3_BathFlow; set => SetProperty(ref _PLT3_BathFlow, value); }
            private float _PLT3_BathTemperatureSensor;
            public float PLT3_BathTemperatureSensor { get => _PLT3_BathTemperatureSensor; set => SetProperty(ref _PLT3_BathTemperatureSensor, value); }

            private float _PLT4_ChuckOverhang;
            public float PLT4_ChuckOverhang { get => _PLT4_ChuckOverhang; set => SetProperty(ref _PLT4_ChuckOverhang, value); }
            private float _PLT4_EpeakLevel;
            public float PLT4_EpeakLevel { get => _PLT4_EpeakLevel; set => SetProperty(ref _PLT4_EpeakLevel, value); }
            private float _PLT4_SacInletFlow;
            public float PLT4_SacInletFlow { get => _PLT4_SacInletFlow; set => SetProperty(ref _PLT4_SacInletFlow, value); }
            private float _PLT4_BathFlow;
            public float PLT4_BathFlow { get => _PLT4_BathFlow; set => SetProperty(ref _PLT4_BathFlow, value); }
            private float _PLT4_BathTemperatureSensor;
            public float PLT4_BathTemperatureSensor { get => _PLT4_BathTemperatureSensor; set => SetProperty(ref _PLT4_BathTemperatureSensor, value); }
            #endregion

            #region AO模拟量输出
            private float _PLT1_BallValveOpening;
            public float PLT1_BallValveOpening { get => _PLT1_BallValveOpening; set => SetProperty(ref _PLT1_BallValveOpening, value); }
            private float _PLT1_TemperatureControl;
            public float PLT1_TemperatureControl { get => _PLT1_TemperatureControl; set => SetProperty(ref _PLT1_TemperatureControl, value); }
            private float _PLT1_BathLevelControl;
            public float PLT1_BathLevelControl { get => _PLT1_BathLevelControl; set => SetProperty(ref _PLT1_BathLevelControl, value); }

            private float _PLT2_BallValveOpening;
            public float PLT2_BallValveOpening { get => _PLT2_BallValveOpening; set => SetProperty(ref _PLT2_BallValveOpening, value); }
            private float _PLT2_TemperatureControl;
            public float PLT2_TemperatureControl { get => _PLT2_TemperatureControl; set => SetProperty(ref _PLT2_TemperatureControl, value); }
            private float _PLT2_BathLevelControl;
            public float PLT2_BathLevelControl { get => _PLT2_BathLevelControl; set => SetProperty(ref _PLT2_BathLevelControl, value); }

            private float _PLT3_BallValveOpening;
            public float PLT3_BallValveOpening { get => _PLT3_BallValveOpening; set => SetProperty(ref _PLT3_BallValveOpening, value); }
            private float _PLT3_TemperatureControl;
            public float PLT3_TemperatureControl { get => _PLT3_TemperatureControl; set => SetProperty(ref _PLT3_TemperatureControl, value); }
            private float _PLT3_BathLevelControl;
            public float PLT3_BathLevelControl { get => _PLT3_BathLevelControl; set => SetProperty(ref _PLT3_BathLevelControl, value); }

            private float _PLT4_BallValveOpening;
            public float PLT4_BallValveOpening { get => _PLT4_BallValveOpening; set => SetProperty(ref _PLT4_BallValveOpening, value); }
            private float _PLT4_TemperatureControl;
            public float PLT4_TemperatureControl { get => _PLT4_TemperatureControl; set => SetProperty(ref _PLT4_TemperatureControl, value); }
            private float _PLT4_BathLevelControl;
            public float PLT4_BathLevelControl { get => _PLT4_BathLevelControl; set => SetProperty(ref _PLT4_BathLevelControl, value); }
            #endregion

            #region ErrorState报警状态
            //阀打开后，传感器未检测到对应的状态时，报警状态为true
            //液位上下限、设定后超市时未达到设定值时，报警状态为true

            #endregion
        }

        public partial class Manual_WPF : ObservableObject
        {
            #region 手动控制的DO输出
            private bool _PLT1_Main_Value_ManualSwitch;
            public bool PLT1_Main_Value_ManualSwitch { get => _PLT1_Main_Value_ManualSwitch; set => SetProperty(ref _PLT1_Main_Value_ManualSwitch, value); }
            private bool _PLT1_Bath_Value_ManualSwitch;
            public bool PLT1_Bath_Value_ManualSwitch { get => _PLT1_Bath_Value_ManualSwitch; set => SetProperty(ref _PLT1_Bath_Value_ManualSwitch, value); }
            private bool _PLT1_Ccr_Value_ManualSwitch;
            public bool PLT1_Ccr_Value_ManualSwitch { get => _PLT1_Ccr_Value_ManualSwitch; set => SetProperty(ref _PLT1_Ccr_Value_ManualSwitch, value); }
            private bool _PLT1_DiRinse_Value_ManualSwitch;
            public bool PLT1_DiRinse_Value_ManualSwitch { get => _PLT1_DiRinse_Value_ManualSwitch; set => SetProperty(ref _PLT1_DiRinse_Value_ManualSwitch, value); }
            private bool _PLT1_SacAspirator_Value_ManualSwitch;
            public bool PLT1_SacAspirator_Value_ManualSwitch { get => _PLT1_SacAspirator_Value_ManualSwitch; set => SetProperty(ref _PLT1_SacAspirator_Value_ManualSwitch, value); }
            private bool _PLT1_SacInlet_Value_ManualSwitch;
            public bool PLT1_SacInlet_Value_ManualSwitch { get => _PLT1_SacInlet_Value_ManualSwitch; set => SetProperty(ref _PLT1_SacInlet_Value_ManualSwitch, value); }
            private bool _PLT1_Chuck1_Open_ManualSwitch;
            public bool PLT1_Chuck1_Open_ManualSwitch { get => _PLT1_Chuck1_Open_ManualSwitch; set => SetProperty(ref _PLT1_Chuck1_Open_ManualSwitch, value); }
            private bool _PLT1_Chuck1_Close_ManualSwitch;
            public bool PLT1_Chuck1_Close_ManualSwitch { get => _PLT1_Chuck1_Close_ManualSwitch; set => SetProperty(ref _PLT1_Chuck1_Close_ManualSwitch, value); }
            private bool _PLT1_Chuck2_Open_ManualSwitch;
            public bool PLT1_Chuck2_Open_ManualSwitch { get => _PLT1_Chuck2_Open_ManualSwitch; set => SetProperty(ref _PLT1_Chuck2_Open_ManualSwitch, value); }
            private bool _PLT1_Chuck2_Close_ManualSwitch;
            public bool PLT1_Chuck2_Close_ManualSwitch { get => _PLT1_Chuck2_Close_ManualSwitch; set => SetProperty(ref _PLT1_Chuck2_Close_ManualSwitch, value); }

            private bool _PLT2_Main_Value_ManualSwitch;
            public bool PLT2_Main_Value_ManualSwitch { get => _PLT2_Main_Value_ManualSwitch; set => SetProperty(ref _PLT2_Main_Value_ManualSwitch, value); }
            private bool _PLT2_Bath_Value_ManualSwitch;
            public bool PLT2_Bath_Value_ManualSwitch { get => _PLT2_Bath_Value_ManualSwitch; set => SetProperty(ref _PLT2_Bath_Value_ManualSwitch, value); }
            private bool _PLT2_Ccr_Value_ManualSwitch;
            public bool PLT2_Ccr_Value_ManualSwitch { get => _PLT2_Ccr_Value_ManualSwitch; set => SetProperty(ref _PLT2_Ccr_Value_ManualSwitch, value); }
            private bool _PLT2_DiRinse_Value_ManualSwitch;
            public bool PLT2_DiRinse_Value_ManualSwitch { get => _PLT2_DiRinse_Value_ManualSwitch; set => SetProperty(ref _PLT2_DiRinse_Value_ManualSwitch, value); }
            private bool _PLT2_SacAspirator_Value_ManualSwitch;
            public bool PLT2_SacAspirator_Value_ManualSwitch { get => _PLT2_SacAspirator_Value_ManualSwitch; set => SetProperty(ref _PLT2_SacAspirator_Value_ManualSwitch, value); }
            private bool _PLT2_SacInlet_Value_ManualSwitch;
            public bool PLT2_SacInlet_Value_ManualSwitch { get => _PLT2_SacInlet_Value_ManualSwitch; set => SetProperty(ref _PLT2_SacInlet_Value_ManualSwitch, value); }
            private bool _PLT2_Chuck1_Open_ManualSwitch;
            public bool PLT2_Chuck1_Open_ManualSwitch { get => _PLT2_Chuck1_Open_ManualSwitch; set => SetProperty(ref _PLT2_Chuck1_Open_ManualSwitch, value); }
            private bool _PLT2_Chuck1_Close_ManualSwitch;
            public bool PLT2_Chuck1_Close_ManualSwitch { get => _PLT2_Chuck1_Close_ManualSwitch; set => SetProperty(ref _PLT2_Chuck1_Close_ManualSwitch, value); }
            private bool _PLT2_Chuck2_Open_ManualSwitch;
            public bool PLT2_Chuck2_Open_ManualSwitch { get => _PLT2_Chuck2_Open_ManualSwitch; set => SetProperty(ref _PLT2_Chuck2_Open_ManualSwitch, value); }
            private bool _PLT2_Chuck2_Close_ManualSwitch;
            public bool PLT2_Chuck2_Close_ManualSwitch { get => _PLT2_Chuck2_Close_ManualSwitch; set => SetProperty(ref _PLT2_Chuck2_Close_ManualSwitch, value); }

            private bool _PLT3_Main_Value_ManualSwitch;
            public bool PLT3_Main_Value_ManualSwitch { get => _PLT3_Main_Value_ManualSwitch; set => SetProperty(ref _PLT3_Main_Value_ManualSwitch, value); }
            private bool _PLT3_Bath_Value_ManualSwitch;
            public bool PLT3_Bath_Value_ManualSwitch { get => _PLT3_Bath_Value_ManualSwitch; set => SetProperty(ref _PLT3_Bath_Value_ManualSwitch, value); }
            private bool _PLT3_Ccr_Value_ManualSwitch;
            public bool PLT3_Ccr_Value_ManualSwitch { get => _PLT3_Ccr_Value_ManualSwitch; set => SetProperty(ref _PLT3_Ccr_Value_ManualSwitch, value); }
            private bool _PLT3_DiRinse_Value_ManualSwitch;
            public bool PLT3_DiRinse_Value_ManualSwitch { get => _PLT3_DiRinse_Value_ManualSwitch; set => SetProperty(ref _PLT3_DiRinse_Value_ManualSwitch, value); }
            private bool _PLT3_SacAspirator_Value_ManualSwitch;
            public bool PLT3_SacAspirator_Value_ManualSwitch { get => _PLT3_SacAspirator_Value_ManualSwitch; set => SetProperty(ref _PLT3_SacAspirator_Value_ManualSwitch, value); }
            private bool _PLT3_SacInlet_Value_ManualSwitch;
            public bool PLT3_SacInlet_Value_ManualSwitch { get => _PLT3_SacInlet_Value_ManualSwitch; set => SetProperty(ref _PLT3_SacInlet_Value_ManualSwitch, value); }
            private bool _PLT3_Chuck1_Open_ManualSwitch;
            public bool PLT3_Chuck1_Open_ManualSwitch { get => _PLT3_Chuck1_Open_ManualSwitch; set => SetProperty(ref _PLT3_Chuck1_Open_ManualSwitch, value); }
            private bool _PLT3_Chuck1_Close_ManualSwitch;
            public bool PLT3_Chuck1_Close_ManualSwitch { get => _PLT3_Chuck1_Close_ManualSwitch; set => SetProperty(ref _PLT3_Chuck1_Close_ManualSwitch, value); }
            private bool _PLT3_Chuck2_Open_ManualSwitch;
            public bool PLT3_Chuck2_Open_ManualSwitch { get => _PLT3_Chuck2_Open_ManualSwitch; set => SetProperty(ref _PLT3_Chuck2_Open_ManualSwitch, value); }
            private bool _PLT3_Chuck2_Close_ManualSwitch;
            public bool PLT3_Chuck2_Close_ManualSwitch { get => _PLT3_Chuck2_Close_ManualSwitch; set => SetProperty(ref _PLT3_Chuck2_Close_ManualSwitch, value); }

            private bool _PLT4_Main_Value_ManualSwitch;
            public bool PLT4_Main_Value_ManualSwitch { get => _PLT4_Main_Value_ManualSwitch; set => SetProperty(ref _PLT4_Main_Value_ManualSwitch, value); }
            private bool _PLT4_Bath_Value_ManualSwitch;
            public bool PLT4_Bath_Value_ManualSwitch { get => _PLT4_Bath_Value_ManualSwitch; set => SetProperty(ref _PLT4_Bath_Value_ManualSwitch, value); }
            private bool _PLT4_Ccr_Value_ManualSwitch;
            public bool PLT4_Ccr_Value_ManualSwitch { get => _PLT4_Ccr_Value_ManualSwitch; set => SetProperty(ref _PLT4_Ccr_Value_ManualSwitch, value); }
            private bool _PLT4_DiRinse_Value_ManualSwitch;
            public bool PLT4_DiRinse_Value_ManualSwitch { get => _PLT4_DiRinse_Value_ManualSwitch; set => SetProperty(ref _PLT4_DiRinse_Value_ManualSwitch, value); }
            private bool _PLT4_SacAspirator_Value_ManualSwitch;
            public bool PLT4_SacAspirator_Value_ManualSwitch { get => _PLT4_SacAspirator_Value_ManualSwitch; set => SetProperty(ref _PLT4_SacAspirator_Value_ManualSwitch, value); }
            private bool _PLT4_SacInlet_Value_ManualSwitch;
            public bool PLT4_SacInlet_Value_ManualSwitch { get => _PLT4_SacInlet_Value_ManualSwitch; set => SetProperty(ref _PLT4_SacInlet_Value_ManualSwitch, value); }
            private bool _PLT4_Chuck1_Open_ManualSwitch;
            public bool PLT4_Chuck1_Open_ManualSwitch { get => _PLT4_Chuck1_Open_ManualSwitch; set => SetProperty(ref _PLT4_Chuck1_Open_ManualSwitch, value); }
            private bool _PLT4_Chuck1_Close_ManualSwitch;
            public bool PLT4_Chuck1_Close_ManualSwitch { get => _PLT4_Chuck1_Close_ManualSwitch; set => SetProperty(ref _PLT4_Chuck1_Close_ManualSwitch, value); }
            private bool _PLT4_Chuck2_Open_ManualSwitch;
            public bool PLT4_Chuck2_Open_ManualSwitch { get => _PLT4_Chuck2_Open_ManualSwitch; set => SetProperty(ref _PLT4_Chuck2_Open_ManualSwitch, value); }
            private bool _PLT4_Chuck2_Close_ManualSwitch;
            public bool PLT4_Chuck2_Close_ManualSwitch { get => _PLT4_Chuck2_Close_ManualSwitch; set => SetProperty(ref _PLT4_Chuck2_Close_ManualSwitch, value); }
            #endregion

            #region 手动控制的AO输出
            private float _PLT1_BallValveOpening_ManualControl;
            public float PLT1_BallValveOpening_ManualControl { get => _PLT1_BallValveOpening_ManualControl; set => SetProperty(ref _PLT1_BallValveOpening_ManualControl, value); }
            private float _PLT1_TemperatureControl_ManualControl;
            public float PLT1_TemperatureControl_ManualControl { get => _PLT1_TemperatureControl_ManualControl; set => SetProperty(ref _PLT1_TemperatureControl_ManualControl, value); }

            private float _PLT2_BallValveOpening_ManualControl;
            public float PLT2_BallValveOpening_ManualControl { get => _PLT2_BallValveOpening_ManualControl; set => SetProperty(ref _PLT2_BallValveOpening_ManualControl, value); }
            private float _PLT2_TemperatureControl_ManualControl;
            public float PLT2_TemperatureControl_ManualControl { get => _PLT2_TemperatureControl_ManualControl; set => SetProperty(ref _PLT2_TemperatureControl_ManualControl, value); }

            private float _PLT3_BallValveOpening_ManualControl;
            public float PLT3_BallValveOpening_ManualControl { get => _PLT3_BallValveOpening_ManualControl; set => SetProperty(ref _PLT3_BallValveOpening_ManualControl, value); }
            private float _PLT3_TemperatureControl_ManualControl;
            public float PLT3_TemperatureControl_ManualControl { get => _PLT3_TemperatureControl_ManualControl; set => SetProperty(ref _PLT3_TemperatureControl_ManualControl, value); }

            private float _PLT4_BallValveOpening_ManualControl;
            public float PLT4_BallValveOpening_ManualControl { get => _PLT4_BallValveOpening_ManualControl; set => SetProperty(ref _PLT4_BallValveOpening_ManualControl, value); }
            private float _PLT4_TemperatureControl_ManualControl;
            public float PLT4_TemperatureControl_ManualControl { get => _PLT4_TemperatureControl_ManualControl; set => SetProperty(ref _PLT4_TemperatureControl_ManualControl, value); }
            #endregion

            #region 手动控制的电机输出
            private bool _TiltMotor_Enable;
            public bool TiltMotor_Enable { get => _TiltMotor_Enable; set => SetProperty(ref _TiltMotor_Enable, value); }
            private bool _LiftMotor_Enable;
            public bool LiftMotor_Enable { get => _LiftMotor_Enable; set => SetProperty(ref _LiftMotor_Enable, value); }
            private bool _SpanMotor_Enable;
            public bool SpanMotor_Enable { get => _SpanMotor_Enable; set => SetProperty(ref _SpanMotor_Enable, value); }
            private bool _TiltMotor_Jogfor;
            public bool TiltMotor_Jogfor { get => _TiltMotor_Jogfor; set => SetProperty(ref _TiltMotor_Jogfor, value); }
            private bool _LiftMotor_Jogfor;
            public bool LiftMotor_Jogfor { get => _LiftMotor_Jogfor; set => SetProperty(ref _LiftMotor_Jogfor, value); }
            private bool _SpanMotor_Jogfor;
            public bool SpanMotor_Jogfor { get => _SpanMotor_Jogfor; set => SetProperty(ref _SpanMotor_Jogfor, value); }
            private bool _TiltMotor_Jogback;
            public bool TiltMotor_Jogback { get => _TiltMotor_Jogback; set => SetProperty(ref _TiltMotor_Jogback, value); }
            private bool _LiftMotor_Jogback;
            public bool LiftMotor_Jogback { get => _LiftMotor_Jogback; set => SetProperty(ref _LiftMotor_Jogback, value); }
            private bool _SpanMotor_Jogback;
            public bool SpanMotor_Jogback { get => _SpanMotor_Jogback; set => SetProperty(ref _SpanMotor_Jogback, value); }
            private bool _TiltMotor_AbsBtn;
            public bool TiltMotor_AbsBtn { get => _TiltMotor_AbsBtn; set => SetProperty(ref _TiltMotor_AbsBtn, value); }
            private bool _LiftMotor_AbsBtn;
            public bool LiftMotor_AbsBtn { get => _LiftMotor_AbsBtn; set => SetProperty(ref _LiftMotor_AbsBtn, value); }
            private bool _SpanMotor_AbsBtn;
            public bool SpanMotor_AbsBtn { get => _SpanMotor_AbsBtn; set => SetProperty(ref _SpanMotor_AbsBtn, value); }
            private bool _TiltMotor_RecBtn;
            public bool TiltMotor_RecBtn { get => _TiltMotor_RecBtn; set => SetProperty(ref _TiltMotor_RecBtn, value); }
            private bool _LiftMotor_RecBtn;
            public bool LiftMotor_RecBtn { get => _LiftMotor_RecBtn; set => SetProperty(ref _LiftMotor_RecBtn, value); }
            private bool _SpanMotor_RecBtn;
            public bool SpanMotor_RecBtn { get => _SpanMotor_RecBtn; set => SetProperty(ref _SpanMotor_RecBtn, value); }
            private float _TiltMotor_AbsPosition;
            public float TiltMotor_AbsPosition { get => _TiltMotor_AbsPosition; set => SetProperty(ref _TiltMotor_AbsPosition, value); }
            private float _LiftMotor_AbsPosition;
            public float LiftMotor_AbsPosition { get => _LiftMotor_AbsPosition; set => SetProperty(ref _LiftMotor_AbsPosition, value); }
            private float _SpanMotor_AbsPosition;
            public float SpanMotor_AbsPosition { get => _SpanMotor_AbsPosition; set => SetProperty(ref _SpanMotor_AbsPosition, value); }
            private float _TiltMotor_RecPosition;
            public float TiltMotor_RecPosition { get => _TiltMotor_RecPosition; set => SetProperty(ref _TiltMotor_RecPosition, value); }
            private float _LiftMotor_RecPosition;
            public float LiftMotor_RecPosition { get => _LiftMotor_RecPosition; set => SetProperty(ref _LiftMotor_RecPosition, value); }
            private float _SpanMotor_RecPosition;
            public float SpanMotor_RecPosition { get => _SpanMotor_RecPosition; set => SetProperty(ref _SpanMotor_RecPosition, value); }
            private float _TiltMotor_JogVelocity;
            public float TiltMotor_JogVelocity { get => _TiltMotor_JogVelocity; set => SetProperty(ref _TiltMotor_JogVelocity, value); }
            private float _LiftMotor_JogVelocity;
            public float LiftMotor_JogVelocity { get => _LiftMotor_JogVelocity; set => SetProperty(ref _LiftMotor_JogVelocity, value); }
            private float _SpanMotor_JogVelocity;
            public float SpanMotor_JogVelocity { get => _SpanMotor_JogVelocity; set => SetProperty(ref _SpanMotor_JogVelocity, value); }
            private float _TiltMotor_Velocity;
            public float TiltMotor_Velocity { get => _TiltMotor_Velocity; set => SetProperty(ref _TiltMotor_Velocity, value); }
            private float _LiftMotor_Velocity;
            public float LiftMotor_Velocity { get => _LiftMotor_Velocity; set => SetProperty(ref _LiftMotor_Velocity, value); }
            private float _SpanMotor_Velocity;
            public float SpanMotor_Velocity { get => _SpanMotor_Velocity; set => SetProperty(ref _SpanMotor_Velocity, value); }
            #endregion
        }
        public partial class DevicePerameter_WPF : ObservableObject
        {
            #region 伺服电机
            public bool Tilt_EnableSign { get => _Tilt_EnableSign; set => SetProperty(ref _Tilt_EnableSign, value); }
            private bool _Tilt_EnableSign;
            public float Tilt_ActPosition { get => _Tilt_ActPosition; set => SetProperty(ref _Tilt_ActPosition, value); }
            private float _Tilt_ActPosition;
            public float Tilt_ActVelocity { get => _Tilt_ActVelocity; set => SetProperty(ref _Tilt_ActVelocity, value); }
            private float _Tilt_ActVelocity;

            public bool Lift_EnableSign { get => _Lift_EnableSign; set => SetProperty(ref _Lift_EnableSign, value); }
            private bool _Lift_EnableSign;
            public float Lift_ActPosition { get => _Lift_ActPosition; set => SetProperty(ref _Lift_ActPosition, value); }
            private float _Lift_ActPosition;
            public float Lift_ActVelocity { get => _Lift_ActVelocity; set => SetProperty(ref _Lift_ActVelocity, value); }
            private float _Lift_ActVelocity;

            public bool Span_EnableSign { get => _Span_EnableSign; set => SetProperty(ref _Span_EnableSign, value); }
            private bool _Span_EnableSign;
            public float Span_ActPosition { get => _Span_ActPosition; set => SetProperty(ref _Span_ActPosition, value); }
            private float _Span_ActPosition;
            public float Span_ActVelocity { get => _Span_ActVelocity; set => SetProperty(ref _Span_ActVelocity, value); }
            private float _Span_ActVelocity;
            #endregion
        }
        #endregion

    }
}
