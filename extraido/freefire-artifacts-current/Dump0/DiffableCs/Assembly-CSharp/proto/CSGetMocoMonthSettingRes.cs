// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetMocoMonthSettingRes // TypeDefIndex: 8825
{

	// Fields
	[ProtoMember(1)]
	public MocoMonthSettingDesc setting; // 0x10
	[ProtoMember(2)]
	public List<MocoMonthChatDesc> chat_desc; // 0x18
	[ProtoMember(3)]
	public List<MocoMonthLevelDesc> level_desc; // 0x20
	[ProtoMember(4)]
	public List<MocoMonthLevelRandomDesc> level_random_desc; // 0x28
	[ProtoMember(5)]
	public List<MocoMonthEnemyDesc> enemy_desc; // 0x30
	[ProtoMember(6)]
	public MocoMonthPlayerDesc player_desc; // 0x38
	[ProtoMember(7)]
	public MocoMonthGameConfigDesc game_config_desc; // 0x40

	// Methods

	// RVA: 0x3CA2458 Offset: 0x3CA2458 VA: 0x3CA2458
	public void .ctor() { }
}
