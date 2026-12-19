// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPickupListControllerV2 : UIBaseController, IEasyList, IPickupListTagRepeatedSetProxy // TypeDefIndex: 21766
{

	// Fields
	private UIHudPickupListV2View m_View; // 0xB0
	private List<BJIJPAFGAEG> m_CurrentPickupList; // 0xB8
	private List<BJIJPAFGAEG> m_EmptyList; // 0xC0
	private List<BJIJPAFGAEG> m_OriginalPickupList; // 0xC8
	private LevelContainer m_CurrentContainer; // 0xD0
	private NBFBKCMPMOB m_CurrentLContainer; // 0xD8
	private BOCGFLOLOJN m_PickupCombiner; // 0xE0
	private uint m_CurrentContainerID; // 0xE8
	private List<UIHudPickupListItemController> m_InventoryTrashItemControllers; // 0xF0
	private readonly Dictionary<uint, int> m_TagItemToIndexIDInTrashDic; // 0xF8
	private readonly Dictionary<uint, int> m_TagItemToIndexIDInPickUpDic; // 0x100
	private bool m_IsInventoryOpen; // 0x108
	private bool m_PendingInventoryUpdate; // 0x109
	private AutoPickUpHelper m_AutoPickUp; // 0x110
	private int m_ScrollViewDepth; // 0x118
	private bool m_IsEnterPickUpArea; // 0x11C
	private int m_MaxPickupLength; // 0x120
	private int pickupcellwidth; // 0x124
	public const uint VISIBILITY_STATE_TRANSFERPARTIAL = 268435456;
	public const uint VISIBILITY_STATE_ItemMarkGridWnd = 268435456;
	public const uint VISIBILITY_STATE_TRASHPARTIAL = 268435456;
	private Vector3 ScrollViewRootOrgPos; // 0x128
	private float m_defaultGridItemHeight; // 0x134
	private float m_defaultTrashGridItemHeight; // 0x138
	private const string ITEM_POOL_ROOT_NAME = "PickupListItemPoolRoot";
	private List<UIEasyListItemController> m_PooledItemCtrls; // 0x140
	private Transform m_ItemPoolRoot; // 0x148
	private bool m_ItemPoolEnabled; // 0x150
	private List<LevelContainer> m_CurrentContainerList; // 0x158
	private List<NBFBKCMPMOB> m_CurrentLContainerList; // 0x160
	private bool m_NeedRefresh; // 0x168
	private bool m_NeedRefreshAuto; // 0x169
	private EPickupListOp m_PickupOP; // 0x16C
	private List<BJIJPAFGAEG> m_DeletedPickupList; // 0x170
	private bool m_LastPickupDisabledState; // 0x178

	// Methods

	// RVA: 0x3788684 Offset: 0x3788684 VA: 0x3788684
	public static ResourceID GetResourceID() { }

	// RVA: 0x3788730 Offset: 0x3788730 VA: 0x3788730 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x3788790 Offset: 0x3788790 VA: 0x3788790
	public static bool DontDestroy() { }

	// RVA: 0x37887DC Offset: 0x37887DC VA: 0x37887DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3788958 Offset: 0x3788958 VA: 0x3788958 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x3789C14 Offset: 0x3789C14 VA: 0x3789C14 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x378A170 Offset: 0x378A170 VA: 0x378A170 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x378A4F8 Offset: 0x378A4F8 VA: 0x378A4F8
	private Transform GetOrCreateItemPoolRoot() { }

	// RVA: 0x378995C Offset: 0x378995C VA: 0x378995C
	private void PrewarmItemControllerPool() { }

	// RVA: 0x3789DF8 Offset: 0x3789DF8 VA: 0x3789DF8
	private UIEasyListItemController TakeItemControllerFromPool(Transform parent) { }

	// RVA: 0x378A200 Offset: 0x378A200 VA: 0x378A200
	private void RecycleItemControllerToPool(UIEasyListItemController itemController) { }

	// RVA: 0x378A7A8 Offset: 0x378A7A8 VA: 0x378A7A8
	private void ReleaseItemControllerPool() { }

	// RVA: 0x378A944 Offset: 0x378A944 VA: 0x378A944
	private UIHudPickupListItemController GetPickupTrashListItem(int index) { }

	// RVA: 0x378AB34 Offset: 0x378AB34 VA: 0x378AB34 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x378ACE8 Offset: 0x378ACE8 VA: 0x378ACE8
	private void OnShowPickUpList(uint flag) { }

	// RVA: 0x378AD5C Offset: 0x378AD5C VA: 0x378AD5C
	public void SetCustomTrans(Vector3 pos) { }

	// RVA: 0x378AE80 Offset: 0x378AE80 VA: 0x378AE80
	public void SetCustomScale(Vector3 scale) { }

	// RVA: 0x378AFA4 Offset: 0x378AFA4 VA: 0x378AFA4
	private void OnHIdePickUpList(uint flag) { }

	// RVA: 0x378B018 Offset: 0x378B018 VA: 0x378B018
	private void FreezeAutoPickup(uint id) { }

	// RVA: 0x378B08C Offset: 0x378B08C VA: 0x378B08C
	private void FreezeAutoPickupDrop(uint id) { }

	// RVA: 0x378B100 Offset: 0x378B100 VA: 0x378B100
	private void RefreshPickLevel(InventoryAttachmentEquipStateChangedContext data) { }

	// RVA: 0x378B33C Offset: 0x378B33C VA: 0x378B33C
	private void RefreshItemState(bool data) { }

	// RVA: 0x378B694 Offset: 0x378B694 VA: 0x378B694
	private void OnWeaponChange() { }

	// RVA: 0x378B704 Offset: 0x378B704 VA: 0x378B704
	private void ForceRefreshPickUpList() { }

	// RVA: 0x378C9E8 Offset: 0x378C9E8 VA: 0x378C9E8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x378CA4C Offset: 0x378CA4C VA: 0x378CA4C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x378D678 Offset: 0x378D678 VA: 0x378D678
	private void Update() { }

	// RVA: 0x378D6D4 Offset: 0x378D6D4 VA: 0x378D6D4
	public bool IsEqualPickUp(BJIJPAFGAEG pu1, BJIJPAFGAEG pu2) { }

	// RVA: 0x378DA60 Offset: 0x378DA60 VA: 0x378DA60
	public static bool OnPickUpItemAction(bool isAutoPickUp, BJIJPAFGAEG m_CurrentItem, bool isToSafeBox, bool equipImmediately = true) { }

	// RVA: 0x378DE78 Offset: 0x378DE78 VA: 0x378DE78
	private void OnAutoPickUp(AutoPickupItemContext ctx) { }

	// RVA: 0x378E27C Offset: 0x378E27C VA: 0x378E27C
	private void RefreshAutoPickupList() { }

	// RVA: 0x378E3FC Offset: 0x378E3FC VA: 0x378E3FC
	private void OnPlayerDead(object[] data) { }

	// RVA: 0x378E4F8 Offset: 0x378E4F8 VA: 0x378E4F8
	private void SortList(List<BJIJPAFGAEG> targetlist) { }

	// RVA: 0x378E62C Offset: 0x378E62C VA: 0x378E62C
	private void OnRefreshPickupArea(GEvent param) { }

	// RVA: 0x378EC20 Offset: 0x378EC20 VA: 0x378EC20
	private void OnRefreshLPickupArea(GEvent param) { }

	// RVA: 0x378E9D4 Offset: 0x378E9D4 VA: 0x378E9D4
	private void OnEnterPickupArea(GEvent param) { }

	// RVA: 0x378EF0C Offset: 0x378EF0C VA: 0x378EF0C
	private void OnEnterLPickupArea(GEvent param) { }

	// RVA: 0x378EDD4 Offset: 0x378EDD4 VA: 0x378EDD4
	private void DoOnEnterLPickupArea(Player.AHOBOJNHDEB curPickupLAreaEvent) { }

	// RVA: 0x378E7E0 Offset: 0x378E7E0 VA: 0x378E7E0
	private void DoOnEnterPickupArea(Player.DHABMIBMENJ curPickupAreaEvent) { }

	// RVA: 0x378F124 Offset: 0x378F124 VA: 0x378F124
	private void DoOnTriggerPickupChanged() { }

	// RVA: 0x378FA30 Offset: 0x378FA30 VA: 0x378FA30
	private void LateUpdate() { }

	// RVA: 0x378FD10 Offset: 0x378FD10 VA: 0x378FD10
	private void OnLevelLContainerDel(UiHudLevelcontainerDelContext ctx) { }

	// RVA: 0x378FE40 Offset: 0x378FE40 VA: 0x378FE40
	private void OnLevelContainerDel(UiHudLevelcontainerDelContext ctx) { }

	// RVA: 0x378B7DC Offset: 0x378B7DC VA: 0x378B7DC
	private void RefreshCurrentPickUpList(EPickupListOp op) { }

	// RVA: 0x378E918 Offset: 0x378E918 VA: 0x378E918
	private void OnExitPickupArea() { }

	// RVA: 0x37905E8 Offset: 0x37905E8 VA: 0x37905E8
	public bool IsPickupListPanelShowing() { }

	// RVA: 0x378F770 Offset: 0x378F770 VA: 0x378F770
	private void DoOnTriggerPickupEmpty() { }

	// RVA: 0x3790678 Offset: 0x3790678 VA: 0x3790678
	private void OnSettingChange() { }

	// RVA: 0x37907A4 Offset: 0x37907A4 VA: 0x37907A4
	private void OnInventoryOpen() { }

	// RVA: 0x3790980 Offset: 0x3790980 VA: 0x3790980
	private void OnInventoryClose() { }

	// RVA: 0x3790C40 Offset: 0x3790C40 VA: 0x3790C40
	private void RefreshPickupItem() { }

	// RVA: 0x379005C Offset: 0x379005C VA: 0x379005C
	private void RefreshPickupEasyListToTop() { }

	// RVA: 0x3790B84 Offset: 0x3790B84 VA: 0x3790B84
	private void RefreshPickupEasyListPos() { }

	// RVA: 0x37910A0 Offset: 0x37910A0 VA: 0x37910A0
	private void ChcekPickupIsDisappear(List<BJIJPAFGAEG> paramPickupList) { }

	// RVA: 0x37917EC Offset: 0x37917EC VA: 0x37917EC
	private void RefreshPickupNewItem() { }

	// RVA: 0x378FFE4 Offset: 0x378FFE4 VA: 0x378FFE4
	private void RefreshUIData() { }

	// RVA: 0x3791C18 Offset: 0x3791C18 VA: 0x3791C18
	public bool CheckInScrollDrag() { }

	// RVA: 0x3790114 Offset: 0x3790114 VA: 0x3790114
	private void RefreshTutorial() { }

	// RVA: 0x3791D28 Offset: 0x3791D28 VA: 0x3791D28
	public int GetGridepth() { }

	// RVA: 0x3791D80 Offset: 0x3791D80 VA: 0x3791D80 Slot: 59
	public bool CheckShowItemTag(uint itemID, int index, out bool isInDic) { }

	// RVA: 0x3791E90 Offset: 0x3791E90 VA: 0x3791E90 Slot: 58
	public void SetItemTagDic(uint itemID, int index) { }

	// RVA: 0x3790F00 Offset: 0x3790F00 VA: 0x3790F00
	private void ProcessPickUpListV2ItemTagDic(List<BJIJPAFGAEG> pickUpV2List) { }

	// RVA: 0x3791F44 Offset: 0x3791F44 VA: 0x3791F44
	public bool CheckShowItemTagInV2PickUpList(uint itemID, int index) { }

	// RVA: 0x37920A8 Offset: 0x37920A8 VA: 0x37920A8
	public UIWidget GetMaskFullRegion() { }

	// RVA: 0x3792108 Offset: 0x3792108 VA: 0x3792108
	public Vector3 GetPickupFirstItemPos() { }

	// RVA: 0x3792184 Offset: 0x3792184 VA: 0x3792184
	public void .ctor() { }

	// RVA: 0x37923D4 Offset: 0x37923D4 VA: 0x37923D4
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x37923DC Offset: 0x37923DC VA: 0x37923DC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x37923E4 Offset: 0x37923E4 VA: 0x37923E4
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x37923EC Offset: 0x37923EC VA: 0x37923EC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x37923F4 Offset: 0x37923F4 VA: 0x37923F4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x37923FC Offset: 0x37923FC VA: 0x37923FC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
