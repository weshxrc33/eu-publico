// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UICommonSettingContentController : UIBaseController // TypeDefIndex: 20234
{

	// Fields
	protected UICommonSettingContentView m_View; // 0xB0
	protected CommonSettingContentData m_Data; // 0xB8
	protected List<UICommonSettingItemBaseController> m_CtrlList; // 0xC0

	// Methods

	// RVA: 0x2FC0158 Offset: 0x2FC0158 VA: 0x2FC0158
	public static ResourceID GetResourceID() { }

	// RVA: 0x2FC0204 Offset: 0x2FC0204 VA: 0x2FC0204 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2FC0380 Offset: 0x2FC0380 VA: 0x2FC0380 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2FC03E4 Offset: 0x2FC03E4 VA: 0x2FC03E4
	public void SetViewData(CommonSettingContentData ContentData) { }

	// RVA: 0x2FC0DEC Offset: 0x2FC0DEC VA: 0x2FC0DEC Slot: 56
	protected virtual void UpdateWidgetBounds() { }

	// RVA: 0x2FC08C8 Offset: 0x2FC08C8 VA: 0x2FC08C8
	private void CreateItemController(CommonSettingItemDataBase itemData, int key) { }

	// RVA: 0x2FC0E48 Offset: 0x2FC0E48 VA: 0x2FC0E48
	public void RefreshData(CommonSettingContentData ContentData) { }

	// RVA: 0x2FC1068 Offset: 0x2FC1068 VA: 0x2FC1068
	public void RefreshContent() { }

	// RVA: 0x2FC13E0 Offset: 0x2FC13E0 VA: 0x2FC13E0
	public void RefreshTipsState() { }

	// RVA: 0x2FC1574 Offset: 0x2FC1574 VA: 0x2FC1574
	public UICommonSettingItemBaseController GetItemCtrlByType(int type) { }

	// RVA: 0x2FC16B0 Offset: 0x2FC16B0 VA: 0x2FC16B0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2FC1768 Offset: 0x2FC1768 VA: 0x2FC1768
	private void <SetViewData>b__6_0() { }

	// RVA: 0x2FC1950 Offset: 0x2FC1950 VA: 0x2FC1950
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2FC1958 Offset: 0x2FC1958 VA: 0x2FC1958
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 20233
{

	// Fields
	public int type; // 0x10

	// Methods

	// RVA: 0x2FC16A8 Offset: 0x2FC16A8 VA: 0x2FC16A8
	public void .ctor() { }

	// RVA: 0x2FC1960 Offset: 0x2FC1960 VA: 0x2FC1960
	internal bool <GetItemCtrlByType>b__0(UICommonSettingItemBaseController c) { }
}
