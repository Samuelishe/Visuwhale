param([string]$Name='gallery-native',[string]$ProcessName='Visuwhale.Gallery',[int]$ProcessId=0)
Set-StrictMode -Version Latest
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
Add-Type @"
using System;
using System.Runtime.InteropServices;
public class WindowCapture {
 [StructLayout(LayoutKind.Sequential)] public struct Rect { public int Left,Top,Right,Bottom; }
 [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h,out Rect r);
 [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr h,IntPtr dc,uint flags);
}
"@
$p=if($ProcessId) { Get-Process -Id $ProcessId } else { Get-Process $ProcessName | Select-Object -First 1 }
$deadline=[DateTime]::UtcNow.AddSeconds(10)
do { $p.Refresh(); if($p.MainWindowHandle -ne [IntPtr]::Zero) { break }; Start-Sleep -Milliseconds 100 } while([DateTime]::UtcNow -lt $deadline)
if($p.MainWindowHandle -eq [IntPtr]::Zero) { throw 'No live window is available for capture' }
$r=New-Object WindowCapture+Rect
if(![WindowCapture]::GetWindowRect($p.MainWindowHandle,[ref]$r) -or $r.Right -le $r.Left -or $r.Bottom -le $r.Top) { throw 'Invalid window bounds' }
$dest=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../artifacts/screenshots'))
$file=[IO.Path]::GetFullPath((Join-Path $dest "$Name.png"))
if(!$file.StartsWith($dest+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)) { throw 'Capture must stay inside artifacts/screenshots' }
New-Item -ItemType Directory -Force (Split-Path $file -Parent) | Out-Null
$bmp=[Drawing.Bitmap]::new(($r.Right-$r.Left),($r.Bottom-$r.Top))
$g=[Drawing.Graphics]::FromImage($bmp)
try {
    $dc=$g.GetHdc()
    try { if(![WindowCapture]::PrintWindow($p.MainWindowHandle,$dc,2)) { throw 'PrintWindow failed' } } finally { $g.ReleaseHdc($dc) }
    $bmp.Save($file)
} finally { $g.Dispose(); $bmp.Dispose() }
Write-Output "Captured $Name ($($r.Right-$r.Left) x $($r.Bottom-$r.Top))"
