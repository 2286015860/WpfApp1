using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace WpfApp1.Controls
{
    //管路功能属性（两个控件都有）
    //PositionX：控件在 Canvas 中的 X 坐标（左边距）。
    //PositionY：控件在 Canvas 中的 Y 坐标（上边距）。
    //PipeThickness：管路粗细（外径视觉厚度）。
    //PipeOuterBrush：管路外层颜色（管壁外观）。
    //PipeInnerBrush：管路内部液体底色。
    //IsFlowing：是否开启流动动画。
    //FlowBlockBrush：流动液块颜色。
    //FlowBlockSpeed：液块流动速度（像素/秒）。
    //FlowBlockLength：单个液块长度。
    //IsReverseFlow：是否反向流动。
    //PipeCornerRadius：圆角程度（越大越圆）。
    //FlowMode：流动模式（单块 / 连续块）。
    //FlowBlockGap：连续模式下液块间距。
    //StopBehavior：停止动画时行为（保持当前帧 / 重置到起点）。

    //直通控件专属属性（PipelineControl）
    //Orientation：直通方向。
    //Horizontal：水平管
    //Vertical：垂直管

    //弯管控件专属属性（BendingPipelineControl）
    //Bend：90 度弯曲方向。
    //RightDown：向右后向下
    //DownLeft：向下后向左
    //LeftUp：向左后向上
    //UpRight：向上后向右

    //枚举值说明
    //PipelineFlowMode
    //SingleBlock：单液块循环流动
    //ContinuousBlocks：多液块连续流动
    //PipelineStopBehavior
    //HoldCurrentFrame：停止后保持当前位置
    //ResetToStart：停止后回到初始位置

    //阀门属性（ValveControl）
    //ValveWidth（double）:控件内部绘制宽度（影响阀门图形横向尺寸）。
    //ValveHeight（double）:控件内部绘制高度（影响阀门图形纵向尺寸）。
    //RotationAngle（double）:旋转角度（以中心点旋转，单位度）。
    //ValveColor（Brush）:阀门颜色（半圆、竖杆、三角形填充等统一使用）。
    //StrokeThickness（double）:线条粗细；<= 0 时自动按控件尺寸计算，> 0 时使用你指定值。

    public enum PipelineOrientation
    {
        Horizontal,
        Vertical
    }

    public enum PipelineFlowMode
    {
        SingleBlock,
        ContinuousBlocks
    }

    public enum PipelineStopBehavior
    {
        HoldCurrentFrame,
        ResetToStart
    }

    public enum BendDirection
    {
        RightDown,
        DownLeft,
        LeftUp,
        UpRight
    }

    /// <summary>
    /// A reusable pipeline control with configurable flowing liquid block.
    /// </summary>
    public sealed class PipelineControl : FrameworkElement
    {
        private readonly Stopwatch _stopwatch = new Stopwatch();
        private TimeSpan _lastFrameTime = TimeSpan.Zero;
        private double _flowOffset;

        public PipelineControl()
        {
            SnapsToDevicePixels = true;
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        public static readonly DependencyProperty PositionXProperty =
            DependencyProperty.Register(nameof(PositionX), typeof(double), typeof(PipelineControl),
                new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender, OnPositionChanged));

        public static readonly DependencyProperty PositionYProperty =
            DependencyProperty.Register(nameof(PositionY), typeof(double), typeof(PipelineControl),
                new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender, OnPositionChanged));

        public static readonly DependencyProperty PipeThicknessProperty =
            DependencyProperty.Register(nameof(PipeThickness), typeof(double), typeof(PipelineControl),
                new FrameworkPropertyMetadata(24.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty OrientationProperty =
            DependencyProperty.Register(nameof(Orientation), typeof(PipelineOrientation), typeof(PipelineControl),
                new FrameworkPropertyMetadata(PipelineOrientation.Horizontal, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty PipeOuterBrushProperty =
            DependencyProperty.Register(nameof(PipeOuterBrush), typeof(Brush), typeof(PipelineControl),
                new FrameworkPropertyMetadata(Brushes.DimGray, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty PipeInnerBrushProperty =
            DependencyProperty.Register(nameof(PipeInnerBrush), typeof(Brush), typeof(PipelineControl),
                new FrameworkPropertyMetadata(Brushes.DodgerBlue, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty IsFlowingProperty =
            DependencyProperty.Register(nameof(IsFlowing), typeof(bool), typeof(PipelineControl),
                new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty FlowBlockBrushProperty =
            DependencyProperty.Register(nameof(FlowBlockBrush), typeof(Brush), typeof(PipelineControl),
                new FrameworkPropertyMetadata(Brushes.LightCyan, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty FlowBlockSpeedProperty =
            DependencyProperty.Register(nameof(FlowBlockSpeed), typeof(double), typeof(PipelineControl),
                new FrameworkPropertyMetadata(120.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty FlowBlockLengthProperty =
            DependencyProperty.Register(nameof(FlowBlockLength), typeof(double), typeof(PipelineControl),
                new FrameworkPropertyMetadata(36.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty IsReverseFlowProperty =
            DependencyProperty.Register(nameof(IsReverseFlow), typeof(bool), typeof(PipelineControl),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty PipeCornerRadiusProperty =
            DependencyProperty.Register(nameof(PipeCornerRadius), typeof(double), typeof(PipelineControl),
                new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty FlowModeProperty =
            DependencyProperty.Register(nameof(FlowMode), typeof(PipelineFlowMode), typeof(PipelineControl),
                new FrameworkPropertyMetadata(PipelineFlowMode.SingleBlock, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty FlowBlockGapProperty =
            DependencyProperty.Register(nameof(FlowBlockGap), typeof(double), typeof(PipelineControl),
                new FrameworkPropertyMetadata(20.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty StopBehaviorProperty =
            DependencyProperty.Register(nameof(StopBehavior), typeof(PipelineStopBehavior), typeof(PipelineControl),
                new FrameworkPropertyMetadata(PipelineStopBehavior.HoldCurrentFrame, FrameworkPropertyMetadataOptions.AffectsRender));

        public double PositionX
        {
            get => (double)GetValue(PositionXProperty);
            set => SetValue(PositionXProperty, value);
        }

        public double PositionY
        {
            get => (double)GetValue(PositionYProperty);
            set => SetValue(PositionYProperty, value);
        }

        public double PipeThickness
        {
            get => (double)GetValue(PipeThicknessProperty);
            set => SetValue(PipeThicknessProperty, value);
        }

        public PipelineOrientation Orientation
        {
            get => (PipelineOrientation)GetValue(OrientationProperty);
            set => SetValue(OrientationProperty, value);
        }

        public Brush PipeOuterBrush
        {
            get => (Brush)GetValue(PipeOuterBrushProperty);
            set => SetValue(PipeOuterBrushProperty, value);
        }

        public Brush PipeInnerBrush
        {
            get => (Brush)GetValue(PipeInnerBrushProperty);
            set => SetValue(PipeInnerBrushProperty, value);
        }

        public bool IsFlowing
        {
            get => (bool)GetValue(IsFlowingProperty);
            set => SetValue(IsFlowingProperty, value);
        }

        public Brush FlowBlockBrush
        {
            get => (Brush)GetValue(FlowBlockBrushProperty);
            set => SetValue(FlowBlockBrushProperty, value);
        }

        public double FlowBlockSpeed
        {
            get => (double)GetValue(FlowBlockSpeedProperty);
            set => SetValue(FlowBlockSpeedProperty, value);
        }

        public double FlowBlockLength
        {
            get => (double)GetValue(FlowBlockLengthProperty);
            set => SetValue(FlowBlockLengthProperty, value);
        }

        public bool IsReverseFlow
        {
            get => (bool)GetValue(IsReverseFlowProperty);
            set => SetValue(IsReverseFlowProperty, value);
        }

        public double PipeCornerRadius
        {
            get => (double)GetValue(PipeCornerRadiusProperty);
            set => SetValue(PipeCornerRadiusProperty, value);
        }

        public PipelineFlowMode FlowMode
        {
            get => (PipelineFlowMode)GetValue(FlowModeProperty);
            set => SetValue(FlowModeProperty, value);
        }

        public double FlowBlockGap
        {
            get => (double)GetValue(FlowBlockGapProperty);
            set => SetValue(FlowBlockGapProperty, value);
        }

        public PipelineStopBehavior StopBehavior
        {
            get => (PipelineStopBehavior)GetValue(StopBehaviorProperty);
            set => SetValue(StopBehaviorProperty, value);
        }

        protected override void OnRender(DrawingContext drawingContext)
        {
            base.OnRender(drawingContext);
            UpdatePosition();

            var width = Math.Max(0.0, ActualWidth);
            var height = Math.Max(0.0, ActualHeight);
            if (width <= 0.0 || height <= 0.0)
            {
                return;
            }

            var outerRect = new Rect(0, 0, width, height);
            var pipeRadius = Math.Max(0.0, PipeCornerRadius);
            drawingContext.DrawRoundedRectangle(PipeOuterBrush, null, outerRect, pipeRadius, pipeRadius);

            var innerRect = BuildInnerRect(width, height);
            var innerRadius = Math.Max(0.0, Math.Min(pipeRadius - 1.0, Math.Min(innerRect.Width, innerRect.Height) / 2.0));
            drawingContext.DrawRoundedRectangle(PipeInnerBrush, null, innerRect, innerRadius, innerRadius);

            if (!IsFlowing)
            {
                return;
            }

            drawingContext.PushClip(new RectangleGeometry(innerRect, innerRadius, innerRadius));
            if (FlowMode == PipelineFlowMode.SingleBlock)
            {
                DrawSingleFlowBlock(drawingContext, innerRect, innerRadius);
            }
            else
            {
                DrawContinuousFlowBlocks(drawingContext, innerRect, innerRadius);
            }
            drawingContext.Pop();
        }

        protected override Size MeasureOverride(Size constraint)
        {
            var defaultWidth = Orientation == PipelineOrientation.Horizontal ? 240.0 : Math.Max(6.0, PipeThickness);
            var defaultHeight = Orientation == PipelineOrientation.Horizontal ? Math.Max(6.0, PipeThickness) : 240.0;
            return MeasureFromConstraint(constraint, defaultWidth, defaultHeight);
        }

        private Rect BuildInnerRect(double width, double height)
        {
            var t = Math.Max(2.0, Math.Min(PipeThickness, Math.Min(width, height)));
            var wall = Math.Max(1.0, t * 0.18);

            if (Orientation == PipelineOrientation.Horizontal)
            {
                var finalHeight = Math.Min(height, t);
                var y = (height - finalHeight) / 2.0;
                return new Rect(wall, y + wall, Math.Max(0, width - wall * 2), Math.Max(0, finalHeight - wall * 2));
            }

            var finalWidth = Math.Min(width, t);
            var x = (width - finalWidth) / 2.0;
            return new Rect(x + wall, wall, Math.Max(0, finalWidth - wall * 2), Math.Max(0, height - wall * 2));
        }

        private static Size MeasureFromConstraint(Size constraint, double defaultWidth, double defaultHeight)
        {
            var width = double.IsInfinity(constraint.Width) ? defaultWidth : Math.Min(defaultWidth, constraint.Width);
            var height = double.IsInfinity(constraint.Height) ? defaultHeight : Math.Min(defaultHeight, constraint.Height);
            width = Math.Max(1.0, width);
            height = Math.Max(1.0, height);
            return new Size(width, height);
        }

        private Rect BuildFlowRect(Rect innerRect, double position)
        {
            var blockLength = Math.Max(1.0, FlowBlockLength);

            if (Orientation == PipelineOrientation.Horizontal)
            {
                return new Rect(innerRect.X + position, innerRect.Y, blockLength, innerRect.Height);
            }

            return new Rect(innerRect.X, innerRect.Y + position, innerRect.Width, blockLength);
        }

        private void DrawSingleFlowBlock(DrawingContext drawingContext, Rect innerRect, double innerRadius)
        {
            var blockLength = Math.Max(1.0, FlowBlockLength);
            var axisLength = Orientation == PipelineOrientation.Horizontal ? innerRect.Width : innerRect.Height;
            if (axisLength <= 0.0)
            {
                return;
            }

            var period = axisLength + blockLength;
            var basePosition = (_flowOffset % period) - blockLength;
            var position = IsReverseFlow ? (axisLength - basePosition - blockLength) : basePosition;
            var flowRect = BuildFlowRect(innerRect, position);
            if (flowRect.Width > 0 && flowRect.Height > 0)
            {
                drawingContext.DrawRoundedRectangle(FlowBlockBrush, null, flowRect, innerRadius, innerRadius);
            }
        }

        private void DrawContinuousFlowBlocks(DrawingContext drawingContext, Rect innerRect, double innerRadius)
        {
            var blockLength = Math.Max(1.0, FlowBlockLength);
            var gap = Math.Max(1.0, FlowBlockGap);
            var axisLength = Orientation == PipelineOrientation.Horizontal ? innerRect.Width : innerRect.Height;
            if (axisLength <= 0.0)
            {
                return;
            }

            var spacing = blockLength + gap;
            var start = _flowOffset % spacing;
            var drawStart = -blockLength - start;
            var drawEnd = axisLength + blockLength;
            for (var pos = drawStart; pos <= drawEnd; pos += spacing)
            {
                var position = IsReverseFlow ? (axisLength - pos - blockLength) : pos;
                var flowRect = BuildFlowRect(innerRect, position);
                if (flowRect.Width > 0 && flowRect.Height > 0)
                {
                    drawingContext.DrawRoundedRectangle(FlowBlockBrush, null, flowRect, innerRadius, innerRadius);
                }
            }
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            _lastFrameTime = TimeSpan.Zero;
            _flowOffset = 0;
            _stopwatch.Restart();
            CompositionTarget.Rendering += OnRendering;
            UpdatePosition();
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            CompositionTarget.Rendering -= OnRendering;
            _stopwatch.Stop();
        }

        private void OnRendering(object sender, EventArgs e)
        {
            var now = _stopwatch.Elapsed;
            if (_lastFrameTime == TimeSpan.Zero)
            {
                _lastFrameTime = now;
                return;
            }

            var dt = (now - _lastFrameTime).TotalSeconds;
            _lastFrameTime = now;
            if (dt <= 0)
            {
                return;
            }

            if (!IsFlowing)
            {
                if (StopBehavior == PipelineStopBehavior.ResetToStart)
                {
                    _flowOffset = 0;
                }

                InvalidateVisual();
                return;
            }

            _flowOffset += Math.Max(0.0, FlowBlockSpeed) * dt;
            InvalidateVisual();
        }

        private static void OnPositionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (PipelineControl)d;
            control.UpdatePosition();
        }

        private void UpdatePosition()
        {
            // Position can be controlled via these two properties when hosted in a Canvas.
            Canvas.SetLeft(this, PositionX);
            Canvas.SetTop(this, PositionY);
        }
    }

    /// <summary>
    /// 90-degree bending pipeline control with the same feature set as straight pipeline.
    /// </summary>
    public sealed class BendingPipelineControl : FrameworkElement
    {
        private readonly Stopwatch _stopwatch = new Stopwatch();
        private TimeSpan _lastFrameTime = TimeSpan.Zero;
        private double _flowOffset;

        public BendingPipelineControl()
        {
            SnapsToDevicePixels = true;
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        public static readonly DependencyProperty PositionXProperty =
            DependencyProperty.Register(nameof(PositionX), typeof(double), typeof(BendingPipelineControl),
                new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender, OnPositionChanged));

        public static readonly DependencyProperty PositionYProperty =
            DependencyProperty.Register(nameof(PositionY), typeof(double), typeof(BendingPipelineControl),
                new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender, OnPositionChanged));

        public static readonly DependencyProperty PipeThicknessProperty =
            DependencyProperty.Register(nameof(PipeThickness), typeof(double), typeof(BendingPipelineControl),
                new FrameworkPropertyMetadata(24.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty BendProperty =
            DependencyProperty.Register(nameof(Bend), typeof(BendDirection), typeof(BendingPipelineControl),
                new FrameworkPropertyMetadata(BendDirection.RightDown, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty PipeOuterBrushProperty =
            DependencyProperty.Register(nameof(PipeOuterBrush), typeof(Brush), typeof(BendingPipelineControl),
                new FrameworkPropertyMetadata(Brushes.DimGray, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty PipeInnerBrushProperty =
            DependencyProperty.Register(nameof(PipeInnerBrush), typeof(Brush), typeof(BendingPipelineControl),
                new FrameworkPropertyMetadata(Brushes.DodgerBlue, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty IsFlowingProperty =
            DependencyProperty.Register(nameof(IsFlowing), typeof(bool), typeof(BendingPipelineControl),
                new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty FlowBlockBrushProperty =
            DependencyProperty.Register(nameof(FlowBlockBrush), typeof(Brush), typeof(BendingPipelineControl),
                new FrameworkPropertyMetadata(Brushes.LightCyan, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty FlowBlockSpeedProperty =
            DependencyProperty.Register(nameof(FlowBlockSpeed), typeof(double), typeof(BendingPipelineControl),
                new FrameworkPropertyMetadata(120.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty FlowBlockLengthProperty =
            DependencyProperty.Register(nameof(FlowBlockLength), typeof(double), typeof(BendingPipelineControl),
                new FrameworkPropertyMetadata(36.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty IsReverseFlowProperty =
            DependencyProperty.Register(nameof(IsReverseFlow), typeof(bool), typeof(BendingPipelineControl),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty PipeCornerRadiusProperty =
            DependencyProperty.Register(nameof(PipeCornerRadius), typeof(double), typeof(BendingPipelineControl),
                new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty FlowModeProperty =
            DependencyProperty.Register(nameof(FlowMode), typeof(PipelineFlowMode), typeof(BendingPipelineControl),
                new FrameworkPropertyMetadata(PipelineFlowMode.SingleBlock, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty FlowBlockGapProperty =
            DependencyProperty.Register(nameof(FlowBlockGap), typeof(double), typeof(BendingPipelineControl),
                new FrameworkPropertyMetadata(20.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty StopBehaviorProperty =
            DependencyProperty.Register(nameof(StopBehavior), typeof(PipelineStopBehavior), typeof(BendingPipelineControl),
                new FrameworkPropertyMetadata(PipelineStopBehavior.HoldCurrentFrame, FrameworkPropertyMetadataOptions.AffectsRender));

        public double PositionX
        {
            get => (double)GetValue(PositionXProperty);
            set => SetValue(PositionXProperty, value);
        }

        public double PositionY
        {
            get => (double)GetValue(PositionYProperty);
            set => SetValue(PositionYProperty, value);
        }

        public double PipeThickness
        {
            get => (double)GetValue(PipeThicknessProperty);
            set => SetValue(PipeThicknessProperty, value);
        }

        public BendDirection Bend
        {
            get => (BendDirection)GetValue(BendProperty);
            set => SetValue(BendProperty, value);
        }

        public Brush PipeOuterBrush
        {
            get => (Brush)GetValue(PipeOuterBrushProperty);
            set => SetValue(PipeOuterBrushProperty, value);
        }

        public Brush PipeInnerBrush
        {
            get => (Brush)GetValue(PipeInnerBrushProperty);
            set => SetValue(PipeInnerBrushProperty, value);
        }

        public bool IsFlowing
        {
            get => (bool)GetValue(IsFlowingProperty);
            set => SetValue(IsFlowingProperty, value);
        }

        public Brush FlowBlockBrush
        {
            get => (Brush)GetValue(FlowBlockBrushProperty);
            set => SetValue(FlowBlockBrushProperty, value);
        }

        public double FlowBlockSpeed
        {
            get => (double)GetValue(FlowBlockSpeedProperty);
            set => SetValue(FlowBlockSpeedProperty, value);
        }

        public double FlowBlockLength
        {
            get => (double)GetValue(FlowBlockLengthProperty);
            set => SetValue(FlowBlockLengthProperty, value);
        }

        public bool IsReverseFlow
        {
            get => (bool)GetValue(IsReverseFlowProperty);
            set => SetValue(IsReverseFlowProperty, value);
        }

        public double PipeCornerRadius
        {
            get => (double)GetValue(PipeCornerRadiusProperty);
            set => SetValue(PipeCornerRadiusProperty, value);
        }

        public PipelineFlowMode FlowMode
        {
            get => (PipelineFlowMode)GetValue(FlowModeProperty);
            set => SetValue(FlowModeProperty, value);
        }

        public double FlowBlockGap
        {
            get => (double)GetValue(FlowBlockGapProperty);
            set => SetValue(FlowBlockGapProperty, value);
        }

        public PipelineStopBehavior StopBehavior
        {
            get => (PipelineStopBehavior)GetValue(StopBehaviorProperty);
            set => SetValue(StopBehaviorProperty, value);
        }

        protected override Size MeasureOverride(Size constraint)
        {
            return MeasureFromConstraint(constraint, 260.0, 260.0);
        }

        protected override void OnRender(DrawingContext drawingContext)
        {
            base.OnRender(drawingContext);
            UpdatePosition();

            var width = Math.Max(0.0, ActualWidth);
            var height = Math.Max(0.0, ActualHeight);
            if (width <= 0.0 || height <= 0.0)
            {
                return;
            }

            var wall = Math.Max(1.0, Math.Max(2.0, PipeThickness) * 0.18);
            var centerLine = CreateCenterLineGeometry(width, height, wall);
            var cap = PipeCornerRadius > 0 ? PenLineCap.Round : PenLineCap.Flat;
            var outerThickness = Math.Max(2.0, Math.Min(PipeThickness, Math.Min(width, height)));
            var outerPen = new Pen(PipeOuterBrush, outerThickness) { StartLineCap = cap, EndLineCap = cap, LineJoin = PenLineJoin.Round };
            var innerThickness = Math.Max(1.0, outerThickness - wall * 2.0);
            var innerPen = new Pen(PipeInnerBrush, innerThickness) { StartLineCap = cap, EndLineCap = cap, LineJoin = PenLineJoin.Round };
            var flowPen = new Pen(FlowBlockBrush, innerThickness) { StartLineCap = PenLineCap.Flat, EndLineCap = PenLineCap.Flat, LineJoin = PenLineJoin.Round };

            drawingContext.DrawGeometry(null, outerPen, centerLine);
            drawingContext.DrawGeometry(null, innerPen, centerLine);

            if (!IsFlowing)
            {
                return;
            }

            var segments = BuildSegments(width, height, wall);
            var totalLength = segments.Item1 + segments.Item2;
            if (totalLength <= 0.0)
            {
                return;
            }

            if (FlowMode == PipelineFlowMode.SingleBlock)
            {
                DrawSingleFlow(drawingContext, flowPen, segments.Item1, segments.Item2, totalLength);
            }
            else
            {
                DrawContinuousFlow(drawingContext, flowPen, segments.Item1, segments.Item2, totalLength);
            }
        }

        private void DrawSingleFlow(DrawingContext drawingContext, Pen flowPen, double firstLen, double secondLen, double totalLength)
        {
            var blockLength = Math.Max(1.0, FlowBlockLength);
            var period = totalLength + blockLength;
            var start = (_flowOffset % period) - blockLength;
            DrawFlowRange(drawingContext, flowPen, firstLen, secondLen, totalLength, start, blockLength);
        }

        private void DrawContinuousFlow(DrawingContext drawingContext, Pen flowPen, double firstLen, double secondLen, double totalLength)
        {
            var blockLength = Math.Max(1.0, FlowBlockLength);
            var spacing = blockLength + Math.Max(1.0, FlowBlockGap);
            var startOffset = _flowOffset % spacing;
            for (var start = -blockLength - startOffset; start <= totalLength + blockLength; start += spacing)
            {
                DrawFlowRange(drawingContext, flowPen, firstLen, secondLen, totalLength, start, blockLength);
            }
        }

        private void DrawFlowRange(DrawingContext drawingContext, Pen flowPen, double firstLen, double secondLen, double totalLength, double start, double length)
        {
            if (IsReverseFlow)
            {
                start = totalLength - start - length;
            }

            var clampedStart = Math.Max(0.0, start);
            var clampedEnd = Math.Min(totalLength, start + length);
            if (clampedEnd <= clampedStart)
            {
                return;
            }

            var geom = CreateFlowGeometry(clampedStart, clampedEnd, firstLen, secondLen);
            if (geom != null)
            {
                drawingContext.DrawGeometry(null, flowPen, geom);
            }
        }

        private Geometry CreateFlowGeometry(double start, double end, double firstLen, double secondLen)
        {
            var p0 = GetPointAtDistance(start, firstLen, secondLen);
            var p1 = GetPointAtDistance(end, firstLen, secondLen);
            var split = firstLen;

            var fig = new PathFigure { StartPoint = p0, IsClosed = false, IsFilled = false };
            var segments = new PathSegmentCollection();
            if (start < split && end > split)
            {
                segments.Add(new LineSegment(GetCornerPoint(), true));
            }

            segments.Add(new LineSegment(p1, true));
            fig.Segments = segments;
            return new PathGeometry(new[] { fig });
        }

        private Tuple<double, double> BuildSegments(double width, double height, double wall)
        {
            var sx = 0.0;
            var sy = 0.0;
            var corner = GetCornerPoint(width, height);
            var ex = 0.0;
            var ey = 0.0;

            switch (Bend)
            {
                case BendDirection.RightDown:
                    sx = wall;
                    sy = corner.Y;
                    ex = corner.X;
                    ey = height - wall;
                    break;
                case BendDirection.DownLeft:
                    sx = corner.X;
                    sy = wall;
                    ex = wall;
                    ey = corner.Y;
                    break;
                case BendDirection.LeftUp:
                    sx = width - wall;
                    sy = corner.Y;
                    ex = corner.X;
                    ey = wall;
                    break;
                case BendDirection.UpRight:
                    sx = corner.X;
                    sy = height - wall;
                    ex = width - wall;
                    ey = corner.Y;
                    break;
            }

            var firstLen = Math.Sqrt(Math.Pow(corner.X - sx, 2) + Math.Pow(corner.Y - sy, 2));
            var secondLen = Math.Sqrt(Math.Pow(ex - corner.X, 2) + Math.Pow(ey - corner.Y, 2));
            return Tuple.Create(firstLen, secondLen);
        }

        private Geometry CreateCenterLineGeometry(double width, double height, double wall)
        {
            var corner = GetCornerPoint(width, height);
            var start = new Point();
            var end = new Point();

            switch (Bend)
            {
                case BendDirection.RightDown:
                    start = new Point(wall, corner.Y);
                    end = new Point(corner.X, height - wall);
                    break;
                case BendDirection.DownLeft:
                    start = new Point(corner.X, wall);
                    end = new Point(wall, corner.Y);
                    break;
                case BendDirection.LeftUp:
                    start = new Point(width - wall, corner.Y);
                    end = new Point(corner.X, wall);
                    break;
                case BendDirection.UpRight:
                    start = new Point(corner.X, height - wall);
                    end = new Point(width - wall, corner.Y);
                    break;
            }

            var fig = new PathFigure { StartPoint = start, IsClosed = false, IsFilled = false };
            fig.Segments.Add(new LineSegment(corner, true));
            fig.Segments.Add(new LineSegment(end, true));
            return new PathGeometry(new[] { fig });
        }

        private Point GetPointAtDistance(double distance, double firstLen, double secondLen)
        {
            var corner = GetCornerPoint();
            var total = firstLen + secondLen;
            var d = Math.Max(0.0, Math.Min(distance, total));
            if (d <= firstLen)
            {
                var t = firstLen <= 0.0 ? 0.0 : d / firstLen;
                var start = GetStartPoint();
                return new Point(start.X + (corner.X - start.X) * t, start.Y + (corner.Y - start.Y) * t);
            }
            else
            {
                var t = secondLen <= 0.0 ? 0.0 : (d - firstLen) / secondLen;
                var end = GetEndPoint();
                return new Point(corner.X + (end.X - corner.X) * t, corner.Y + (end.Y - corner.Y) * t);
            }
        }

        private Point GetStartPoint()
        {
            var w = ActualWidth;
            var h = ActualHeight;
            var wall = Math.Max(1.0, Math.Max(2.0, PipeThickness) * 0.18);
            var c = GetCornerPoint(w, h);

            switch (Bend)
            {
                case BendDirection.RightDown: return new Point(wall, c.Y);
                case BendDirection.DownLeft: return new Point(c.X, wall);
                case BendDirection.LeftUp: return new Point(w - wall, c.Y);
                case BendDirection.UpRight: return new Point(c.X, h - wall);
                default: return new Point(wall, c.Y);
            }
        }

        private Point GetEndPoint()
        {
            var w = ActualWidth;
            var h = ActualHeight;
            var wall = Math.Max(1.0, Math.Max(2.0, PipeThickness) * 0.18);
            var c = GetCornerPoint(w, h);

            switch (Bend)
            {
                case BendDirection.RightDown: return new Point(c.X, h - wall);
                case BendDirection.DownLeft: return new Point(wall, c.Y);
                case BendDirection.LeftUp: return new Point(c.X, wall);
                case BendDirection.UpRight: return new Point(w - wall, c.Y);
                default: return new Point(c.X, h - wall);
            }
        }

        private Point GetCornerPoint()
        {
            return GetCornerPoint(ActualWidth, ActualHeight);
        }

        private Point GetCornerPoint(double width, double height)
        {
            var safeWidth = Math.Max(2.0, width);
            var safeHeight = Math.Max(2.0, height);
            var thickness = Math.Max(2.0, Math.Min(PipeThickness, Math.Min(safeWidth, safeHeight)));
            var wall = Math.Max(1.0, thickness * 0.18);
            var x = Math.Max(wall, Math.Min(width - wall, width * 0.5));
            var y = Math.Max(wall, Math.Min(height - wall, height * 0.5));
            return new Point(x, y);
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            _lastFrameTime = TimeSpan.Zero;
            _flowOffset = 0;
            _stopwatch.Restart();
            CompositionTarget.Rendering += OnRendering;
            UpdatePosition();
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            CompositionTarget.Rendering -= OnRendering;
            _stopwatch.Stop();
        }

        private void OnRendering(object sender, EventArgs e)
        {
            var now = _stopwatch.Elapsed;
            if (_lastFrameTime == TimeSpan.Zero)
            {
                _lastFrameTime = now;
                return;
            }

            var dt = (now - _lastFrameTime).TotalSeconds;
            _lastFrameTime = now;
            if (dt <= 0)
            {
                return;
            }

            if (!IsFlowing)
            {
                if (StopBehavior == PipelineStopBehavior.ResetToStart)
                {
                    _flowOffset = 0;
                }

                InvalidateVisual();
                return;
            }

            _flowOffset += Math.Max(0.0, FlowBlockSpeed) * dt;
            InvalidateVisual();
        }

        private static void OnPositionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (BendingPipelineControl)d;
            control.UpdatePosition();
        }

        private void UpdatePosition()
        {
            Canvas.SetLeft(this, PositionX);
            Canvas.SetTop(this, PositionY);
        }

        private static Size MeasureFromConstraint(Size constraint, double defaultWidth, double defaultHeight)
        {
            var width = double.IsInfinity(constraint.Width) ? defaultWidth : Math.Min(defaultWidth, constraint.Width);
            var height = double.IsInfinity(constraint.Height) ? defaultHeight : Math.Min(defaultHeight, constraint.Height);
            width = Math.Max(1.0, width);
            height = Math.Max(1.0, height);
            return new Size(width, height);
        }
    }

    /// <summary>
    /// Gate valve custom control.
    /// </summary>
    public sealed class ValveControl : Control
    {
        public ValveControl()
        {
            SnapsToDevicePixels = true;
        }

        public static readonly DependencyProperty ValveWidthProperty =
            DependencyProperty.Register(nameof(ValveWidth), typeof(double), typeof(ValveControl),
                new FrameworkPropertyMetadata(80.0, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ValveHeightProperty =
            DependencyProperty.Register(nameof(ValveHeight), typeof(double), typeof(ValveControl),
                new FrameworkPropertyMetadata(80.0, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty RotationAngleProperty =
            DependencyProperty.Register(nameof(RotationAngle), typeof(double), typeof(ValveControl),
                new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ValveColorProperty =
            DependencyProperty.Register(nameof(ValveColor), typeof(Brush), typeof(ValveControl),
                new FrameworkPropertyMetadata(Brushes.RoyalBlue, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty StrokeThicknessProperty =
            DependencyProperty.Register(nameof(StrokeThickness), typeof(double), typeof(ValveControl),
                new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ValveBackgroundProperty =
            DependencyProperty.Register(nameof(ValveBackground), typeof(Brush), typeof(ValveControl),
                new FrameworkPropertyMetadata(Brushes.Transparent, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly RoutedEvent ClickEvent = EventManager.RegisterRoutedEvent(
            nameof(Click),
            RoutingStrategy.Bubble,
            typeof(RoutedEventHandler),
            typeof(ValveControl));

        public event RoutedEventHandler Click
        {
            add => AddHandler(ClickEvent, value);
            remove => RemoveHandler(ClickEvent, value);
        }

        public double ValveWidth
        {
            get => (double)GetValue(ValveWidthProperty);
            set => SetValue(ValveWidthProperty, value);
        }

        public double ValveHeight
        {
            get => (double)GetValue(ValveHeightProperty);
            set => SetValue(ValveHeightProperty, value);
        }

        public double RotationAngle
        {
            get => (double)GetValue(RotationAngleProperty);
            set => SetValue(RotationAngleProperty, value);
        }

        public Brush ValveColor
        {
            get => (Brush)GetValue(ValveColorProperty);
            set => SetValue(ValveColorProperty, value);
        }

        /// <summary>
        /// Valve symbol stroke thickness. <= 0 means auto thickness by control size.
        /// </summary>
        public double StrokeThickness
        {
            get => (double)GetValue(StrokeThicknessProperty);
            set => SetValue(StrokeThicknessProperty, value);
        }

        /// <summary>
        /// Background fill of the valve drawing area. Used to mask pipelines behind the valve.
        /// </summary>
        public Brush ValveBackground
        {
            get => (Brush)GetValue(ValveBackgroundProperty);
            set => SetValue(ValveBackgroundProperty, value);
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonUp(e);
            if (e.ChangedButton != MouseButton.Left)
                return;
            RaiseEvent(new RoutedEventArgs(ClickEvent, this));
            e.Handled = true;
        }

        protected override Size MeasureOverride(Size constraint)
        {
            var width = Math.Max(1.0, ValveWidth);
            var height = Math.Max(1.0, ValveHeight);
            return new Size(width, height);
        }

        protected override void OnRender(DrawingContext drawingContext)
        {
            base.OnRender(drawingContext);

            var width = Math.Max(1.0, ActualWidth > 0 ? ActualWidth : ValveWidth);
            var height = Math.Max(1.0, ActualHeight > 0 ? ActualHeight : ValveHeight);
            var center = new Point(width * 0.5, height * 0.5);
            var valveBrush = ValveColor ?? Brushes.Black;
            var strokeThickness = StrokeThickness > 0
                ? StrokeThickness
                : Math.Max(1.0, Math.Min(width, height) * 0.12);
            var pen = new Pen(valveBrush, strokeThickness)
            {
                StartLineCap = PenLineCap.Round,
                EndLineCap = PenLineCap.Round,
                LineJoin = PenLineJoin.Round
            };

            drawingContext.PushTransform(new RotateTransform(RotationAngle, center.X, center.Y));

            // Draw a background layer first so the valve can cover pipelines behind it.
            drawingContext.DrawRectangle(ValveBackground, null, new Rect(0, 0, width, height));

            // Top semicircle with baseline
            var wheelRadius = Math.Min(width, height) * 0.18;
            var wheelCenter = new Point(center.X, height * 0.27);
            var arcStart = new Point(wheelCenter.X - wheelRadius, wheelCenter.Y);
            var arcEnd = new Point(wheelCenter.X + wheelRadius, wheelCenter.Y);
            var topArc = new StreamGeometry();
            using (var g = topArc.Open())
            {
                g.BeginFigure(arcStart, false, false);
                g.ArcTo(arcEnd, new Size(wheelRadius, wheelRadius), 0, false, SweepDirection.Clockwise, true, false);
            }
            topArc.Freeze();
            drawingContext.DrawGeometry(null, pen, topArc);
            drawingContext.DrawLine(pen, arcStart, arcEnd);

            // Valve stem
            var stemTop = new Point(center.X, wheelCenter.Y + strokeThickness * 0.5);
            var stemBottom = new Point(center.X, height * 0.54);
            drawingContext.DrawLine(pen, stemTop, stemBottom);

            // Valve body (two solid docking triangles)
            var bodyTop = height * 0.45;
            var bodyBottom = height * 0.86;
            var bodyMiddle = (bodyTop + bodyBottom) * 0.5;
            var halfBodyWidth = width * 0.48;

            var leftTriangle = new StreamGeometry();
            using (var g = leftTriangle.Open())
            {
                g.BeginFigure(new Point(center.X - halfBodyWidth, bodyTop), true, true);
                g.LineTo(new Point(center.X, bodyMiddle), true, false);
                g.LineTo(new Point(center.X - halfBodyWidth, bodyBottom), true, false);
            }
            leftTriangle.Freeze();
            drawingContext.DrawGeometry(valveBrush, null, leftTriangle);

            var rightTriangle = new StreamGeometry();
            using (var g = rightTriangle.Open())
            {
                g.BeginFigure(new Point(center.X + halfBodyWidth, bodyTop), true, true);
                g.LineTo(new Point(center.X, bodyMiddle), true, false);
                g.LineTo(new Point(center.X + halfBodyWidth, bodyBottom), true, false);
            }
            rightTriangle.Freeze();
            drawingContext.DrawGeometry(valveBrush, null, rightTriangle);

            drawingContext.Pop();
        }
    }
}
