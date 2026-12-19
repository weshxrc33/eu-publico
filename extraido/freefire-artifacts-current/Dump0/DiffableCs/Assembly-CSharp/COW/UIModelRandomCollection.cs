// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelRandomCollection : UIBaseModel // TypeDefIndex: 26876
{

	// Fields
	public const uint PropID_MultiSelectUpdate = 2;
	public const uint propID_ShowFastEquipOK = 4;
	public const string MUTLI_SELECT_MAX_LIMIT_TIPS = "BR_INVENTORY_RANDOM_SKIN_NUM_LIMITED";
	public static readonly int AUTO_MUTLI_SELECT_MAX_LIMIT; // 0x0
	public static readonly int MUTLI_SELECT_MAX_LIMIT; // 0x4
	public static readonly uint MUTLI_SELECT_CACHE_COMPOSITE_VALUE; // 0x8
	private UIModelCollection m_ModelCollection; // 0x20
	private readonly Dictionary<uint, List<uint>> m_MultiSelectTypeIDToSkinsCacheDic; // 0x28
	private readonly Dictionary<uint, uint> m_InGameSkillIDToRandomSkinID; // 0x30
	private List<RandomSlotInfo> m_CurRandomSlotInfo; // 0x38
	private List<uint> m_CollectionSubTypeUseRandomSlot; // 0x40
	private const string RANDOM_COLLECTION_PREFS_PREFIX = "RandomCollection_";

	// Methods

	// RVA: 0x4C0E88C Offset: 0x4C0E88C VA: 0x4C0E88C Slot: 4
	public override void Init() { }

	// RVA: 0x4C0E950 Offset: 0x4C0E950 VA: 0x4C0E950 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4C0EA70 Offset: 0x4C0EA70 VA: 0x4C0EA70 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4C0EAD0 Offset: 0x4C0EAD0 VA: 0x4C0EAD0
	public int GetSlotIndexByWeaponID(int weaponID) { }

	// RVA: 0x4C0ECAC Offset: 0x4C0ECAC VA: 0x4C0ECAC
	public UIWeaponSkinLobbyMainController.ECollectionMultiSelectEquipBtnState GetEquipBtnState(int skinID, int weaponID) { }

	// RVA: 0x4C0EE10 Offset: 0x4C0EE10 VA: 0x4C0EE10
	public bool IsOpenMultiSelectByRandomSlotWeapon(uint weaponID) { }

	// RVA: 0x4C0EF28 Offset: 0x4C0EF28 VA: 0x4C0EF28
	public bool IsMultiSelectEquipedByRandomSlot(int skinID, int slotIndex) { }

	// RVA: 0x4C0F040 Offset: 0x4C0F040 VA: 0x4C0F040
	public int GetMultiSelectNum(int weaponID) { }

	// RVA: 0x4C0F14C Offset: 0x4C0F14C VA: 0x4C0F14C
	public uint MutliIds2SingleID(uint[] ids) { }

	// RVA: 0x4C0F3B0 Offset: 0x4C0F3B0 VA: 0x4C0F3B0
	private ulong GetCurGroupID() { }

	// RVA: 0x4C0F494 Offset: 0x4C0F494 VA: 0x4C0F494
	private RandomSlotInfo CloneRandomSlotInfo(RandomSlotInfo temp) { }

	// RVA: 0x4C0F580 Offset: 0x4C0F580 VA: 0x4C0F580
	private RandomSkinInfo CloneRandomSkinInfo(RandomSkinInfo temp) { }

	// RVA: 0x4C0F230 Offset: 0x4C0F230 VA: 0x4C0F230
	private uint CompareMutliID(uint cur, uint next) { }

	// RVA: 0x4C0F66C Offset: 0x4C0F66C VA: 0x4C0F66C
	private uint GetLowestPrioritySkinToRemove(uint subCollection, uint secondaryID) { }

	// RVA: 0x4C0F95C Offset: 0x4C0F95C VA: 0x4C0F95C
	private bool CheckSubCollectionHasRandomSlotInfo(uint slotIndex, uint subCollectionType) { }

	// RVA: 0x4C0FB40 Offset: 0x4C0FB40 VA: 0x4C0FB40
	private int GetSubCollectionBySlotID(int slotIndex) { }

	// RVA: 0x4C0FCE4 Offset: 0x4C0FCE4 VA: 0x4C0FCE4
	public bool GetWeaponIDBySlotIndex(int slotIndex, out uint weaponID) { }

	// RVA: 0x4C0FF3C Offset: 0x4C0FF3C VA: 0x4C0FF3C
	public uint GetFirstCollectionIDCacheSelect(List<WeaponSkinBaseInfo> weapons) { }

	// RVA: 0x4C10250 Offset: 0x4C10250 VA: 0x4C10250
	public void ChangeMultiOrSelectStateInCustomForSingle(uint uniqueID) { }

	// RVA: 0x4C10428 Offset: 0x4C10428 VA: 0x4C10428
	public void ChangeMultiOrSelectStateInCustomForRandom(uint uniqueID, List<uint> skinIDList) { }

	// RVA: 0x4C1073C Offset: 0x4C1073C VA: 0x4C1073C
	public List<uint> GetCollectionIDByWeaponSkinBaseInfo(List<WeaponSkinBaseInfo> weapons) { }

	// RVA: 0x4C109F4 Offset: 0x4C109F4 VA: 0x4C109F4
	public bool IsRandomSelectOpenInCustomWeapon(uint weaponID) { }

	// RVA: 0x4C10B70 Offset: 0x4C10B70 VA: 0x4C10B70
	public List<uint> GetRandomSkinIDsInCustomWeapon(uint weaponID) { }

	// RVA: 0x4C10CEC Offset: 0x4C10CEC VA: 0x4C10CEC
	public bool IsCustomWeaponMultiSelected(uint weaponID, uint skinID) { }

	// RVA: 0x4C10E24 Offset: 0x4C10E24 VA: 0x4C10E24
	private List<uint> GetCollectionIDByNewVaultData(List<UINewVaultItemViewData> newVaultItemViewDatas) { }

	// RVA: 0x4C111C4 Offset: 0x4C111C4 VA: 0x4C111C4
	public void ChangeMultiOrSelectStateInVaultForSingle(uint collectionType, uint uniqueID) { }

	// RVA: 0x4C112A8 Offset: 0x4C112A8 VA: 0x4C112A8
	public void ChangeMultiOrSelectStateInVaultForRandom(uint collectionType, uint uniqueID, List<UINewVaultItemViewData> dataList, uint equipSkinID) { }

	// RVA: 0x4C1171C Offset: 0x4C1171C VA: 0x4C1171C
	public bool UpdateMultiSelectCache(uint collectionType, uint uniqueID, uint skinID, bool isEquip = false, bool forceReplace = false) { }

	// RVA: 0x4C11FB0 Offset: 0x4C11FB0 VA: 0x4C11FB0
	public bool CheckCanMultiSelectInAutoEquip(uint collectionType, uint uniqueID) { }

	// RVA: 0x4C11BE0 Offset: 0x4C11BE0 VA: 0x4C11BE0
	public bool SetMultiSelectCacheDic(uint subCollection, uint secondaryID, uint skinID) { }

	// RVA: 0x4C10320 Offset: 0x4C10320 VA: 0x4C10320
	private void SetMultiSelectCacheDicBatch(uint subCollection, uint secondaryID, List<uint> skinIDs) { }

	// RVA: 0x4C11AB0 Offset: 0x4C11AB0 VA: 0x4C11AB0
	public void RemoveMultiSelectCacheDic(uint subCollection, uint secondaryID, uint skinID) { }

	// RVA: 0x4C11968 Offset: 0x4C11968 VA: 0x4C11968
	private bool IsMultiSelectCacheReachMaxLimit(uint subCollection, uint secondaryID) { }

	// RVA: 0x4C122BC Offset: 0x4C122BC VA: 0x4C122BC
	public bool IsMultiSelectReachMaxLimitFromSource(uint subCollection, uint uniqueID) { }

	// RVA: 0x4C123E4 Offset: 0x4C123E4 VA: 0x4C123E4
	private int GetWeaponMultiSelectCountFromSource(uint weaponID) { }

	// RVA: 0x4C12708 Offset: 0x4C12708 VA: 0x4C12708
	private int GetSkillEffectMultiSelectCountFromSource(uint skillID) { }

	// RVA: 0x4C12918 Offset: 0x4C12918 VA: 0x4C12918
	private int GetOtherCollectionMultiSelectCountFromSource(uint subCollection, uint uniqueID) { }

	// RVA: 0x4C11E84 Offset: 0x4C11E84 VA: 0x4C11E84
	private bool IsMultiSelectCacheReachMinLimit(uint subCollection, uint secondaryID) { }

	// RVA: 0x4C12D28 Offset: 0x4C12D28 VA: 0x4C12D28
	public bool IsMultiSelectOpenInCache(uint subCollection, uint secondaryID) { }

	// RVA: 0x4C12E58 Offset: 0x4C12E58 VA: 0x4C12E58
	public uint GetSlotIndexByCollectionSubType(uint collectionSubType) { }

	// RVA: 0x4C1302C Offset: 0x4C1302C VA: 0x4C1302C
	public List<uint> GetMultiSelectCacheSkinIDs(uint subCollection, uint secondaryID) { }

	// RVA: 0x4C10118 Offset: 0x4C10118 VA: 0x4C10118
	public bool CheckMultiSelectCacheExist(uint subCollection, uint secondaryID, uint skinID) { }

	// RVA: 0x4C13120 Offset: 0x4C13120 VA: 0x4C13120
	public void ClearMultiSelectCache(uint subCollection, uint secondaryID) { }

	// RVA: 0x4C13234 Offset: 0x4C13234 VA: 0x4C13234
	public bool NeedRequestMultiSelectInRandomSkin(uint collectionSubType, uint uniqueID) { }

	// RVA: 0x4C13500 Offset: 0x4C13500 VA: 0x4C13500
	public bool NeedRequestMultiSelectInRandomSlot(uint collectionSubType, uint uniqueID, uint slotID) { }

	// RVA: 0x4C133A4 Offset: 0x4C133A4 VA: 0x4C133A4
	private bool MultiSelectSkinIDsInRandomSkinCompare(List<uint> listCache, List<uint> listServer) { }

	// RVA: 0x4C13674 Offset: 0x4C13674 VA: 0x4C13674
	public uint[] GetReqMultiSelectCacheSkinIDs(uint subCollection, uint secondaryID) { }

	// RVA: 0x4C137A4 Offset: 0x4C137A4 VA: 0x4C137A4
	public RandomSkinInfo GetReqMultiSelectCacheSkinInfo(uint subCollection, uint uniqueID) { }

	// RVA: 0x4C13920 Offset: 0x4C13920 VA: 0x4C13920
	public List<RandomSkinInfo> GetReqMultiSelectCacheSkinInfos(uint subCollection, uint uniqueID) { }

	// RVA: 0x4C13AA0 Offset: 0x4C13AA0 VA: 0x4C13AA0
	private RandomSkinInfo ProcessRandomSkinInfo(uint subCollection, uint uniqueID, List<uint> skinIDs) { }

	// RVA: 0x4C13BC4 Offset: 0x4C13BC4 VA: 0x4C13BC4
	public List<RandomSkinInfo> GetReqRandomInfosSpecificFromCache(uint subCollection) { }

	// RVA: 0x4C14514 Offset: 0x4C14514 VA: 0x4C14514
	public List<RandomSkinInfo> GetRandomCollectionActions(out List<uint> toEquipActions) { }

	// RVA: 0x4C1490C Offset: 0x4C1490C VA: 0x4C1490C
	public void SetRandomSkillSkinOnJoinMatch() { }

	// RVA: 0x4C14BA4 Offset: 0x4C14BA4 VA: 0x4C14BA4
	public uint GetInGameRandomSkinIDBySkillID(uint skillID) { }

	// RVA: 0x4C14C60 Offset: 0x4C14C60 VA: 0x4C14C60
	public void UnequipMultiSelect(int skinID, int weaponID) { }

	// RVA: 0x4C15494 Offset: 0x4C15494 VA: 0x4C15494
	public void EquipMultiSelect(int skinID, int weaponID) { }

	// RVA: 0x4C15B48 Offset: 0x4C15B48 VA: 0x4C15B48
	public void ChangeMultiOrSelectState(int weaponID, EInventory.SlotChooseType slotChooseType, List<WeaponSkinBaseInfo> weapons) { }

	// RVA: 0x4C16FF0 Offset: 0x4C16FF0 VA: 0x4C16FF0
	public void RequestChooseRandomSlotsExceptWeapon(uint collectionType, uint uniqueID, bool isFastEquip = false, Action callback) { }

	// RVA: 0x4C170B0 Offset: 0x4C170B0 VA: 0x4C170B0
	private List<RandomSlotInfo> GetUpdateRandomSlotInfosExceptWeapon(uint collectionType, uint uniqueID) { }

	// RVA: 0x4C17638 Offset: 0x4C17638 VA: 0x4C17638
	public void RequestChooseRandomSlotsByRandomSlotInfos(List<RandomSlotInfo> randomSlotInfos, bool isFastEquip, List<uint> autoEquipSkinIds) { }

	// RVA: 0x4C17330 Offset: 0x4C17330 VA: 0x4C17330
	private void UpdateRandomSlotInfo(List<RandomSlotInfo> tempRandomSlotInfos, uint collectionSubType, uint uniqueID, uint slotID, bool OnlyAdd = false) { }

	// RVA: 0x4C176CC Offset: 0x4C176CC VA: 0x4C176CC
	public List<RandomSlotInfo> GetReqAllRandomSlotInfos() { }

	// RVA: 0x4C1503C Offset: 0x4C1503C VA: 0x4C1503C
	private void RequestChooseRandomSlots(List<RandomSlotInfo> randomSlotInfos, bool isChangeMultiState = false, bool isShowFastEquip = false, uint weaponSkinLobbyWeaponID = 0, List<uint> autoEquipSkinIds, Action callback) { }

	// RVA: 0x4C17C4C Offset: 0x4C17C4C VA: 0x4C17C4C
	public void RequestBatchRandomCustomWeaponsInAutoEquip(HashSet<uint> weaponIDs, List<uint> selectSkinIDs) { }

	// RVA: 0x4C180B8 Offset: 0x4C180B8 VA: 0x4C180B8
	public void SyncMultiSelectCacheFromRandomSlotInfoExceptWeapon(uint collectionSubType, uint secondaryID) { }

	// RVA: 0x4C18590 Offset: 0x4C18590 VA: 0x4C18590
	public void SyncMultiSelectCacheFromRandomSkinInfo(uint collectionSubType, uint secondaryID) { }

	// RVA: 0x4C186F4 Offset: 0x4C186F4 VA: 0x4C186F4
	public void SyncMultiSelectCacheFromWeaponSkinCustom(uint weaponID) { }

	// RVA: 0x4C18860 Offset: 0x4C18860 VA: 0x4C18860
	public void SyncAllMultiSelectRandomData() { }

	// RVA: 0x4C1832C Offset: 0x4C1832C VA: 0x4C1832C
	private List<uint> GetValidSkinIDs(uint[] randomSkinIDs) { }

	// RVA: 0x4C14828 Offset: 0x4C14828 VA: 0x4C14828
	public uint GetMultiSelectEquipFirstItemID(uint subCollection, uint uniqueID) { }

	// RVA: 0x4C1202C Offset: 0x4C1202C VA: 0x4C1202C
	public bool IsMultiSelectOpen(uint subCollection, uint uniqueID) { }

	// RVA: 0x4C18F38 Offset: 0x4C18F38 VA: 0x4C18F38
	public bool IsOpenMultiSelectByWeaponID(int weaponID) { }

	// RVA: 0x4C18FA0 Offset: 0x4C18FA0 VA: 0x4C18FA0
	public List<uint> GetMultiSelectSkinIDsInSlot(uint subType) { }

	// RVA: 0x4C190BC Offset: 0x4C190BC VA: 0x4C190BC
	public bool IsMultiSelectEquipped(uint subCollection, uint uniqueID, uint skinID) { }

	// RVA: 0x4C19380 Offset: 0x4C19380 VA: 0x4C19380
	public void GetGotoParamsWithWeaponSkin(uint skinID, out uint gopos, out string subParam) { }

	// RVA: 0x4C19748 Offset: 0x4C19748 VA: 0x4C19748
	public bool UpdateCurSlotInfo() { }

	// RVA: 0x4C19CC8 Offset: 0x4C19CC8 VA: 0x4C19CC8
	public List<RandomSlotInfo> GetFixedCurRandomSlot() { }

	// RVA: 0x4C19D20 Offset: 0x4C19D20 VA: 0x4C19D20
	public void RequestUpdateFixedRandomInfo() { }

	// RVA: 0x4C19E94 Offset: 0x4C19E94 VA: 0x4C19E94
	public bool IsSlotChanged() { }

	// RVA: 0x4C1A014 Offset: 0x4C1A014 VA: 0x4C1A014
	public void RequestUpdateFixedSlots() { }

	// RVA: 0x4C1A0E8 Offset: 0x4C1A0E8 VA: 0x4C1A0E8
	private string GetRandomCollectionPrefsKey(uint collectionType, uint uniqueID) { }

	// RVA: 0x4C16730 Offset: 0x4C16730 VA: 0x4C16730
	public void SaveMultiSelectDataToPlayerPrefs(uint collectionType, uint uniqueID) { }

	// RVA: 0x4C16980 Offset: 0x4C16980 VA: 0x4C16980
	public List<uint> LoadMultiSelectDataFromPlayerPrefs(uint collectionType, uint uniqueID) { }

	// RVA: 0x4C16C3C Offset: 0x4C16C3C VA: 0x4C16C3C
	private List<uint> ValidateOwnedSkinIDs(List<uint> skinIDs) { }

	// RVA: 0x4C1A370 Offset: 0x4C1A370 VA: 0x4C1A370
	public void ChangeMultiOrSelectStateInVaultForRandomWithRestore(uint collectionType, uint uniqueID, List<UINewVaultItemViewData> dataList, uint equipSkinID) { }

	// RVA: 0x4C1A498 Offset: 0x4C1A498 VA: 0x4C1A498
	public void ChangeMultiOrSelectStateInCustomForSingleWithSave(uint uniqueID) { }

	// RVA: 0x4C1A514 Offset: 0x4C1A514 VA: 0x4C1A514
	public void ChangeMultiOrSelectStateInCustomForRandomWithRestore(uint uniqueID, List<uint> skinIDList) { }

	// RVA: 0x4C1A614 Offset: 0x4C1A614 VA: 0x4C1A614
	public void .ctor() { }

	// RVA: 0x4C1AA14 Offset: 0x4C1AA14 VA: 0x4C1AA14
	private static void .cctor() { }

	// RVA: 0x4C1AA74 Offset: 0x4C1AA74 VA: 0x4C1AA74
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4C1AA7C Offset: 0x4C1AA7C VA: 0x4C1AA7C
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26873
{

	// Fields
	public static readonly UIModelRandomCollection.<>c <>9; // 0x0
	public static Converter<uint, string> <>9__93_0; // 0x8

	// Methods

	// RVA: 0x4C1AA84 Offset: 0x4C1AA84 VA: 0x4C1AA84
	private static void .cctor() { }

	// RVA: 0x4C1AAE8 Offset: 0x4C1AAE8 VA: 0x4C1AAE8
	public void .ctor() { }

	// RVA: 0x4C1AAF0 Offset: 0x4C1AAF0 VA: 0x4C1AAF0
	internal string <SaveMultiSelectDataToPlayerPrefs>b__93_0(uint id) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 26874
{

	// Fields
	public int weaponID; // 0x10

	// Methods

	// RVA: 0x4C1AB18 Offset: 0x4C1AB18 VA: 0x4C1AB18
	public void .ctor() { }

	// RVA: 0x4C1AB20 Offset: 0x4C1AB20 VA: 0x4C1AB20
	internal bool <GetSlotIndexByWeaponID>b__0(uint a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass73_0 // TypeDefIndex: 26875
{

	// Fields
	public UIModelRandomCollection <>4__this; // 0x10
	public bool isChangeMultiState; // 0x18
	public bool isShowFastEquip; // 0x19
	public List<uint> autoEquipSkinIds; // 0x20
	public uint weaponSkinLobbyWeaponID; // 0x28
	public Action callback; // 0x30

	// Methods

	// RVA: 0x4C1AB34 Offset: 0x4C1AB34 VA: 0x4C1AB34
	public void .ctor() { }

	// RVA: 0x4C1AB3C Offset: 0x4C1AB3C VA: 0x4C1AB3C
	internal void <RequestChooseRandomSlots>b__0(HttpErrorCode errorCode, object res) { }
}
