using System;

namespace WpfApp1.Services
{
    #region 离散PID算法

    /// <summary>
    /// PID 控制器：根据目标值和当前反馈值计算控制输出。
    /// </summary>
    public class PidController
    {
        /// <summary>
        /// 比例系数 Kp：误差越大，比例输出越大。
        /// </summary>
        public double Kp { get; set; }

        /// <summary>
        /// 积分系数 Ki：用于消除长期存在的静态误差。
        /// </summary>
        public double Ki { get; set; }

        /// <summary>
        /// 微分系数 Kd：用于抑制误差快速变化带来的超调。
        /// </summary>
        public double Kd { get; set; }

        /// <summary>
        /// 输出最小值：用于限制控制量下限，例如阀门最小开度。
        /// </summary>
        public double OutputMin { get; set; }

        /// <summary>
        /// 输出最大值：用于限制控制量上限，例如阀门最大开度。
        /// </summary>
        public double OutputMax { get; set; }

        /// <summary>
        /// 积分项最小值：限制积分累加，防止积分饱和。
        /// </summary>
        public double IntegralMin { get; set; }

        /// <summary>
        /// 积分项最大值：限制积分累加，防止积分饱和。
        /// </summary>
        public double IntegralMax { get; set; }

        /// <summary>
        /// 误差积分累计值：每次计算都会根据误差和周期累加。
        /// </summary>
        private double _integral;

        /// <summary>
        /// 上一次误差：用于计算微分项。
        /// </summary>
        private double _lastError;

        /// <summary>
        /// 是否已经完成过第一次计算：第一次计算时没有上一次误差，微分项按 0 处理。
        /// </summary>
        private bool _hasLastError;

        /// <summary>
        /// 创建 PID 控制器，并设置 PID 参数及输出限幅。
        /// </summary>
        /// <param name="kp">比例系数，决定当前误差对输出的影响。</param>
        /// <param name="ki">积分系数，决定历史误差累计对输出的影响。</param>
        /// <param name="kd">微分系数，决定误差变化速度对输出的影响。</param>
        /// <param name="outputMin">输出下限，默认不限制。</param>
        /// <param name="outputMax">输出上限，默认不限制。</param>
        /// <param name="integralMin">积分下限，默认不限制。</param>
        /// <param name="integralMax">积分上限，默认不限制。</param>
        public PidController(
            double kp,
            double ki,
            double kd,
            double outputMin = double.MinValue,
            double outputMax = double.MaxValue,
            double integralMin = double.MinValue,
            double integralMax = double.MaxValue)
        {
            // 保存比例系数。
            Kp = kp;

            // 保存积分系数。
            Ki = ki;

            // 保存微分系数。
            Kd = kd;

            // 保存输出下限。
            OutputMin = outputMin;

            // 保存输出上限。
            OutputMax = outputMax;

            // 保存积分下限。
            IntegralMin = integralMin;

            // 保存积分上限。
            IntegralMax = integralMax;
        }

        /// <summary>
        /// 根据目标值、当前值和采样周期计算 PID 输出。
        /// </summary>
        /// <param name="setPoint">目标值，例如目标温度、目标压力或目标速度。</param>
        /// <param name="processValue">当前反馈值，例如当前温度、当前压力或当前速度。</param>
        /// <param name="deltaTimeSeconds">距离上一次计算的时间，单位为秒。</param>
        /// <returns>经过限幅后的 PID 控制输出。</returns>
        public double Calculate(double setPoint, double processValue, double deltaTimeSeconds)
        {
            // 采样周期必须大于 0，否则积分和微分计算没有物理意义。
            if (deltaTimeSeconds <= 0)
                throw new ArgumentOutOfRangeException(nameof(deltaTimeSeconds), "采样周期必须大于 0 秒。");

            // 计算当前误差：目标值 - 当前反馈值。
            double error = setPoint - processValue;

            // 累加积分项：误差 * 时间。
            _integral += error * deltaTimeSeconds;

            // 对积分项限幅，避免长时间误差导致积分过大。
            _integral = Clamp(_integral, IntegralMin, IntegralMax);

            // 第一次计算没有历史误差，所以微分项设为 0。
            double derivative = _hasLastError ? (error - _lastError) / deltaTimeSeconds : 0;

            // PID 公式：输出 = Kp * 误差 + Ki * 积分 + Kd * 微分。
            double output = Kp * error + Ki * _integral + Kd * derivative;

            // 保存当前误差，供下一次计算微分项使用。
            _lastError = error;

            // 标记已经完成过至少一次计算。
            _hasLastError = true;

            // 返回经过输出限幅后的控制量。
            return Clamp(output, OutputMin, OutputMax);
        }

