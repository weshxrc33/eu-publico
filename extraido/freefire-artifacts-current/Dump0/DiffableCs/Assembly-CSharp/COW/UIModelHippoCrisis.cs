// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelHippoCrisis : UIBaseModel // TypeDefIndex: 26138
{

	// Fields
	private CSGetHippoInventoryDescRes m_HippoCrisisDescRes; // 0x20
	private CSGetHippoInventoryAccountInfoRes m_CSGetHippoInventoryAccountInfoRes; // 0x28
	private HippoCrisisInventoryData m_HippoCrisisInventoryData; // 0x30
	private uint m_HippoCrisisMoney; // 0x38
	public Dictionary<uint, uint> VirtualItemCntDict; // 0x40
	public List<HippoCrisisOutGameItemUIData> InventorySelectedItems; // 0x48
	public const uint PropID_GetAccountInfoRes = 1;
	public const uint PropID_HippoInventorySell = 2;
	public const uint PropID_HippoInventoryCapacityUpgrade = 4;
	public const uint PropID_MoneyChange = 8;
	public const uint PropID_HCModifyInfoOK = 16;
	public const uint PropID_TimeOutCntReachThreshold = 32;
	public const uint PropID_TcpDataUpdate = 64;
	public const uint PropID_OnStroeAllToInventory = 128;
	public const uint PropID_HCModifyInfoOK_EquipRecommendPreStart = 256;
	public const uint PropID_HCRepairResOK = 512;
	public const uint PropID_HCModifyInfoOK_PreStartExit = 1024;
	public const uint PropID_HCModifyInfoOK_PreStartConfirm = 2048;
	public const uint PropID_HCModifyInfoOK_PreStartEnterRecommend = 4096;
	public const uint PropID_PreStartBtnChange = 8192;
	public const uint PropID_HCModifyInfoOK_InventoryEnterBlackMarket = 16384;
	public const uint PropID_HCModifyInfoOK_InventoryExit = 32768;
	public const uint PropID_HCModifyInfoOK_InventoryEnterSelling = 65536;
	public const uint PropID_HCModifyInfoOK_PreStatBuy = 131072;
	public const uint PropId_GetHippoInventoryDesc = 262144;
	public const uint moneyId = 1670000;
	public readonly uint[] ReviveItemIds; // 0x50
	public readonly uint[] SafeBoxItemIds; // 0x58
	public const string moneyIcon = "UI_HC_Item_Value";
	public const string reviveIcon = "UI_HC_Material_Icon_ResurrectionAddOne_BP";
	public const string safeBoxIcon = "UI_HC_Material_Icon_StrongBoxAddCard_BP";
	public bool IneventoryIsSelling; // 0x60
	public bool ShowPreStartBtn; // 0x61
	public List<HippoCrisisStoreItemData> StoreItems; // 0x68
	public List<HippoCrisisStoreItemData> PurchaseItems; // 0x70
	public List<HippoCrisisOutGameItemUIData> PurchaseInventoryItems; // 0x78
	public List<CSHippoInventoryModifyEquipReq.ModifyInfo> OperationList; // 0x80
	private Dictionary<uint, HippoCrisisStoreItemData> m_StoreItemDict; // 0x88
	private Dictionary<uint, HippoCrisisStoreItemData> m_StoreItemDictByItemID; // 0x90
	public Dictionary<uint, uint> StorePurchaseCnt; // 0x98
	public Dictionary<uint, uint> DifficultyValueLimitDict; // 0xA0
	public List<ClientActivityDesc> HippoCrisisActivityDescs; // 0xA8
	private bool m_IsInRequest; // 0xB0
	private bool m_HippoCrisisInventoryAccountInfoCacheDirty; // 0xB1
	public bool NeedSyncData; // 0xB2
	public bool StartLogLobbyTime; // 0xB3
	public ulong LeaveHCLobbyStartTime; // 0xB8
	public bool BackToHippoCrisisLobby; // 0xC0
	public bool BackToHippoCrisisStorage; // 0xC1
	public string LoadingCdnURL; // 0xC8
	public int InventoryLastStep; // 0xD0
	public uint ModifyEquipRequestTimeOutCnt; // 0xD4
	private HashSet<int> m_CannotSelectLevels; // 0xD8
	public List<int> ClickedRecommendPreset; // 0xE0
	private HippoCrisisOutGameEquipmentData m_HippoCrisisLobbyEquipmentData_UI; // 0xE8
	private HippoCrisisOutGameEquipmentData m_HippoCrisisLobbyEquipmentData_Backup; // 0xF0
	private HippoCrisisInGameEquipmentData m_HippoCrisisInGameEquipmentData; // 0xF8
	private List<int> CheckCanEquipItemTmpList; // 0x100

	// Properties
	public HippoCrisisInventoryData HippoCrisisInventoryData { get; }
	public uint HippoCrisisMoney { get; set; }
	public HippoCrisisOutGameEquipmentData LocalHippoCrisisLobbyEquipmentData { get; }
	public HippoCrisisInGameEquipmentData HippoCrisisInGameEquipmentData { get; }

	// Methods

	// RVA: 0x48C2758 Offset: 0x48C2758 VA: 0x48C2758
	public HippoCrisisInventoryData get_HippoCrisisInventoryData() { }

	// RVA: 0x48C27B0 Offset: 0x48C27B0 VA: 0x48C27B0
	public uint get_HippoCrisisMoney() { }

	// RVA: 0x48C2808 Offset: 0x48C2808 VA: 0x48C2808
	public void set_HippoCrisisMoney(uint value) { }

	// RVA: 0x48C2868 Offset: 0x48C2868 VA: 0x48C2868 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x48C28C8 Offset: 0x48C28C8 VA: 0x48C28C8 Slot: 4
	public override void Init() { }

	// RVA: 0x48C292C Offset: 0x48C292C VA: 0x48C292C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x48C2B50 Offset: 0x48C2B50 VA: 0x48C2B50
	public uint GetEquipWeaponID() { }

	// RVA: 0x48C2D08 Offset: 0x48C2D08 VA: 0x48C2D08
	public static bool InHippoCrisisMatch() { }

	// RVA: 0x48C2DE4 Offset: 0x48C2DE4 VA: 0x48C2DE4
	public List<ResourceID> GetHCNeedDownloadMapResList() { }

	// RVA: 0x48C2F88 Offset: 0x48C2F88 VA: 0x48C2F88
	public MapModeData GetUIHippoCrisisMapDataByDifficulty(int difficulty) { }

	// RVA: 0x48C309C Offset: 0x48C309C VA: 0x48C309C
	public uint GetMemberValue(GroupMemberInfo member) { }

	// RVA: 0x48C32DC Offset: 0x48C32DC VA: 0x48C32DC
	public void TryBackupLobbyBackpackData() { }

	// RVA: 0x48C333C Offset: 0x48C333C VA: 0x48C333C
	public void RequestHippoCrisisDescs() { }

	// RVA: 0x48C3578 Offset: 0x48C3578 VA: 0x48C3578
	public void SetHippoInventoryAccountInfoCacheDirty(bool dirty) { }

	// RVA: 0x48C35D8 Offset: 0x48C35D8 VA: 0x48C35D8
	public void RequestHippoCrisisGetInfo(uint httpOption = 0, bool force = false) { }

	// RVA: 0x48C3AE4 Offset: 0x48C3AE4 VA: 0x48C3AE4
	private void UpdateBackpackInfoByHttpRes(CSGetHippoInventoryAccountInfoRes info) { }

	// RVA: 0x48C3BA8 Offset: 0x48C3BA8 VA: 0x48C3BA8
	public void UpdateMoney(uint money) { }

	// RVA: 0x48C3C64 Offset: 0x48C3C64 VA: 0x48C3C64
	public void OperationListAdd(CSHippoInventoryModifyEquipReq.ModifyInfo modifyInfo) { }

	// RVA: 0x48C4354 Offset: 0x48C4354 VA: 0x48C4354
	public void AddMoveToOperation(EHippoInventory.EquipType srcEquipType, ulong srcInstId, uint srcItemId, EHippoInventory.EquipType dstEquipType, uint dstSlot, uint amount = 1) { }

	// RVA: 0x48C4504 Offset: 0x48C4504 VA: 0x48C4504
	public void AddAttachmentEquipOperation(EHippoInventory.EquipType srcEquipType, ulong srcInstId, EHippoInventory.EquipType dstEquipType, ulong dstInstId, uint dstSlot, uint srcItemId = 0) { }

	// RVA: 0x48C4668 Offset: 0x48C4668 VA: 0x48C4668
	public void AddAttachmentUnEquipOperation(EHippoInventory.EquipType srcEquipType, ulong srcInstId, uint srcSlot, EHippoInventory.EquipType dstEquipType) { }

	// RVA: 0x48C47A8 Offset: 0x48C47A8 VA: 0x48C47A8
	public void AddAttachmentMoveOperation(EHippoInventory.EquipType srcEquipType, ulong srcInstId, uint srcSlot, EHippoInventory.EquipType dstEquipType, ulong dstInstId, uint dstSlot) { }

	// RVA: 0x48C490C Offset: 0x48C490C VA: 0x48C490C
	public void AddPurchaseOperation(uint storeid, uint purchaseAmount, bool freeBuy = false) { }

	// RVA: 0x48C4A48 Offset: 0x48C4A48 VA: 0x48C4A48
	public void RequestHippoCrisisInventorySell(List<CSHippoInventorySellReq.SellInfo> sellList) { }

	// RVA: 0x48C4C5C Offset: 0x48C4C5C VA: 0x48C4C5C
	public void RequestHippoCrisisInventoryWarehouseUpgrade() { }

	// RVA: 0x48C4E54 Offset: 0x48C4E54 VA: 0x48C4E54
	public void RequestHippoCrisisInventoryRepair(List<HCRepairRequestItemInfo> list) { }

	// RVA: 0x48C599C Offset: 0x48C599C VA: 0x48C599C
	public void RequestPurchaseItem(List<CSHippoInventoryPurchasesReq.PurchasesInfo> purchases_list, int purchaseMethod) { }

	// RVA: 0x48C3E1C Offset: 0x48C3E1C VA: 0x48C3E1C
	public void RequestModifyEquip(uint httpOption = 0, bool isBriefBoxReq = false, bool isFromRepair = false, bool isRecommendReq = false, bool isPreStartExitReq = false, bool isPreStartConfirmReq = false, bool isPreStartEnterRecommendReq = false, bool isInventoryEnterBlackMarket = false, bool isInventoryExit = false, bool isInventoryEnterSelling = false, uint purchaseRecommendPreset = 0, bool isPreStartBuy = false) { }

	// RVA: 0x48C5C34 Offset: 0x48C5C34 VA: 0x48C5C34
	private void UpdateLobbyBackpackData(CSHippoInventoryModifyEquipRes modifyEquipRes) { }

	// RVA: 0x48C5CF4 Offset: 0x48C5CF4 VA: 0x48C5CF4
	private void RestoreLobbyBackpackData() { }

	// RVA: 0x48C5D54 Offset: 0x48C5D54 VA: 0x48C5D54
	public void OnInventoryDragDropItemDragRelease(HippoCrisisDragOperationResult dragOperationResult, HippoCrisisDragSourceInfo info) { }

	// RVA: 0x48C6468 Offset: 0x48C6468 VA: 0x48C6468
	private void CheckDragCanPurchaseInPreStart(HippoCrisisDragOperationResult dragOperationResult, HippoCrisisDragSourceInfo info) { }

	// RVA: 0x48C62E0 Offset: 0x48C62E0 VA: 0x48C62E0
	public void OnInventoryDragDropItemDragSuccess(HippoCrisisDragOperationResult dragOperationResult, HippoCrisisDragSourceInfo dragSourceInfo) { }

	// RVA: 0x48C69CC Offset: 0x48C69CC VA: 0x48C69CC
	public void OnUIHippoCrisisCanDragItemDragRelease(HippoCrisisDragOperationResult dragOperationResult, HippoCrisisDragSourceInfo info) { }

	// RVA: 0x48C6FE8 Offset: 0x48C6FE8 VA: 0x48C6FE8
	public void OnUIHippoCrisisCanDragItemDragSuccess(HippoCrisisDragOperationResult dragOperationResult, HippoCrisisDragSourceInfo dragSourceInfo) { }

	// RVA: 0x48C8034 Offset: 0x48C8034 VA: 0x48C8034
	public HippoCrisisDragOperationResult EquipCB(HippoCrisisDragSourceInfo hippoCrisisDragSourceInfo) { }

	// RVA: 0x48C981C Offset: 0x48C981C VA: 0x48C981C
	public HippoCrisisDragOperationResult DragToEquipmentContainerCB(HippoCrisisDragSourceInfo hippoCrisisDragSourceInfo, EDragReleaseResponseAreaType areaType) { }

	// RVA: 0x48C9F38 Offset: 0x48C9F38 VA: 0x48C9F38
	public HippoCrisisDragOperationResult DragToInventoryCB(HippoCrisisDragSourceInfo hippoCrisisDragSourceInfo, EDragReleaseResponseAreaType areaType, bool onlyCheckResult = false) { }

	// RVA: 0x48CA62C Offset: 0x48CA62C VA: 0x48CA62C
	public HippoCrisisDragOperationResult DragToBackpackCB(HippoCrisisDragSourceInfo dragSourceInfo, EDragReleaseResponseAreaType areaType, bool onlyCheckResult = false) { }

	// RVA: 0x48C9300 Offset: 0x48C9300 VA: 0x48C9300
	public HippoCrisisDragOperationResult DragToEquipmentBaseCB(HippoCrisisDragSourceInfo sourceInfo, EDragReleaseResponseAreaType areaType, IHippoCrisisBackPackItemUIData exchangeData, EHippoCrisisEquipmentSlot slot, EHippoInventory.EquipType equipType, bool onlyCheckResult = false) { }

	// RVA: 0x48CB5A8 Offset: 0x48CB5A8 VA: 0x48CB5A8
	public void BuyItem(uint storeID) { }

	// RVA: 0x48C6828 Offset: 0x48C6828 VA: 0x48C6828
	public bool CanBuySelectItem(uint price, uint weight, EHippoInventory.EquipType dest = 0) { }

	// RVA: 0x48CB998 Offset: 0x48CB998 VA: 0x48CB998
	public List<uint> CheckAndGetNotSatisfiedStartCondition() { }

	// RVA: 0x48CC9AC Offset: 0x48CC9AC VA: 0x48CC9AC
	public bool CheckAndGetTotalValueLimit(ref uint limitNum) { }

	// RVA: 0x48CCE64 Offset: 0x48CCE64 VA: 0x48CCE64
	public bool CheckHasItemInBagByType(uint type) { }

	// RVA: 0x48CCBAC Offset: 0x48CCBAC VA: 0x48CCBAC
	public uint GetCarryAmmoNumByWeaponData(IHippoCrisisBackPackItemUIData weaponData) { }

	// RVA: 0x48CE800 Offset: 0x48CE800 VA: 0x48CE800
	public uint GetItemNumInInventory(uint itemID) { }

	// RVA: 0x48CE06C Offset: 0x48CE06C VA: 0x48CE06C
	public uint GetItemNumInBagAndSafeBox(uint itemID) { }

	// RVA: 0x48CE9C4 Offset: 0x48CE9C4 VA: 0x48CE9C4
	public void OnMainWeaponAmmoLimit() { }

	// RVA: 0x48CF03C Offset: 0x48CF03C VA: 0x48CF03C
	public void TryBuyMainWeaponAmmo(uint weaponAmmoID) { }

	// RVA: 0x48CD234 Offset: 0x48CD234 VA: 0x48CD234
	public uint GetCurSelectDifficulty() { }

	// RVA: 0x48CF1A4 Offset: 0x48CF1A4 VA: 0x48CF1A4
	private void UpdateInventoryInfo(CSGetHippoInventoryAccountInfoRes info) { }

	// RVA: 0x48CF588 Offset: 0x48CF588 VA: 0x48CF588
	public void UpdateInventoryInfoByModifyInfos(CSHippoInventoryModifyEquipRes modifyEquipRes) { }

	// RVA: 0x48C3854 Offset: 0x48C3854 VA: 0x48C3854
	public void SyncInventoryUIData() { }

	// RVA: 0x48CFC8C Offset: 0x48CFC8C VA: 0x48CFC8C
	private void UpdateInventoryTotalCapacity() { }

	// RVA: 0x48CF4D8 Offset: 0x48CF4D8 VA: 0x48CF4D8
	public void UpdateInventoryUsageCapacity(uint weight) { }

	// RVA: 0x48CFEE8 Offset: 0x48CFEE8 VA: 0x48CFEE8
	public string MoneyFormat(uint money) { }

	// RVA: 0x48CFD10 Offset: 0x48CFD10 VA: 0x48CFD10
	public HippoWarehouseLevelDesc GetInventoryInfoByLevel(uint level) { }

	// RVA: 0x48D0304 Offset: 0x48D0304 VA: 0x48D0304
	public List<uint> GetSubTabs(HippoCrisisInventoryTab parentTab) { }

	// RVA: 0x48D103C Offset: 0x48D103C VA: 0x48D103C
	public string GetNameByTab(HippoCrisisInventoryTab tab) { }

	// RVA: 0x48D129C Offset: 0x48D129C VA: 0x48D129C
	public string GetIconNameBySubTab(HippoCrisisInventorySubTab tab) { }

	// RVA: 0x48D16CC Offset: 0x48D16CC VA: 0x48D16CC
	public HippoCrisisInventoryTab GetTabByItemType(MLCCIBBAOAN type) { }

	// RVA: 0x48D1838 Offset: 0x48D1838 VA: 0x48D1838
	public HippoCrisisInventorySubTab GetSubTabByItemType(MLCCIBBAOAN type, uint itemId = 0) { }

	// RVA: 0x48D19F0 Offset: 0x48D19F0 VA: 0x48D19F0
	public HippoCrisisInventorySubTab GetWeaponSubTabByItemId(uint itemId) { }

	// RVA: 0x48D1B84 Offset: 0x48D1B84 VA: 0x48D1B84
	public HippoCrisisInventorySubTab GetAttachmentSubTabByItemId(uint itemId) { }

	// RVA: 0x48D1C64 Offset: 0x48D1C64 VA: 0x48D1C64
	public HippoCrisisInventorySubTab GetConsumableSubTabByItemId(uint itemId) { }

	// RVA: 0x48D1D58 Offset: 0x48D1D58 VA: 0x48D1D58
	public bool IsSubTabAll(HippoCrisisInventorySubTab tab) { }

	// RVA: 0x48D1DD8 Offset: 0x48D1DD8 VA: 0x48D1DD8
	public bool IsSubTabAllOrNone(HippoCrisisInventorySubTab tab) { }

	// RVA: 0x48D1E58 Offset: 0x48D1E58 VA: 0x48D1E58
	public int InventoryItemSort(IHippoCrisisBackPackItemUIData a, IHippoCrisisBackPackItemUIData b) { }

	// RVA: 0x48D2728 Offset: 0x48D2728 VA: 0x48D2728
	public int InventoryItemSortByLevel(IHippoCrisisBackPackItemUIData a, IHippoCrisisBackPackItemUIData b) { }

	// RVA: 0x48D2A3C Offset: 0x48D2A3C VA: 0x48D2A3C
	public int InventoryItemSortByValue(IHippoCrisisBackPackItemUIData a, IHippoCrisisBackPackItemUIData b) { }

	// RVA: 0x48D25B0 Offset: 0x48D25B0 VA: 0x48D25B0
	private uint GetPriortyByItemType(MLCCIBBAOAN type) { }

	// RVA: 0x48D2DA4 Offset: 0x48D2DA4 VA: 0x48D2DA4
	public string GetWeightStringByGram(uint gram) { }

	// RVA: 0x48D2F3C Offset: 0x48D2F3C VA: 0x48D2F3C
	public string GetCapacityStringByGram(uint gram) { }

	// RVA: 0x48D3090 Offset: 0x48D3090 VA: 0x48D3090
	public string GetStackAmmountString(uint count) { }

	// RVA: 0x48D3238 Offset: 0x48D3238 VA: 0x48D3238
	public List<HippoCrisisOutGameItemUIData> GetInventoryCanSelectMaterialData() { }

	// RVA: 0x48D36E0 Offset: 0x48D36E0 VA: 0x48D36E0
	public uint GetInventoryItemCnt(uint itemId) { }

	// RVA: 0x48D38B8 Offset: 0x48D38B8 VA: 0x48D38B8
	public bool CheckAndMergeInventoryItem(HippoCrisisOutGameItemUIData newData, uint selectNum, out HippoCrisisOutGameItemUIData brandNewData) { }

	// RVA: 0x48D3E70 Offset: 0x48D3E70 VA: 0x48D3E70
	public float GetHippoCrisisWeaponProperty(uint itemID, List<IHippoCrisisBackPackItemUIData> attachments, EWeaponScoreID scoreId) { }

	// RVA: 0x48D402C Offset: 0x48D402C VA: 0x48D402C
	public float GetWeaponDamage(uint itemID, List<IHippoCrisisBackPackItemUIData> attachments) { }

	// RVA: 0x48D56A4 Offset: 0x48D56A4 VA: 0x48D56A4
	public float HippoCrisisDamageFormulaNew(int damage, int oneAmmo) { }

	// RVA: 0x48D4320 Offset: 0x48D4320 VA: 0x48D4320
	public float GetWeaponRateOfFire(uint itemID, List<IHippoCrisisBackPackItemUIData> attachments) { }

	// RVA: 0x48D4620 Offset: 0x48D4620 VA: 0x48D4620
	public float GetWeaponRange(uint itemID, List<IHippoCrisisBackPackItemUIData> attachments) { }

	// RVA: 0x48D4924 Offset: 0x48D4924 VA: 0x48D4924
	public float GetWeaponReloadSpeed(uint itemID, List<IHippoCrisisBackPackItemUIData> attachments) { }

	// RVA: 0x48D4C08 Offset: 0x48D4C08 VA: 0x48D4C08
	public float GetWeaponAmmoClipSize(uint itemID, List<IHippoCrisisBackPackItemUIData> attachments) { }

	// RVA: 0x48D4F60 Offset: 0x48D4F60 VA: 0x48D4F60
	public float GetWeaponAccuracy(uint itemID, List<IHippoCrisisBackPackItemUIData> attachments) { }

	// RVA: 0x48D52CC Offset: 0x48D52CC VA: 0x48D52CC
	public float GetWeaponBiteAmmor(uint itemID, List<IHippoCrisisBackPackItemUIData> attachments) { }

	// RVA: 0x48D55CC Offset: 0x48D55CC VA: 0x48D55CC
	public float GetWeaponMovementSpeed(uint itemID, List<IHippoCrisisBackPackItemUIData> attachments) { }

	// RVA: 0x48D57C8 Offset: 0x48D57C8 VA: 0x48D57C8
	private void ProcessDifficultyValueLimit(List<HippoValueLimitDesc> limitList) { }

	// RVA: 0x48D5A24 Offset: 0x48D5A24 VA: 0x48D5A24
	public void ProcessStoreItem(List<HippoStoreDesc> storeDescs) { }

	// RVA: 0x48CB858 Offset: 0x48CB858 VA: 0x48CB858
	public HippoCrisisStoreItemData GetStoreItemDataByStoreId(uint storeId) { }

	// RVA: 0x48CF0C4 Offset: 0x48CF0C4 VA: 0x48CF0C4
	public HippoCrisisStoreItemData GetStoreItemDataByItemId(uint itemId) { }

	// RVA: 0x48D5E2C Offset: 0x48D5E2C VA: 0x48D5E2C
	public bool IsItemReachMaxPurchase(HippoCrisisStoreItemData item) { }

	// RVA: 0x48D5F78 Offset: 0x48D5F78 VA: 0x48D5F78
	public IHippoCrisisBackPackItemUIData CheckOwnedItemByItemId(uint itemId, out uint ownedNum) { }

	// RVA: 0x48D69BC Offset: 0x48D69BC VA: 0x48D69BC
	public void RemoveAllEquipmentsToInventory() { }

	// RVA: 0x48D7864 Offset: 0x48D7864 VA: 0x48D7864
	public void PurchaseAndEquipAllItems(List<HippoCrisisPreSetData> list, bool freeBuy = false) { }

	// RVA: 0x48D7A7C Offset: 0x48D7A7C VA: 0x48D7A7C
	public void AddRecommendPreset(int id) { }

	// RVA: 0x48D7B80 Offset: 0x48D7B80 VA: 0x48D7B80
	public uint GetFreeBuyAllowValue() { }

	// RVA: 0x48D7BF8 Offset: 0x48D7BF8 VA: 0x48D7BF8
	public void GetOwnedBestItems(out IHippoCrisisBackPackItemUIData bestWeapon, out IHippoCrisisBackPackItemUIData bestBackPack, out IHippoCrisisBackPackItemUIData bestArmor, out IHippoCrisisBackPackItemUIData bestHelmet, out List<IHippoCrisisBackPackItemUIData> bestAttachments, out IHippoCrisisBackPackItemUIData bestBullet) { }

	// RVA: 0x48D8D3C Offset: 0x48D8D3C VA: 0x48D8D3C
	public List<IHippoCrisisBackPackItemUIData> FindBestAttachmentsForWeapon(IHippoCrisisBackPackItemUIData weapon, List<IHippoCrisisBackPackItemUIData> items) { }

	// RVA: 0x48D9784 Offset: 0x48D9784 VA: 0x48D9784
	public IHippoCrisisBackPackItemUIData FindBestBulletForWeapon(IHippoCrisisBackPackItemUIData weapon, List<IHippoCrisisBackPackItemUIData> items) { }

	// RVA: 0x48D8A28 Offset: 0x48D8A28 VA: 0x48D8A28
	private uint CalculateAttachmentValue(IHippoCrisisBackPackItemUIData weapon) { }

	// RVA: 0x48D9B34 Offset: 0x48D9B34 VA: 0x48D9B34
	public void ChangeLobbyStartGameBtn(bool showPreStart) { }

	// RVA: 0x48D9BF0 Offset: 0x48D9BF0 VA: 0x48D9BF0
	public void SendPreStartEventlog() { }

	// RVA: 0x48CB940 Offset: 0x48CB940 VA: 0x48CB940
	public HippoCrisisOutGameEquipmentData get_LocalHippoCrisisLobbyEquipmentData() { }

	// RVA: 0x48DAB58 Offset: 0x48DAB58 VA: 0x48DAB58
	public HippoCrisisInGameEquipmentData get_HippoCrisisInGameEquipmentData() { }

	// RVA: 0x48C7798 Offset: 0x48C7798 VA: 0x48C7798
	public IHippoCrisisEquipmentBackpackData GetCurrentHippoCrisisEquipmentData() { }

	// RVA: 0x48DAC10 Offset: 0x48DAC10 VA: 0x48DAC10
	public uint GetCurrentBackpackTotalCapacity() { }

	// RVA: 0x48DAD38 Offset: 0x48DAD38 VA: 0x48DAD38
	public uint GetCurrentSafeBoxTotalCapacity() { }

	// RVA: 0x48DAE60 Offset: 0x48DAE60 VA: 0x48DAE60
	public uint GetCurrentBackpackRemainCapacity() { }

	// RVA: 0x48DAF80 Offset: 0x48DAF80 VA: 0x48DAF80
	public uint GetCurrentSafeBoxRemainCapacity() { }

	// RVA: 0x48CD378 Offset: 0x48CD378 VA: 0x48CD378
	public ulong GetEquipmentTotalValue(IHippoCrisisEquipmentBackpackData data) { }

	// RVA: 0x48DB0A0 Offset: 0x48DB0A0 VA: 0x48DB0A0
	public ulong GetBackpackItemsTotalValue(IHippoCrisisEquipmentBackpackData data) { }

	// RVA: 0x48DB33C Offset: 0x48DB33C VA: 0x48DB33C
	public ulong GetSafeBoxItemsTotalValue(IHippoCrisisEquipmentBackpackData data) { }

	// RVA: 0x48DB5D8 Offset: 0x48DB5D8 VA: 0x48DB5D8
	public uint GetLobbyEquipTotalValue() { }

	// RVA: 0x48DBB78 Offset: 0x48DBB78 VA: 0x48DBB78
	public uint GetCurTotalValue() { }

	// RVA: 0x48DC540 Offset: 0x48DC540 VA: 0x48DC540
	public void SortItemListByType(List<IHippoCrisisBackPackItemUIData> list, HippoCrisisPopMenuSort sortType) { }

	// RVA: 0x48CAC20 Offset: 0x48CAC20 VA: 0x48CAC20
	public bool IsBagInteralDrag(EHippoInventory.EquipType fromEquipType) { }

	// RVA: 0x48CA94C Offset: 0x48CA94C VA: 0x48CA94C
	public EDragOperationResultType CheckCanPutInBagBox(IHippoCrisisBackPackItemUIData data, EDragReleaseResponseAreaType areaType, bool isPurchaseEquipImmediately = false) { }

	// RVA: 0x48CAC88 Offset: 0x48CAC88 VA: 0x48CAC88
	public HippoCrisisDragOperationResult CheckCanEquipItemFromContainer(IHippoCrisisBackPackItemUIData data, Nullable<int> sourceRemainCap, EHippoInventory.EquipType fromEquipType, EHippoInventory.EquipType equipType, EHippoCrisisEquipmentSlot targetSlot, EDragReleaseResponseAreaType areaType) { }

	// RVA: 0x48DD994 Offset: 0x48DD994 VA: 0x48DD994
	public bool IsAreaTypeSameRegion(EDragReleaseResponseAreaType areaType1, EDragReleaseResponseAreaType areaType2) { }

	// RVA: 0x48DDAE8 Offset: 0x48DDAE8 VA: 0x48DDAE8
	public bool IsEquipmentRegionByAreaType(EDragReleaseResponseAreaType areaType) { }

	// RVA: 0x48DD914 Offset: 0x48DD914 VA: 0x48DD914
	private EDragReleaseResponseAreaType GetAreaTypeByEquipSlot(EHippoCrisisEquipmentSlot slot) { }

	// RVA: 0x48DD328 Offset: 0x48DD328 VA: 0x48DD328
	private HippoCrisisDragOperationResult TryEquipItemToTargetSlot(IHippoCrisisBackPackItemUIData currentEquip, Nullable<int> sourceRemainCap, IHippoCrisisBackPackItemUIData dragData, EHippoInventory.EquipType equipType, EHippoCrisisEquipmentSlot targetSlot, EDragReleaseResponseAreaType areaType) { }

	// RVA: 0x48DC6B0 Offset: 0x48DC6B0 VA: 0x48DC6B0
	private HippoCrisisDragOperationResult CheckCanEquipWeaponAttachFromBag(IHippoCrisisBackPackItemUIData weaponData, Nullable<int> sourceRemainCap, EKGCLNDJDMO attachData, EHippoInventory.EquipType fromEquipType, EHippoInventory.EquipType equipType, EHippoCrisisEquipmentSlot slot, EDragReleaseResponseAreaType areaType) { }

	// RVA: 0x48DCC70 Offset: 0x48DCC70 VA: 0x48DCC70
	private HippoCrisisDragOperationResult CheckCanEquipEquipmentAttachFromBag(IHippoCrisisBackPackItemUIData equipment, Nullable<int> sourceRemainCap, KBBOBAHJJHL attachData, EHippoInventory.EquipType fromEquipType, EHippoInventory.EquipType equipType, EHippoCrisisEquipmentSlot slot, EDragReleaseResponseAreaType areaType) { }

	// RVA: 0x48C9078 Offset: 0x48C9078 VA: 0x48C9078
	public bool CheckWeaponAttachCanAdapt(uint weaponId, uint attachId) { }

	// RVA: 0x48C9234 Offset: 0x48C9234 VA: 0x48C9234
	private bool CheckEquipmentItemAttachCanAdapt(IDGAEIEEJJA equipmentData, KBBOBAHJJHL attachData) { }

	// RVA: 0x48C8958 Offset: 0x48C8958 VA: 0x48C8958
	public IHippoCrisisBackPackItemUIData GetCurrentEquipAttachItemBySlot(EHippoCrisisEquipmentSlot slot, IHippoCrisisEquipmentBackpackData data, HIBNAJHCNIM attachmentType = -1) { }

	// RVA: 0x48DDB58 Offset: 0x48DDB58 VA: 0x48DDB58
	public IHippoCrisisBackPackItemUIData GetWeaponAttachItemByType(IHippoCrisisBackPackItemUIData weaponData, HIBNAJHCNIM attachmentType) { }

	// RVA: 0x48DDE5C Offset: 0x48DDE5C VA: 0x48DDE5C
	public IHippoCrisisBackPackItemUIData GetCurrentEquipItemByAreaType(EDragReleaseResponseAreaType areaType) { }

	// RVA: 0x48C7960 Offset: 0x48C7960 VA: 0x48C7960
	public IHippoCrisisBackPackItemUIData GetCurrentEquipItemBySlot(EHippoCrisisEquipmentSlot slot, IHippoCrisisEquipmentBackpackData data) { }

	// RVA: 0x48DE26C Offset: 0x48DE26C VA: 0x48DE26C
	public bool TryDelBackpackEquipmentByUniqueId(ulong uniqueId, HippoCrisisOutGameEquipmentData data) { }

	// RVA: 0x48C9D44 Offset: 0x48C9D44 VA: 0x48C9D44
	public bool IsCanSplitItem(IHippoCrisisBackPackItemUIData data) { }

	// RVA: 0x48DE3FC Offset: 0x48DE3FC VA: 0x48DE3FC
	public uint GetDefaultBagCapacity() { }

	// RVA: 0x48DE46C Offset: 0x48DE46C VA: 0x48DE46C
	public uint GetDefaultSafeBoxCapacity() { }

	// RVA: 0x48DE4E4 Offset: 0x48DE4E4 VA: 0x48DE4E4
	public uint GetCurrentSafeBoxId() { }

	// RVA: 0x48DE55C Offset: 0x48DE55C VA: 0x48DE55C
	public void ChangeSafeBoxId(uint id) { }

	// RVA: 0x48C5580 Offset: 0x48C5580 VA: 0x48C5580
	public uint GetRepairCost(IHippoCrisisBackPackItemUIData item) { }

	// RVA: 0x48DE5C4 Offset: 0x48DE5C4 VA: 0x48DE5C4
	public void OnTcpUpdateNtf(HippoInventoryUpdateNtf ntf, HippoInventoryChangeList changeList) { }

	// RVA: 0x48DE7B4 Offset: 0x48DE7B4 VA: 0x48DE7B4
	private void UpdateBackpackDataTcp(HippoInventoryChangeList list) { }

	// RVA: 0x48C7D60 Offset: 0x48C7D60 VA: 0x48C7D60
	public int GetAttachmentSlot(IHippoCrisisBackPackItemUIData item) { }

	// RVA: 0x48CA4C0 Offset: 0x48CA4C0 VA: 0x48CA4C0
	public bool IsCanOperateBackpackEquipment() { }

	// RVA: 0x48DE884 Offset: 0x48DE884 VA: 0x48DE884
	public void BackpackSafeBoxStoreToInventory() { }

	// RVA: 0x48DFF28 Offset: 0x48DFF28 VA: 0x48DFF28
	public uint GetAllItemNumInBackpackBoxById(uint itemId) { }

	// RVA: 0x48E0478 Offset: 0x48E0478 VA: 0x48E0478
	public string WeightFormat(int weight, bool isShowDecimal = true) { }

	// RVA: 0x48C9990 Offset: 0x48C9990 VA: 0x48C9990
	public bool CheckEquipingBagCanMove() { }

	// RVA: 0x48E0608 Offset: 0x48E0608 VA: 0x48E0608
	public void AfterMatch(MatchStats stats) { }

	// RVA: 0x48E072C Offset: 0x48E072C VA: 0x48E072C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x48E0A34 Offset: 0x48E0A34 VA: 0x48E0A34
	private void <RequestHippoCrisisDescs>b__65_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x48E0B58 Offset: 0x48E0B58 VA: 0x48E0B58
	private void <RequestHippoCrisisGetInfo>b__67_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x48E1228 Offset: 0x48E1228 VA: 0x48E1228
	private void <RequestHippoCrisisInventorySell>b__76_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x48E1A5C Offset: 0x48E1A5C VA: 0x48E1A5C
	private void <RequestHippoCrisisInventoryWarehouseUpgrade>b__77_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x48E2118 Offset: 0x48E2118 VA: 0x48E2118
	private void <RequestHippoCrisisInventoryRepair>b__78_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x48E241C Offset: 0x48E241C VA: 0x48E241C
	private int <CheckCanEquipItemFromContainer>b__181_0(int a, int b) { }

	// RVA: 0x48E24D4 Offset: 0x48E24D4 VA: 0x48E24D4
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x48E24DC Offset: 0x48E24DC VA: 0x48E24DC
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26125
{

	// Fields
	public static readonly UIModelHippoCrisis.<>c <>9; // 0x0
	public static Comparison<uint> <>9__96_0; // 0x8
	public static Comparison<HippoCrisisOutGameItemUIData> <>9__132_0; // 0x10

	// Methods

	// RVA: 0x48F50F8 Offset: 0x48F50F8 VA: 0x48F50F8
	private static void .cctor() { }

	// RVA: 0x48F515C Offset: 0x48F515C VA: 0x48F515C
	public void .ctor() { }

	// RVA: 0x48F5164 Offset: 0x48F5164 VA: 0x48F5164
	internal int <CheckAndGetNotSatisfiedStartCondition>b__96_0(uint a, uint b) { }

	// RVA: 0x48F5240 Offset: 0x48F5240 VA: 0x48F5240
	internal int <CheckAndMergeInventoryItem>b__132_0(HippoCrisisOutGameItemUIData a, HippoCrisisOutGameItemUIData b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass106_0 // TypeDefIndex: 26126
{

	// Fields
	public HippoInventoryChangeInfo modify; // 0x10

	// Methods

	// RVA: 0x48F529C Offset: 0x48F529C VA: 0x48F529C
	public void .ctor() { }

	// RVA: 0x48F52A4 Offset: 0x48F52A4 VA: 0x48F52A4
	internal bool <UpdateInventoryInfoByModifyInfos>b__1(HippoCrisisOutGameItemUIData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass106_1 // TypeDefIndex: 26127
{

	// Fields
	public HippoInventoryEquipItem changeItem; // 0x10

	// Methods

	// RVA: 0x48F52E4 Offset: 0x48F52E4 VA: 0x48F52E4
	public void .ctor() { }

	// RVA: 0x48F52EC Offset: 0x48F52EC VA: 0x48F52EC
	internal bool <UpdateInventoryInfoByModifyInfos>b__0(HippoCrisisOutGameItemUIData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass148_0 // TypeDefIndex: 26128
{

	// Fields
	public uint itemId; // 0x10

	// Methods

	// RVA: 0x48F5338 Offset: 0x48F5338 VA: 0x48F5338
	public void .ctor() { }

	// RVA: 0x48F5340 Offset: 0x48F5340 VA: 0x48F5340
	internal bool <CheckOwnedItemByItemId>b__0(IHippoCrisisBackPackItemUIData a) { }

	// RVA: 0x48F540C Offset: 0x48F540C VA: 0x48F540C
	internal bool <CheckOwnedItemByItemId>b__1(IHippoCrisisBackPackItemUIData a) { }

	// RVA: 0x48F54D8 Offset: 0x48F54D8 VA: 0x48F54D8
	internal bool <CheckOwnedItemByItemId>b__2(HippoCrisisOutGameItemUIData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass205_0 // TypeDefIndex: 26129
{

	// Fields
	public IHippoCrisisBackPackItemUIData item; // 0x10

	// Methods

	// RVA: 0x48F5514 Offset: 0x48F5514 VA: 0x48F5514
	public void .ctor() { }

	// RVA: 0x48F551C Offset: 0x48F551C VA: 0x48F551C
	internal bool <BackpackSafeBoxStoreToInventory>b__0(int x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass205_1 // TypeDefIndex: 26130
{

	// Fields
	public IHippoCrisisBackPackItemUIData item; // 0x10

	// Methods

	// RVA: 0x48F55E8 Offset: 0x48F55E8 VA: 0x48F55E8
	public void .ctor() { }

	// RVA: 0x48F55F0 Offset: 0x48F55F0 VA: 0x48F55F0
	internal bool <BackpackSafeBoxStoreToInventory>b__1(int x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass76_0 // TypeDefIndex: 26131
{

	// Fields
	public HippoInventoryChangeInfo item; // 0x10

	// Methods

	// RVA: 0x48F56BC Offset: 0x48F56BC VA: 0x48F56BC
	public void .ctor() { }

	// RVA: 0x48F56C4 Offset: 0x48F56C4 VA: 0x48F56C4
	internal bool <RequestHippoCrisisInventorySell>b__1(HippoCrisisOutGameItemUIData a) { }

	// RVA: 0x48F5704 Offset: 0x48F5704 VA: 0x48F5704
	internal bool <RequestHippoCrisisInventorySell>b__2(HippoCrisisOutGameItemUIData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass77_0 // TypeDefIndex: 26132
{

	// Fields
	public HippoInventoryChangeInfo item; // 0x10

	// Methods

	// RVA: 0x48F5758 Offset: 0x48F5758 VA: 0x48F5758
	public void .ctor() { }

	// RVA: 0x48F5760 Offset: 0x48F5760 VA: 0x48F5760
	internal bool <RequestHippoCrisisInventoryWarehouseUpgrade>b__1(HippoCrisisOutGameItemUIData a) { }

	// RVA: 0x48F57A0 Offset: 0x48F57A0 VA: 0x48F57A0
	internal bool <RequestHippoCrisisInventoryWarehouseUpgrade>b__2(HippoCrisisOutGameItemUIData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass79_0 // TypeDefIndex: 26133
{

	// Fields
	public UIModelHippoCrisis <>4__this; // 0x10
	public List<CSHippoInventoryPurchasesReq.PurchasesInfo> purchases_list; // 0x18
	public int purchaseMethod; // 0x20

	// Methods

	// RVA: 0x48F57F4 Offset: 0x48F57F4 VA: 0x48F57F4
	public void .ctor() { }

	// RVA: 0x48F57FC Offset: 0x48F57FC VA: 0x48F57FC
	internal void <RequestPurchaseItem>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass79_1 // TypeDefIndex: 26134
{

	// Fields
	public HippoInventoryChangeInfo item; // 0x10

	// Methods

	// RVA: 0x48F6740 Offset: 0x48F6740 VA: 0x48F6740
	public void .ctor() { }

	// RVA: 0x48F6798 Offset: 0x48F6798 VA: 0x48F6798
	internal bool <RequestPurchaseItem>b__1(HippoCrisisOutGameItemUIData a) { }

	// RVA: 0x48F67D8 Offset: 0x48F67D8 VA: 0x48F67D8
	internal bool <RequestPurchaseItem>b__2(HippoCrisisOutGameItemUIData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass79_2 // TypeDefIndex: 26135
{

	// Fields
	public HippoCrisisStoreItemData storeItemData; // 0x10

	// Methods

	// RVA: 0x48F6748 Offset: 0x48F6748 VA: 0x48F6748
	public void .ctor() { }

	// RVA: 0x48F682C Offset: 0x48F682C VA: 0x48F682C
	internal bool <RequestPurchaseItem>b__3(CSHippoInventoryPurchasesReq.PurchasesInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass79_3 // TypeDefIndex: 26136
{

	// Fields
	public CSHippoInventoryPurchasesReq.PurchasesInfo purchase; // 0x10

	// Methods

	// RVA: 0x48F6750 Offset: 0x48F6750 VA: 0x48F6750
	public void .ctor() { }

	// RVA: 0x48F685C Offset: 0x48F685C VA: 0x48F685C
	internal bool <RequestPurchaseItem>b__4(HippoCrisisStoreItemData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass81_0 // TypeDefIndex: 26137
{

	// Fields
	public UIModelHippoCrisis <>4__this; // 0x10
	public bool isBriefBoxReq; // 0x18
	public bool isFromRepair; // 0x19
	public bool isRecommendReq; // 0x1A
	public uint purchaseRecommendPreset; // 0x1C
	public bool isPreStartExitReq; // 0x20
	public bool isPreStartConfirmReq; // 0x21
	public bool isPreStartEnterRecommendReq; // 0x22
	public bool isInventoryEnterBlackMarket; // 0x23
	public bool isInventoryExit; // 0x24
	public bool isInventoryEnterSelling; // 0x25
	public bool isPreStartBuy; // 0x26

	// Methods

	// RVA: 0x48F688C Offset: 0x48F688C VA: 0x48F688C
	public void .ctor() { }

	// RVA: 0x48F6894 Offset: 0x48F6894 VA: 0x48F6894
	internal void <RequestModifyEquip>b__0(HttpErrorCode errorCode, object res) { }
}
