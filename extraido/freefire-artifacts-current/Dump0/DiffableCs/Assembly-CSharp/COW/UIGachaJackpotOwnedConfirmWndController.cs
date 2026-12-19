// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaJackpotOwnedConfirmWndController : UIPopupWindowController // TypeDefIndex: 20905
{

	// Fields
	private const string TITLE_KEY = "TXT_MALL_PURCHASE_CONFIRM";
	private UIGachaJackpotOwnedConfirmWndView m_View; // 0xF0
	private Action m_OnConfirm; // 0xF8
	private Action m_OnSkipToday; // 0x100

	// Methods

	// RVA: 0x32E0FA4 Offset: 0x32E0FA4 VA: 0x32E0FA4
	public static ResourceID GetResourceID() { }

	// RVA: 0x32E1058 Offset: 0x32E1058 VA: 0x32E1058 Slot: 58
	public override string CustomTitle() { }

	// RVA: 0x32E10E0 Offset: 0x32E10E0 VA: 0x32E10E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32E1408 Offset: 0x32E1408 VA: 0x32E1408
	public void SetData(string contentKey, string confirmButtonTextKey, Action onConfirm, Action onSkipToday) { }

	// RVA: 0x32E1568 Offset: 0x32E1568 VA: 0x32E1568
	private void OnBuyBtnClick() { }

	// RVA: 0x32E1600 Offset: 0x32E1600 VA: 0x32E1600
	private void OnCancelBtnClick() { }

	// RVA: 0x32E1674 Offset: 0x32E1674 VA: 0x32E1674 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x32E172C Offset: 0x32E172C VA: 0x32E172C
	public void .ctor() { }

	// RVA: 0x32E1734 Offset: 0x32E1734 VA: 0x32E1734
	public string <>iFixBaseProxy_CustomTitle() { }

	// RVA: 0x32E1780 Offset: 0x32E1780 VA: 0x32E1780
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x32E1788 Offset: 0x32E1788 VA: 0x32E1788
	public void <>iFixBaseProxy_OnUIClose() { }
}
