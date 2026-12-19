// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudAskPurchaseItemController : UIEasyListItemController // TypeDefIndex: 21110
{

	// Fields
	private UIHudAskPurchaseItemView m_View; // 0xC8
	private AskCSPurchaseInfo m_Info; // 0xD0
	private static Color ENABLE_COLOR; // 0x0
	private static Color DISABLE_COLOR; // 0x10

	// Methods

	// RVA: 0x33EEF14 Offset: 0x33EEF14 VA: 0x33EEF14 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33EF1D0 Offset: 0x33EF1D0 VA: 0x33EF1D0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x33EF300 Offset: 0x33EF300 VA: 0x33EF300
	public static ResourceID GetResourceID() { }

	// RVA: 0x33EF3AC Offset: 0x33EF3AC VA: 0x33EF3AC
	public void SetUIData(AskCSPurchaseInfo info) { }

	// RVA: 0x33F0008 Offset: 0x33F0008 VA: 0x33F0008
	private void RefreshLeadarboardTitle() { }

	// RVA: 0x33EF9D0 Offset: 0x33EF9D0 VA: 0x33EF9D0
	private void RefreshPayBtnStatus() { }

	// RVA: 0x33F0370 Offset: 0x33F0370 VA: 0x33F0370
	public void ClearData() { }

	// RVA: 0x33F03F4 Offset: 0x33F03F4 VA: 0x33F03F4
	private void OnClickPurchaseBtn() { }

	// RVA: 0x33F096C Offset: 0x33F096C VA: 0x33F096C
	private void OnCoinChange(int data) { }

	// RVA: 0x33F0A48 Offset: 0x33F0A48 VA: 0x33F0A48 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x33F05B8 Offset: 0x33F05B8 VA: 0x33F05B8
	private bool CheckMushroomCanBuy() { }

	// RVA: 0x33F0B34 Offset: 0x33F0B34 VA: 0x33F0B34
	public void .ctor() { }

	// RVA: 0x33F0B3C Offset: 0x33F0B3C VA: 0x33F0B3C
	private static void .cctor() { }

	// RVA: 0x33F0BBC Offset: 0x33F0BBC VA: 0x33F0BBC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33F0BC4 Offset: 0x33F0BC4 VA: 0x33F0BC4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
