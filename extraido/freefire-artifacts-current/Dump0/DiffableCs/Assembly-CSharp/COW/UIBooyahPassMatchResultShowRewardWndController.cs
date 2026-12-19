// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIBooyahPassMatchResultShowRewardWndController : UIPopupWindowController, IEasyList // TypeDefIndex: 19879
{

	// Fields
	private UIBooyahPassMatchResultShowRewardWndView m_View; // 0xF0
	private UIModelBooyahPass m_ModelBooyahPass; // 0xF8
	private UIModelPrime m_ModelPrime; // 0x100
	private UIPrimePiggyBankNoticeController m_PiggyBankNotice; // 0x108
	private uint m_ShowGrade; // 0x110

	// Methods

	// RVA: 0x2DE6F08 Offset: 0x2DE6F08 VA: 0x2DE6F08
	public static ResourceID GetResourceID() { }

	// RVA: 0x2DE6FB4 Offset: 0x2DE6FB4 VA: 0x2DE6FB4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2DE7324 Offset: 0x2DE7324 VA: 0x2DE7324 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2DE7388 Offset: 0x2DE7388 VA: 0x2DE7388 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2DE73EC Offset: 0x2DE73EC VA: 0x2DE73EC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2DE64AC Offset: 0x2DE64AC VA: 0x2DE64AC
	public void SetViewData(uint showGrade) { }

	// RVA: 0x2DE7550 Offset: 0x2DE7550 VA: 0x2DE7550
	private void RefreshCurShowView() { }

	// RVA: 0x2DE7884 Offset: 0x2DE7884 VA: 0x2DE7884
	private void RefreshUnlcokView() { }

	// RVA: 0x2DE8458 Offset: 0x2DE8458 VA: 0x2DE8458
	private void RefreshPiggyBankNotice(bool paysWithGems) { }

	// RVA: 0x2DE8148 Offset: 0x2DE8148 VA: 0x2DE8148
	private void SetupDiamondSymbol() { }

	// RVA: 0x2DE7EB0 Offset: 0x2DE7EB0 VA: 0x2DE7EB0
	private void SetupPrimeDiamondSymbols() { }

	// RVA: 0x2DE7450 Offset: 0x2DE7450 VA: 0x2DE7450
	private void RefreshView() { }

	// RVA: 0x2DE8638 Offset: 0x2DE8638 VA: 0x2DE8638
	private void OnCancelBtnClick() { }

	// RVA: 0x2DE869C Offset: 0x2DE869C VA: 0x2DE869C
	private void OnPurchaseClick() { }

	// RVA: 0x2DE88C8 Offset: 0x2DE88C8 VA: 0x2DE88C8 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2DE89A8 Offset: 0x2DE89A8 VA: 0x2DE89A8 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2DE8A18 Offset: 0x2DE8A18 VA: 0x2DE8A18
	public void .ctor() { }

	// RVA: 0x2DE8A20 Offset: 0x2DE8A20 VA: 0x2DE8A20
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2DE8A28 Offset: 0x2DE8A28 VA: 0x2DE8A28
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2DE8A30 Offset: 0x2DE8A30 VA: 0x2DE8A30
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2DE8A38 Offset: 0x2DE8A38 VA: 0x2DE8A38
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
