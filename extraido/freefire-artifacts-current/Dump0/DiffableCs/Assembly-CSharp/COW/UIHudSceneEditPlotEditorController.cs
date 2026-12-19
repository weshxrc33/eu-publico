// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudSceneEditPlotEditorController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 18765
{

	// Fields
	private UIHudSceneEditPlotEditorView m_View; // 0xF0
	private UIModelUGCPlotEdit m_Model; // 0xF8
	private UIHudSceneEditPlotEditorController.EState m_CurState; // 0x100
	private List<UIHudSceneEditPlotEditorPlotItemController> m_PlotItemControllers; // 0x108
	private List<UIHudSceneEditPlotEditorDialogueItemController> m_DialogueItemControllers; // 0x110
	private UIHudSceneEditPlotEditorDialogueInspectorController m_DialogueInspectorController; // 0x118
	private UIHudSceneEditPlotEditorOptionInspectorController m_OptionInspectorController; // 0x120
	private UIHudSceneEditPlotEditorDropdownController m_DialogueListPlotDropdownController; // 0x128

	// Properties
	private ANOEMAOLMFH m_CurSelectPlot { get; set; }
	private int m_CurSelectPlotIndex { get; }
	private OPOPPDBALIF m_CurSelectDialogue { get; set; }
	private int m_CurSelectDialogueIndex { get; }

	// Methods

	// RVA: 0x28D28F8 Offset: 0x28D28F8 VA: 0x28D28F8
	private ANOEMAOLMFH get_m_CurSelectPlot() { }

	// RVA: 0x28D2960 Offset: 0x28D2960 VA: 0x28D2960
	private void set_m_CurSelectPlot(ANOEMAOLMFH value) { }

	// RVA: 0x28D29D4 Offset: 0x28D29D4 VA: 0x28D29D4
	private int get_m_CurSelectPlotIndex() { }

	// RVA: 0x28D2B14 Offset: 0x28D2B14 VA: 0x28D2B14
	private OPOPPDBALIF get_m_CurSelectDialogue() { }

	// RVA: 0x28D2B7C Offset: 0x28D2B7C VA: 0x28D2B7C
	private void set_m_CurSelectDialogue(OPOPPDBALIF value) { }

	// RVA: 0x28D2BF0 Offset: 0x28D2BF0 VA: 0x28D2BF0
	private int get_m_CurSelectDialogueIndex() { }

	// RVA: 0x28D2D64 Offset: 0x28D2D64 VA: 0x28D2D64
	public static ResourceID GetResourceID() { }

	// RVA: 0x28D2E10 Offset: 0x28D2E10 VA: 0x28D2E10 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28D3488 Offset: 0x28D3488 VA: 0x28D3488 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x28D469C Offset: 0x28D469C VA: 0x28D469C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x28D4800 Offset: 0x28D4800 VA: 0x28D4800
	private void TurnToState(UIHudSceneEditPlotEditorController.EState state) { }

	// RVA: 0x28D32B4 Offset: 0x28D32B4 VA: 0x28D32B4
	private void InitDialogueListPlotDropdown() { }

	// RVA: 0x28D5618 Offset: 0x28D5618 VA: 0x28D5618 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x28D56A4 Offset: 0x28D56A4 VA: 0x28D56A4 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x28D5CF8 Offset: 0x28D5CF8 VA: 0x28D5CF8
	private void OnBtnLeaveClick() { }

	// RVA: 0x28D5D6C Offset: 0x28D5D6C VA: 0x28D5D6C
	private void OnBtnReturnClick() { }

	// RVA: 0x28D5DD0 Offset: 0x28D5DD0 VA: 0x28D5DD0
	private void OnBtnNewPlotClick() { }

	// RVA: 0x28D5E90 Offset: 0x28D5E90 VA: 0x28D5E90
	private void OnDialogueListBtnEditPlotClick() { }

	// RVA: 0x28D5FA8 Offset: 0x28D5FA8 VA: 0x28D5FA8
	private void OnDialogueListBtnEditActorClick() { }

	// RVA: 0x28D60C0 Offset: 0x28D60C0 VA: 0x28D60C0
	private void OnBtnPlotPopupClick() { }

	// RVA: 0x28D3760 Offset: 0x28D3760 VA: 0x28D3760
	private void RefreshPlots() { }

	// RVA: 0x28D3CA8 Offset: 0x28D3CA8 VA: 0x28D3CA8
	private void RefreshSelectedPlot() { }

	// RVA: 0x28D5B9C Offset: 0x28D5B9C VA: 0x28D5B9C
	private void RefreshPlotDisplay(ANOEMAOLMFH plot) { }

	// RVA: 0x28D3E98 Offset: 0x28D3E98 VA: 0x28D3E98
	private void RefreshDialogues() { }

	// RVA: 0x28D540C Offset: 0x28D540C VA: 0x28D540C
	public void RefreshSelectedDialogue(bool recenter = false) { }

	// RVA: 0x28D453C Offset: 0x28D453C VA: 0x28D453C
	public void RefreshEmpty() { }

	// RVA: 0x28D61E8 Offset: 0x28D61E8 VA: 0x28D61E8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x28D62C8 Offset: 0x28D62C8 VA: 0x28D62C8
	private void <TurnToState>b__23_2() { }

	[CompilerGenerated]
	// RVA: 0x28D6390 Offset: 0x28D6390 VA: 0x28D6390
	private void <TurnToState>b__23_3() { }

	[CompilerGenerated]
	// RVA: 0x28D6458 Offset: 0x28D6458 VA: 0x28D6458
	private void <TurnToState>b__23_4() { }

	[CompilerGenerated]
	// RVA: 0x28D6528 Offset: 0x28D6528 VA: 0x28D6528
	private void <TurnToState>b__23_0() { }

	[CompilerGenerated]
	// RVA: 0x28D66B0 Offset: 0x28D66B0 VA: 0x28D66B0
	private void <TurnToState>b__23_5() { }

	[CompilerGenerated]
	// RVA: 0x28D6780 Offset: 0x28D6780 VA: 0x28D6780
	private void <TurnToState>b__23_1() { }

	// RVA: 0x28D6904 Offset: 0x28D6904 VA: 0x28D6904
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x28D690C Offset: 0x28D690C VA: 0x28D690C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x28D6914 Offset: 0x28D6914 VA: 0x28D6914
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EState // TypeDefIndex: 18760
{

	// Fields
	public int value__; // 0x0
	public const UIHudSceneEditPlotEditorController.EState EditPlot = 0;
	public const UIHudSceneEditPlotEditorController.EState EditDialogue = 1;
	public const UIHudSceneEditPlotEditorController.EState EditOption = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 18761
{

	// Fields
	public UIHudSceneEditPlotEditorDropdownController dropdown; // 0x10
	public UIModelUGCPlotEdit model; // 0x18

	// Methods

	// RVA: 0x28D5610 Offset: 0x28D5610 VA: 0x28D5610
	public void .ctor() { }

	// RVA: 0x28D691C Offset: 0x28D691C VA: 0x28D691C
	internal void <InitDialogueListPlotDropdown>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_1 // TypeDefIndex: 18762
{

	// Fields
	public ANOEMAOLMFH plot; // 0x10
	public UIHudSceneEditPlotEditorController.<>c__DisplayClass24_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x28D6AB8 Offset: 0x28D6AB8 VA: 0x28D6AB8
	public void .ctor() { }

	// RVA: 0x28D6AC0 Offset: 0x28D6AC0 VA: 0x28D6AC0
	internal void <InitDialogueListPlotDropdown>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass33_0 // TypeDefIndex: 18763
{

	// Fields
	public UIHudSceneEditPlotEditorPlotItemController controller; // 0x10

	// Methods

	// RVA: 0x28D61D8 Offset: 0x28D61D8 VA: 0x28D61D8
	public void .ctor() { }

	// RVA: 0x28D6C44 Offset: 0x28D6C44 VA: 0x28D6C44
	internal void <RefreshPlots>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass36_0 // TypeDefIndex: 18764
{

	// Fields
	public UIHudSceneEditPlotEditorDialogueItemController controller; // 0x10
	public UIHudSceneEditPlotEditorController <>4__this; // 0x18

	// Methods

	// RVA: 0x28D61E0 Offset: 0x28D61E0 VA: 0x28D61E0
	public void .ctor() { }

	// RVA: 0x28D6CE4 Offset: 0x28D6CE4 VA: 0x28D6CE4
	internal void <RefreshDialogues>b__0() { }
}