        /// <summary>
        /// 清空 PID 的历史状态，适合在切换目标值、设备停止或重新开始控制时调用。
        /// </summary>
        public void Reset()
        {
            // 清空积分累计值。
            _integral = 0;

            // 清空上一次误差。
            _lastError = 0;

            // 重置首次计算标记。
            _hasLastError = false;
        }

        /// <summary>
        /// 把数值限制在指定的最小值和最大值之间。
        /// </summary>
        /// <param name="value">待限制的原始数值。</param>
        /// <param name="min">允许的最小值。</param>
        /// <param name="max">允许的最大值。</param>
        /// <returns>限幅后的数值。</returns>
        private static double Clamp(double value, double min, double max)
        {
            // 如果最小值大于最大值，说明调用方配置错误。
            if (min > max)
                throw new ArgumentException("最小值不能大于最大值。");

            // 小于下限时返回下限。
            if (value < min)
                return min;

            // 大于上限时返回上限。
            if (value > max)
                return max;

            // 已经在范围内时直接返回原值。
            return value;
        }
    }

    #endregion

    #region 模糊PID算法

    /// <summary>
    /// 模糊 PID 一次计算的结果：包含最终输出、误差、误差变化率以及本次实际参与运算的 PID 参数，便于界面显示与调试。
    /// </summary>
    public sealed class FuzzyPidResult
    {
        /// <summary>
        /// 经过输出限幅后的控制量，可直接下发 PLC（阀开度、泵速、加热功率等）。
        /// </summary>
        public double Output { get; }

        /// <summary>
        /// 当前误差 e = 设定值 - 过程值。
        /// </summary>
        public double Error { get; }

        /// <summary>
        /// 误差变化率 ec = (e - 上次误差) / 采样周期，单位与误差/秒一致。
        /// </summary>
        public double ErrorChange { get; }

        /// <summary>
        /// 本次模糊推理后实际使用的比例系数。
        /// </summary>
        public double EffectiveKp { get; }

        /// <summary>
        /// 本次模糊推理后实际使用的积分系数。
        /// </summary>
        public double EffectiveKi { get; }

        /// <summary>
        /// 本次模糊推理后实际使用的微分系数。
        /// </summary>
        public double EffectiveKd { get; }

        /// <summary>
        /// 归一化后的误差，范围约 [-1, 1]，用于模糊化输入。
        /// </summary>
        public double NormalizedError { get; }

        /// <summary>
        /// 归一化后的误差变化率，范围约 [-1, 1]，用于模糊化输入。
        /// </summary>
        public double NormalizedErrorChange { get; }

        /// <summary>
        /// 模糊推理得到的 Kp 修正量（加权平均后的无量纲量，再经 <see cref="FuzzyPidController.FuzzyKpGain"/> 缩放后叠加到基准 Kp）。
        /// </summary>
        public double FuzzyDeltaKp { get; }

        /// <summary>
        /// 模糊推理得到的 Ki 修正量。
        /// </summary>
        public double FuzzyDeltaKi { get; }

        /// <summary>
        /// 模糊推理得到的 Kd 修正量。
        /// </summary>
        public double FuzzyDeltaKd { get; }

