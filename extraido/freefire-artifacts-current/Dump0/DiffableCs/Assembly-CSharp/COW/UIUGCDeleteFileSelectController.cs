// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIUGCDeleteFileSelectController : UIPopupWindowController // TypeDefIndex: 23685
{

	// Fields
	private UIUGCDeleteFileSelectView m_View; // 0xF0
	private bool m_SelectedLocal; // 0xF8
	private uint m_SelecetedSlot; // 0xFC
	private Action<bool> m_OnApplyCallBack; // 0x100

	// Methods

	// RVA: 0x408D934 Offset: 0x408D934 VA: 0x408D934
	public static ResourceID GetResourceID() { }

	// RVA: 0x408D9E0 Offset: 0x408D9E0 VA: 0x408D9E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x408DD60 Offset: 0x408DD60 VA: 0x408DD60
	public void SetUIData(uint selected, Action<bool> action) { }

	// RVA: 0x408DF40 Offset: 0x408DF40 VA: 0x408DF40
	private void OnBtnApplyClick() { }

	// RVA: 0x408DFC0 Offset: 0x408DFC0 VA: 0x408DFC0
	private void OnBtnPublishedClick() { }

	// RVA: 0x408E05C Offset: 0x408E05C VA: 0x408E05C
	private void OnBtnLocalClick() { }

	// RVA: 0x408E0FC Offset: 0x408E0FC VA: 0x408E0FC
	public void .ctor() { }

	// RVA: 0x408E104 Offset: 0x408E104 VA: 0x408E104
	public void <>iFixBaseProxy_OnUIInit() { }
}
