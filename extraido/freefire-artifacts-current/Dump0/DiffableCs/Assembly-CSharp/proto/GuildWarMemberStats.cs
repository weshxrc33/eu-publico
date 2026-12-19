// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GuildWarMemberStats : IComparable<GuildWarMemberStats> // TypeDefIndex: 6717
{

	// Fields
	[ProtoMember(1)]
	public uint rank; // 0x10
	[ProtoMember(2)]
	public uint player_count; // 0x14
	[ProtoMember(3)]
	public uint kills; // 0x18
	[ProtoMember(4)]
	public uint start_time; // 0x1C
	[ProtoMember(5)]
	public uint personal_point; // 0x20
	[ProtoMember(6, IsPacked = true)]
	public uint[] teams_game_point; // 0x28
	[ProtoMember(7)]
	public bool has_quit_clan; // 0x30

	// Methods

	// RVA: 0x3A85C74 Offset: 0x3A85C74 VA: 0x3A85C74
	public void .ctor() { }

	// RVA: 0x3A85C7C Offset: 0x3A85C7C VA: 0x3A85C7C Slot: 4
	public int CompareTo(GuildWarMemberStats other) { }
}
