// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GuildWarHackerPunishNtf // TypeDefIndex: 1686
{

	// Fields
	[ProtoMember(1)]
	public ulong clan_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public ulong[] hacker_account_ids; // 0x18
	[ProtoMember(3)]
	public List<string> hacker_nicknames; // 0x20
	[ProtoMember(4)]
	public uint rule_hacker_cnt; // 0x28
	[ProtoMember(5)]
	public uint guild_war_score_reduce_rate; // 0x2C
	[ProtoMember(6)]
	public bool guild_war_banned; // 0x30
	[ProtoMember(7)]
	public long punish_until; // 0x38
	[ProtoMember(8)]
	public bool tournament_banned; // 0x40

	// Methods

	// RVA: 0x2201AFC Offset: 0x2201AFC VA: 0x2201AFC
	public void .ctor() { }
}
