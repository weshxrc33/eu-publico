// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetRamadan25BSettingRes // TypeDefIndex: 9571
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventProgressAwardDesc> progress_awards; // 0x10
	[ProtoMember(2)]
	public BigEventProgressCycleAwardDesc cycle_award; // 0x18
	[ProtoMember(3)]
	public Ramadan25BSettingDesc setting; // 0x20
	[ProtoMember(4)]
	public List<Ramadan25BFoodDesc> foods; // 0x28

	// Methods

	// RVA: 0x3DAEF70 Offset: 0x3DAEF70 VA: 0x3DAEF70
	public void .ctor() { }
}
