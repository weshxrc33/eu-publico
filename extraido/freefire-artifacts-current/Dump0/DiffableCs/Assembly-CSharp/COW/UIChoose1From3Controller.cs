// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChoose1From3Controller : UIPreviewPopUpWindowController, IUIModelDataChangeObserver // TypeDefIndex: 20014
{

	// Fields
	private UIModelIAPBundle m_ModelBundle; // 0x118
	private UIModelActivity m_ModelActivity; // 0x120
	private UIModelMall m_ModelMall; // 0x128
	private UIChoose1From3View m_View; // 0x130
	private UIRoot m_UIRoot; // 0x138
	private uint m_ItemID; // 0x140
	private List<UIChoose1From3ItemController> m_Items; // 0x148
	private Transform[] m_ItemRoots; // 0x150
	private OptionalBundleShowData m_CurData; // 0x158
	private uint m_BundleID; // 0x160

	// Methods

	// RVA: 0x2EB43E4 Offset: 0x2EB43E4 VA: 0x2EB43E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2EB4490 Offset: 0x2EB4490 VA: 0x2EB4490 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2EB514C Offset: 0x2EB514C VA: 0x2EB514C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2EB5244 Offset: 0x2EB5244 VA: 0x2EB5244
	public void OnClickRecharge() { }

	// RVA: 0x2EB52F8 Offset: 0x2EB52F8 VA: 0x2EB52F8
	public void OnClickClaim() { }

	// RVA: 0x2EB4A14 Offset: 0x2EB4A14 VA: 0x2EB4A14
	private void UpdateView() { }

	// RVA: 0x2EB5700 Offset: 0x2EB5700 VA: 0x2EB5700
	private void SetItemID(OptionalBundleShowData data) { }

	// RVA: 0x2EB5A8C Offset: 0x2EB5A8C VA: 0x2EB5A8C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2EB59C0 Offset: 0x2EB59C0 VA: 0x2EB59C0
	private void ShowPreview() { }

	// RVA: 0x2EB5B50 Offset: 0x2EB5B50 VA: 0x2EB5B50
	private void SetPreviewInfo() { }

	// RVA: 0x2EB5C8C Offset: 0x2EB5C8C VA: 0x2EB5C8C Slot: 113
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2EB5F94 Offset: 0x2EB5F94 VA: 0x2EB5F94 Slot: 114
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2EB6050 Offset: 0x2EB6050 VA: 0x2EB6050
	private void OnCountDownEnd() { }

	// RVA: 0x2EB611C Offset: 0x2EB611C VA: 0x2EB611C Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x2EB617C Offset: 0x2EB617C VA: 0x2EB617C Slot: 94
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x2EB61E4 Offset: 0x2EB61E4 VA: 0x2EB61E4
	public void .ctor() { }

	// RVA: 0x2EB6270 Offset: 0x2EB6270 VA: 0x2EB6270
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2EB6278 Offset: 0x2EB6278 VA: 0x2EB6278
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2EB6280 Offset: 0x2EB6280 VA: 0x2EB6280
	public void <>iFixBaseProxy_OnUIOpen() { }
}
