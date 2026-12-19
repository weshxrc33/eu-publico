// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetBackpackRes : IMessage // TypeDefIndex: 7798
{

	// Fields
	[ProtoMember(1)]
	public AccountWallet wallet; // 0x10
	[ProtoMember(2)]
	public SelectedItems selected_items; // 0x18
	[ProtoMember(3)]
	public List<Item> items; // 0x20
	[ProtoMember(4)]
	public MaxLobbyDisplayInfo max_lobby_display; // 0x28
	[ProtoMember(5)]
	public List<PermanentValueItem> expired_permanent_value_items; // 0x30
	[ProtoMember(6)]
	public List<WeaponSkinStat> weapon_skin_stat; // 0x38
	[ProtoMember(7)]
	public AccountCoinsOutGame coins_out_game; // 0x40
	[ProtoMember(8, IsPacked = true)]
	public uint[] collection_guides; // 0x48
	[ProtoMember(9)]
	public List<WeaponSkinCustom> weapon_skin_customs; // 0x50
	[ProtoMember(10)]
	public List<ItemTagInfo> tag_items; // 0x58
	[ProtoMember(11, IsPacked = true)]
	public uint[] permanent_weapon_skin_ids; // 0x60
	[ProtoMember(12)]
	public List<LoadoutInfo> all_loadouts; // 0x68

	// Methods

	// RVA: 0x3A9BCC4 Offset: 0x3A9BCC4 VA: 0x3A9BCC4
	public void .ctor() { }

	// RVA: 0x3A9BEE4 Offset: 0x3A9BEE4 VA: 0x3A9BEE4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
