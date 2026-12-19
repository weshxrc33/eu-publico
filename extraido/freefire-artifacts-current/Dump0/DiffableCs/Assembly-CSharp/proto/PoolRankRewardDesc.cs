// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PoolRankRewardDesc // TypeDefIndex: 10647
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint rank_upper; // 0x14
	[ProtoMember(3)]
	public uint rank_lower; // 0x18
	[ProtoMember(4)]
	public List<AwardDesc> awards; // 0x20

	// Methods

	// RVA: 0x3FBBF40 Offset: 0x3FBBF40 VA: 0x3FBBF40
	public void .ctor() { }
}
