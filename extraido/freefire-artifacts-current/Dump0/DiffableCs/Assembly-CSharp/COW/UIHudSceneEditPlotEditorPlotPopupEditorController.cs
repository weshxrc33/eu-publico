// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudSceneEditPlotEditorPlotPopupEditorController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 18791
{

	// Fields
	private UIHudSceneEditPlotEditorPlotPopupEditorView m_View; // 0xF0
	private UIModelUGCPlotEdit m_Model; // 0xF8
	private List<UIHudSceneEditPlotEditorPlotPopupEditorPlotItemController> m_ItemControllers; // 0x100
	private int m_CurSelectPlotIndex; // 0x108
	private bool m_FieldNameInputFocused; // 0x10C

	// Properties
	private ANOEMAOLMFH m_CurSelectPlot { get; set; }

	// Methods

	// RVA: 0x28E4E28 Offset: 0x28E4E28 VA: 0x28E4E28
	private ANOEMAOLMFH get_m_CurSelectPlot() { }

	// RVA: 0x28E4EF8 Offset: 0x28E4EF8 VA: 0x28E4EF8
	private void set_m_CurSelectPlot(ANOEMAOLMFH value) { }

	// RVA: 0x28E518C Offset: 0x28E518C VA: 0x28E518C
	public static ResourceID GetResourceID() { }

	// RVA: 0x28E5238 Offset: 0x28E5238 VA: 0x28E5238 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28E5A14 Offset: 0x28E5A14 VA: 0x28E5A14 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x28E6084 Offset: 0x28E6084 VA: 0x28E6084
	private void RefreshViewData() { }

	// RVA: 0x28E5F24 Offset: 0x28E5F24 VA: 0x28E5F24
	private void RefreshEmpty() { }

	// RVA: 0x28E56EC Offset: 0x28E56EC VA: 0x28E56EC
	private void OnUIInitFieldPlotId() { }

	// RVA: 0x28E622C Offset: 0x28E622C VA: 0x28E622C
	private void OnRefreshViewDataFieldPlotId() { }

	// RVA: 0x28E5748 Offset: 0x28E5748 VA: 0x28E5748
	private void OnUIInitFieldName() { }

	// RVA: 0x28E62B0 Offset: 0x28E62B0 VA: 0x28E62B0
	private void OnRefreshViewDataFieldName() { }

	// RVA: 0x28E59B8 Offset: 0x28E59B8 VA: 0x28E59B8
	private void OnUIInitFieldTriggerType() { }

	// RVA: 0x28E6364 Offset: 0x28E6364 VA: 0x28E6364
	private void OnRefreshViewDataFieldTriggerType() { }

	// RVA: 0x28E63C0 Offset: 0x28E63C0 VA: 0x28E63C0
	private void OnBtnLeave() { }

	// RVA: 0x28E6424 Offset: 0x28E6424 VA: 0x28E6424
	private void OnBtnNewPlot() { }

	// RVA: 0x28E64A0 Offset: 0x28E64A0 VA: 0x28E64A0
	private void OnBtnOpen() { }

	// RVA: 0x28E6654 Offset: 0x28E6654 VA: 0x28E6654
	private void OnBtnCopy() { }

	// RVA: 0x28E66F4 Offset: 0x28E66F4 VA: 0x28E66F4
	private void OnBtnDelete() { }

	// RVA: 0x28E6944 Offset: 0x28E6944 VA: 0x28E6944
	private void OnFieldTriggerTypeBtnHelp() { }

	// RVA: 0x28E6B70 Offset: 0x28E6B70 VA: 0x28E6B70 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x28E6BFC Offset: 0x28E6BFC VA: 0x28E6BFC Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x28E5B00 Offset: 0x28E5B00 VA: 0x28E5B00
	private void RefreshPlots() { }

	// RVA: 0x28E505C Offset: 0x28E505C VA: 0x28E505C
	private void RefreshSelectedPlot() { }

	// RVA: 0x28E6D6C Offset: 0x28E6D6C VA: 0x28E6D6C
	private void RefreshPlotDisplay(ANOEMAOLMFH plot) { }

	// RVA: 0x28E7214 Offset: 0x28E7214 VA: 0x28E7214
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x28E72A0 Offset: 0x28E72A0 VA: 0x28E72A0
	private void <OnUIInitFieldName>b__15_0() { }

	[CompilerGenerated]
	// RVA: 0x28E7370 Offset: 0x28E7370 VA: 0x28E7370
	private void <OnUIInitFieldName>b__15_1() { }

	[CompilerGenerated]
	// RVA: 0x28E737C Offset: 0x28E737C VA: 0x28E737C
	private void <OnUIInitFieldName>b__15_2() { }

	[CompilerGenerated]
	// RVA: 0x28E76D8 Offset: 0x28E76D8 VA: 0x28E76D8
	private void <OnBtnDelete>b__23_0() { }

	// RVA: 0x28E7794 Offset: 0x28E7794 VA: 0x28E7794
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x28E779C Offset: 0x28E779C VA: 0x28E779C
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_0 // TypeDefIndex: 18790
{

	// Fields
	public UIHudSceneEditPlotEditorPlotPopupEditorPlotItemController controller; // 0x10
	public UIHudSceneEditPlotEditorPlotPopupEditorController <>4__this; // 0x18

	// Methods

	// RVA: 0x28E6EA0 Offset: 0x28E6EA0 VA: 0x28E6EA0
	public void .ctor() { }

	// RVA: 0x28E77A4 Offset: 0x28E77A4 VA: 0x28E77A4
	internal void <RefreshPlots>b__0() { }
}
