# Temporary generator for IoPage XAML fragments; safe to delete after use.
out_ai = r"c:\Users\hu152\Desktop\WPF\WpfApp1\_gen_ai32.xml"
out_ao = r"c:\Users\hu152\Desktop\WPF\WpfApp1\_gen_ao16.xml"

def ai_block():
    lines = []
    lines.append('                        <GroupBox Grid.Row="1" Grid.Column="0" Header="模拟量输入（32路）" Style="{StaticResource GroupBoxStyle}">')
    lines.append('                            <UniformGrid Columns="4" Margin="5">')
    for i in range(32):
        row, col = i // 8, i % 8
        lab = f"AI{row}{col}"
        lines.append('                                <Border Background="White" BorderBrush="#FF007ACC" BorderThickness="1" Margin="3" Padding="8">')
        lines.append('                                    <StackPanel>')
        lines.append(f'                                        <TextBlock Text="{lab}" Style="{{StaticResource LabelStyle}}" HorizontalAlignment="Center" FontSize="10" FontWeight="Bold"/>')
        lines.append(f'                                        <TextBlock x:Name="AnalogInput{i}" Text="---" Style="{{StaticResource ValueTextStyle}}" FontSize="11" Foreground="#FF007ACC"/>')
        lines.append('                                    </StackPanel>')
        lines.append('                                </Border>')
    lines.append('                            </UniformGrid>')
    lines.append('                        </GroupBox>')
    return "\n".join(lines)

def ao_block():
    lines = []
    lines.append('                        <GroupBox Grid.Row="1" Grid.Column="1" Header="模拟量输出（16路）" Style="{StaticResource GroupBoxStyle}">')
    lines.append('                            <UniformGrid Columns="4" Margin="5">')
    for i in range(16):
        row, col = i // 4, i % 4
        lab = f"AO{row}{col}"
        lines.append('                                <Border Background="White" BorderBrush="#FF007ACC" BorderThickness="1" Margin="3" Padding="8">')
        lines.append('                                    <StackPanel>')
        lines.append(f'                                        <TextBlock Text="{lab}" Style="{{StaticResource LabelStyle}}" HorizontalAlignment="Center" FontSize="10" FontWeight="Bold"/>')
        lines.append(f'                                        <TextBlock x:Name="AnalogOutput{i}" Text="---" Style="{{StaticResource ValueTextStyle}}" FontSize="11" Foreground="#FF007ACC"/>')
        lines.append('                                    </StackPanel>')
        lines.append('                                </Border>')
    lines.append('                            </UniformGrid>')
    lines.append('                        </GroupBox>')
    return "\n".join(lines)

open(out_ai, "w", encoding="utf-8").write(ai_block())
open(out_ao, "w", encoding="utf-8").write(ao_block())
print("written", out_ai, out_ao)
