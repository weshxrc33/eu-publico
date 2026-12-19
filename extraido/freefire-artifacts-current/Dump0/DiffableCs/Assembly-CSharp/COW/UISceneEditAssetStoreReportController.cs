// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UISceneEditAssetStoreReportController : UIPopupWindowController // TypeDefIndex: 18837
{

	// Fields
	public static readonly uint COMMONREPORT; // 0x0
	public static readonly uint OTHERREPORT; // 0x4
	private List<UISceneEditAssetStoreReportController.ReportToggleItem> m_CommonReportToggles; // 0xF0
	private List<UISceneEditAssetStoreReportController.ReportToggleItem> m_OtherReportToggles; // 0xF8
	private UISceneEditReportView m_View; // 0x100
	private UGCResourceShopMetaData m_MetaData; // 0x108
	private UIModelSceneEdit m_Model; // 0x110
	private SceneEditResourceShopManager m_Manager; // 0x118

	// Methods

	// RVA: 0x29115C4 Offset: 0x29115C4 VA: 0x29115C4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2911670 Offset: 0x2911670 VA: 0x2911670 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29121FC Offset: 0x29121FC VA: 0x29121FC
	public void SetUIData(UGCResourceShopMetaData metaData) { }

	// RVA: 0x2911AAC Offset: 0x2911AAC VA: 0x2911AAC
	private void InitToggles() { }

	// RVA: 0x291241C Offset: 0x291241C VA: 0x291241C
	private void OnToggleSelected(UISceneEditAssetStoreReportController.ReportToggleItem item) { }

	// RVA: 0x2912620 Offset: 0x2912620 VA: 0x2912620
	private void OnBtnConfirmClick() { }

	// RVA: 0x2912EC8 Offset: 0x2912EC8 VA: 0x2912EC8
	private void OnReportFinished() { }

	// RVA: 0x2912F94 Offset: 0x2912F94 VA: 0x2912F94
	public void .ctor() { }

	// RVA: 0x2913044 Offset: 0x2913044 VA: 0x2913044
	private static void .cctor() { }

	// RVA: 0x2913098 Offset: 0x2913098 VA: 0x2913098
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ReportToggleItem // TypeDefIndex: 18835
{

	// Fields
	public UICheckboxButton Toggle; // 0x10
	public AssetStoreReportConfig AssetStoreReportConfig; // 0x18

	// Methods

	// RVA: 0x29123D4 Offset: 0x29123D4 VA: 0x29123D4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 18836
{

	// Fields
	public UISceneEditAssetStoreReportController.ReportToggleItem item; // 0x10
	public UISceneEditAssetStoreReportController <>4__this; // 0x18

	// Methods

	// RVA: 0x29123CC Offset: 0x29123CC VA: 0x29123CC
	public void .ctor() { }

	// RVA: 0x29130A0 Offset: 0x29130A0 VA: 0x29130A0
	internal void <InitToggles>b__0() { }
}