        /// <summary>
        /// 使用各字段构造一次计算结果（由 <see cref="FuzzyPidController"/> 内部创建）。
        /// </summary>
        public FuzzyPidResult(
            double output,
            double error,
            double errorChange,
            double effectiveKp,
            double effectiveKi,
            double effectiveKd,
            double normalizedError,
            double normalizedErrorChange,
            double fuzzyDeltaKp,
            double fuzzyDeltaKi,
            double fuzzyDeltaKd)
        {
            Output = output;
            Error = error;
            ErrorChange = errorChange;
            EffectiveKp = effectiveKp;
            EffectiveKi = effectiveKi;
            EffectiveKd = effectiveKd;
            NormalizedError = normalizedError;
            NormalizedErrorChange = normalizedErrorChange;
            FuzzyDeltaKp = fuzzyDeltaKp;
            FuzzyDeltaKi = fuzzyDeltaKi;
            FuzzyDeltaKd = fuzzyDeltaKd;
        }
    }

    /// <summary>
    /// 自整定模糊 PID：根据误差 e 与误差变化率 ec，经模糊规则在线修正 Kp、Ki、Kd，再按离散 PID 计算输出。
    /// 适用于液位、流量、温度等慢过程；规则表为通用启发式，现场需结合 <see cref="FuzzyKpGain"/> 等与基准参数整定。
    /// </summary>
    public sealed class FuzzyPidController
    {
        /// <summary>
        /// 基准比例系数，模糊推理在其附近修正。
        /// </summary>
        public double BaseKp { get; set; }

        /// <summary>
        /// 基准积分系数。
        /// </summary>
        public double BaseKi { get; set; }

        /// <summary>
        /// 基准微分系数。
        /// </summary>
        public double BaseKd { get; set; }

        /// <summary>
        /// 误差归一化尺度：|e| 达到该值时归一化后约为 1，用于模糊论域。应取与工艺相关的典型最大误差。
        /// </summary>
        public double ErrorScale { get; set; }

        /// <summary>
        /// 误差变化率归一化尺度：|ec| 达到该值时归一化后约为 1。
        /// </summary>
        public double ErrorChangeScale { get; set; }

        /// <summary>
        /// 模糊推理得到的 Kp 无量纲修正量，乘以本系数后叠加到 <see cref="BaseKp"/>。
        /// </summary>
        public double FuzzyKpGain { get; set; }

        /// <summary>
        /// 模糊推理得到的 Ki 无量纲修正量缩放系数。
        /// </summary>
        public double FuzzyKiGain { get; set; }

        /// <summary>
        /// 模糊推理得到的 Kd 无量纲修正量缩放系数。
        /// </summary>
        public double FuzzyKdGain { get; set; }

        /// <summary>
        /// 控制输出下限。
        /// </summary>
        public double OutputMin { get; set; }

        /// <summary>
        /// 控制输出上限。
        /// </summary>
        public double OutputMax { get; set; }

        /// <summary>
        /// 积分累加下限，防止积分饱和。
        /// </summary>
        public double IntegralMin { get; set; }

        /// <summary>
        /// 积分累加上限。
        /// </summary>
        public double IntegralMax { get; set; }

        /// <summary>
        /// 有效 Kp 的下限，避免模糊修正后为负或非数。
        /// </summary>
        public double MinEffectiveKp { get; set; }

        /// <summary>
        /// 有效 Ki 的下限。
        /// </summary>
        public double MinEffectiveKi { get; set; }

        /// <summary>
        /// 有效 Kd 的下限。
        /// </summary>
        public double MinEffectiveKd { get; set; }

        /// <summary>
        /// 误差积分累计值。
        /// </summary>
        private double _integral;

        /// <summary>
        /// 上一次误差，用于计算 ec 与微分项。
        /// </summary>
        private double _lastError;

        /// <summary>
        /// 是否已有历史误差（首周期微分、ec 特殊处理）。
        /// </summary>
        private bool _hasLastError;

        /// <summary>
        /// 模糊语言变量在归一化论域 [-1, 1] 上的 7 个三角隶属函数顶点中心：NB, NM, NS, ZO, PS, PM, PB。
        /// </summary>
        private static readonly double[] FuzzyCenters =
        {
            -1.0,
            -2.0 / 3.0,
            -1.0 / 3.0,
            0.0,
            1.0 / 3.0,
            2.0 / 3.0,
            1.0
        };

        /// <summary>
        /// 三角隶属函数半底宽（与相邻顶点间距一致），保证相邻语言项在边界处交叠为 0。
        /// </summary>
        private const double FuzzyHalfBase = 1.0 / 3.0;

