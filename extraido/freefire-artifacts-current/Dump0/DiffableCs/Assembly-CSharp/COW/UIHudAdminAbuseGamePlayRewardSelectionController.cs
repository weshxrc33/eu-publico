// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseGamePlayRewardSelectionController : UIPopupWindowController, IEasyList // TypeDefIndex: 15751
{

	// Fields
	private UIHudAdminAbuseGamePlayRewardSelectionView m_View; // 0xF0
	private readonly List<GEEPPNFKBFO> m_RewardConfigs; // 0xF8
	private Action<List<int>> m_OnConfirm; // 0x100
	private int m_SelectedGemsIndex; // 0x108
	private int m_SelectedItemIndex; // 0x10C

	// Methods

	// RVA: 0x1A9FE7C Offset: 0x1A9FE7C VA: 0x1A9FE7C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1A9FF28 Offset: 0x1A9FF28 VA: 0x1A9FF28 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1AA0180 Offset: 0x1AA0180 VA: 0x1AA0180 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1AA0270 Offset: 0x1AA0270 VA: 0x1AA0270 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1AA0330 Offset: 0x1AA0330 VA: 0x1AA0330 Slot: 33
	protected override void OnUIDestroy() { }

	[IDTag(1)]
	// RVA: 0x1AA038C Offset: 0x1AA038C VA: 0x1AA038C
	public void SetViewData(Action<List<int>> onConfirm) { }

	[IDTag(0)]
	// RVA: 0x1AA03F4 Offset: 0x1AA03F4 VA: 0x1AA03F4
	public void SetViewData(Action<List<int>> onConfirm, IList<uint> selectedRewardIDs) { }

	// RVA: 0x1AA0924 Offset: 0x1AA0924 VA: 0x1AA0924
	public void BoostDepthAboveAdminAbusePanel() { }

	// RVA: 0x1AA0984 Offset: 0x1AA0984 VA: 0x1AA0984 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1AA0ACC Offset: 0x1AA0ACC VA: 0x1AA0ACC Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1AA0B34 Offset: 0x1AA0B34 VA: 0x1AA0B34
	private void OnRewardItemClicked(UIHudAdminAbuseGamePlayRewardSelectionItemController item) { }

	// RVA: 0x1AA06CC Offset: 0x1AA06CC VA: 0x1AA06CC
	private void RefreshSelectedState() { }

	// RVA: 0x1AA0CD8 Offset: 0x1AA0CD8 VA: 0x1AA0CD8
	public bool IsSelected(int index) { }

	// RVA: 0x1AA0D5C Offset: 0x1AA0D5C VA: 0x1AA0D5C
	private void OnConfirmBtnClick() { }

	// RVA: 0x1AA0F54 Offset: 0x1AA0F54 VA: 0x1AA0F54
	public void .ctor() { }

	// RVA: 0x1AA0FE8 Offset: 0x1AA0FE8 VA: 0x1AA0FE8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1AA0FF0 Offset: 0x1AA0FF0 VA: 0x1AA0FF0
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1AA0FF8 Offset: 0x1AA0FF8 VA: 0x1AA0FF8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1AA1000 Offset: 0x1AA1000 VA: 0x1AA1000
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
