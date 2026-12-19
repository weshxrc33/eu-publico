// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaIchisNormalSwitchPoolKellyWndController : UIPopupWindowController // TypeDefIndex: 17129
{

	// Fields
	private const string LOC_KEY_POOL_GOOD = "T_54_ZT_ICHIS59";
	private const string LOC_KEY_NEXT_BOARD = "T_54_ZT_ICHIS65";
	private const string LOC_KEY_GUARANTEE_KEEP = "T_54_ZT_ICHIS66";
	private UIGachaIchisNormalSwitchPoolKellyWndView m_View; // 0xF0
	private UIModelIchis m_ModelIchis; // 0xF8
	private Action m_OnConfirm; // 0x100

	// Methods

	// RVA: 0x20C6A40 Offset: 0x20C6A40 VA: 0x20C6A40
	public static ResourceID GetResourceID() { }

	// RVA: 0x20C6AF4 Offset: 0x20C6AF4 VA: 0x20C6AF4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20C6EB8 Offset: 0x20C6EB8 VA: 0x20C6EB8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x20C6F2C Offset: 0x20C6F2C VA: 0x20C6F2C
	public void SetConfirmCallback(Action callback) { }

	// RVA: 0x20C6F9C Offset: 0x20C6F9C VA: 0x20C6F9C
	public void SetContentData(uint chestId, uint chestSubId) { }

	// RVA: 0x20C7158 Offset: 0x20C7158 VA: 0x20C7158
	private void SetLabelText(UILabel label, string locKey) { }

	// RVA: 0x20C727C Offset: 0x20C727C VA: 0x20C727C
	private void SetLabelVisible(UILabel label, bool visible) { }

	// RVA: 0x20C73B0 Offset: 0x20C73B0 VA: 0x20C73B0
	private void OnConfirmClick() { }

	// RVA: 0x20C7438 Offset: 0x20C7438 VA: 0x20C7438
	private void OnCancelClick() { }

	// RVA: 0x20C749C Offset: 0x20C749C VA: 0x20C749C
	public void .ctor() { }

	// RVA: 0x20C74A4 Offset: 0x20C74A4 VA: 0x20C74A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20C74AC Offset: 0x20C74AC VA: 0x20C74AC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
