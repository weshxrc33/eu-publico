// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClanDiamondAwardSettingDesc : IMessage // TypeDefIndex: 10325
{

	// Fields
	[ProtoMember(1)]
	public uint diamond_cost; // 0x10
	[ProtoMember(2)]
	public long duration; // 0x18
	[ProtoMember(3)]
	public long buy_limit; // 0x20
	[ProtoMember(4)]
	public uint item_id; // 0x28
	[ProtoMember(5)]
	public uint get_reward_activity; // 0x2C
	[ProtoMember(6)]
	public long expired_remind; // 0x30
	[ProtoMember(7)]
	public bool clan_diamond_award_switch; // 0x38
	[DefaultValue("")]
	[ProtoMember(8)]
	public string store_cdn_small; // 0x40
	[DefaultValue("")]
	[ProtoMember(9)]
	public string claim_cdn_big; // 0x48
	[ProtoMember(10)]
	[DefaultValue("")]
	public string share_cdn_big; // 0x50

	// Methods

	// RVA: 0x3DC23CC Offset: 0x3DC23CC VA: 0x3DC23CC
	public void .ctor() { }

	// RVA: 0x3DC2450 Offset: 0x3DC2450 VA: 0x3DC2450 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
