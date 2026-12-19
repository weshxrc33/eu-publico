// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PotentiaBStarRewardDesc // TypeDefIndex: 10815
{

	// Fields
	[ProtoMember(1)]
	public uint unlock_id; // 0x10
	[ProtoMember(2)]
	public bool is_share_reward; // 0x14
	[ProtoMember(3)]
	public uint star_reward_type; // 0x18
	[ProtoMember(4)]
	public uint required_num; // 0x1C
	[ProtoMember(5)]
	public AwardDesc star_reward; // 0x20

	// Methods

	// RVA: 0x3FC538C Offset: 0x3FC538C VA: 0x3FC538C
	public void .ctor() { }
}