        /// <summary>
        /// 行：误差 E 的语言项索引 0=NB … 6=PB；列：误差变化 EC 的语言项索引 0=NB … 6=PB。
        /// 表内数值为无量纲后件，经加权平均后分别乘以 <see cref="FuzzyKpGain"/> 等叠加到基准 PID。
        /// 启发式：|e| 大时略增 Kp、略减 Ki；接近设定时略增 Ki、略减 Kp；|ec| 大时略增 Kd 以抑制振荡。
        /// </summary>
        private static readonly double[,] RuleTableKp =
        {
            { 0.55, 0.50, 0.45, 0.40, 0.35, 0.30, 0.25 },
            { 0.45, 0.40, 0.35, 0.30, 0.25, 0.20, 0.15 },
            { 0.30, 0.25, 0.20, 0.10, 0.05, 0.00, -0.05 },
            { 0.10, 0.05, 0.00, -0.15, 0.00, 0.05, 0.10 },
            { -0.05, 0.00, 0.05, 0.10, 0.20, 0.25, 0.30 },
            { 0.15, 0.20, 0.25, 0.30, 0.35, 0.40, 0.45 },
            { 0.25, 0.30, 0.35, 0.40, 0.45, 0.50, 0.55 }
        };

        /// <summary>
        /// Ki 修正规则表（同维）。|e| 大时减小 Ki 减轻积分饱和；|e| 小时增大 Ki 提高稳态精度。
        /// </summary>
        private static readonly double[,] RuleTableKi =
        {
            { -0.50, -0.45, -0.40, -0.35, -0.30, -0.25, -0.20 },
            { -0.40, -0.35, -0.30, -0.25, -0.20, -0.15, -0.10 },
            { -0.25, -0.20, -0.15, -0.10, -0.05, 0.00, 0.05 },
            { 0.15, 0.20, 0.25, 0.35, 0.25, 0.20, 0.15 },
            { 0.05, 0.00, -0.05, -0.10, -0.15, -0.20, -0.25 },
            { -0.10, -0.15, -0.20, -0.25, -0.30, -0.35, -0.40 },
            { -0.20, -0.25, -0.30, -0.35, -0.40, -0.45, -0.50 }
        };

        /// <summary>
        /// Kd 修正规则表（同维）。|ec| 大时增大 Kd 抑制超调与振荡；误差与变化均小时 Kd 适中偏小。
        /// </summary>
        private static readonly double[,] RuleTableKd =
        {
            { 0.45, 0.40, 0.30, 0.20, 0.30, 0.40, 0.45 },
            { 0.40, 0.35, 0.25, 0.15, 0.25, 0.35, 0.40 },
            { 0.30, 0.25, 0.15, 0.10, 0.15, 0.25, 0.30 },
            { 0.20, 0.15, 0.05, 0.00, 0.05, 0.15, 0.20 },
            { 0.30, 0.25, 0.15, 0.10, 0.15, 0.25, 0.30 },
            { 0.40, 0.35, 0.25, 0.15, 0.25, 0.35, 0.40 },
            { 0.45, 0.40, 0.30, 0.20, 0.30, 0.40, 0.45 }
        };

