// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIBooyahPassPurchaseRewardTipsWndController : UIPopupWindowController, IEasyList // TypeDefIndex: 19893
{

	// Fields
	private UIBooyahPassPurchaseRewardTipsWndView m_View; // 0xF0
	private UIModelBooyahPass m_ModelBooyahPass; // 0xF8
	private const uint PURCHASE_PP_REWARD_SHOW_COUNT = 10;
	public ulong m_StartShowTime; // 0x100

	// Methods

	// RVA: 0x2E12E38 Offset: 0x2E12E38 VA: 0x2E12E38
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E12EE4 Offset: 0x2E12EE4 VA: 0x2E12EE4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E13578 Offset: 0x2E13578 VA: 0x2E13578 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2E135DC Offset: 0x2E135DC VA: 0x2E135DC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2E13754 Offset: 0x2E13754 VA: 0x2E13754 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2E13258 Offset: 0x2E13258 VA: 0x2E13258
	private void RefreshView() { }

	// RVA: 0x2E137B8 Offset: 0x2E137B8 VA: 0x2E137B8
	public bool CheckSequenceEqual(List<BaseItemInfo> imediateBaseItemInfoList, List<BaseItemInfo> futureBaseItemInfoList) { }

	// RVA: 0x2E138FC Offset: 0x2E138FC VA: 0x2E138FC
	public void SetViewData() { }

	// RVA: 0x2E13958 Offset: 0x2E13958 VA: 0x2E13958
	private void OnCancelBtnClick() { }

	// RVA: 0x2E139BC Offset: 0x2E139BC VA: 0x2E139BC
	private void OnPurchaseClick() { }

	// RVA: 0x2E13B4C Offset: 0x2E13B4C VA: 0x2E13B4C Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2E13C2C Offset: 0x2E13C2C VA: 0x2E13C2C Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2E13C9C Offset: 0x2E13C9C VA: 0x2E13C9C
	public void .ctor() { }

	// RVA: 0x2E13CA4 Offset: 0x2E13CA4 VA: 0x2E13CA4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E13CAC Offset: 0x2E13CAC VA: 0x2E13CAC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2E13CB4 Offset: 0x2E13CB4 VA: 0x2E13CB4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2E13CBC Offset: 0x2E13CBC VA: 0x2E13CBC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
