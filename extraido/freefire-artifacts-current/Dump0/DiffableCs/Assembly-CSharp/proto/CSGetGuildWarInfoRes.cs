// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetGuildWarInfoRes // TypeDefIndex: 8006
{

	// Fields
	[ProtoMember(1)]
	public List<GuildWarMemberInfo> members_info; // 0x10
	[ProtoMember(2)]
	public uint guild_war_total_point; // 0x18
	[ProtoMember(3)]
	public List<GuildWarRoundInfo> rounds_info; // 0x20

	// Methods

	// RVA: 0x3BA3AB0 Offset: 0x3BA3AB0 VA: 0x3BA3AB0
	public void .ctor() { }
}