        /// <summary>
        /// 创建模糊 PID 控制器。
        /// </summary>
        /// <param name="baseKp">基准比例系数。</param>
        /// <param name="baseKi">基准积分系数。</param>
        /// <param name="baseKd">基准微分系数。</param>
        /// <param name="errorScale">误差归一化尺度，必须大于 0。</param>
        /// <param name="errorChangeScale">误差变化率归一化尺度，必须大于 0。</param>
        /// <param name="outputMin">输出下限。</param>
        /// <param name="outputMax">输出上限。</param>
        /// <param name="integralMin">积分项下限。</param>
        /// <param name="integralMax">积分项上限。</param>
        /// <param name="fuzzyKpGain">Kp 模糊修正量缩放。</param>
        /// <param name="fuzzyKiGain">Ki 模糊修正量缩放。</param>
        /// <param name="fuzzyKdGain">Kd 模糊修正量缩放。</param>
        public FuzzyPidController(
            double baseKp,
            double baseKi,
            double baseKd,
            double errorScale,
            double errorChangeScale,
            double outputMin,
            double outputMax,
            double integralMin = double.MinValue,
            double integralMax = double.MaxValue,
            double fuzzyKpGain = 0.5,
            double fuzzyKiGain = 0.5,
            double fuzzyKdGain = 0.5)
        {
            if (errorScale <= 0)
                throw new ArgumentOutOfRangeException(nameof(errorScale), "误差归一化尺度必须大于 0。");
            if (errorChangeScale <= 0)
                throw new ArgumentOutOfRangeException(nameof(errorChangeScale), "误差变化率归一化尺度必须大于 0。");

            BaseKp = baseKp;
            BaseKi = baseKi;
            BaseKd = baseKd;
            ErrorScale = errorScale;
            ErrorChangeScale = errorChangeScale;
            OutputMin = outputMin;
            OutputMax = outputMax;
            IntegralMin = integralMin;
            IntegralMax = integralMax;
            FuzzyKpGain = fuzzyKpGain;
            FuzzyKiGain = fuzzyKiGain;
            FuzzyKdGain = fuzzyKdGain;
            MinEffectiveKp = 0.0;
            MinEffectiveKi = 0.0;
            MinEffectiveKd = 0.0;
        }

        /// <summary>
        /// 根据设定值、过程反馈与采样周期计算模糊 PID 输出。
        /// </summary>
        /// <param name="setPoint">设定值 SP。</param>
        /// <param name="processValue">过程值 PV。</param>
        /// <param name="deltaTimeSeconds">采样周期（秒），须大于 0。</param>
        /// <returns>包含输出与调试信息的计算结果。</returns>
        public FuzzyPidResult Calculate(double setPoint, double processValue, double deltaTimeSeconds)
        {
            // 采样周期必须大于 0。
            if (deltaTimeSeconds <= 0)
                throw new ArgumentOutOfRangeException(nameof(deltaTimeSeconds), "采样周期必须大于 0 秒。");

            // 当前误差 e = SP - PV。
            double error = setPoint - processValue;

            // 误差变化率 ec：首周期无历史时按 0 处理，避免微分脉冲过大。
            double errorChange = _hasLastError ? (error - _lastError) / deltaTimeSeconds : 0.0;

            // 归一化到模糊论域 [-1, 1]，超出部分截断，避免隶属度计算失真。
            double eNorm = Clamp(error / ErrorScale, -1.0, 1.0);
            double ecNorm = Clamp(errorChange / ErrorChangeScale, -1.0, 1.0);

            // 计算 e、ec 对各语言项的三角隶属度（长度 7）。
            var muE = new double[7];
            var muEc = new double[7];
            ComputeTriangularMemberships(eNorm, muE);
            ComputeTriangularMemberships(ecNorm, muEc);

            // Mamdani：规则(i,j) 触发强度为 min(muE[i], muEc[j])，后件取规则表常值，重心法加权平均。
            double dKp = DefuzzifyWeightedAverage(muE, muEc, RuleTableKp);
            double dKi = DefuzzifyWeightedAverage(muE, muEc, RuleTableKi);
            double dKd = DefuzzifyWeightedAverage(muE, muEc, RuleTableKd);

            // 将无量纲模糊输出缩放后叠加到基准 PID 参数，并限制为非负有效值。
            double kp = Math.Max(MinEffectiveKp, BaseKp + FuzzyKpGain * dKp);
            double ki = Math.Max(MinEffectiveKi, BaseKi + FuzzyKiGain * dKi);
            double kd = Math.Max(MinEffectiveKd, BaseKd + FuzzyKdGain * dKd);

            // 积分项：误差 * dt。
            _integral += error * deltaTimeSeconds;
            _integral = Clamp(_integral, IntegralMin, IntegralMax);

            // 微分项：de/dt。
            double derivative = _hasLastError ? (error - _lastError) / deltaTimeSeconds : 0.0;

            // 离散 PID 输出。
            double output = kp * error + ki * _integral + kd * derivative;
            output = Clamp(output, OutputMin, OutputMax);

            _lastError = error;
            _hasLastError = true;

            return new FuzzyPidResult(
                output,
                error,
                errorChange,
                kp,
                ki,
                kd,
                eNorm,
                ecNorm,
                dKp,
                dKi,
                dKd);
        }

