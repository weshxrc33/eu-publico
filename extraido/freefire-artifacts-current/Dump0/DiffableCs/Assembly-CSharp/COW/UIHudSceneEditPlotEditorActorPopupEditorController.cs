// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudSceneEditPlotEditorActorPopupEditorController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 18759
{

	// Fields
	private UIHudSceneEditPlotEditorActorPopupEditorView m_View; // 0xF0
	private UIModelUGCPlotEdit m_Model; // 0xF8
	private List<UIHudSceneEditPlotEditorActorPopupEditorActorItemController> m_ActorItemControllers; // 0x100
	private bool m_FieldActorNameInputFocused; // 0x108
	private List<UIHudSceneEditPlotEditorActorPopupEditorActorIconItemController> m_IconControllers; // 0x110

	// Properties
	public PFBDBEJNDOL m_CurSelectActor { get; set; }
	public int m_CurSelectActorIndex { get; }

	// Methods

	// RVA: 0x28D0258 Offset: 0x28D0258 VA: 0x28D0258
	public PFBDBEJNDOL get_m_CurSelectActor() { }

	// RVA: 0x28D02C0 Offset: 0x28D02C0 VA: 0x28D02C0
	public void set_m_CurSelectActor(PFBDBEJNDOL value) { }

	// RVA: 0x28D0334 Offset: 0x28D0334 VA: 0x28D0334
	public int get_m_CurSelectActorIndex() { }

	// RVA: 0x28D0488 Offset: 0x28D0488 VA: 0x28D0488
	public static ResourceID GetResourceID() { }

	// RVA: 0x28D0534 Offset: 0x28D0534 VA: 0x28D0534 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28D0888 Offset: 0x28D0888 VA: 0x28D0888 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x28D16BC Offset: 0x28D16BC VA: 0x28D16BC
	private void RefreshViewData() { }

	// RVA: 0x28D155C Offset: 0x28D155C VA: 0x28D155C
	private void RefreshEmpty() { }

	// RVA: 0x28D1B20 Offset: 0x28D1B20 VA: 0x28D1B20 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x28D1BAC Offset: 0x28D1BAC VA: 0x28D1BAC Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x28D1C9C Offset: 0x28D1C9C VA: 0x28D1C9C
	private void OnBtnLeaveClick() { }

	// RVA: 0x28D1D00 Offset: 0x28D1D00 VA: 0x28D1D00
	private void OnBtnNewActorClick() { }

	// RVA: 0x28D1DD0 Offset: 0x28D1DD0 VA: 0x28D1DD0
	private void OnBtnDeleteClick() { }

	// RVA: 0x28D09E0 Offset: 0x28D09E0 VA: 0x28D09E0
	private void OnUIInitFieldActorName() { }

	// RVA: 0x28D1844 Offset: 0x28D1844 VA: 0x28D1844
	private void OnRefreshViewDataFieldActorName() { }

	// RVA: 0x28D0C50 Offset: 0x28D0C50 VA: 0x28D0C50
	private void OnUIInitFieldActorIcon() { }

	// RVA: 0x28D1938 Offset: 0x28D1938 VA: 0x28D1938
	private void OnRefreshViewDataFieldActorIcon(bool recenter = false) { }

	// RVA: 0x28D0FF4 Offset: 0x28D0FF4 VA: 0x28D0FF4
	private void RefreshActorData() { }

	// RVA: 0x28D13AC Offset: 0x28D13AC VA: 0x28D13AC
	private void RefreshSelectedActor() { }

	// RVA: 0x28D2144 Offset: 0x28D2144 VA: 0x28D2144
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x28D2224 Offset: 0x28D2224 VA: 0x28D2224
	private void <OnUIInitFieldActorName>b__19_0() { }

	[CompilerGenerated]
	// RVA: 0x28D22F4 Offset: 0x28D22F4 VA: 0x28D22F4
	private void <OnUIInitFieldActorName>b__19_1() { }

	[CompilerGenerated]
	// RVA: 0x28D2300 Offset: 0x28D2300 VA: 0x28D2300
	private void <OnUIInitFieldActorName>b__19_2() { }

	// RVA: 0x28D25BC Offset: 0x28D25BC VA: 0x28D25BC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x28D25C4 Offset: 0x28D25C4 VA: 0x28D25C4
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 18757
{

	// Fields
	public UIHudSceneEditPlotEditorActorPopupEditorActorIconItemController controller; // 0x10
	public UIHudSceneEditPlotEditorActorPopupEditorController <>4__this; // 0x18

	// Methods

	// RVA: 0x28D2134 Offset: 0x28D2134 VA: 0x28D2134
	public void .ctor() { }

	// RVA: 0x28D25CC Offset: 0x28D25CC VA: 0x28D25CC
	internal void <OnUIInitFieldActorIcon>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 18758
{

	// Fields
	public UIHudSceneEditPlotEditorActorPopupEditorActorItemController controller; // 0x10

	// Methods

	// RVA: 0x28D213C Offset: 0x28D213C VA: 0x28D213C
	public void .ctor() { }

	// RVA: 0x28D2858 Offset: 0x28D2858 VA: 0x28D2858
	internal void <RefreshActorData>b__0() { }
}
