# -*- coding: utf-8 -*-
"""Generate device monitor Tab inner XAML (StackPanel content only)."""
from pathlib import Path


def valve_di_row(plt: int, r: int, sa: str, la: str, sb: str, lb: str) -> str:
    p = f"PLT{plt}_"
    return f"""
                                        <StackPanel Grid.Row="{r}" Grid.Column="0" Orientation="Horizontal" Margin="3">
                                            <Ellipse x:Name="DevMon_{p}{sa}" Style="{{StaticResource IoIndicatorStyle}}"/>
                                            <TextBlock Text="{la}" Style="{{StaticResource LabelStyle}}"/>
                                        </StackPanel>
                                        <StackPanel Grid.Row="{r}" Grid.Column="1" Orientation="Horizontal" Margin="3">
                                            <Ellipse x:Name="DevMon_{p}{sb}" Style="{{StaticResource IoIndicatorStyle}}"/>
                                            <TextBlock Text="{lb}" Style="{{StaticResource LabelStyle}}"/>
                                        </StackPanel>"""


def valve_do_row(plt: int, r: int, da: str, la: str, db: str, lb: str) -> str:
    p = f"PLT{plt}_"
    return f"""
                                        <StackPanel Grid.Row="{r}" Grid.Column="0" Orientation="Horizontal" Margin="3">
                                            <Ellipse x:Name="DevMon_{p}{da}" Style="{{StaticResource IoIndicatorStyle}}"/>
                                            <TextBlock Text="{la}" Style="{{StaticResource LabelStyle}}"/>
                                        </StackPanel>
                                        <StackPanel Grid.Row="{r}" Grid.Column="1" Orientation="Horizontal" Margin="3">
                                            <Ellipse x:Name="DevMon_{p}{db}" Style="{{StaticResource IoIndicatorStyle}}"/>
                                            <TextBlock Text="{lb}" Style="{{StaticResource LabelStyle}}"/>
                                        </StackPanel>"""


def cyl_di_cell(plt: int, r: int, c: int, name: str, label: str) -> str:
    p = f"PLT{plt}_"
    return f"""
                                        <StackPanel Grid.Row="{r}" Grid.Column="{c}" Orientation="Horizontal" Margin="3">
                                            <Ellipse x:Name="DevMon_{p}{name}" Style="{{StaticResource IoIndicatorStyle}}"/>
                                            <TextBlock Text="{label}" Style="{{StaticResource LabelStyle}}"/>
                                        </StackPanel>"""


def cyl_do_chuck_block(plt: int, chuck: int) -> str:
    p = f"PLT{plt}_"
    ch = f"Chuck{chuck}_"
    return f"""
                                        <StackPanel Margin="0,6,0,0">
                                            <TextBlock Text="气缸 {chuck}（DO）" FontWeight="Bold" Style="{{StaticResource LabelStyle}}" Margin="0,0,0,4"/>
                                            <StackPanel Orientation="Horizontal" Margin="0,0,0,4">
                                                <Ellipse x:Name="DevMon_{p}{ch}Open" Style="{{StaticResource IoIndicatorStyle}}"/>
                                                <TextBlock Text="开线圈" VerticalAlignment="Center" Style="{{StaticResource LabelStyle}}" Margin="6,0,16,0"/>
                                                <Ellipse x:Name="DevMon_{p}{ch}Close" Style="{{StaticResource IoIndicatorStyle}}"/>
                                                <TextBlock Text="关线圈" VerticalAlignment="Center" Style="{{StaticResource LabelStyle}}" Margin="6,0,0,0"/>
                                            </StackPanel>
                                            <StackPanel Orientation="Horizontal">
                                                <TextBlock x:Name="DevMonC_{p}Chuck{chuck}_LblOpen" Text="开" FontSize="13" VerticalAlignment="Center" Margin="0,0,14,0" Foreground="#FF888888"/>
                                                <TextBlock Text="|" VerticalAlignment="Center" Foreground="#FFCCCCCC" Margin="0,0,14,0"/>
                                                <TextBlock x:Name="DevMonC_{p}Chuck{chuck}_LblNeutral" Text="无状态" FontSize="13" VerticalAlignment="Center" Margin="0,0,14,0" Foreground="#FF888888"/>
                                                <TextBlock Text="|" VerticalAlignment="Center" Foreground="#FFCCCCCC" Margin="0,0,14,0"/>
                                                <TextBlock x:Name="DevMonC_{p}Chuck{chuck}_LblClose" Text="关" FontSize="13" VerticalAlignment="Center" Foreground="#FF888888"/>
                                            </StackPanel>
                                        </StackPanel>"""


