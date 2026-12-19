// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GameMasterStatsInfo // TypeDefIndex: 7572
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string nickname; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string gm_name; // 0x20
	[ProtoMember(4)]
	public uint head_pic; // 0x28
	[ProtoMember(5)]
	public uint banner_id; // 0x2C
	[ProtoMember(6)]
	public ExternalIconInfo external_icon_info; // 0x30
	[ProtoMember(7)]
	public uint avatar_frame; // 0x38
	[ProtoMember(8)]
	public BadgeInfo badge_info; // 0x40
	[ProtoMember(9)]
	public uint role; // 0x48
	[ProtoMember(10)]
	public uint trans_buff_id; // 0x4C
	[ProtoMember(11)]
	public GameMasterHunterStatsInfo hunter_info; // 0x50

	// Methods

	// RVA: 0x3A95714 Offset: 0x3A95714 VA: 0x3A95714
	public void .ctor() { }
}
