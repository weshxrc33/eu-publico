// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetLimitedEventEPInfoRes // TypeDefIndex: 8713
{

	// Fields
	[ProtoMember(1)]
	public bool is_purchase_ep; // 0x10
	[ProtoMember(2)]
	public uint progress; // 0x14
	[ProtoMember(3)]
	public List<RewardStatus> rewards; // 0x18
	[ProtoMember(4)]
	public uint exchange_progress; // 0x20

	// Methods

	// RVA: 0x3CA0460 Offset: 0x3CA0460 VA: 0x3CA0460
	public void .ctor() { }
}
