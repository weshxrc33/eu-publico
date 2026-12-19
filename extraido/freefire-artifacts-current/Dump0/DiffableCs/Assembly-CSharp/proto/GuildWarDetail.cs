// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GuildWarDetail // TypeDefIndex: 8015
{

	// Fields
	[ProtoMember(1)]
	public uint team_guild_war_point; // 0x10
	[ProtoMember(2)]
	public uint personal_guild_war_point; // 0x14
	[ProtoMember(3)]
	public bool is_new_record; // 0x18
	[ProtoMember(4)]
	public bool affected_guild_war_total_point; // 0x19
	[ProtoMember(5)]
	public List<GuildWarPersonalPoint> personal_guild_war_points; // 0x20

	// Methods

	// RVA: 0x3BA3D5C Offset: 0x3BA3D5C VA: 0x3BA3D5C
	public void .ctor() { }
}
