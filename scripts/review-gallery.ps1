param([Parameter(Mandatory)][int]$ProcessId)
Set-StrictMode -Version Latest
$ErrorActionPreference='Stop'
Add-Type @"
using System;
using System.Runtime.InteropServices;
public class GalleryReviewInput {
 [DllImport("user32.dll")] public static extern IntPtr SendMessage(IntPtr h,int msg,IntPtr w,IntPtr l);
 [DllImport("user32.dll")] public static extern bool MoveWindow(IntPtr h,int x,int y,int w,int ht,bool repaint);
 [DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr h,out Rect r);
 [StructLayout(LayoutKind.Sequential)] public struct Rect { public int Left,Top,Right,Bottom; }
}
"@
$p=Get-Process -Id $ProcessId
$null=$p.WaitForInputIdle(10000); $p.Refresh(); $h=$p.MainWindowHandle
if($h -eq [IntPtr]::Zero) { throw 'Gallery window is not ready' }
function Mouse([int]$msg,[int]$x,[int]$y,[int]$button=0) {
 [GalleryReviewInput]::SendMessage($h,$msg,[IntPtr]$button,[IntPtr](($y -shl 16) -bor ($x -band 65535))) | Out-Null
}
function KeyDown([int]$key) { [GalleryReviewInput]::SendMessage($h,256,[IntPtr]$key,[IntPtr]1) | Out-Null }
function KeyUp([int]$key) { [GalleryReviewInput]::SendMessage($h,257,[IntPtr]$key,[IntPtr](-1073741823)) | Out-Null }
function Key([int]$key) { KeyDown $key; KeyUp $key }
function Click([int]$x,[int]$y) { Mouse 512 $x $y; Mouse 513 $x $y 1; Mouse 514 $x $y }
function Shot([string]$name) {
 Start-Sleep -Milliseconds 150
 & (Join-Path $PSScriptRoot 'capture-gallery.ps1') -ProcessId $ProcessId -Name "review-002/$name"
}
[GalleryReviewInput]::MoveWindow($h,40,20,1320,1100,$true) | Out-Null
Start-Sleep -Milliseconds 200
Shot 'light-normal'
Mouse 512 300 295
Shot 'light-hover'
Mouse 513 300 295 1
Shot 'light-held'
Mouse 512 850 850 1
Mouse 514 850 850
Shot 'light-cancelled'
Click 672 138
Key 9
KeyDown 32
Shot 'light-keyboard-held'
KeyUp 32
Shot 'light-keyboard-return'
$r=New-Object GalleryReviewInput+Rect
[GalleryReviewInput]::GetClientRect($h,[ref]$r) | Out-Null
Click ($r.Right-90) 64
Shot 'dark-normal'
Mouse 512 300 295
Mouse 513 300 295 1
Shot 'dark-held'
Mouse 514 300 295
Click 672 138
Key 9
Shot 'dark-button-tab-focus'
Click 300 295
Shot 'dark-button-pointer-focus'
Key 9
Key 9
Shot 'dark-knob-tab-focus'
Click 324 575
Shot 'dark-knob-pointer-focus'
# Circular drag around the active knob; then keyboard endpoints.
Mouse 513 380 575 1
foreach($pt in @(@(324,635),@(264,575),@(324,515))) { Mouse 512 $pt[0] $pt[1] 1 }
Mouse 514 324 515
Key 36
Shot 'dark-knob-min'
Key 35
Shot 'dark-knob-max'
# One size editor modifies only the currently selected first specimen.
Click 495 138
Key 36
Shot 'dark-size-min'
Key 35
Shot 'dark-size-max'
# Open sample picker, choose next specimen and preserve the first specimen's size.
Click 320 128
Key 36
Key 40
Key 13
Shot 'dark-other-sample'
Click 685 138
Key 35
Shot 'dark-view-150'
Key 36
Shot 'dark-view-75'
[GalleryReviewInput]::MoveWindow($h,80,40,800,740,$true) | Out-Null
Shot 'dark-narrow-75'
# Capture both themes in a narrow window as well.
[GalleryReviewInput]::GetClientRect($h,[ref]$r) | Out-Null
Click ($r.Right-90) 64
Shot 'light-narrow-75'
[GalleryReviewInput]::MoveWindow($h,40,20,1320,1100,$true) | Out-Null
Shot 'light-size-comparison'
Click 672 138
Click 320 128
Key 36
Key 40
Key 40
Key 40
Key 13
Click 495 138
Key 36
Shot 'light-knob-size-min'
Key 35
Shot 'light-knob-size-max'
[GalleryReviewInput]::GetClientRect($h,[ref]$r) | Out-Null
Click ($r.Right-90) 64
Shot 'dark-knob-size-max'
Click 495 138
Key 36
Shot 'dark-knob-size-min'
Click 320 128
Key 36
Key 13
Click 495 138
Key 36
Click ($r.Right-90) 64
Shot 'light-button-size-min'
Click 495 138
Key 35
Shot 'light-button-size-max'
