// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudInventoryController : UIBaseController // TypeDefIndex: 21533
{

	// Fields
	public static float bag_open_time_delta; // 0x0
	private UIHudInventoryView m_View; // 0xB0
	private Dictionary<uint, List<UIHudInventoryItemController>> m_ItemControllers; // 0xB8
	private List<UIHudInventoryItemController> m_ListEndControllers; // 0xC0
	private UIHudInventoryEquipSlotItemController m_VestSlot; // 0xC8
	private UIHudInventoryEquipSlotItemController m_HelmetSlot; // 0xD0
	private UIHudInventoryEquipSlotItemController m_BagSlot; // 0xD8
	private UIHudInventoryEquipSlotItemController m_CamouflageSlot; // 0xE0
	private UIHudInventoryEquipSlotItemController m_PassiveDeviceSlot; // 0xE8
	private UIHudInventoryEquipSlotItemController m_DeviceSlot; // 0xF0
	private UIHudInventoryWeaponSlotItemController m_WeaponP1Slot; // 0xF8
	private UIHudInventoryWeaponSlotItemController m_WeaponP2Slot; // 0x100
	private UIHudInventoryWeaponSlotItemController m_WeaponS1Slot; // 0x108
	private UIHudInventoryWeaponSlotItemController m_WeaponM1Slot; // 0x110
	private UIHudPartialTrashController m_PartialTrash; // 0x118
	private UIHudInventoryTeammateItemGivenController m_TeammateItemGivenCtrl; // 0x120
	private UIHudPartialTrasferController m_PartialTransferCtrl; // 0x128
	private UIHudTechDeviceEnergyController m_InfoTechDeviceEnergyCtrl; // 0x130
	private TechDevicePowerUpData m_InfoPowerUpData; // 0x138
	private bool m_InfoPoweredUpState; // 0x140
	private const string TechDevicePowerUpDescKey = "T_55_WH_NB2REGP_BIGITEM_UPGRADE_DESC";
	private static readonly Color TechDevicePowerUpDescColor; // 0x4
	private static readonly Color TechDevicePoweredUpDescColor; // 0x14
	private UIPanel m_ScrollViewPanel; // 0x148
	private Vector2 m_CurrentClipOffset; // 0x150
	private Vector3 m_CurrentPanelLocalPos; // 0x158
	private Vector3 tempGridPos; // 0x164
	private bool m_IsInventoryClosed; // 0x170
	private bool m_IsEquipmentStateChangeEventRegistered; // 0x171
	private bool inventoryTutorialShowed; // 0x172
	private bool showDropTutorialPrepared; // 0x173
	private bool dropCamouflageOpenBagShowed; // 0x174
	private bool showDropCamouflageNoteTutorialPrepared; // 0x175
	private bool m_SortState; // 0x176
	private bool m_ItemDragged; // 0x177
	private bool m_PendingRefreshCollectionTrialSightItems; // 0x178
	private bool m_FirstGridReposition; // 0x179
	public static Color m_SpareItemNameColor; // 0x24
	public static Color m_NormalItemNameColor; // 0x34
	protected static int m_ItemToggleGroupID; // 0x44
	private UIHudWeaponAttributeTipsController m_TipCtrl; // 0x180
	private List<UIItem> m_DeviceItemData; // 0x188
	private float m_ValidRequestTime; // 0x190
	private Dictionary<int, List<string>> SlotsKey; // 0x198
	private List<UIHudInventoryTagController> m_Ctrl; // 0x1A0
	private LGDPEFPFOBK m_weaponReplacer; // 0x1A8
	private bool m_CurCombineState; // 0x1B0
	private const string ItemCombineSpriteName = "FF_UI_bagchange";
	private const string ItemNotCombineSpriteName = "FF_UI_bagchange01";
	private UIHudWeaponPropertyListHelper m_PropertyListHelper; // 0x1B8
	private IEnumerator InitCoroutine; // 0x1C0
	private bool isInited; // 0x1C8
	private bool needRefresh; // 0x1C9
	private bool m_LastSelectIsAttachment; // 0x1CA
	private bool m_LastSelectIsEquipAttachment; // 0x1CB
	private bool m_IsOverTrashPartial; // 0x1CC
	private bool m_IsFirstMoveUpDown; // 0x1CD
	private List<UISprite> m_LineUIList; // 0x1D0
	private List<UISprite> m_LineUIAllList; // 0x1D8
	public float DragScale; // 0x1E0
	public float LockedDragScale; // 0x1E4
	public float DragFullHeight; // 0x1E8
	public float CachedDragY; // 0x1EC
	public float OneForHeight; // 0x1F0
	public bool IsInLockedArea; // 0x1F4
	public UIInventoryItemControllerBase m_CurDragItem; // 0x1F8
	public float CurDragItemCount; // 0x200
	private bool m_IsShowAmmoGuideEffectOnce; // 0x204
	private UIHudInventoryItemController m_ShowGuideItem; // 0x208
	private uint m_ShowGuideItemID; // 0x210
	private bool ShowEighthInfiniteEffect; // 0x214
	private UIHudInvUpgradeToggleBtnsController m_InvUpgradeToggleBtnsController; // 0x218
	private UIHudInvUpgradeInfoPanelController m_InvUpgradeInfoPanelController; // 0x220
	private bool m_IsUpgradeTabSelectedWhenInit; // 0x228
	private bool m_IsPreSelectedTabWeapon; // 0x229

	// Properties
	protected override bool DelayRefreshVisibilityOneFrame { get; }

	// Methods

	// RVA: 0x35F3A20 Offset: 0x35F3A20 VA: 0x35F3A20
	public static ResourceID GetResourceID() { }

	// RVA: 0x35F3ACC Offset: 0x35F3ACC VA: 0x35F3ACC Slot: 13
	public override bool IsSuspendingEnabled() { }

	// RVA: 0x35F3C34 Offset: 0x35F3C34 VA: 0x35F3C34
	public static bool KillCamDontDestroy() { }

	// RVA: 0x35F3C80 Offset: 0x35F3C80 VA: 0x35F3C80 Slot: 11
	public override bool KillCamRecyleDontDestroy() { }

	// RVA: 0x35F3CE0 Offset: 0x35F3CE0 VA: 0x35F3CE0 Slot: 44
	protected override bool get_DelayRefreshVisibilityOneFrame() { }

	// RVA: 0x35F3E04 Offset: 0x35F3E04 VA: 0x35F3E04 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x35F3F80 Offset: 0x35F3F80 VA: 0x35F3F80 Slot: 27
	public override void OnUIReInit() { }

	[IteratorStateMachine]
	// RVA: 0x35F4144 Offset: 0x35F4144 VA: 0x35F4144
	protected IEnumerator InitFCoroutine() { }

	// RVA: 0x35F41F8 Offset: 0x35F41F8 VA: 0x35F41F8
	protected void Init() { }

	// RVA: 0x35F43C4 Offset: 0x35F43C4 VA: 0x35F43C4
	protected void PreRegisterEvents() { }

	// RVA: 0x35F4548 Offset: 0x35F4548 VA: 0x35F4548
	protected void Init_Part1() { }

	// RVA: 0x35F4E0C Offset: 0x35F4E0C VA: 0x35F4E0C
	protected void Init_Part2() { }

	// RVA: 0x35F4F20 Offset: 0x35F4F20 VA: 0x35F4F20
	protected void Init_Part3() { }

	// RVA: 0x35F5034 Offset: 0x35F5034 VA: 0x35F5034
	protected void Init_Part4() { }

	// RVA: 0x35F567C Offset: 0x35F567C VA: 0x35F567C
	protected void Init_Part5() { }

	// RVA: 0x35F86D8 Offset: 0x35F86D8 VA: 0x35F86D8
	private void RegisterEquipmentStateChangeEvent() { }

	// RVA: 0x35F882C Offset: 0x35F882C VA: 0x35F882C
	private void UnRegisterEquipmentStateChangeEvent() { }

	// RVA: 0x35F5894 Offset: 0x35F5894 VA: 0x35F5894
	protected void Init_Part6() { }

	// RVA: 0x35F594C Offset: 0x35F594C VA: 0x35F594C
	protected void Init_Part7() { }

	// RVA: 0x35F83E8 Offset: 0x35F83E8 VA: 0x35F83E8
	private void InitView1() { }

	// RVA: 0x35F8980 Offset: 0x35F8980 VA: 0x35F8980
	private void InitView2() { }

	// RVA: 0x35FC55C Offset: 0x35FC55C VA: 0x35FC55C
	private int SortItemListGrid(Transform tr1, Transform tr2) { }

	// RVA: 0x35FC7D4 Offset: 0x35FC7D4 VA: 0x35FC7D4
	private int SortItemListGridByPriority(LGDPEFPFOBK itemData1, LGDPEFPFOBK itemData2, out bool isSorted) { }

	// RVA: 0x35FC930 Offset: 0x35FC930 VA: 0x35FC930
	private void SwitchItemCombineState() { }

	// RVA: 0x35F77C8 Offset: 0x35F77C8 VA: 0x35F77C8
	private void InitInventoryItemPool() { }

	// RVA: 0x35F7AD4 Offset: 0x35F7AD4 VA: 0x35F7AD4
	private void InitInventoryTagPool() { }

	// RVA: 0x35FDB4C Offset: 0x35FDB4C VA: 0x35FDB4C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x35FDBB0 Offset: 0x35FDBB0 VA: 0x35FDBB0
	private void Update() { }

	// RVA: 0x35FE09C Offset: 0x35FE09C VA: 0x35FE09C
	private void OnInventoryTrashStateChange(UiInventoryDragdropContainerHoverContext data) { }

	// RVA: 0x35FF350 Offset: 0x35FF350 VA: 0x35FF350
	private void OnInventoryDragMove(GEvent data) { }

	// RVA: 0x35FF068 Offset: 0x35FF068 VA: 0x35FF068
	private void UpdatePartialScrollInfo() { }

	// RVA: 0x35FEC38 Offset: 0x35FEC38 VA: 0x35FEC38
	private void RefreshDropInfoEffect(bool isShowPanel, bool isShowTotalNum) { }

	// RVA: 0x35FF7A8 Offset: 0x35FF7A8 VA: 0x35FF7A8
	private void OnTrashPartialShow(UiPartialTrashShowContext ctx) { }

	// RVA: 0x35FFCD8 Offset: 0x35FFCD8 VA: 0x35FFCD8
	private void OnPartialTransferShow(UiPartialTransferShowContext ctx) { }

	// RVA: 0x360012C Offset: 0x360012C VA: 0x360012C
	private void OnVestToggleChanged() { }

	// RVA: 0x360084C Offset: 0x360084C VA: 0x360084C
	private void OnHelmetToggleChanged() { }

	// RVA: 0x3600A38 Offset: 0x3600A38 VA: 0x3600A38
	private void OnBagToggleChanged() { }

	// RVA: 0x3600C24 Offset: 0x3600C24 VA: 0x3600C24
	private void OnCoverToggleChanged() { }

	// RVA: 0x3600E10 Offset: 0x3600E10 VA: 0x3600E10
	private void OnPassiveDeviceToggleChanged() { }

	// RVA: 0x3600FFC Offset: 0x3600FFC VA: 0x3600FFC
	private void OnDeviceToggleChanged() { }

	// RVA: 0x36011E8 Offset: 0x36011E8 VA: 0x36011E8
	private void OnPrimaryWToggleChanged() { }

	// RVA: 0x36013D4 Offset: 0x36013D4 VA: 0x36013D4
	private void OnSecondaryWToggleChanged() { }

	// RVA: 0x36015C0 Offset: 0x36015C0 VA: 0x36015C0
	private void OnSideWToggleChanged() { }

	// RVA: 0x36017AC Offset: 0x36017AC VA: 0x36017AC
	private void OnMeleeToggleChanged() { }

	// RVA: 0x3601998 Offset: 0x3601998 VA: 0x3601998
	private bool OnEscapeClick() { }

	// RVA: 0x35F8D28 Offset: 0x35F8D28 VA: 0x35F8D28
	private void OnInventoryOpen() { }

	// RVA: 0x35FB838 Offset: 0x35FB838 VA: 0x35FB838
	private void CheckChangeItemColor() { }

	// RVA: 0x3603498 Offset: 0x3603498 VA: 0x3603498
	private void OnClickDropAllUselessItem() { }

	// RVA: 0x3603EF0 Offset: 0x3603EF0 VA: 0x3603EF0
	private void OnItemDragStart(UIInventoryItemControllerBase ctrl) { }

	// RVA: 0x35F7208 Offset: 0x35F7208 VA: 0x35F7208
	private void OnShowIngameShop(UiHudShowIngameShopPointContext ctx) { }

	// RVA: 0x3604088 Offset: 0x3604088 VA: 0x3604088
	private void OnTryReplaceWeapon(LGDPEFPFOBK ctx) { }

	// RVA: 0x36040F4 Offset: 0x36040F4 VA: 0x36040F4
	private void setTryReplaceWeapon(LGDPEFPFOBK replacer) { }

	// RVA: 0x360418C Offset: 0x360418C VA: 0x360418C
	private void OnRepositionGrid() { }

	// RVA: 0x3604234 Offset: 0x3604234 VA: 0x3604234
	private void OnTokenChanged(int data) { }

	// RVA: 0x3604334 Offset: 0x3604334 VA: 0x3604334 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3601A20 Offset: 0x3601A20 VA: 0x3601A20
	private void OnBtnCloseClick() { }

	// RVA: 0x3605B3C Offset: 0x3605B3C VA: 0x3605B3C
	private void OnBtnCloseMask() { }

	// RVA: 0x3602748 Offset: 0x3602748 VA: 0x3602748
	private void OnBtnSort() { }

	// RVA: 0x3605DFC Offset: 0x3605DFC VA: 0x3605DFC
	public int Exchange2NewNegativeId(int type) { }

	// RVA: 0x3605E84 Offset: 0x3605E84 VA: 0x3605E84
	public int Exchange2NewPositiveId(int type) { }

	// RVA: 0x3605F0C Offset: 0x3605F0C VA: 0x3605F0C
	private int ItemPositiveSort(UIItem a, UIItem b) { }

	// RVA: 0x3606130 Offset: 0x3606130 VA: 0x3606130
	private int ItemPositiveSortBySiblingIndex(UIHudInventoryItemController a, UIHudInventoryItemController b) { }

	// RVA: 0x36061E8 Offset: 0x36061E8 VA: 0x36061E8
	private int ItemNegativeSort(UIItem a, UIItem b) { }

	// RVA: 0x36063D0 Offset: 0x36063D0 VA: 0x36063D0
	private void OnAddLocalPlayer() { }

	// RVA: 0x35FC23C Offset: 0x35FC23C VA: 0x35FC23C
	private void OnCapacityRefresh(bool param) { }

	// RVA: 0x3606434 Offset: 0x3606434 VA: 0x3606434 Slot: 34
	protected override void OnUIActiveGroupSwitch(UInt128 activeGroup) { }

	// RVA: 0x36064CC Offset: 0x36064CC VA: 0x36064CC
	private void RefreshVisibilityWithType(UInt128 activeGroup) { }

	// RVA: 0x36065A0 Offset: 0x36065A0 VA: 0x36065A0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3606F58 Offset: 0x3606F58 VA: 0x3606F58
	private void OnInventoryRefresh(LGDPEFPFOBK item) { }

	// RVA: 0x3607164 Offset: 0x3607164 VA: 0x3607164
	private static void RefreshWeaponSlotDisplayName(UIHudInventoryWeaponSlotItemController controller, LLKBKJNHFAO weapon) { }

	// RVA: 0x36083C4 Offset: 0x36083C4 VA: 0x36083C4
	private void CloseWeaponInfoCtrls() { }

	// RVA: 0x3603330 Offset: 0x3603330 VA: 0x3603330
	private bool IsAttachmentValid(EKGCLNDJDMO data) { }

	// RVA: 0x36033E4 Offset: 0x36033E4 VA: 0x36033E4
	private bool IsEquipAttachmentValid(KBBOBAHJJHL data) { }

	// RVA: 0x36085B4 Offset: 0x36085B4 VA: 0x36085B4
	private void ShowEquipAttachmentTip(KBBOBAHJJHL data) { }

	// RVA: 0x3608650 Offset: 0x3608650 VA: 0x3608650
	private void StopEquipAttachmentTip() { }

	// RVA: 0x36086D8 Offset: 0x36086D8 VA: 0x36086D8
	private void DisableBtnEmptySlot() { }

	// RVA: 0x3608790 Offset: 0x3608790 VA: 0x3608790
	private void EnableBtnEmptySlot() { }

	// RVA: 0x3608848 Offset: 0x3608848 VA: 0x3608848
	private void ShowAttachmentTip(EKGCLNDJDMO data) { }

	// RVA: 0x36088E4 Offset: 0x36088E4 VA: 0x36088E4
	private void StopAttachmentTip() { }

	// RVA: 0x3607288 Offset: 0x3607288 VA: 0x3607288
	private void OnInventoryItemSelected(InventoryItemSelectedContext ctx) { }

	// RVA: 0x3608A80 Offset: 0x3608A80 VA: 0x3608A80
	private void ShowIceWallMaker(CHJDJHMPOJG itemData) { }

	// RVA: 0x3608D24 Offset: 0x3608D24 VA: 0x3608D24
	private void ShowIceWallMakerExp() { }

	// RVA: 0x3608FD8 Offset: 0x3608FD8 VA: 0x3608FD8
	private void OnIceWallMakerExpChange(int value) { }

	// RVA: 0x3609068 Offset: 0x3609068 VA: 0x3609068
	private void OnIceWallMakerLevelChange(int newLv) { }

	// RVA: 0x3609250 Offset: 0x3609250 VA: 0x3609250
	private void OnInventoryItemUnSelected() { }

	// RVA: 0x36055C0 Offset: 0x36055C0 VA: 0x36055C0
	private void ShowWeaponAttributeTips(bool show, LGDPEFPFOBK item) { }

	// RVA: 0x360934C Offset: 0x360934C VA: 0x360934C
	private void OnInventoryItemReleased(InventoryDragReleaseContext ctx) { }

	[IteratorStateMachine]
	// RVA: 0x3609CAC Offset: 0x3609CAC VA: 0x3609CAC
	private IEnumerator RefreshCorListItem() { }

	// RVA: 0x3609D60 Offset: 0x3609D60 VA: 0x3609D60
	private void OnInventoryAttachmentStateChanged(InventoryAttachmentEquipStateChangedContext param) { }

	// RVA: 0x360A240 Offset: 0x360A240 VA: 0x360A240
	private void OnInventoryEquipmentMinDurabilityLockChanged() { }

	// RVA: 0x35FA360 Offset: 0x35FA360 VA: 0x35FA360
	private void OnInventoryEquipmentStateChanged(GEvent param) { }

	// RVA: 0x3600330 Offset: 0x3600330 VA: 0x3600330
	private void SetDescItemName(string txt, string typeTxt = "") { }

	// RVA: 0x35F755C Offset: 0x35F755C VA: 0x35F755C
	private void ClearDescription() { }

	// RVA: 0x360A2B8 Offset: 0x360A2B8 VA: 0x360A2B8
	private void OnTechDeviceInfoUpdated() { }

	// RVA: 0x36003F8 Offset: 0x36003F8 VA: 0x36003F8
	private void RefreshTechDevicePowerUpInfo(LGDPEFPFOBK item, bool keepLayoutIfUnchanged = false) { }

	// RVA: 0x360A504 Offset: 0x360A504 VA: 0x360A504
	private void FitTechDevicePowerUpBottomToDesc() { }

	// RVA: 0x360A6E8 Offset: 0x360A6E8 VA: 0x360A6E8
	private void RepositionDescTable() { }

	// RVA: 0x3609F58 Offset: 0x3609F58 VA: 0x3609F58
	private void RemoveItemFromList(LGDPEFPFOBK item) { }

	// RVA: 0x360A9B8 Offset: 0x360A9B8 VA: 0x360A9B8
	private void ReSumeItemGrid() { }

	// RVA: 0x360AA84 Offset: 0x360AA84 VA: 0x360AA84
	private void ReSetNewItemListGrid() { }

	// RVA: 0x360A890 Offset: 0x360A890 VA: 0x360A890
	private void ResetItemListGrid(bool flag = true) { }

	// RVA: 0x35F9778 Offset: 0x35F9778 VA: 0x35F9778
	private void RefreshItemList(LGDPEFPFOBK item) { }

	// RVA: 0x360A7F0 Offset: 0x360A7F0 VA: 0x360A7F0
	private bool TryRefreshCollectionTrialSightItems(LGDPEFPFOBK item) { }

	// RVA: 0x360B254 Offset: 0x360B254 VA: 0x360B254
	private bool IsCollectionTrialSightItem(LGDPEFPFOBK item) { }

	// RVA: 0x36094E0 Offset: 0x36094E0 VA: 0x36094E0
	private void RefreshCollectionTrialSightItems() { }

	// RVA: 0x360B684 Offset: 0x360B684 VA: 0x360B684
	private bool RemoveCollectionTrialSightControllers() { }

	// RVA: 0x360B39C Offset: 0x360B39C VA: 0x360B39C
	private bool RemoveCollectionTrialSightDeviceItems() { }

	// RVA: 0x360BBC4 Offset: 0x360BBC4 VA: 0x360BBC4
	private int CompareCollectionTrialSightItem(LGDPEFPFOBK itemA, LGDPEFPFOBK itemB) { }

	// RVA: 0x35FD0E4 Offset: 0x35FD0E4 VA: 0x35FD0E4
	private void RemoveAmmoGuide() { }

	// RVA: 0x360BCB4 Offset: 0x360BCB4 VA: 0x360BCB4
	private void UpdateItemGrid() { }

	// RVA: 0x3606E18 Offset: 0x3606E18 VA: 0x3606E18
	private void ShowHGGuid() { }

	// RVA: 0x35FB738 Offset: 0x35FB738 VA: 0x35FB738
	private void RefreshWeaponAmmo() { }

	// RVA: 0x35FB7C0 Offset: 0x35FB7C0 VA: 0x35FB7C0
	private void RefreshWeaponUpgradeInfo() { }

	// RVA: 0x35FD56C Offset: 0x35FD56C VA: 0x35FD56C
	private UIHudInventoryItemController OpenInventoryItemControllerFromPool(Transform transform) { }

	// RVA: 0x35FD21C Offset: 0x35FD21C VA: 0x35FD21C
	private void CloseInventoryItemController(UIHudInventoryItemController itemController, LGDPEFPFOBK item) { }

	// RVA: 0x35FD790 Offset: 0x35FD790 VA: 0x35FD790
	private UIHudInventoryTagController OpenInventoryTagFromPool(Transform transform) { }

	// RVA: 0x35FD9B4 Offset: 0x35FD9B4 VA: 0x35FD9B4
	private void CloseInventoryTagItemController(UIHudInventoryTagController itemController) { }

	// RVA: 0x36026B8 Offset: 0x36026B8 VA: 0x36026B8
	private void SetScrollPos() { }

	// RVA: 0x360AEBC Offset: 0x360AEBC VA: 0x360AEBC
	private void RessetScrollPos() { }

	[IDTag(1)]
	// RVA: 0x360C174 Offset: 0x360C174 VA: 0x360C174
	private void CloseInventory(UiHudRefreshTdmlikeshopContext data) { }

	[IDTag(0)]
	// RVA: 0x360C2D4 Offset: 0x360C2D4 VA: 0x360C2D4
	private void CloseInventory(UiHudShowCsshopContext data) { }

	// RVA: 0x360C47C Offset: 0x360C47C VA: 0x360C47C
	private void OnInventoryDragAndDrop(UiInventoryitemdragdropContext ctx) { }

	// RVA: 0x360CD90 Offset: 0x360CD90 VA: 0x360CD90
	private void OnInventoryNoCapacityToPickup() { }

	// RVA: 0x360CDF4 Offset: 0x360CDF4 VA: 0x360CDF4
	private void OnShowDropTutorial() { }

	// RVA: 0x360CE58 Offset: 0x360CE58 VA: 0x360CE58
	private void OnDropCamouflageOpenBagShowed() { }

	// RVA: 0x360CEBC Offset: 0x360CEBC VA: 0x360CEBC
	private void OnShowTutorialDropCamouflageNote() { }

	// RVA: 0x360CF20 Offset: 0x360CF20 VA: 0x360CF20
	private void OnReplacerCountChange() { }

	// RVA: 0x36032B8 Offset: 0x36032B8 VA: 0x36032B8
	private void RefreshUpgradeWeaponStatus() { }

	// RVA: 0x35F8120 Offset: 0x35F8120 VA: 0x35F8120
	private void InitToggle() { }

	[IDTag(1)]
	// RVA: 0x360B11C Offset: 0x360B11C VA: 0x360B11C
	private void RefreshDeviceBag(LGDPEFPFOBK item, uint sortId, bool isBigItem) { }

	// RVA: 0x360D0B4 Offset: 0x360D0B4 VA: 0x360D0B4
	private bool AddDeviceToBag(LGDPEFPFOBK item, bool isBigItem, uint sortId) { }

	// RVA: 0x360D814 Offset: 0x360D814 VA: 0x360D814
	private void CreateItem(LGDPEFPFOBK item, bool isBigItem, uint sortId, int index) { }

	// RVA: 0x360D688 Offset: 0x360D688 VA: 0x360D688
	private int FindIndexInDeivce(LGDPEFPFOBK item) { }

	// RVA: 0x360D2B8 Offset: 0x360D2B8 VA: 0x360D2B8
	private bool RemoveDeviceFromBag(LGDPEFPFOBK item, bool isBigItem) { }

	// RVA: 0x360B60C Offset: 0x360B60C VA: 0x360B60C
	private void RebuildTable2View() { }

	// RVA: 0x360DBF8 Offset: 0x360DBF8 VA: 0x360DBF8
	private void OnCapactiyMenuSelected() { }

	// RVA: 0x360DD70 Offset: 0x360DD70 VA: 0x360DD70
	private void OnDeviceMenuSelected() { }

	// RVA: 0x360CF80 Offset: 0x360CF80 VA: 0x360CF80
	private void RefreshToggleState(bool capactiySelected) { }

	[IDTag(0)]
	// RVA: 0x36023E8 Offset: 0x36023E8 VA: 0x36023E8
	private void RefreshDeviceBag() { }

	// RVA: 0x360DEC8 Offset: 0x360DEC8 VA: 0x360DEC8
	private void OnItemClick(UIInventoryItemControllerBase itemController) { }

	// RVA: 0x360DFD4 Offset: 0x360DFD4 VA: 0x360DFD4
	private void TrySendNeedItemQuickMsg(UIInventoryItemControllerBase itemController) { }

	// RVA: 0x360E270 Offset: 0x360E270 VA: 0x360E270
	private void OnItemLongPress(UIInventoryItemControllerBase ctx) { }

	// RVA: 0x360E358 Offset: 0x360E358 VA: 0x360E358
	private void TrySendHasItemQuickMsg(UIInventoryItemControllerBase itemController) { }

	// RVA: 0x360E6B0 Offset: 0x360E6B0 VA: 0x360E6B0
	private void OnWeaponUpgradeServerChanged(int data) { }

	// RVA: 0x360E820 Offset: 0x360E820 VA: 0x360E820
	private void OnShowPersonalShop(UiHudIngamePersonalShopShowHudContext ctx) { }

	// RVA: 0x360E8C4 Offset: 0x360E8C4 VA: 0x360E8C4 Slot: 37
	protected override void SetControllerCursorEvent(Action OnShow, Action OnHideOrDestory) { }

	// RVA: 0x360EABC Offset: 0x360EABC VA: 0x360EABC
	private void OnEighthShowInfiniteItemRewardFlyEnd(uint type, bool show) { }

	// RVA: 0x360EB54 Offset: 0x360EB54 VA: 0x360EB54
	private void RefreshEighthBg() { }

	// RVA: 0x35F4288 Offset: 0x35F4288 VA: 0x35F4288
	private void RefreshShowEighthInfiniteEffect() { }

	// RVA: 0x360AFB0 Offset: 0x360AFB0 VA: 0x360AFB0
	private bool ShouldFilterAmmoItem(LGDPEFPFOBK item) { }

	// RVA: 0x360EBEC Offset: 0x360EBEC VA: 0x360EBEC
	private void Init_Part8() { }

	// RVA: 0x3606E80 Offset: 0x3606E80 VA: 0x3606E80
	private void CheckAndShowTutorial() { }

	// RVA: 0x360F028 Offset: 0x360F028 VA: 0x360F028
	private void OnInventorySelectUpgradeTab() { }

	// RVA: 0x360F128 Offset: 0x360F128 VA: 0x360F128
	private void RefreshWeaponPropertyLayout() { }

	// RVA: 0x360896C Offset: 0x360896C VA: 0x360896C
	private void RefreshInventoryWeaponPropertyList(LLKBKJNHFAO weapon) { }

	// RVA: 0x360F4D8 Offset: 0x360F4D8 VA: 0x360F4D8
	private void OnSelectedInventoryWeaponReinforced(uint uniqueID) { }

	// RVA: 0x360F1A8 Offset: 0x360F1A8 VA: 0x360F1A8
	private bool HasCSReinforceAbility(LLKBKJNHFAO weapon) { }

	// RVA: 0x360F30C Offset: 0x360F30C VA: 0x360F30C
	private bool HasBRReinforceAbility() { }

	// RVA: 0x360F678 Offset: 0x360F678 VA: 0x360F678
	public void .ctor() { }

	// RVA: 0x3610498 Offset: 0x3610498 VA: 0x3610498
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x3610514 Offset: 0x3610514 VA: 0x3610514
	private void <Init_Part7>b__75_0(GameObject obj) { }

	[CompilerGenerated]
	// RVA: 0x361051C Offset: 0x361051C VA: 0x361051C
	private void <Init_Part7>b__75_1(GameObject obj) { }

	[CompilerGenerated]
	// RVA: 0x3610524 Offset: 0x3610524 VA: 0x3610524
	private void <Init_Part7>b__75_2(GameObject obj) { }

	[CompilerGenerated]
	// RVA: 0x361052C Offset: 0x361052C VA: 0x361052C
	private void <Init_Part7>b__75_3(GameObject obj) { }

	[CompilerGenerated]
	// RVA: 0x3610534 Offset: 0x3610534 VA: 0x3610534
	private void <Init_Part7>b__75_4(GameObject obj) { }

	[CompilerGenerated]
	// RVA: 0x361053C Offset: 0x361053C VA: 0x361053C
	private void <Init_Part7>b__75_5(GameObject obj) { }

	[CompilerGenerated]
	// RVA: 0x3610544 Offset: 0x3610544 VA: 0x3610544
	private void <Init_Part7>b__75_6(GameObject obj) { }

	[CompilerGenerated]
	// RVA: 0x361054C Offset: 0x361054C VA: 0x361054C
	private void <Init_Part7>b__75_7(GameObject obj) { }

	[CompilerGenerated]
	// RVA: 0x3610554 Offset: 0x3610554 VA: 0x3610554
	private void <Init_Part7>b__75_8(GameObject obj) { }

	[CompilerGenerated]
	// RVA: 0x361055C Offset: 0x361055C VA: 0x361055C
	private void <Init_Part7>b__75_9(GameObject obj) { }

	[CompilerGenerated]
	// RVA: 0x3610564 Offset: 0x3610564 VA: 0x3610564
	private void <OnVisibilityChanged>b__139_0() { }

	[CompilerGenerated]
	// RVA: 0x36106FC Offset: 0x36106FC VA: 0x36106FC
	private UITable2.IUITable2Item <InitToggle>b__200_0() { }

	[CompilerGenerated]
	// RVA: 0x36107B0 Offset: 0x36107B0 VA: 0x36107B0
	private UITable2.IUITable2Item <InitToggle>b__200_1() { }

	[CompilerGenerated]
	// RVA: 0x3610864 Offset: 0x3610864 VA: 0x3610864
	private UITable2.IUITable2Item <InitToggle>b__200_2() { }

	[CompilerGenerated]
	// RVA: 0x36109C0 Offset: 0x36109C0 VA: 0x36109C0
	private UITable2.IUITable2Item <InitToggle>b__200_3() { }

	[CompilerGenerated]
	// RVA: 0x3610B1C Offset: 0x3610B1C VA: 0x3610B1C
	private void <Init_Part8>b__227_0() { }

	[CompilerGenerated]
	// RVA: 0x3610B68 Offset: 0x3610B68 VA: 0x3610B68
	private void <Init_Part8>b__227_1() { }

	// RVA: 0x3610C40 Offset: 0x3610C40 VA: 0x3610C40
	public bool <>iFixBaseProxy_IsSuspendingEnabled() { }

	// RVA: 0x3610C48 Offset: 0x3610C48 VA: 0x3610C48
	public bool <>iFixBaseProxy_KillCamRecyleDontDestroy() { }

	// RVA: 0x3610C50 Offset: 0x3610C50 VA: 0x3610C50
	public bool <>iFixBaseProxy_get_DelayRefreshVisibilityOneFrame() { }

	// RVA: 0x3610C58 Offset: 0x3610C58 VA: 0x3610C58
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3610C60 Offset: 0x3610C60 VA: 0x3610C60
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x3610C68 Offset: 0x3610C68 VA: 0x3610C68
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3610C70 Offset: 0x3610C70 VA: 0x3610C70
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3610C78 Offset: 0x3610C78 VA: 0x3610C78
	public void <>iFixBaseProxy_OnUIActiveGroupSwitch(UInt128 P0) { }

	// RVA: 0x3610C80 Offset: 0x3610C80 VA: 0x3610C80
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SlotType // TypeDefIndex: 21529
{

	// Fields
	public byte value__; // 0x0
	public const UIHudInventoryController.SlotType Vest = 0;
	public const UIHudInventoryController.SlotType Helmet = 1;
	public const UIHudInventoryController.SlotType Bag = 2;
	public const UIHudInventoryController.SlotType Cover = 3;
	public const UIHudInventoryController.SlotType PrimaryW = 4;
	public const UIHudInventoryController.SlotType SecondaryW = 5;
	public const UIHudInventoryController.SlotType SideW = 6;
	public const UIHudInventoryController.SlotType Melee = 7;
	public const UIHudInventoryController.SlotType Device = 8;
	public const UIHudInventoryController.SlotType PassiveDevice = 9;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21530
{

	// Fields
	public static readonly UIHudInventoryController.<>c <>9; // 0x0
	public static Action <>9__139_1; // 0x8
	public static Action <>9__217_0; // 0x10
	public static Action <>9__217_1; // 0x18

	// Methods

	// RVA: 0x361F860 Offset: 0x361F860 VA: 0x361F860
	private static void .cctor() { }

	// RVA: 0x361F8C4 Offset: 0x361F8C4 VA: 0x361F8C4
	public void .ctor() { }

	// RVA: 0x361F8CC Offset: 0x361F8CC VA: 0x361F8CC
	internal void <OnVisibilityChanged>b__139_1() { }

	// RVA: 0x361F96C Offset: 0x361F96C VA: 0x361F96C
	internal void <SetControllerCursorEvent>b__217_0() { }

	// RVA: 0x361F9C4 Offset: 0x361F9C4 VA: 0x361F9C4
	internal void <SetControllerCursorEvent>b__217_1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <InitFCoroutine>d__64 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21531
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudInventoryController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x361FA1C Offset: 0x361FA1C VA: 0x361FA1C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x361FA48 Offset: 0x361FA48 VA: 0x361FA48 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x361FA4C Offset: 0x361FA4C VA: 0x361FA4C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x361FD50 Offset: 0x361FD50 VA: 0x361FD50 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x361FD58 Offset: 0x361FD58 VA: 0x361FD58 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x361FD98 Offset: 0x361FD98 VA: 0x361FD98 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshCorListItem>d__159 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21532
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudInventoryController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x361FDA0 Offset: 0x361FDA0 VA: 0x361FDA0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x361FDCC Offset: 0x361FDCC VA: 0x361FDCC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x361FDD0 Offset: 0x361FDD0 VA: 0x361FDD0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x361FE64 Offset: 0x361FE64 VA: 0x361FE64 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x361FE6C Offset: 0x361FE6C VA: 0x361FE6C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x361FEAC Offset: 0x361FEAC VA: 0x361FEAC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
