// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NewPlayerLevelUpLimitTimeDesc // TypeDefIndex: 10300
{

	// Fields
	[ProtoMember(1)]
	public ulong date_ob19_timestamp; // 0x10
	[ProtoMember(2)]
	public ulong date_cut_apart_timestamp; // 0x18
	[ProtoMember(3)]
	public ulong new_player_days; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string date_ob19; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string date_cut_apart; // 0x30
	[ProtoMember(6)]
	public ulong date_ob32_timestamp; // 0x38
	[ProtoMember(7)]
	public uint level_upper_limit; // 0x40
	[ProtoMember(8)]
	public uint newbie_offer_days; // 0x44
	[ProtoMember(9)]
	public ulong fresh_gacha_start_timestamp; // 0x48
	[ProtoMember(10)]
	public ulong date_ob52_timestamp; // 0x50

	// Methods

	// RVA: 0x3DC1504 Offset: 0x3DC1504 VA: 0x3DC1504
	public void .ctor() { }
}
