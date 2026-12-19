// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TeamMatchStats // TypeDefIndex: 8473
{

	// Fields
	[ProtoMember(1)]
	public ulong team_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public ulong[] member_account_ids; // 0x18
	[ProtoMember(3)]
	public uint rank; // 0x20
	[ProtoMember(4)]
	public uint kills; // 0x24
	[ProtoMember(5)]
	public uint damage; // 0x28
	[ProtoMember(6)]
	public uint moving_distance; // 0x2C
	[ProtoMember(7)]
	public uint revival_count; // 0x30
	[ProtoMember(8)]
	public uint survival_time; // 0x34
	[ProtoMember(10)]
	public uint headshot_kills; // 0x38
	[ProtoMember(11)]
	public uint birth_island_quit; // 0x3C
	[ProtoMember(12)]
	public uint knockdown_count; // 0x40
	[ProtoMember(13)]
	public uint team_count; // 0x44
	[ProtoMember(14)]
	public uint direct_kills; // 0x48

	// Methods

	// RVA: 0x3C999C8 Offset: 0x3C999C8 VA: 0x3C999C8
	public void .ctor() { }
}
