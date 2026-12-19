// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AllGuildWarPointParamDesc : IMessage // TypeDefIndex: 10342
{

	// Fields
	[ProtoMember(1)]
	public List<GuildWarPointParamDesc> guild_war_point_param; // 0x10
	[ProtoMember(2)]
	public CSGuildWarPointParamDesc cs_guild_war_point_param; // 0x18
	[ProtoMember(3)]
	public List<GuildWarPointParamDesc> guild_war_tournament_point_param; // 0x20
	[ProtoMember(4)]
	public CSGuildWarPointParamDesc cs_guild_war_tournament_point_param; // 0x28

	// Methods

	// RVA: 0x3DC3C94 Offset: 0x3DC3C94 VA: 0x3DC3C94
	public void .ctor() { }

	// RVA: 0x3DC3D44 Offset: 0x3DC3D44 VA: 0x3DC3D44 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
