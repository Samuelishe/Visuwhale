# Visuwhale.Skeuo.Avalonia

Development controls for Avalonia 12.2.1 and .NET 10: MechanicalButton, RotaryKnob, LensIndicator.
Owner visual review is pending. No project license has been selected. No network assets at runtime.

Add the theme to your App.axaml resources alongside your chosen application theme:

```xml
<Application.Resources>
  <ResourceDictionary>
    <ResourceDictionary.MergedDictionaries>
      <ResourceInclude Source="avares://Visuwhale.Skeuo.Avalonia/Themes/Skeuo.axaml" />
    </ResourceDictionary.MergedDictionaries>
  </ResourceDictionary>
</Application.Resources>
```

Use `xmlns:s="using:Visuwhale.Skeuo.Avalonia"`:

```xml
<s:MechanicalButton Command="{Binding FireCommand}" AutomationProperties.Name="Fire" />
<s:RotaryKnob Minimum="0" Maximum="100" Value="{Binding Level, Mode=TwoWay}"
              SmallChange="1" LargeChange="10" Step="1" AutomationProperties.Name="Level" />
<s:LensIndicator IsOn="{Binding HasSignal}" LensColor="#4be3b1"
                 AutomationProperties.Name="Signal" />
```

Button retains normal Button Content/Click/Command semantics. Knob supports circular left-drag,
arrow keys, Page Up/Down, Home/End and wheel when focused. Clockwise increases Value; 270 degrees
covers the range. Pressing does not jump Value. Step=0 is continuous; positive Step snaps user
changes relative to Minimum. Configure SmallChange >= Step. IsReadOnly blocks user/automation
input but permits bound model updates. Capture cancels on release/loss/disable/read-only/detach.

Lens is passive, not a button. Use a separate switch to change IsOn. Set AutomationProperties.Name
for every instance; knob reports Slider/RangeValue, lens Text with On/Off. External screen-reader
behavior has not been verified. Width/Height, enabled state and Light/Dark are supported.
Materials and templates are embedded in this package; no Gallery dependency is required.
