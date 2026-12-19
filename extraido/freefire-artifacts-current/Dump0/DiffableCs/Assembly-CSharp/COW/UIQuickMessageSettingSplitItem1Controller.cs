// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIQuickMessageSettingSplitItem1Controller : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 23210
{

	// Fields
	private UIQuickMessageSettingSplitItem1View m_View; // 0xB0
	private UIQuickMessageSettingController m_ParentCtrl; // 0xB8
	private uint m_SplitLabelNormalColor; // 0xC0
	private uint m_SplitLabelHighLightColor; // 0xC4

	// Methods

	// RVA: 0x3E963E0 Offset: 0x3E963E0 VA: 0x3E963E0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E9648C Offset: 0x3E9648C VA: 0x3E9648C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E96628 Offset: 0x3E96628 VA: 0x3E96628 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x3E9675C Offset: 0x3E9675C VA: 0x3E9675C Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x3E9691C Offset: 0x3E9691C VA: 0x3E9691C Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x3E969B4 Offset: 0x3E969B4 VA: 0x3E969B4 Slot: 58
	public void SetTable2Visible(bool visible) { }

	[IDTag(1)]
	// RVA: 0x3E967EC Offset: 0x3E967EC VA: 0x3E967EC
	private void RefreshUI(object data) { }

	[IDTag(0)]
	// RVA: 0x3E96A4C Offset: 0x3E96A4C VA: 0x3E96A4C
	private void RefreshUI(SplitlineQuickChatData data) { }

	// RVA: 0x3E96D60 Offset: 0x3E96D60 VA: 0x3E96D60
	private void SetSplitLabelColor(EQuickChatMainTab maintab, uint groupId) { }

	// RVA: 0x3E96EBC Offset: 0x3E96EBC VA: 0x3E96EBC
	public void .ctor() { }

	// RVA: 0x3E96F5C Offset: 0x3E96F5C VA: 0x3E96F5C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E96F64 Offset: 0x3E96F64 VA: 0x3E96F64
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}
