// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetVillainBSettingRes // TypeDefIndex: 9278
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventProgressAwardDesc> progress_award; // 0x10
	[ProtoMember(2)]
	public List<VillainBSettingDesc> settings; // 0x18
	[ProtoMember(3)]
	public BigEventProgressCycleAwardDesc cycle_award; // 0x20

	// Methods

	// RVA: 0x3CB0D40 Offset: 0x3CB0D40 VA: 0x3CB0D40
	public void .ctor() { }
}
