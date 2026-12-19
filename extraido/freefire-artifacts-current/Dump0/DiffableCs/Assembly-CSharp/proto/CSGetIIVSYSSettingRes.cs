// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetIIVSYSSettingRes // TypeDefIndex: 9751
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventProgressAwardDesc> progress_awards; // 0x10
	[ProtoMember(2)]
	public BigEventProgressCycleAwardDesc cycle_award; // 0x18
	[ProtoMember(3)]
	public IIVSettingDesc settings; // 0x20
	[ProtoMember(4)]
	public List<IIVRateControlDesc> rate_settings; // 0x28
	[ProtoMember(5)]
	public List<IIVSpellsDesc> spells_settings; // 0x30

	// Methods

	// RVA: 0x3DB26F4 Offset: 0x3DB26F4 VA: 0x3DB26F4
	public void .ctor() { }
}
