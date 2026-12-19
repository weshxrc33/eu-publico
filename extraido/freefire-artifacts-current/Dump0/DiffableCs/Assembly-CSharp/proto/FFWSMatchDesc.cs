// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FFWSMatchDesc // TypeDefIndex: 10633
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint match_score_lower_bound; // 0x14
	[ProtoMember(3)]
	public uint match_score_upper_bound; // 0x18
	[ProtoMember(4)]
	public uint sword_difficulty_lower_bound; // 0x1C
	[ProtoMember(5)]
	public uint sword_difficulty_upper_bound; // 0x20
	[ProtoMember(6)]
	public uint policy_difficulty_lower_bound; // 0x24
	[ProtoMember(7)]
	public uint policy_difficulty_upper_bound; // 0x28
	[ProtoMember(8, IsPacked = true)]
	public uint[] weight; // 0x30
	[ProtoMember(9)]
	public long start_time; // 0x38
	[ProtoMember(10)]
	public long end_time; // 0x40

	// Methods

	// RVA: 0x3FBBA18 Offset: 0x3FBBA18 VA: 0x3FBBA18
	public void .ctor() { }
}
