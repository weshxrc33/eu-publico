// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetAccountSixthBInfoRes // TypeDefIndex: 8659
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public bool is_distributor; // 0x18
	[ProtoMember(3)]
	public uint distributions; // 0x1C
	[ProtoMember(4)]
	public List<AwardDesc> first_distribution_award; // 0x20

	// Methods

	// RVA: 0x3C9F3C4 Offset: 0x3C9F3C4 VA: 0x3C9F3C4
	public void .ctor() { }
}
