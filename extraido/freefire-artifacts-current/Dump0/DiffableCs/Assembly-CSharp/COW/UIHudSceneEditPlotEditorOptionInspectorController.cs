// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudSceneEditPlotEditorOptionInspectorController : UIBaseController // TypeDefIndex: 18788
{

	// Fields
	private UIHudSceneEditPlotEditorOptionInspectorView m_View; // 0xB0
	private UIModelUGCPlotEdit m_Model; // 0xB8
	private UIHudSceneEditPlotEditorDropdownController m_IndexDropdown; // 0xC0
	private UIHudSceneEditPlotEditorDropdownController m_TurnToDropdown; // 0xC8
	private UIHudSceneEditPlotEditorDropdownController m_TurnToIdDropdown; // 0xD0

	// Properties
	private OPOPPDBALIF m_CurSelectDialogue { get; set; }
	private int m_CurSelectDialogueIndex { get; }
	private GLAEBKCBONP m_CurSelectOption { get; set; }
	private int m_CurSelectOptionIndex { get; }

	// Methods

	// RVA: 0x28E1590 Offset: 0x28E1590 VA: 0x28E1590
	private OPOPPDBALIF get_m_CurSelectDialogue() { }

	// RVA: 0x28E15F8 Offset: 0x28E15F8 VA: 0x28E15F8
	private void set_m_CurSelectDialogue(OPOPPDBALIF value) { }

	// RVA: 0x28E166C Offset: 0x28E166C VA: 0x28E166C
	private int get_m_CurSelectDialogueIndex() { }

	// RVA: 0x28E17E0 Offset: 0x28E17E0 VA: 0x28E17E0
	private GLAEBKCBONP get_m_CurSelectOption() { }

	// RVA: 0x28E1848 Offset: 0x28E1848 VA: 0x28E1848
	private void set_m_CurSelectOption(GLAEBKCBONP value) { }

	// RVA: 0x28E18BC Offset: 0x28E18BC VA: 0x28E18BC
	private int get_m_CurSelectOptionIndex() { }

	// RVA: 0x28E19F0 Offset: 0x28E19F0 VA: 0x28E19F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x28E1A9C Offset: 0x28E1A9C VA: 0x28E1A9C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28E278C Offset: 0x28E278C VA: 0x28E278C
	public void RefreshViewData() { }

	// RVA: 0x28E33D0 Offset: 0x28E33D0 VA: 0x28E33D0
	private void OnBtnDeleteClick() { }

	// RVA: 0x28E1D4C Offset: 0x28E1D4C VA: 0x28E1D4C
	private void OnUIInitFieldOptionId() { }

	// RVA: 0x28E2888 Offset: 0x28E2888 VA: 0x28E2888
	private void OnRefreshViewDataFieldOptionId() { }

	// RVA: 0x28E1DFC Offset: 0x28E1DFC VA: 0x28E1DFC
	private void OnUIInitFieldIndex() { }

	// RVA: 0x28E294C Offset: 0x28E294C VA: 0x28E294C
	private void OnRefreshViewDataFieldIndex() { }

	// RVA: 0x28E1FA4 Offset: 0x28E1FA4 VA: 0x28E1FA4
	private void OnUIInitFieldOptionContent() { }

	// RVA: 0x28E2A38 Offset: 0x28E2A38 VA: 0x28E2A38
	private void OnRefreshViewDataFieldOptionContent() { }

	// RVA: 0x28E2174 Offset: 0x28E2174 VA: 0x28E2174
	private void OnUIInitFieldTurnTo() { }

	// RVA: 0x28E2BBC Offset: 0x28E2BBC VA: 0x28E2BBC
	private void OnRefreshViewDataFieldTurnTo() { }

	// RVA: 0x28E24B8 Offset: 0x28E24B8 VA: 0x28E24B8
	private void OnUIInitFieldTurnToId() { }

	// RVA: 0x28E2E90 Offset: 0x28E2E90 VA: 0x28E2E90
	private void OnRefreshViewDataFieldTurnToId() { }

	// RVA: 0x28E2660 Offset: 0x28E2660 VA: 0x28E2660
	private void OnUIInitFieldTriggerName() { }

	// RVA: 0x28E330C Offset: 0x28E330C VA: 0x28E330C
	private void OnRefreshViewDataFieldTriggerName() { }

	// RVA: 0x28E34F0 Offset: 0x28E34F0 VA: 0x28E34F0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x28E3578 Offset: 0x28E3578 VA: 0x28E3578
	private void <OnUIInitFieldIndex>b__19_0() { }

	[CompilerGenerated]
	// RVA: 0x28E372C Offset: 0x28E372C VA: 0x28E372C
	private void <OnUIInitFieldOptionContent>b__21_1() { }

	[CompilerGenerated]
	// RVA: 0x28E3914 Offset: 0x28E3914 VA: 0x28E3914
	private void <OnUIInitFieldOptionContent>b__21_0() { }

	[CompilerGenerated]
	// RVA: 0x28E39E8 Offset: 0x28E39E8 VA: 0x28E39E8
	private void <OnUIInitFieldTurnTo>b__24_0() { }

	[CompilerGenerated]
	// RVA: 0x28E3B50 Offset: 0x28E3B50 VA: 0x28E3B50
	private void <OnUIInitFieldTurnTo>b__24_1() { }

	[CompilerGenerated]
	// RVA: 0x28E3CBC Offset: 0x28E3CBC VA: 0x28E3CBC
	private void <OnUIInitFieldTurnTo>b__24_2() { }

	[CompilerGenerated]
	// RVA: 0x28E3E28 Offset: 0x28E3E28 VA: 0x28E3E28
	private void <OnUIInitFieldTurnTo>b__24_3() { }

	[CompilerGenerated]
	// RVA: 0x28E3F94 Offset: 0x28E3F94 VA: 0x28E3F94
	private void <OnUIInitFieldTurnToId>b__27_0() { }

	[CompilerGenerated]
	// RVA: 0x28E4364 Offset: 0x28E4364 VA: 0x28E4364
	private void <OnUIInitFieldTriggerName>b__29_0() { }

	// RVA: 0x28E44B0 Offset: 0x28E44B0 VA: 0x28E44B0
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 18784
{

	// Fields
	public int index; // 0x10
	public UIHudSceneEditPlotEditorOptionInspectorController <>4__this; // 0x18

	// Methods

	// RVA: 0x28E3724 Offset: 0x28E3724 VA: 0x28E3724
	public void .ctor() { }

	// RVA: 0x28E44B8 Offset: 0x28E44B8 VA: 0x28E44B8
	internal void <OnUIInitFieldIndex>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_0 // TypeDefIndex: 18785
{

	// Fields
	public UIModelUGCPlotEdit model; // 0x10
	public UIHudSceneEditPlotEditorOptionInspectorController <>4__this; // 0x18

	// Methods

	// RVA: 0x28E434C Offset: 0x28E434C VA: 0x28E434C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_1 // TypeDefIndex: 18786
{

	// Fields
	public ANOEMAOLMFH plot; // 0x10
	public UIHudSceneEditPlotEditorOptionInspectorController.<>c__DisplayClass27_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x28E4354 Offset: 0x28E4354 VA: 0x28E4354
	public void .ctor() { }

	// RVA: 0x28E45AC Offset: 0x28E45AC VA: 0x28E45AC
	internal void <OnUIInitFieldTurnToId>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_2 // TypeDefIndex: 18787
{

	// Fields
	public int index; // 0x10
	public UIHudSceneEditPlotEditorOptionInspectorController.<>c__DisplayClass27_0 CS$<>8__locals2; // 0x18

	// Methods

	// RVA: 0x28E435C Offset: 0x28E435C VA: 0x28E435C
	public void .ctor() { }

	// RVA: 0x28E4710 Offset: 0x28E4710 VA: 0x28E4710
	internal void <OnUIInitFieldTurnToId>b__2() { }
}
