// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWinterLand24BSettingRes // TypeDefIndex: 9541
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventProgressAwardDesc> progress_awards; // 0x10
	[ProtoMember(2)]
	public BigEventProgressCycleAwardDesc cycle_award; // 0x18
	[ProtoMember(3)]
	public WinterLand24BSettingDesc settings; // 0x20
	[ProtoMember(4)]
	public List<WinterLand24BWeatherDesc> weathers; // 0x28
	[ProtoMember(5)]
	public List<WinterLand24BWeatherDateDesc> weather_date; // 0x30

	// Methods

	// RVA: 0x3DAE19C Offset: 0x3DAE19C VA: 0x3DAE19C
	public void .ctor() { }
}
