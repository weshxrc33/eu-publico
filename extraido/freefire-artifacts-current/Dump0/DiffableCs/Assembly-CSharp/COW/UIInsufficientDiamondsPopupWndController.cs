// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIInsufficientDiamondsPopupWndController : UIPopupWindowController // TypeDefIndex: 22396
{

	// Fields
	private UIInsufficientDiamondsPopupWndView m_View; // 0xF0
	private UINavigationUtil.UINavigationFrom m_From; // 0xF8
	private EInsufficientDiamondsGotoType m_Type; // 0xFC
	private int m_NeedGems; // 0x100
	private UIModelPayment m_ModelPayment; // 0x108
	private UIModelUGCCommerceIAP m_ModelUGCCommerceIAP; // 0x110
	private bool m_FromUGCExchange; // 0x118
	private Action<bool> m_OnUGCExchangeRestore; // 0x120
	private bool m_IsCloseByGoto; // 0x128

	// Methods

	// RVA: 0x3A9ECF8 Offset: 0x3A9ECF8 VA: 0x3A9ECF8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A9EDA4 Offset: 0x3A9EDA4 VA: 0x3A9EDA4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A9F0C4 Offset: 0x3A9F0C4 VA: 0x3A9F0C4
	public void SetViewData(UINavigationUtil.UINavigationFrom from, EInsufficientDiamondsGotoType type, int needGems, bool fromUGCExchange = false, Action<bool> onUGCExchangeRestore) { }

	// RVA: 0x3A9F1C0 Offset: 0x3A9F1C0 VA: 0x3A9F1C0
	private void RefreshView() { }

	// RVA: 0x3A9F220 Offset: 0x3A9F220 VA: 0x3A9F220
	private void RefreshInfo() { }

	// RVA: 0x3A9F98C Offset: 0x3A9F98C VA: 0x3A9F98C
	private void RefreshGrowthFundV2RebateLabel() { }

	// RVA: 0x3A9F610 Offset: 0x3A9F610 VA: 0x3A9F610
	private void RefreshNewBieBundleRebateLabel() { }

	// RVA: 0x3A9F4A8 Offset: 0x3A9F4A8 VA: 0x3A9F4A8
	private void RefreshCDN() { }

	// RVA: 0x3A9FC3C Offset: 0x3A9FC3C VA: 0x3A9FC3C
	private void OnIAPBundleBtnClick() { }

	// RVA: 0x3AA00EC Offset: 0x3AA00EC VA: 0x3AA00EC
	private void OnBundleBtnClick() { }

	// RVA: 0x3A9FE8C Offset: 0x3A9FE8C VA: 0x3A9FE8C
	private void OpenUGCPayment(UIPaymentController.Tab tab) { }

	// RVA: 0x3AA0384 Offset: 0x3AA0384 VA: 0x3AA0384 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3AA04A4 Offset: 0x3AA04A4 VA: 0x3AA04A4
	public void .ctor() { }

	// RVA: 0x3AA04AC Offset: 0x3AA04AC VA: 0x3AA04AC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3AA04B4 Offset: 0x3AA04B4 VA: 0x3AA04B4
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 22395
{

	// Fields
	public Action<bool> onUGCExchangeRestore; // 0x10

	// Methods

	// RVA: 0x3AA037C Offset: 0x3AA037C VA: 0x3AA037C
	public void .ctor() { }

	// RVA: 0x3AA04BC Offset: 0x3AA04BC VA: 0x3AA04BC
	internal void <OpenUGCPayment>b__0() { }
}
