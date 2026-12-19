// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DigitaluniverseBMissionRewardDesc // TypeDefIndex: 10585
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint progress; // 0x14
	[ProtoMember(3)]
	public List<AwardDesc> award_items; // 0x18
	[ProtoMember(4)]
	public ELimitedEvent.DigitaluniverseBGateType gate_type; // 0x20

	// Methods

	// RVA: 0x3FB9DD4 Offset: 0x3FB9DD4 VA: 0x3FB9DD4
	public void .ctor() { }
}