        /// <summary>
        /// 清空积分与误差历史，用于手自动切换、停机或重新投运。
        /// </summary>
        public void Reset()
        {
            _integral = 0.0;
            _lastError = 0.0;
            _hasLastError = false;
        }

        /// <summary>
        /// 对归一化输入 x∈[-1,1] 计算 7 个三角隶属度，写入 <paramref name="memberships"/>。
        /// </summary>
        private static void ComputeTriangularMemberships(double normalizedInput, double[] memberships)
        {
            // 7 个语言项，顶点均匀分布在 [-1, 1]。
            for (int i = 0; i < 7; i++)
            {
                double d = Math.Abs(normalizedInput - FuzzyCenters[i]);
                // 距离超过半底宽时隶属度为 0；否则线性下降至 0。
                memberships[i] = d >= FuzzyHalfBase ? 0.0 : (1.0 - d / FuzzyHalfBase);
            }
        }

        /// <summary>
        /// 对规则表做加权平均去模糊：sum_ij w_ij * C_ij / sum_ij w_ij，其中 w_ij = min(muE[i], muEc[j])。
        /// </summary>
        private static double DefuzzifyWeightedAverage(double[] muE, double[] muEc, double[,] ruleTable)
        {
            double weightedSum = 0.0;
            double weightTotal = 0.0;

            for (int i = 0; i < 7; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    // 规则触发强度取输入隶属度的较小值，表示“同时满足 e 为第 i 项且 ec 为第 j 项”的程度。
                    double w = muE[i] < muEc[j] ? muE[i] : muEc[j];
                    if (w <= 0.0)
                        continue;

                    weightedSum += w * ruleTable[i, j];
                    weightTotal += w;
                }
            }

            // 若无任何规则被激活（理论上在归一化域内极少发生），返回 0 表示不修正。
            if (weightTotal <= 0.0)
                return 0.0;

            return weightedSum / weightTotal;
        }

