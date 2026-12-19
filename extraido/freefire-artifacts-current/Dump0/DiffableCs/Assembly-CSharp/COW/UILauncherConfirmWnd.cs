// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILauncherConfirmWnd : UIPopupWindowController // TypeDefIndex: 22442
{

	// Fields
	private UILauncherConfirmWndView m_View; // 0xF0
	private Action m_ConfirmAction; // 0xF8
	private Action m_CancelAction; // 0x100

	// Methods

	// RVA: 0x3ACF244 Offset: 0x3ACF244 VA: 0x3ACF244 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3ACF550 Offset: 0x3ACF550 VA: 0x3ACF550
	protected void OnCancelClick() { }

	// RVA: 0x3ACF5CC Offset: 0x3ACF5CC VA: 0x3ACF5CC
	private void OnConfirmClick() { }

	// RVA: 0x3ACF648 Offset: 0x3ACF648 VA: 0x3ACF648
	public void SetData(string text = "") { }

	// RVA: 0x3ACF6C4 Offset: 0x3ACF6C4 VA: 0x3ACF6C4
	public void SetOneTextOverflow(UILabel.Overflow overflow) { }

	// RVA: 0x3ACF740 Offset: 0x3ACF740 VA: 0x3ACF740
	public void SetTitle(string title) { }

	// RVA: 0x3ACF80C Offset: 0x3ACF80C VA: 0x3ACF80C
	public void ShowCancelButton() { }

	// RVA: 0x3ACF88C Offset: 0x3ACF88C VA: 0x3ACF88C
	public void SetConfirmBtnLabel(string key) { }

	// RVA: 0x3ACF958 Offset: 0x3ACF958 VA: 0x3ACF958
	public void SetCancelBtnLabel(string key) { }

	// RVA: 0x3ACFA24 Offset: 0x3ACFA24 VA: 0x3ACFA24
	public void SetConfirmCallback(Action action) { }

	// RVA: 0x3ACFA94 Offset: 0x3ACFA94 VA: 0x3ACFA94
	public void SetCancelCallback(Action action) { }

	// RVA: 0x3ACFB04 Offset: 0x3ACFB04 VA: 0x3ACFB04
	public void .ctor() { }

	// RVA: 0x3ACFB0C Offset: 0x3ACFB0C VA: 0x3ACFB0C
	public void <>iFixBaseProxy_OnUIInit() { }
}
