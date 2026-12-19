// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelWeaponSkinPokedex : UIBaseModel // TypeDefIndex: 27474
{

	// Fields
	public Dictionary<uint, string> m_DictWeaponType2Text; // 0x20
	private readonly bool[] m_UsedQualities; // 0x28
	private readonly Dictionary<int, List<WeaponPokedexDesc>> m_DictWeaponSkinPokedexByQuality; // 0x30
	private readonly Dictionary<uint, WeaponPokedexDesc> m_WeaponSkinPokedexDescDict; // 0x38
	private readonly Dictionary<uint, WeaponSkinPermanentGoPosDesc> m_WeaponSkinPermanentGoPosDescDict; // 0x40
	public const uint WEAPON_MODEL_FILTER_ALL = 0;
	private List<WeaponSkinPermanentDesc> m_WeaponSkinPermanentDesc; // 0x48
	private Dictionary<uint, uint> m_OldWeaponSkinPermanent; // 0x50
	private RewardWndCfg m_GachaRewardCfg; // 0x58
	private List<WeaponPokedexDesc> m_WeaponPermanentServerData; // 0x60
	private bool m_HasProcessWeaponPermanentData; // 0x68

	// Methods

	// RVA: 0x4E171C8 Offset: 0x4E171C8 VA: 0x4E171C8 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4E17228 Offset: 0x4E17228 VA: 0x4E17228 Slot: 4
	public override void Init() { }

	// RVA: 0x4E1732C Offset: 0x4E1732C VA: 0x4E1732C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4E17294 Offset: 0x4E17294 VA: 0x4E17294
	private void InitUsedQualities() { }

	// RVA: 0x4E17440 Offset: 0x4E17440 VA: 0x4E17440
	public void RecordGachaRewardInfo(List<CommonRewardItemInfo> rewardItemInfos) { }

	// RVA: 0x4E174E8 Offset: 0x4E174E8 VA: 0x4E174E8
	public void CheckAndShowWeaponPermanentView() { }

	// RVA: 0x4E17594 Offset: 0x4E17594 VA: 0x4E17594
	public void ShowGachaWeaponPermanentView(bool showFull = false) { }

	// RVA: 0x4E17714 Offset: 0x4E17714 VA: 0x4E17714
	public void ProcessWeaponSkinPermanent(CSGetWeaponPermanentRes res) { }

	// RVA: 0x4E17958 Offset: 0x4E17958 VA: 0x4E17958
	public void EnsureWeaponSkinPokedexData() { }

	// RVA: 0x4E179BC Offset: 0x4E179BC VA: 0x4E179BC
	private void ProcessWeaponSkinPokedex(List<WeaponPokedexDesc> pokedexDescList) { }

	// RVA: 0x4E17E04 Offset: 0x4E17E04 VA: 0x4E17E04
	private void InitPokedexByQuality(WeaponPokedexDesc descItem) { }

	// RVA: 0x4E18018 Offset: 0x4E18018 VA: 0x4E18018
	public List<WeaponPokedexDesc> GetWeaponSkinPokedexByRareOwnerState(CSSharedItemDataManager.StoreQuality quality, UIModelWeaponSkinPokedex.OwnerState ownerState) { }

	// RVA: 0x4E18A60 Offset: 0x4E18A60 VA: 0x4E18A60
	public Dictionary<uint, List<WeaponPokedexDesc>> GetWeaponSkinOwnerStateDictByQuality(CSSharedItemDataManager.StoreQuality quality) { }

	// RVA: 0x4E18124 Offset: 0x4E18124 VA: 0x4E18124
	private List<WeaponPokedexDesc> GetWeaponSkinPokedexByRare(CSSharedItemDataManager.StoreQuality quality) { }

	// RVA: 0x4E18374 Offset: 0x4E18374 VA: 0x4E18374
	private Dictionary<uint, List<WeaponPokedexDesc>> PokedexDescListSortByOwnerState(List<WeaponPokedexDesc> list) { }

	// RVA: 0x4E18B18 Offset: 0x4E18B18 VA: 0x4E18B18
	public List<WeaponPokedexDesc> SortPokedexDesc(List<WeaponPokedexDesc> list) { }

	// RVA: 0x4E18E3C Offset: 0x4E18E3C VA: 0x4E18E3C
	private int CompareToQuality(WeaponPokedexDesc x, WeaponPokedexDesc y) { }

	// RVA: 0x4E194A8 Offset: 0x4E194A8 VA: 0x4E194A8
	public Dictionary<uint, Dictionary<uint, List<WeaponPokedexDesc>>> GetPokedexDescByCurrentFilters(CSSharedItemDataManager.StoreQuality curQuality, UIModelWeaponSkinPokedex.OwnerState curOwnerState) { }

	// RVA: 0x4E19270 Offset: 0x4E19270 VA: 0x4E19270
	public int QualitySortID(int rare) { }

	// RVA: 0x4E192FC Offset: 0x4E192FC VA: 0x4E192FC
	public int WeaponTypeSortID(uint type) { }

	// RVA: 0x4E19B50 Offset: 0x4E19B50 VA: 0x4E19B50
	public WeaponSkinPermanentDesc FindWeaponPermanentDescByID(uint id) { }

	// RVA: 0x4E19DD4 Offset: 0x4E19DD4 VA: 0x4E19DD4
	public WeaponSkinPermanentGoPosDesc FindWeaponPermanentGoPosDescByID(uint id) { }

	// RVA: 0x4E19EA0 Offset: 0x4E19EA0 VA: 0x4E19EA0
	public void OnBackPackInfoUpdate(Item it, Item origItem) { }

	// RVA: 0x4E19FF4 Offset: 0x4E19FF4 VA: 0x4E19FF4
	public int GetOldPermanentByID(uint id) { }

	// RVA: 0x4E1768C Offset: 0x4E1768C VA: 0x4E1768C
	public void ClearOldPermanent() { }

	// RVA: 0x4E19384 Offset: 0x4E19384 VA: 0x4E19384
	public uint GetWeaponPermanentValue(uint itemID) { }

	// RVA: 0x4E1A0D4 Offset: 0x4E1A0D4 VA: 0x4E1A0D4
	public void .ctor() { }

	// RVA: 0x4E1A640 Offset: 0x4E1A640 VA: 0x4E1A640
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4E1A648 Offset: 0x4E1A648 VA: 0x4E1A648
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum OwnerState // TypeDefIndex: 27471
{

	// Fields
	public int value__; // 0x0
	public const UIModelWeaponSkinPokedex.OwnerState All = 0;
	public const UIModelWeaponSkinPokedex.OwnerState Permanent = 1;
	public const UIModelWeaponSkinPokedex.OwnerState Limit = 2;
	public const UIModelWeaponSkinPokedex.OwnerState PastDue = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27472
{

	// Fields
	public static readonly UIModelWeaponSkinPokedex.<>c <>9; // 0x0
	public static Predicate<WeaponSkinPermanentDesc> <>9__32_1; // 0x8

	// Methods

	// RVA: 0x4E1A650 Offset: 0x4E1A650 VA: 0x4E1A650
	private static void .cctor() { }

	// RVA: 0x4E1A6B4 Offset: 0x4E1A6B4 VA: 0x4E1A6B4
	public void .ctor() { }

	// RVA: 0x4E1A6BC Offset: 0x4E1A6BC VA: 0x4E1A6BC
	internal bool <FindWeaponPermanentDescByID>b__32_1(WeaponSkinPermanentDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass32_0 // TypeDefIndex: 27473
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x4E19DCC Offset: 0x4E19DCC VA: 0x4E19DCC
	public void .ctor() { }

	// RVA: 0x4E1A6DC Offset: 0x4E1A6DC VA: 0x4E1A6DC
	internal bool <FindWeaponPermanentDescByID>b__0(WeaponSkinPermanentDesc x) { }
}
