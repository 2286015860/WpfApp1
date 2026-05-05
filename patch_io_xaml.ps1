$ErrorActionPreference = 'Stop'
$p = Join-Path $PSScriptRoot 'WpfApp1\Pages\IoPage.xaml'
$ai = [IO.File]::ReadAllText((Join-Path $PSScriptRoot '_gen_ai32.xml')).TrimEnd("`r", "`n")
$ao = [IO.File]::ReadAllText((Join-Path $PSScriptRoot '_gen_ao16.xml')).TrimEnd("`r", "`n")
$c = [IO.File]::ReadAllText($p)
$pat = '(?s)                        <!-- 模拟量输入（16位） -->.*?                        </GroupBox>\s*                        <!-- 模拟量输出（8位） -->.*?                        </GroupBox>'
$rep = @"
                        <!-- 模拟量输入：32 路，1-8/9-16/17-24/25-32 对应 PLT1-4；每平台第 6-8 路预留 -->
$ai

                        <!-- 模拟量输出：16 路，每平台 4 路；第 4 路预留 -->
$ao
"@
$n = [regex]::Replace($c, $pat, $rep)
if ($n -eq $c) { throw 'regex replace matched nothing' }
[IO.File]::WriteAllText($p, $n)
Write-Host 'patched' $p
