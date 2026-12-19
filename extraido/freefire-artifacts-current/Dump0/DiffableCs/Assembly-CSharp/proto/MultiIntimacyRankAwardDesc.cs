// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MultiIntimacyRankAwardDesc // TypeDefIndex: 10746
{

	// Fields
	[ProtoMember(1)]
	public EChummy.MultiRelationType multi_relation_type; // 0x10
	[ProtoMember(2)]
	public EChummy.Role relation_role; // 0x14
	[ProtoMember(3)]
	public uint intimacy_rank; // 0x18
	[ProtoMember(4)]
	public uint intimacy_point; // 0x1C
	[ProtoMember(5)]
	public List<AwardDesc> awards; // 0x20

	// Methods

	// RVA: 0x3FC0650 Offset: 0x3FC0650 VA: 0x3FC0650
	public void .ctor() { }
}
