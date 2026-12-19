// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCModuleCollection : IUGCModule // TypeDefIndex: 38452
{

	// Fields
	public const string SYNC_OTHER_PLAYER_WARDROBE_OUTFIT_KEY = "SyncOtherPlayerWardrobeOutfit";
	public const string FASHION_TAB_SWITCH_KEY = "FashionTabSwitch";
	public const string EMOTE_TAB_SWITCH_KEY = "EmoteTabSwitch";
	public const string WEAPON_SKIN_TAB_SWITCH_KEY = "WeaponSkinTabSwitch";
	private readonly UIHUDUGC_AvatarVaultAdditionalOutfitData m_AdditionalWardrobeOutfitData; // 0x10
	private readonly UGCInGameWardrobeStats m_InGameWardrobeStats; // 0x18
	private bool m_SyncOtherPlayerWardrobeOutfit; // 0x20
	public readonly UGCInGameEmoteSlots EmoteSlots; // 0x28
	public readonly UGCInGameTransformer Transformer; // 0x30
	public readonly UGCInGameWeaponSkins WeaponSkins; // 0x38
	[CompilerGenerated]
	private bool <FashionTabSwitch>k__BackingField; // 0x40
	[CompilerGenerated]
	private bool <EmoteTabSwitch>k__BackingField; // 0x41
	[CompilerGenerated]
	private bool <WeaponSkinTabSwitch>k__BackingField; // 0x42
	[CompilerGenerated]
	private UGCFriendQueryCache <FriendQueries>k__BackingField; // 0x48
	internal bool FriendOutfitQueryUsed; // 0x50

	// Properties
	public UIHUDUGC_AvatarVaultAdditionalOutfitData AdditionalWardrobeOutfitData { get; }
	public bool SyncOtherPlayerWardrobeOutfit { get; }
	public bool FashionTabSwitch { get; set; }
	public bool EmoteTabSwitch { get; set; }
	public bool WeaponSkinTabSwitch { get; set; }
	public UGCInGameWardrobeStats InGameWardrobeStats { get; }
	public UGCFriendQueryCache FriendQueries { get; set; }

	// Methods

	// RVA: 0x6FE9E58 Offset: 0x6FE9E58 VA: 0x6FE9E58
	public UIHUDUGC_AvatarVaultAdditionalOutfitData get_AdditionalWardrobeOutfitData() { }

	// RVA: 0x6FEBFC8 Offset: 0x6FEBFC8 VA: 0x6FEBFC8
	public bool get_SyncOtherPlayerWardrobeOutfit() { }

	[CompilerGenerated]
	// RVA: 0x6FEC028 Offset: 0x6FEC028 VA: 0x6FEC028
	public bool get_FashionTabSwitch() { }

	[CompilerGenerated]
	// RVA: 0x6FEC030 Offset: 0x6FEC030 VA: 0x6FEC030
	private void set_FashionTabSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FEC038 Offset: 0x6FEC038 VA: 0x6FEC038
	public bool get_EmoteTabSwitch() { }

	[CompilerGenerated]
	// RVA: 0x6FEC040 Offset: 0x6FEC040 VA: 0x6FEC040
	private void set_EmoteTabSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FEC048 Offset: 0x6FEC048 VA: 0x6FEC048
	public bool get_WeaponSkinTabSwitch() { }

	[CompilerGenerated]
	// RVA: 0x6FEC050 Offset: 0x6FEC050 VA: 0x6FEC050
	private void set_WeaponSkinTabSwitch(bool value) { }

	// RVA: 0x6FEC058 Offset: 0x6FEC058 VA: 0x6FEC058
	public UGCInGameWardrobeStats get_InGameWardrobeStats() { }

	[CompilerGenerated]
	// RVA: 0x6FEC0B8 Offset: 0x6FEC0B8 VA: 0x6FEC0B8
	public UGCFriendQueryCache get_FriendQueries() { }

	[CompilerGenerated]
	// RVA: 0x6FEC0C0 Offset: 0x6FEC0C0 VA: 0x6FEC0C0
	private void set_FriendQueries(UGCFriendQueryCache value) { }

	// RVA: 0x6FEC0C8 Offset: 0x6FEC0C8 VA: 0x6FEC0C8
	public UGCModuleCollection Create(UGCRuntime ugcRuntime) { }

	// RVA: 0x6FEC1A0 Offset: 0x6FEC1A0 VA: 0x6FEC1A0 Slot: 4
	public void Init(object[] args) { }

	// RVA: 0x6FEC204 Offset: 0x6FEC204 VA: 0x6FEC204
	public bool TryHandleMsgNotify(BCNALGBPKGE msg) { }

	// RVA: 0x6FEC418 Offset: 0x6FEC418 VA: 0x6FEC418 Slot: 5
	public void LoadParameters(Dictionary<object, object> parameters) { }

	// RVA: 0x6FEC634 Offset: 0x6FEC634 VA: 0x6FEC634 Slot: 6
	public void Destroy() { }

	[IDTag(1)]
	// RVA: 0x6FEC7F0 Offset: 0x6FEC7F0 VA: 0x6FEC7F0
	public void ModifyAdditionalWardrobeOutfit(List<uint> outfitIDs, int sortType) { }

	[IDTag(0)]
	// RVA: 0x6FEC878 Offset: 0x6FEC878 VA: 0x6FEC878
	public void ModifyAdditionalWardrobeOutfit(UIHUDUGC_WardrobeCollectionType type, List<uint> outfitIDs, int sortType) { }

	// RVA: 0x6FEC548 Offset: 0x6FEC548 VA: 0x6FEC548
	private static bool GetBoolParameter(Dictionary<object, object> parameters, string key, bool defaultValue) { }

	// RVA: 0x6FEC9B8 Offset: 0x6FEC9B8 VA: 0x6FEC9B8
	private static bool TryConvertToBool(object value, out bool result) { }

	// RVA: 0x6FECD64 Offset: 0x6FECD64 VA: 0x6FECD64
	private static bool SetBoolFromInteger(int value, out bool result) { }

	// RVA: 0x6FECDDC Offset: 0x6FECDDC VA: 0x6FECDDC
	public void .ctor() { }
}
