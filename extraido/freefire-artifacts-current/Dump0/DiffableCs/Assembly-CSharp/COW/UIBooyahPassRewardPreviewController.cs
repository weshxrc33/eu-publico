// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBooyahPassRewardPreviewController : UIPreviewNavigationController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 16034
{

	// Fields
	private const string NAVIGATION_TITLE = "RewardPreviewNavigation";
	private UIBooyahPassRewardPreviewView m_View; // 0x150
	private UIModelBooyahPass m_ModelBooyahPass; // 0x158
	private bool m_HasInitData; // 0x160
	private List<UIBooyahPassPreviewBaseItemController> m_FPPreviewBaseItemCtrlList; // 0x168
	private List<UIBooyahPassPreviewBaseItemController> m_PPPreviewBaseItemCtrlList; // 0x170
	private List<BooyahPassBaseItemData> m_FPBaseItemDataList; // 0x178
	private List<BooyahPassBaseItemData> m_PPBaseItemDataList; // 0x180
	private int m_BpDiscountSpriteWidth; // 0x188
	private int m_SaleBgWidth; // 0x18C

	// Methods

	// RVA: 0x1BE6F9C Offset: 0x1BE6F9C VA: 0x1BE6F9C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1BE7040 Offset: 0x1BE7040 VA: 0x1BE7040 Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x1BE70A0 Offset: 0x1BE70A0 VA: 0x1BE70A0 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x1BE70F8 Offset: 0x1BE70F8 VA: 0x1BE70F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1BE74E0 Offset: 0x1BE74E0 VA: 0x1BE74E0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1BE7634 Offset: 0x1BE7634 VA: 0x1BE7634
	private void ShowBigReward() { }

	// RVA: 0x1BE7750 Offset: 0x1BE7750 VA: 0x1BE7750 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1BE7DB8 Offset: 0x1BE7DB8 VA: 0x1BE7DB8 Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x1BE80B0 Offset: 0x1BE80B0 VA: 0x1BE80B0
	private void OnUnlockBtnClick() { }

	// RVA: 0x1BE8220 Offset: 0x1BE8220 VA: 0x1BE8220
	private void OnPreviewItem(uint baseItemIndex) { }

	// RVA: 0x1BE7D2C Offset: 0x1BE7D2C VA: 0x1BE7D2C
	private void RefreshView() { }

	// RVA: 0x1BE8478 Offset: 0x1BE8478 VA: 0x1BE8478
	private void RefreshBtnView() { }

	// RVA: 0x1BE7818 Offset: 0x1BE7818 VA: 0x1BE7818
	private void InitPreviewItemDataList() { }

	// RVA: 0x1BE90E4 Offset: 0x1BE90E4 VA: 0x1BE90E4
	private void OnDowloadFinished(ResultTextureInfo textureInfo) { }

	// RVA: 0x1BE8BF0 Offset: 0x1BE8BF0 VA: 0x1BE8BF0
	private void RefreshItemView() { }

	// RVA: 0x1BE91B8 Offset: 0x1BE91B8 VA: 0x1BE91B8 Slot: 119
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1BE92F0 Offset: 0x1BE92F0 VA: 0x1BE92F0 Slot: 120
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1BE9374 Offset: 0x1BE9374 VA: 0x1BE9374 Slot: 121
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1BE944C Offset: 0x1BE944C VA: 0x1BE944C Slot: 122
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1BE94B4 Offset: 0x1BE94B4 VA: 0x1BE94B4
	public void .ctor() { }

	// RVA: 0x1BE95DC Offset: 0x1BE95DC VA: 0x1BE95DC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1BE95E4 Offset: 0x1BE95E4 VA: 0x1BE95E4
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1BE95EC Offset: 0x1BE95EC VA: 0x1BE95EC
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x1BE95F4 Offset: 0x1BE95F4 VA: 0x1BE95F4
	public void <>iFixBaseProxy_OnHelpButtonClick() { }
}