def analog_ai_grid(plt: int) -> str:
    p = f"PLT{plt}_"
    return f"""
                                        <TextBlock Grid.Row="0" Grid.Column="0" Text="Chuck 悬出：" Style="{{StaticResource LabelStyle}}"/>
                                        <TextBlock Grid.Row="0" Grid.Column="1" x:Name="DevMonA_{p}ChuckOverhang" Text="---" Style="{{StaticResource ValueTextStyle}}" FontSize="12" HorizontalAlignment="Left" Foreground="#FF007ACC"/>
                                        <TextBlock Grid.Row="1" Grid.Column="0" Text="Epeak 液位：" Style="{{StaticResource LabelStyle}}"/>
                                        <TextBlock Grid.Row="1" Grid.Column="1" x:Name="DevMonA_{p}EpeakLevel" Text="---" Style="{{StaticResource ValueTextStyle}}" FontSize="12" HorizontalAlignment="Left" Foreground="#FF007ACC"/>
                                        <TextBlock Grid.Row="2" Grid.Column="0" Text="SAC 入口流量：" Style="{{StaticResource LabelStyle}}"/>
                                        <TextBlock Grid.Row="2" Grid.Column="1" x:Name="DevMonA_{p}SacInletFlow" Text="---" Style="{{StaticResource ValueTextStyle}}" FontSize="12" HorizontalAlignment="Left" Foreground="#FF007ACC"/>
                                        <TextBlock Grid.Row="3" Grid.Column="0" Text="浴液流量：" Style="{{StaticResource LabelStyle}}"/>
                                        <TextBlock Grid.Row="3" Grid.Column="1" x:Name="DevMonA_{p}BathFlow" Text="---" Style="{{StaticResource ValueTextStyle}}" FontSize="12" HorizontalAlignment="Left" Foreground="#FF007ACC"/>
                                        <TextBlock Grid.Row="4" Grid.Column="0" Text="浴槽温度：" Style="{{StaticResource LabelStyle}}"/>
                                        <TextBlock Grid.Row="4" Grid.Column="1" x:Name="DevMonA_{p}BathTemperatureSensor" Text="---" Style="{{StaticResource ValueTextStyle}}" FontSize="12" HorizontalAlignment="Left" Foreground="#FF007ACC"/>"""


def analog_ao_grid(plt: int) -> str:
    p = f"PLT{plt}_"
    return f"""
                                        <TextBlock Grid.Row="0" Grid.Column="0" Text="球阀开度：" Style="{{StaticResource LabelStyle}}"/>
                                        <TextBlock Grid.Row="0" Grid.Column="1" x:Name="DevMonA_{p}BallValveOpening" Text="---" Style="{{StaticResource ValueTextStyle}}" FontSize="12" HorizontalAlignment="Left" Foreground="#FF007ACC"/>
                                        <TextBlock Grid.Row="1" Grid.Column="0" Text="温控输出：" Style="{{StaticResource LabelStyle}}"/>
                                        <TextBlock Grid.Row="1" Grid.Column="1" x:Name="DevMonA_{p}TemperatureControl" Text="---" Style="{{StaticResource ValueTextStyle}}" FontSize="12" HorizontalAlignment="Left" Foreground="#FF007ACC"/>
                                        <TextBlock Grid.Row="2" Grid.Column="0" Text="浴液液位控制：" Style="{{StaticResource LabelStyle}}"/>
                                        <TextBlock Grid.Row="2" Grid.Column="1" x:Name="DevMonA_{p}BathLevelControl" Text="---" Style="{{StaticResource ValueTextStyle}}" FontSize="12" HorizontalAlignment="Left" Foreground="#FF007ACC"/>"""


