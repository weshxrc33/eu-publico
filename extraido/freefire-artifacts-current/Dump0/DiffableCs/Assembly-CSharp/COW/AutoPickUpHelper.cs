// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AutoPickUpHelper // TypeDefIndex: 13778
{

	// Fields
	private Queue<BJIJPAFGAEG> m_AutoPickupQueue; // 0x10
	private bool m_PickupQueueSorted; // 0x18
	private List<BJIJPAFGAEG> m_PickupInContainer; // 0x20
	private uint m_AutoPickupDelayCall; // 0x28
	private uint[] PickupListNewModes; // 0x30
	private static bool pauseAutoPickup; // 0x0
	private static bool m_AutoPickupSwitch; // 0x1
	private Player m_LocalPlayer; // 0x38
	public BountyPickupStatus m_BountyStatus; // 0x40
	private static List<AutoPickupConfigData> m_AutoPickConfigList; // 0x8
	private static Dictionary<int, Dictionary<uint, AutoPickupConfigData>> m_ItemIDToDataDict; // 0x10
	private static Dictionary<int, int> m_ChildTypeToParentTypeID; // 0x18
	private static Dictionary<uint, int> m_GameModeToTypeDic; // 0x20
	private static bool hasInit; // 0x28
	private static Dictionary<uint, int> m_TemporaryCloseIDToTypeDict; // 0x30
	private static Dictionary<int, bool> m_TemporaryCloseTypeOpenStateDict; // 0x38
	private static Dictionary<int, uint> m_TemporaryCloseTypeDelayCallDict; // 0x40
	private static HashSet<int> m_TemporaryCloseIDToAttachmentEquipment; // 0x48
	private static readonly Dictionary<int, AutoPickupConfigData> m_AutoPickupDataDict; // 0x50
	private static readonly Dictionary<int, int> m_AutoPickupIDToType; // 0x58
	private static readonly Dictionary<int, List<AutoPickupConfigData>> m_TypeToPrioritySortedList; // 0x60
	private List<ResourceID> weaponRids; // 0x48

	// Properties
	private AACOHFNEAJJ m_InventoryManager { get; }
	public Dictionary<int, Dictionary<uint, AutoPickupConfigData>> ItemIDToDataDict { get; }

	// Methods

	// RVA: 0x68FB2F4 Offset: 0x68FB2F4 VA: 0x68FB2F4
	private AACOHFNEAJJ get_m_InventoryManager() { }

	// RVA: 0x68FB460 Offset: 0x68FB460 VA: 0x68FB460
	public void .ctor() { }

	// RVA: 0x68FB8B8 Offset: 0x68FB8B8 VA: 0x68FB8B8
	public void StartAutoPickup() { }

	// RVA: 0x68FC2F0 Offset: 0x68FC2F0 VA: 0x68FC2F0
	private void DoPickupCache() { }

	// RVA: 0x68FC8C8 Offset: 0x68FC8C8 VA: 0x68FC8C8
	public Dictionary<int, Dictionary<uint, AutoPickupConfigData>> get_ItemIDToDataDict() { }

	// RVA: 0x68FC974 Offset: 0x68FC974 VA: 0x68FC974
	public static void SetAutoPickupSwitch(bool isOn) { }

	// RVA: 0x68FCA20 Offset: 0x68FCA20 VA: 0x68FCA20
	public static void SetAutoPickupPaused(bool isPaused) { }

	// RVA: 0x68FCB98 Offset: 0x68FCB98 VA: 0x68FCB98
	public void StopAutoPickup(bool changedBySetting = false) { }

	// RVA: 0x68FD5DC Offset: 0x68FD5DC VA: 0x68FD5DC
	public static void ResetAutoPickUpTemporaryTypeOpenState() { }

	// RVA: 0x68FDB04 Offset: 0x68FDB04 VA: 0x68FDB04
	private void DoAutoPickUp() { }

	// RVA: 0x68FC6A8 Offset: 0x68FC6A8 VA: 0x68FC6A8
	private void SortAutoPickQueue() { }

	// RVA: 0x68FDF74 Offset: 0x68FDF74 VA: 0x68FDF74
	private int SortAutoPickByCapcity(BJIJPAFGAEG pickUp) { }

	// RVA: 0x68FE0C8 Offset: 0x68FE0C8 VA: 0x68FE0C8
	public void SetPickUpList(List<BJIJPAFGAEG> pickupList) { }

	// RVA: 0x68FCD4C Offset: 0x68FCD4C VA: 0x68FCD4C
	public void RefreshAutoPickUpList() { }

	// RVA: 0x68FE1A4 Offset: 0x68FE1A4 VA: 0x68FE1A4
	public bool GetAutoPickupState(BJIJPAFGAEG pickup) { }

	// RVA: 0x68FE708 Offset: 0x68FE708 VA: 0x68FE708
	public static void LoadAutopickupTemporaryCloseData() { }

	// RVA: 0x68FEAE8 Offset: 0x68FEAE8 VA: 0x68FEAE8
	private void TryAddAutopickupTemporaryCloseData(int type) { }

	// RVA: 0x68FEC40 Offset: 0x68FEC40 VA: 0x68FEC40
	public void FreezeAutoPickup(uint itemID) { }

	// RVA: 0x68FF018 Offset: 0x68FF018 VA: 0x68FF018
	public void FreezeAutoPickupAttachmentEquipment(uint itemID) { }

	// RVA: 0x68FE5DC Offset: 0x68FE5DC VA: 0x68FE5DC
	private bool IsAttachmentEquipFreeze(uint itemID) { }

	// RVA: 0x68FBB6C Offset: 0x68FBB6C VA: 0x68FBB6C
	public static bool EnableAutoPickupFunction() { }

	// RVA: 0x68FF214 Offset: 0x68FF214 VA: 0x68FF214
	public static bool CSPhaseForbidAutoPickup() { }

	// RVA: 0x68FE48C Offset: 0x68FE48C VA: 0x68FE48C
	public void SortPickupList(List<BJIJPAFGAEG> pickUps) { }

	// RVA: 0x68FF480 Offset: 0x68FF480 VA: 0x68FF480
	public int AutoPickupSort(BJIJPAFGAEG x, BJIJPAFGAEG y) { }

	// RVA: 0x68FF9C8 Offset: 0x68FF9C8 VA: 0x68FF9C8
	public int AutoPickupSortHippoCrisis(BJIJPAFGAEG x, BJIJPAFGAEG y) { }

	// RVA: 0x68FFB0C Offset: 0x68FFB0C VA: 0x68FFB0C
	public void SortNotAutoPickupList(List<BJIJPAFGAEG> pickUps) { }

	// RVA: 0x68FFC80 Offset: 0x68FFC80 VA: 0x68FFC80
	public int AutoNotAutoPickupSort(BJIJPAFGAEG x, BJIJPAFGAEG y) { }

	// RVA: 0x68FFD94 Offset: 0x68FFD94 VA: 0x68FFD94
	public static List<AutoPickupConfigData> GetAutoPickUpConfigDataList() { }

	// RVA: 0x6900100 Offset: 0x6900100 VA: 0x6900100
	public static List<AutoPickupConfigData> GetSettingTypeAutoPickupItemList(int type, bool filter = false, bool available = true) { }

	// RVA: 0x69005D4 Offset: 0x69005D4 VA: 0x69005D4
	public static List<AutoPickupConfigData> GetAllAutoPickupItemListBySettingType(int type) { }

	// RVA: 0x69009F4 Offset: 0x69009F4 VA: 0x69009F4
	public static AutoPickupConfigData GetPickupSpeedConfig() { }

	// RVA: 0x6900BB8 Offset: 0x6900BB8 VA: 0x6900BB8
	public static List<AutoPickupConfigData> GetPrioritySortedItemListWithSettingType(int type) { }

	// RVA: 0x6900F84 Offset: 0x6900F84 VA: 0x6900F84
	public static AutoPickupConfigData GetAutoPickupItemWithID(int id) { }

	// RVA: 0x69010F0 Offset: 0x69010F0 VA: 0x69010F0
	public static void ResetAllAutoPickupItemPreferenceWithType(int type) { }

	// RVA: 0x69014DC Offset: 0x69014DC VA: 0x69014DC
	public static void CreateAutoPickupItemDictAndOrderList() { }

	// RVA: 0x6901EF0 Offset: 0x6901EF0 VA: 0x6901EF0
	public static void CreateAutoPickupTypeMapping() { }

	// RVA: 0x6902324 Offset: 0x6902324 VA: 0x6902324
	public static void SetAutoPickupItemActive(AutoPickupConfigData configData, bool active) { }

	// RVA: 0x6902694 Offset: 0x6902694 VA: 0x6902694
	private static void InsertParentAutoPickupItemPriority(AutoPickupConfigData sourceConfig, AutoPickupConfigData targetConfig, bool up) { }

	// RVA: 0x6902DE8 Offset: 0x6902DE8 VA: 0x6902DE8
	private static void InsertChildAutoPickupItemPriority(AutoPickupConfigData sourceConfig, AutoPickupConfigData targetConfig, bool up) { }

	// RVA: 0x690297C Offset: 0x690297C VA: 0x690297C
	private static int InsertPriorityUpOrDown(int targetOrder, int sourceOrder, List<AutoPickupConfigData> sortedList, bool up) { }

	// RVA: 0x69031BC Offset: 0x69031BC VA: 0x69031BC
	public static void InsertActiveAutoPickupItemPriority(int sourceId, int targetId, bool up) { }

	// RVA: 0x6903484 Offset: 0x6903484 VA: 0x6903484
	public static int GetAutoPickupSettingTypeWithGameMode(uint gameMode) { }

	// RVA: 0x68FBE74 Offset: 0x68FBE74 VA: 0x68FBE74
	public static AutoPickupConfigData GetAutoPickupSettingByType(int itemType, int itemSubType, uint itemID = 0) { }

	// RVA: 0x6903560 Offset: 0x6903560 VA: 0x6903560
	public static bool InitAutoPickUpKeyMap(bool forceRefresh = false) { }

	// RVA: 0x69037B8 Offset: 0x69037B8 VA: 0x69037B8
	public static void UploadUserSetting(SettingDetail request) { }

	// RVA: 0x6903A80 Offset: 0x6903A80 VA: 0x6903A80
	private static void DownloadUserSettingV0(SettingDetail result) { }

	// RVA: 0x6903D58 Offset: 0x6903D58 VA: 0x6903D58
	private static void DownloadUserSettingV1(SettingDetail result) { }

	// RVA: 0x6904264 Offset: 0x6904264 VA: 0x6904264
	public static void DownloadUserSetting(SettingDetail result) { }

	// RVA: 0x6904358 Offset: 0x6904358 VA: 0x6904358
	public static EAutoPickup GetTransferAutoPickupSystemStatus(int statusFromCloud) { }

	// RVA: 0x69044EC Offset: 0x69044EC VA: 0x69044EC
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x6904840 Offset: 0x6904840 VA: 0x6904840
	private int <SortAutoPickQueue>b__34_0(BJIJPAFGAEG a, BJIJPAFGAEG b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 13776
{

	// Fields
	public static readonly AutoPickUpHelper.<>c <>9; // 0x0
	public static Converter<string, uint> <>9__23_0; // 0x8

	// Methods

	// RVA: 0x6A1E9F0 Offset: 0x6A1E9F0 VA: 0x6A1E9F0
	private static void .cctor() { }

	// RVA: 0x6A1EA54 Offset: 0x6A1EA54 VA: 0x6A1EA54
	public void .ctor() { }

	// RVA: 0x6A1EA5C Offset: 0x6A1EA5C VA: 0x6A1EA5C
	internal uint <.ctor>b__23_0(string s) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass41_0 // TypeDefIndex: 13777
{

	// Fields
	public int type; // 0x10

	// Methods

	// RVA: 0x6A1EA68 Offset: 0x6A1EA68 VA: 0x6A1EA68
	public void .ctor() { }

	// RVA: 0x6A1EA70 Offset: 0x6A1EA70 VA: 0x6A1EA70
	internal void <FreezeAutoPickup>b__0() { }
}
