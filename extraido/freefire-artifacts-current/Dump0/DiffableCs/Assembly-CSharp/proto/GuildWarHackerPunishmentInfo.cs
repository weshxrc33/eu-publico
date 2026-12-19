// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GuildWarHackerPunishmentInfo : IMessage // TypeDefIndex: 6721
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public ulong[] hacker_account_ids; // 0x10
	[ProtoMember(2)]
	public List<string> hacker_nicknames; // 0x18
	[ProtoMember(3)]
	public uint rule_hacker_cnt; // 0x20
	[ProtoMember(4)]
	public uint guild_war_score_reduce_rate; // 0x24
	[ProtoMember(5)]
	public bool guild_war_banned; // 0x28
	[ProtoMember(6)]
	public long punish_until; // 0x30
	[ProtoMember(7)]
	public bool tournament_banned; // 0x38

	// Methods

	// RVA: 0x3A85D94 Offset: 0x3A85D94 VA: 0x3A85D94
	public void .ctor() { }

	// RVA: 0x3A85E20 Offset: 0x3A85E20 VA: 0x3A85E20 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