def servo_block() -> str:
    return """
                                        <Border Grid.Row="0" Grid.Column="0" Grid.ColumnSpan="4" Background="White" BorderBrush="#FF007ACC" BorderThickness="1" Margin="0,4,0,0" Padding="8">
                                            <UniformGrid Columns="3" Margin="2">
                                                <Border Background="#FFF8F8F8" BorderBrush="#FFCCCCCC" BorderThickness="1" Margin="4" Padding="8">
                                                    <StackPanel>
                                                        <TextBlock Text="Tilt" FontWeight="Bold" HorizontalAlignment="Center" Style="{StaticResource LabelStyle}"/>
                                                        <TextBlock Text="--" Style="{StaticResource ValueTextStyle}" FontSize="12" HorizontalAlignment="Center" Margin="0,4"/>
                                                        <StackPanel Orientation="Horizontal" HorizontalAlignment="Center">
                                                            <Ellipse Width="14" Height="14" Fill="Gray" Stroke="DarkGray" StrokeThickness="1" Margin="4,0"/>
                                                            <TextBlock Text="未接 PLC" FontSize="10" Style="{StaticResource LabelStyle}"/>
                                                        </StackPanel>
                                                    </StackPanel>
                                                </Border>
                                                <Border Background="#FFF8F8F8" BorderBrush="#FFCCCCCC" BorderThickness="1" Margin="4" Padding="8">
                                                    <StackPanel>
                                                        <TextBlock Text="Lift" FontWeight="Bold" HorizontalAlignment="Center" Style="{StaticResource LabelStyle}"/>
                                                        <TextBlock Text="--" Style="{StaticResource ValueTextStyle}" FontSize="12" HorizontalAlignment="Center" Margin="0,4"/>
                                                        <StackPanel Orientation="Horizontal" HorizontalAlignment="Center">
                                                            <Ellipse Width="14" Height="14" Fill="Gray" Stroke="DarkGray" StrokeThickness="1" Margin="4,0"/>
                                                            <TextBlock Text="未接 PLC" FontSize="10" Style="{StaticResource LabelStyle}"/>
                                                        </StackPanel>
                                                    </StackPanel>
                                                </Border>
                                                <Border Background="#FFF8F8F8" BorderBrush="#FFCCCCCC" BorderThickness="1" Margin="4" Padding="8">
                                                    <StackPanel>
                                                        <TextBlock Text="Span" FontWeight="Bold" HorizontalAlignment="Center" Style="{StaticResource LabelStyle}"/>
                                                        <TextBlock Text="--" Style="{StaticResource ValueTextStyle}" FontSize="12" HorizontalAlignment="Center" Margin="0,4"/>
                                                        <StackPanel Orientation="Horizontal" HorizontalAlignment="Center">
                                                            <Ellipse Width="14" Height="14" Fill="Gray" Stroke="DarkGray" StrokeThickness="1" Margin="4,0"/>
                                                            <TextBlock Text="未接 PLC" FontSize="10" Style="{StaticResource LabelStyle}"/>
                                                        </StackPanel>
                                                    </StackPanel>
                                                </Border>
                                            </UniformGrid>
                                        </Border>"""