        /// <summary>
        /// 限幅辅助函数。
        /// </summary>
        private static double Clamp(double value, double min, double max)
        {
            if (min > max)
                throw new ArgumentException("最小值不能大于最大值。");
            if (value < min)
                return min;
            if (value > max)
                return max;
            return value;
        }
    }

    #endregion

    #region 串级PID算法

    /// <summary>
    /// PID 正反作用：与 <see cref="PidController"/> 内部误差定义 e = 设定值 - 过程值 配合使用。
    /// <see cref="Direct"/> 为常规进液等场景；<see cref="Reverse"/> 等价于误差改为 e = 过程值 - 设定值（对调传入 PID 的 SP 与 PV）。
    /// </summary>
    public enum PidActionDirection
    {
        /// <summary>
        /// 正作用：误差 = 设定值 - 过程值（液位低则增大外环输出流量设定等典型场景）。
        /// </summary>
        Direct,

        /// <summary>
        /// 反作用：误差 = 过程值 - 设定值（液位高则增大外环输出流量设定等排液场景，或执行机构方向与测量相反时）。
        /// </summary>
        Reverse
    }

    /// <summary>
    /// 串级 PID 一次计算的结果：液位外环给出的流量设定、流量内环最终输出，以及便于显示的工程误差。
    /// </summary>
    public sealed class CascadePidResult
    {
        /// <summary>
        /// 内环输出，经内环 PID 输出限幅后的值，可直接下发 PLC（阀开度、泵频率等）。
        /// </summary>
        public double Output { get; }

        /// <summary>
        /// 外环输出，即流量回路设定值（已受外环 PID 输出限幅约束，如 0～最大流量）。
        /// </summary>
        public double FlowSetPoint { get; }

        /// <summary>
        /// 液位工程误差：液位设定值 - 液位过程值，与正反作用配置无关，便于界面显示。
        /// </summary>
        public double LevelError { get; }

        /// <summary>
        /// 流量工程误差：流量设定值 - 流量过程值，便于界面显示。
        /// </summary>
        public double FlowError { get; }

        /// <summary>
        /// 构造串级 PID 计算结果。
        /// </summary>
        public CascadePidResult(double output, double flowSetPoint, double levelError, double flowError)
        {
            Output = output;
            FlowSetPoint = flowSetPoint;
            LevelError = levelError;
            FlowError = flowError;
        }
    }

    /// <summary>
    /// 串级 PID：液位为外环、流量为内环。外环输出作为内环设定值，内环输出作为最终执行量。
    /// 外环与内环均可独立配置 <see cref="PidActionDirection"/>，以适应进液、排液或执行机构反向等情况。
    /// </summary>
    public sealed class CascadePidController
    {
        /// <summary>
        /// 液位外环 PID，其输出限幅应配置为目标流量允许范围。
        /// </summary>
        public PidController OuterLoop { get; }

        /// <summary>
        /// 流量内环 PID，其输出限幅应配置为阀门开度、泵速等执行量允许范围。
        /// </summary>
        public PidController InnerLoop { get; }

        /// <summary>
        /// 液位外环正反作用。
        /// </summary>
        public PidActionDirection LevelDirection { get; set; }

        /// <summary>
        /// 流量内环正反作用。
        /// </summary>
        public PidActionDirection FlowDirection { get; set; }

        /// <summary>
        /// 创建串级 PID 控制器。
        /// </summary>
        /// <param name="outerLoop">液位外环，输出为流量设定。</param>
        /// <param name="innerLoop">流量内环，输出为下发 PLC 的控制量。</param>
        /// <param name="levelDirection">外环正反作用，默认正作用。</param>
        /// <param name="flowDirection">内环正反作用，默认正作用。</param>
        public CascadePidController(
            PidController outerLoop,
            PidController innerLoop,
            PidActionDirection levelDirection = PidActionDirection.Direct,
            PidActionDirection flowDirection = PidActionDirection.Direct)
        {
            OuterLoop = outerLoop ?? throw new ArgumentNullException(nameof(outerLoop));
            InnerLoop = innerLoop ?? throw new ArgumentNullException(nameof(innerLoop));
            LevelDirection = levelDirection;
            FlowDirection = flowDirection;
        }

        /// <summary>
        /// 执行一次串级计算：先外环再内环，使用同一采样周期。
        /// </summary>
        /// <param name="levelSetPoint">液位设定值。</param>
        /// <param name="levelProcessValue">液位过程值（反馈）。</param>
        /// <param name="flowProcessValue">流量过程值（反馈）。</param>
        /// <param name="deltaTimeSeconds">采样周期（秒），须大于 0。</param>
        /// <returns>内环输出、外环给出的流量设定及工程误差。</returns>
        public CascadePidResult Calculate(
            double levelSetPoint,
            double levelProcessValue,
            double flowProcessValue,
            double deltaTimeSeconds)
        {
            // 外环：按正反作用映射为 PidController 所需的设定值与过程值（其内部误差恒为 设定值 - 过程值）。
            double outerSp;
            double outerPv;
            if (LevelDirection == PidActionDirection.Direct)
            {
                outerSp = levelSetPoint;
                outerPv = levelProcessValue;
            }
            else
            {
                // 反作用：等价于误差 e = 液位过程值 - 液位设定值，故对调传入外环 PID 的 SP 与 PV。
                outerSp = levelProcessValue;
                outerPv = levelSetPoint;
            }

            // 外环输出 = 流量回路设定值。
            double flowSetPoint = OuterLoop.Calculate(outerSp, outerPv, deltaTimeSeconds);

            // 内环：流量设定跟踪流量反馈，同样按正反作用映射。
            double innerSp;
            double innerPv;
            if (FlowDirection == PidActionDirection.Direct)
            {
                innerSp = flowSetPoint;
                innerPv = flowProcessValue;
            }
            else
            {
                innerSp = flowProcessValue;
                innerPv = flowSetPoint;
            }

            double output = InnerLoop.Calculate(innerSp, innerPv, deltaTimeSeconds);

            // 工程误差用于人机显示，与 PID 内部映射无关。
            double levelError = levelSetPoint - levelProcessValue;
            double flowError = flowSetPoint - flowProcessValue;

            return new CascadePidResult(output, flowSetPoint, levelError, flowError);
        }

        /// <summary>
        /// 复位外环与内环的积分及历史误差，用于手自动切换、停机或重新投运。
        /// </summary>
        public void Reset()
        {
            OuterLoop.Reset();
            InnerLoop.Reset();
        }
    }

    #endregion

    #region PID算法使用示例

    /// <summary>
    /// PID 算法调用示例。
    /// 实际项目中通常把控制器实例定义为页面、服务或控制任务的字段，定时器每个周期只调用 Calculate 方法。
    /// </summary>
    public static class PidAlgorithmExamples
    {
        /// <summary>
        /// 离散 PID 示例：目标温度 80，当前温度 72.5，周期 0.1 秒，输出限制在 0～100。
        /// </summary>
        /// <returns>本周期可下发 PLC 的控制输出。</returns>
        public static double DiscretePidExample()
        {
            // 创建普通离散 PID 控制器；实际使用时不要每个定时周期都 new，应作为字段长期保存。
            var pid = new PidController(
                kp: 1.2,
                ki: 0.05,
                kd: 0.1,
                outputMin: 0,
                outputMax: 100,
                integralMin: -50,
                integralMax: 50);

            // 采样周期，单位秒；如果定时器有抖动，建议用 Stopwatch 计算真实周期。
            double deltaTimeSeconds = 0.1;

            // Calculate 返回的 output 可写入 PLC，例如阀门开度、泵频率、加热功率等。
            return pid.Calculate(setPoint: 80, processValue: 72.5, deltaTimeSeconds: deltaTimeSeconds);
        }

        /// <summary>
        /// 模糊 PID 示例：在基准 PID 参数附近，根据误差和误差变化率自动修正 Kp、Ki、Kd。
        /// </summary>
        /// <returns>包含输出和本周期有效 PID 参数的结果。</returns>
        public static FuzzyPidResult FuzzyPidExample()
        {
            // errorScale 表示典型最大误差；errorChangeScale 表示典型最大误差变化率。
            var fuzzyPid = new FuzzyPidController(
                baseKp: 1.0,
                baseKi: 0.02,
                baseKd: 0.1,
                errorScale: 100,
                errorChangeScale: 50,
                outputMin: 0,
                outputMax: 100,
                integralMin: -100,
                integralMax: 100,
                fuzzyKpGain: 0.5,
                fuzzyKiGain: 0.05,
                fuzzyKdGain: 0.1);

            // result.Output 可下发 PLC；result.EffectiveKp/Ki/Kd 可显示到界面用于调试。
            return fuzzyPid.Calculate(setPoint: 500, processValue: 450, deltaTimeSeconds: 0.1);
        }

        /// <summary>
        /// 串级 PID 示例：液位外环输出流量设定值，流量内环输出最终 PLC 控制量。
        /// </summary>
        /// <returns>包含最终输出、流量设定、液位误差和流量误差的结果。</returns>
        public static CascadePidResult CascadePidExample()
        {
            // 外环输出范围就是流量设定范围，例如 0～100 L/min。
            var levelOuterLoop = new PidController(
                kp: 1.0,
                ki: 0.02,
                kd: 0.0,
                outputMin: 0,
                outputMax: 100,
                integralMin: -100,
                integralMax: 100);

            // 内环输出范围就是执行机构范围，例如阀门开度或泵频率 0～100%。
            var flowInnerLoop = new PidController(
                kp: 1.5,
                ki: 0.05,
                kd: 0.01,
                outputMin: 0,
                outputMax: 100,
                integralMin: -100,
                integralMax: 100);

            var cascadePid = new CascadePidController(
                outerLoop: levelOuterLoop,
                innerLoop: flowInnerLoop,
                levelDirection: PidActionDirection.Direct,
                flowDirection: PidActionDirection.Direct);

            // 液位目标 500，当前液位 450，当前流量 30；返回值 Output 可下发 PLC。
            return cascadePid.Calculate(
                levelSetPoint: 500,
                levelProcessValue: 450,
                flowProcessValue: 30,
                deltaTimeSeconds: 0.1);
        }
    }

    #endregion
}
