// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseGamePlayCommonController : UIHudAdminAbuseGamePlaySubPanelBase, IUIModelDataChangeObserver // TypeDefIndex: 15724
{

	// Fields
	private const UIHudAdminAbuseGamePlayCommonController.EItemType TARGET_PLAYER_ITEM = 0;
	private static readonly UIHudAdminAbuseGamePlayCommonController.EItemType[] DEFAULT_ITEM_ORDER; // 0x0
	public const string TargetPlayerUnavailableTipKey = "T_56_D_ADMINABUSE_TIP34";
	private UIHudAdminAbuseGamePlayCommonView m_View; // 0xB0
	private UIHudAdminAbuseGamePlayCommonController.EItemType m_CurrentItem; // 0xB8
	private bool m_HasSelectedItem; // 0xBC
	private readonly List<int> m_SortedItems; // 0xC0
	private readonly Dictionary<Transform, int> m_TabOrderMap; // 0xC8
	private readonly Dictionary<int, UIBaseController> m_ItemControllerCache; // 0xD0
	private readonly Dictionary<int, UIBaseScene.AsyncUICreationRequest> m_PanelCreates; // 0xD8
	private readonly Dictionary<int, float> m_PanelHiddenSince; // 0xE0
	private readonly List<int> m_PanelTrimKeys; // 0xE8
	private uint m_PanelTrimTicket; // 0xF0
	private NJNJIKMMBGK m_PendingPreset; // 0xF8
	private UIHudAdminAbuseGamePlayCommonController.EItemType m_PendingPresetItem; // 0x100
	private HMGPJFPFGNN m_TargetPlayerID; // 0x108
	private string m_TargetPlayerName; // 0x120

	// Methods

	// RVA: 0x1A7DC34 Offset: 0x1A7DC34 VA: 0x1A7DC34
	private void CancelPanelCreates() { }

	// RVA: 0x1A7DE8C Offset: 0x1A7DE8C VA: 0x1A7DE8C
	private void SavePanelInput(int key, UIBaseController controller) { }

	// RVA: 0x1A7E2B0 Offset: 0x1A7E2B0 VA: 0x1A7E2B0
	private void RestorePanelInput(int key, UIBaseController controller) { }

	// RVA: 0x1A7E6D4 Offset: 0x1A7E6D4 VA: 0x1A7E6D4
	private void TrimHiddenPanels() { }

	// RVA: 0x1A7ED78 Offset: 0x1A7ED78 VA: 0x1A7ED78 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1A7EFCC Offset: 0x1A7EFCC VA: 0x1A7EFCC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1A7F078 Offset: 0x1A7F078 VA: 0x1A7F078 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1A7F63C Offset: 0x1A7F63C VA: 0x1A7F63C Slot: 56
	protected override void OnPanelShow() { }

	// RVA: 0x1A800A0 Offset: 0x1A800A0 VA: 0x1A800A0
	private static IGODHBIMNNH GetSkillType(UIHudAdminAbuseGamePlayCommonController.EItemType item) { }

	// RVA: 0x1A80118 Offset: 0x1A80118 VA: 0x1A80118
	private static uint GetItemSort(UIHudAdminAbuseGamePlayCommonController.EItemType item) { }

	// RVA: 0x1A802B4 Offset: 0x1A802B4 VA: 0x1A802B4
	private static int CompareItem(UIHudAdminAbuseGamePlayCommonController.EItemType left, UIHudAdminAbuseGamePlayCommonController.EItemType right) { }

	// RVA: 0x1A803B0 Offset: 0x1A803B0 VA: 0x1A803B0
	private void RebuildTabOrder() { }

	// RVA: 0x1A80848 Offset: 0x1A80848 VA: 0x1A80848
	private int CompareTabTransform(Transform left, Transform right) { }

	// RVA: 0x1A7F9A0 Offset: 0x1A7F9A0 VA: 0x1A7F9A0
	private bool IsItemVisible(UIHudAdminAbuseGamePlayCommonController.EItemType item) { }

	// RVA: 0x1A7FAA0 Offset: 0x1A7FAA0 VA: 0x1A7FAA0
	private UIHudAdminAbuseGamePlayCommonController.EItemType GetFirstVisibleItem() { }

	// RVA: 0x1A80750 Offset: 0x1A80750 VA: 0x1A80750
	private UIToggleButton GetItemButton(UIHudAdminAbuseGamePlayCommonController.EItemType item) { }

	// RVA: 0x1A7FF20 Offset: 0x1A7FF20 VA: 0x1A7FF20
	private void SelectRootToggle(UIHudAdminAbuseGamePlayCommonController.EItemType item) { }

	// RVA: 0x1A7F6E4 Offset: 0x1A7F6E4 VA: 0x1A7F6E4
	private void RefreshTabs() { }

	// RVA: 0x1A809EC Offset: 0x1A809EC VA: 0x1A809EC Slot: 62
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1A80D14 Offset: 0x1A80D14 VA: 0x1A80D14 Slot: 63
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1A80AC4 Offset: 0x1A80AC4 VA: 0x1A80AC4
	private void InvalidateConfigDrivenItems() { }

	// RVA: 0x1A80D74 Offset: 0x1A80D74 VA: 0x1A80D74 Slot: 57
	protected override void OnPanelHide() { }

	// RVA: 0x1A812B8 Offset: 0x1A812B8 VA: 0x1A812B8
	public static bool CanSetTargetPlayer() { }

	// RVA: 0x1A8137C Offset: 0x1A8137C VA: 0x1A8137C
	public bool SetTargetPlayer(HMGPJFPFGNN playerID, string playerName) { }

	// RVA: 0x1A81208 Offset: 0x1A81208 VA: 0x1A81208
	private void ClearTargetPlayer() { }

	// RVA: 0x1A817C0 Offset: 0x1A817C0 VA: 0x1A817C0
	private bool IsTargetPlayerUsable() { }

	// RVA: 0x1A81A14 Offset: 0x1A81A14 VA: 0x1A81A14
	private bool ApplyTargetPlayerToItem(UIHudAdminAbuseGamePlayCommonController.EItemType item) { }

	// RVA: 0x1A81EC8 Offset: 0x1A81EC8 VA: 0x1A81EC8
	private bool IsTargetPlayerKept(UIHudAdminAbuseGamePlayCommonController.EItemType item) { }

	// RVA: 0x1A82388 Offset: 0x1A82388 VA: 0x1A82388
	private void OnRewardBtnClick() { }

	// RVA: 0x1A823E4 Offset: 0x1A823E4 VA: 0x1A823E4
	private void OnBuffBtnClick() { }

	// RVA: 0x1A82440 Offset: 0x1A82440 VA: 0x1A82440
	private void OnPickupBtnClick() { }

	// RVA: 0x1A8249C Offset: 0x1A8249C VA: 0x1A8249C
	private void OnTargetBoomBtnClick() { }

	// RVA: 0x1A824F8 Offset: 0x1A824F8 VA: 0x1A824F8
	private void OnShapeBtnClick() { }

	// RVA: 0x1A82554 Offset: 0x1A82554 VA: 0x1A82554
	public bool EditSavedPreset(NJNJIKMMBGK preset) { }

	// RVA: 0x1A828D4 Offset: 0x1A828D4 VA: 0x1A828D4
	private bool ApplyPresetToItem(UIHudAdminAbuseGamePlayCommonController.EItemType item, UIBaseController controller, NJNJIKMMBGK preset) { }

	// RVA: 0x1A82D20 Offset: 0x1A82D20 VA: 0x1A82D20 Slot: 58
	public override bool OnConfirmExecute() { }

	// RVA: 0x1A82DF8 Offset: 0x1A82DF8 VA: 0x1A82DF8
	private bool ExecuteReward() { }

	// RVA: 0x1A830E0 Offset: 0x1A830E0 VA: 0x1A830E0
	private bool ExecuteBuff() { }

	// RVA: 0x1A83250 Offset: 0x1A83250 VA: 0x1A83250
	private bool ExecutePickup() { }

	// RVA: 0x1A833C8 Offset: 0x1A833C8 VA: 0x1A833C8
	private bool ExecuteTargetBoom() { }

	// RVA: 0x1A82F6C Offset: 0x1A82F6C VA: 0x1A82F6C
	private bool ExecuteShape() { }

	// RVA: 0x1A8353C Offset: 0x1A8353C VA: 0x1A8353C Slot: 59
	public override bool OnSaveAsPreset() { }

	// RVA: 0x1A83614 Offset: 0x1A83614 VA: 0x1A83614
	private bool SaveReward() { }

	// RVA: 0x1A838FC Offset: 0x1A838FC VA: 0x1A838FC
	private bool SaveBuff() { }

	// RVA: 0x1A83A6C Offset: 0x1A83A6C VA: 0x1A83A6C
	private bool SavePickup() { }

	// RVA: 0x1A83BE0 Offset: 0x1A83BE0 VA: 0x1A83BE0
	private bool SaveTargetBoom() { }

	// RVA: 0x1A83788 Offset: 0x1A83788 VA: 0x1A83788
	private bool SaveShape() { }

	// RVA: 0x1A7FB98 Offset: 0x1A7FB98 VA: 0x1A7FB98
	private void SelectItem(UIHudAdminAbuseGamePlayCommonController.EItemType item) { }

	// RVA: 0x1A8445C Offset: 0x1A8445C VA: 0x1A8445C
	private void NotifyCancelAllShapeButtonVisible(bool visible) { }

	// RVA: 0x1A8459C Offset: 0x1A8459C VA: 0x1A8459C
	private void NotifyOnGoingHintBuff(uint buffID) { }

	// RVA: 0x1A83D50 Offset: 0x1A83D50 VA: 0x1A83D50
	private void ShowItem(UIHudAdminAbuseGamePlayCommonController.EItemType item) { }

	// RVA: 0x1A80DEC Offset: 0x1A80DEC VA: 0x1A80DEC
	private void HideItem(UIHudAdminAbuseGamePlayCommonController.EItemType item) { }

	// RVA: 0x1A846DC Offset: 0x1A846DC VA: 0x1A846DC
	private UIBaseController GetOrCreateItemController(UIHudAdminAbuseGamePlayCommonController.EItemType item) { }

	// RVA: 0x1A84400 Offset: 0x1A84400 VA: 0x1A84400
	private void RefreshConfirmButtonState() { }

	// RVA: 0x1A84B54 Offset: 0x1A84B54 VA: 0x1A84B54
	private bool IsItemConditionMet(UIHudAdminAbuseGamePlayCommonController.EItemType item) { }

	// RVA: 0x1A84C30 Offset: 0x1A84C30 VA: 0x1A84C30
	private bool IsRewardConditionMet() { }

	// RVA: 0x1A84DA4 Offset: 0x1A84DA4 VA: 0x1A84DA4
	private bool IsBuffConditionMet() { }

	// RVA: 0x1A84E30 Offset: 0x1A84E30 VA: 0x1A84E30
	private bool IsPickupConditionMet() { }

	// RVA: 0x1A84FA4 Offset: 0x1A84FA4 VA: 0x1A84FA4
	private bool IsTargetBoomConditionMet() { }

	// RVA: 0x1A85114 Offset: 0x1A85114 VA: 0x1A85114
	private bool IsShapeConditionMet() { }

	// RVA: 0x1A851A0 Offset: 0x1A851A0 VA: 0x1A851A0
	public void .ctor() { }

	// RVA: 0x1A853D8 Offset: 0x1A853D8 VA: 0x1A853D8
	private static void .cctor() { }

	// RVA: 0x1A85474 Offset: 0x1A85474 VA: 0x1A85474
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1A8547C Offset: 0x1A8547C VA: 0x1A8547C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1A85484 Offset: 0x1A85484 VA: 0x1A85484
	public void <>iFixBaseProxy_OnPanelShow() { }

	// RVA: 0x1A8548C Offset: 0x1A8548C VA: 0x1A8548C
	public void <>iFixBaseProxy_OnPanelHide() { }

	// RVA: 0x1A85494 Offset: 0x1A85494 VA: 0x1A85494
	public bool <>iFixBaseProxy_OnConfirmExecute() { }

	// RVA: 0x1A8549C Offset: 0x1A8549C VA: 0x1A8549C
	public bool <>iFixBaseProxy_OnSaveAsPreset() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal enum EItemType // TypeDefIndex: 15722
{

	// Fields
	public int value__; // 0x0
	public const UIHudAdminAbuseGamePlayCommonController.EItemType Reward = 0;
	public const UIHudAdminAbuseGamePlayCommonController.EItemType Buff = 1;
	public const UIHudAdminAbuseGamePlayCommonController.EItemType Pickup = 2;
	public const UIHudAdminAbuseGamePlayCommonController.EItemType TargetBoom = 3;
	public const UIHudAdminAbuseGamePlayCommonController.EItemType Shape = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass70_0 // TypeDefIndex: 15723
{

	// Fields
	public UIHudAdminAbuseGamePlayCommonController <>4__this; // 0x10
	public UIHudAdminAbuseGamePlayCommonController.EItemType item; // 0x18

	// Methods

	// RVA: 0x1A854A4 Offset: 0x1A854A4 VA: 0x1A854A4
	public void .ctor() { }

	// RVA: 0x1A854AC Offset: 0x1A854AC VA: 0x1A854AC
	internal bool <GetOrCreateItemController>b__0() { }

	// RVA: 0x1A85598 Offset: 0x1A85598 VA: 0x1A85598
	internal void <GetOrCreateItemController>b__1(UIBaseController created) { }
}