def plt_block(plt: int) -> str:
    v_di = valve_di_row(plt, 0, "Main_ValueSensor", "主阀反馈", "Bath_ValueSensor", "浴液阀反馈")
    v_di += valve_di_row(plt, 1, "Ccr_ValueSensor", "CCR 阀反馈", "DiRinse_ValueSensor", "DI 冲洗阀反馈")
    v_di += valve_di_row(plt, 2, "SacAspirator_ValueSensor", "SAC 吸引阀反馈", "SacInlet_ValueSensor", "SAC 入口阀反馈")
    v_do = valve_do_row(plt, 0, "Main_Value", "主阀输出", "Bath_Value", "浴液阀输出")
    v_do += valve_do_row(plt, 1, "Ccr_Value", "CCR 阀输出", "DiRinse_Value", "DI 冲洗阀输出")
    v_do += valve_do_row(plt, 2, "SacAspirator_Value", "SAC 吸引阀输出", "SacInlet_Value", "SAC 入口阀输出")

    c_di = cyl_di_cell(plt, 0, 0, "Chuck1_OpenSensor", "气缸1 开到位")
    c_di += cyl_di_cell(plt, 0, 1, "Chuck1_CloseSensor", "气缸1 关到位")
    c_di += cyl_di_cell(plt, 1, 0, "Chuck2_OpenSensor", "气缸2 开到位")
    c_di += cyl_di_cell(plt, 1, 1, "Chuck2_CloseSensor", "气缸2 关到位")

    c_do = cyl_do_chuck_block(plt, 1) + cyl_do_chuck_block(plt, 2)

    ai = analog_ai_grid(plt)
    ao = analog_ao_grid(plt)

    main = f"""
                        <GroupBox Header="PLT{plt} 平台" Style="{{StaticResource GroupBoxStyle}}">
                            <StackPanel>
                                <GroupBox Header="阀门 — 数字量输入（DI）" Style="{{StaticResource GroupBoxStyle}}">
                                    <Grid Margin="5">
                                        <Grid.ColumnDefinitions>
                                            <ColumnDefinition Width="*"/><ColumnDefinition Width="*"/>
                                        </Grid.ColumnDefinitions>
                                        <Grid.RowDefinitions>
                                            <RowDefinition Height="Auto"/><RowDefinition Height="Auto"/><RowDefinition Height="Auto"/>
                                        </Grid.RowDefinitions>{v_di}
                                    </Grid>
                                </GroupBox>
                                <GroupBox Header="阀门 — 数字量输出（DO）" Style="{{StaticResource GroupBoxStyle}}">
                                    <Grid Margin="5">
                                        <Grid.ColumnDefinitions>
                                            <ColumnDefinition Width="*"/><ColumnDefinition Width="*"/>
                                        </Grid.ColumnDefinitions>
                                        <Grid.RowDefinitions>
                                            <RowDefinition Height="Auto"/><RowDefinition Height="Auto"/><RowDefinition Height="Auto"/>
                                        </Grid.RowDefinitions>{v_do}
                                    </Grid>
                                </GroupBox>
                                <GroupBox Header="气缸 — 数字量输入（DI）" Style="{{StaticResource GroupBoxStyle}}">
                                    <Grid Margin="5">
                                        <Grid.ColumnDefinitions>
                                            <ColumnDefinition Width="*"/><ColumnDefinition Width="*"/>
                                        </Grid.ColumnDefinitions>
                                        <Grid.RowDefinitions>
                                            <RowDefinition Height="Auto"/><RowDefinition Height="Auto"/>
                                        </Grid.RowDefinitions>{c_di}
                                    </Grid>
                                </GroupBox>
                                <GroupBox Header="气缸 — 数字量输出（DO）" Style="{{StaticResource GroupBoxStyle}}">
                                    <StackPanel Margin="5">{c_do}
                                    </StackPanel>
                                </GroupBox>
                                <GroupBox Header="模拟量输入（AI）" Style="{{StaticResource GroupBoxStyle}}">
                                    <Grid Margin="5">
                                        <Grid.ColumnDefinitions>
                                            <ColumnDefinition Width="Auto"/><ColumnDefinition Width="*"/>
                                        </Grid.ColumnDefinitions>
                                        <Grid.RowDefinitions>
                                            <RowDefinition Height="Auto"/><RowDefinition Height="Auto"/><RowDefinition Height="Auto"/>
                                            <RowDefinition Height="Auto"/><RowDefinition Height="Auto"/>
                                        </Grid.RowDefinitions>{ai}
                                    </Grid>
                                </GroupBox>
                                <GroupBox Header="模拟量输出（AO）" Style="{{StaticResource GroupBoxStyle}}">
                                    <Grid Margin="5">
                                        <Grid.ColumnDefinitions>
                                            <ColumnDefinition Width="Auto"/><ColumnDefinition Width="*"/>
                                        </Grid.ColumnDefinitions>
                                        <Grid.RowDefinitions>
                                            <RowDefinition Height="Auto"/><RowDefinition Height="Auto"/><RowDefinition Height="Auto"/>
                                        </Grid.RowDefinitions>{ao}
                                    </Grid>
                                </GroupBox>
                                <GroupBox Header="伺服轴（PLT{plt}，占位 — 未接 PLC）" Style="{{StaticResource GroupBoxStyle}}">
                                    <Grid Margin="5">
                                        <Grid.ColumnDefinitions>
                                            <ColumnDefinition Width="*"/><ColumnDefinition Width="*"/>
                                            <ColumnDefinition Width="*"/><ColumnDefinition Width="*"/>
                                        </Grid.ColumnDefinitions>
                                        <Grid.RowDefinitions>
                                            <RowDefinition Height="Auto"/>
                                        </Grid.RowDefinitions>"""

    tail = """
                                    </Grid>
                                </GroupBox>
                            </StackPanel>
                        </GroupBox>"""

    return main + servo_block() + tail


def main():
    parts = [
        '            <!-- 设备监控：PLT1–PLT4，与 AdsStruct.SystemState_WPF 对齐；伺服为占位直至 PLC 字段落地。 -->\n',
        '            <TabItem Header="设备监控" Style="{StaticResource CustomTabStyle}">\n',
        '                <ScrollViewer VerticalScrollBarVisibility="Auto">\n',
        '                    <StackPanel Margin="10">',
        "                    </StackPanel>\n"
        "                </ScrollViewer>\n"
        "            </TabItem>",
    ]
    body = "".join(plt_block(plt) for plt in range(1, 5))

    def indent_lines(block: str, prefix: str) -> str:
        lines = []
        for line in block.splitlines():
            lines.append(prefix + line.lstrip() if line.strip() else "")
        return "\n".join(lines)

    body = indent_lines(body, "                        ")
    text = parts[0] + parts[1] + parts[2] + parts[3] + "\n" + body + "\n" + parts[4]
    out = Path(__file__).resolve().parent / "WpfApp1" / "Pages" / "_DeviceMonitorTab.gen.xaml"
    out.write_text(text, encoding="utf-8")
    print("Wrote", out)


if __name__ == "__main__":
    main()
