// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetChaos24BSettingRes // TypeDefIndex: 9385
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventProgressAwardDesc> progress_awards; // 0x10
	[ProtoMember(2)]
	public BigEventProgressCycleAwardDesc cycle_award; // 0x18
	[ProtoMember(3)]
	public Chaos24BSettingDesc settings; // 0x20
	[ProtoMember(4)]
	public List<Chaos24BEventDesc> events; // 0x28
	[ProtoMember(5)]
	public List<Chaos24BPeriodDesc> periods; // 0x30
	[ProtoMember(6)]
	public List<BigEventShowAwardDesc> show_rewards; // 0x38

	// Methods

	// RVA: 0x3CB3D80 Offset: 0x3CB3D80 VA: 0x3CB3D80
	public void .ctor() { }
}
