// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIModeSettingAttributeController : UIPopupWindowController, IEasyList // TypeDefIndex: 18558
{

	// Fields
	private UIModeSettingAttributeView m_View; // 0xF0
	private HKGAMAIHOJG m_CurrentEntityAttributeData; // 0xF8
	private HKGAMAIHOJG[] m_EntityAttributeData; // 0x100
	private Transform[] m_TabTransRoot; // 0x108
	private string[] m_EntityEditorKey; // 0x110
	private bool mItemChildrenInit; // 0x118
	private UIModeSettingAttributeController.EEntityTypeTab m_CurrentTab; // 0x11C

	// Properties
	private int m_MaxAttributeCount { get; }

	// Methods

	// RVA: 0x27FA770 Offset: 0x27FA770 VA: 0x27FA770
	private int get_m_MaxAttributeCount() { }

	// RVA: 0x27FA84C Offset: 0x27FA84C VA: 0x27FA84C
	public static ResourceID GetResourceID() { }

	// RVA: 0x27FA8F8 Offset: 0x27FA8F8 VA: 0x27FA8F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27FB434 Offset: 0x27FB434 VA: 0x27FB434 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x27FB4E0 Offset: 0x27FB4E0 VA: 0x27FB4E0
	private void TutorialEditHandler() { }

	// RVA: 0x27FB334 Offset: 0x27FB334 VA: 0x27FB334
	private void UpdateEditBtnLabel() { }

	// RVA: 0x27FB108 Offset: 0x27FB108 VA: 0x27FB108
	private void UpdateAdvancedEditModeView() { }

	// RVA: 0x27FB664 Offset: 0x27FB664 VA: 0x27FB664
	private void OnBtnBlockEdit() { }

	// RVA: 0x27FB990 Offset: 0x27FB990 VA: 0x27FB990
	private void OnClickGlobalTab() { }

	// RVA: 0x27FBCC8 Offset: 0x27FBCC8 VA: 0x27FBCC8
	private void OnClickTeamTab() { }

	// RVA: 0x27FBD2C Offset: 0x27FBD2C VA: 0x27FBD2C
	private void OnPlayerTab() { }

	// RVA: 0x27FB9F4 Offset: 0x27FB9F4 VA: 0x27FB9F4
	private void RefreshTabView(UIModeSettingAttributeController.EEntityTypeTab tab) { }

	// RVA: 0x27FBF70 Offset: 0x27FBF70 VA: 0x27FBF70
	private void OnAddBtnClick() { }

	// RVA: 0x27FC2E4 Offset: 0x27FC2E4 VA: 0x27FC2E4
	private void OnConfirmClick() { }

	// RVA: 0x27FC558 Offset: 0x27FC558 VA: 0x27FC558
	private bool CheckVaild(out string reason) { }

	// RVA: 0x27FB87C Offset: 0x27FB87C VA: 0x27FB87C
	private string GetLogicEntityTypeByTab(UIModeSettingAttributeController.EEntityTypeTab tab) { }

	// RVA: 0x27FAFB4 Offset: 0x27FAFB4 VA: 0x27FAFB4
	private void SetEntityAttributeDate() { }

	// RVA: 0x27FBD90 Offset: 0x27FBD90 VA: 0x27FBD90
	private void RefreshAttributeListView() { }

	// RVA: 0x27FC818 Offset: 0x27FC818 VA: 0x27FC818 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x27FC888 Offset: 0x27FC888 VA: 0x27FC888 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x27FCD00 Offset: 0x27FCD00 VA: 0x27FCD00
	private void OnEnable() { }

	[IteratorStateMachine]
	// RVA: 0x27FCD70 Offset: 0x27FCD70 VA: 0x27FCD70
	private IEnumerator WaitOneFrameUpdateAnchors() { }

	// RVA: 0x27FCE4C Offset: 0x27FCE4C VA: 0x27FCE4C
	private void DeleteAttribute(UiHudSceneeditDelEntityAttributeContext ctx) { }

	// RVA: 0x27FCF74 Offset: 0x27FCF74 VA: 0x27FCF74
	public void .ctor() { }

	// RVA: 0x27FD088 Offset: 0x27FD088 VA: 0x27FD088
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x27FD090 Offset: 0x27FD090 VA: 0x27FD090
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EEntityTypeTab // TypeDefIndex: 18554
{

	// Fields
	public int value__; // 0x0
	public const UIModeSettingAttributeController.EEntityTypeTab Global = 0;
	public const UIModeSettingAttributeController.EEntityTypeTab Team = 1;
	public const UIModeSettingAttributeController.EEntityTypeTab Player = 2;
	public const UIModeSettingAttributeController.EEntityTypeTab Count = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 18555
{

	// Fields
	public UIModeSettingAttributeController <>4__this; // 0x10
	public int i; // 0x18

	// Methods

	// RVA: 0x27FC808 Offset: 0x27FC808 VA: 0x27FC808
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_1 // TypeDefIndex: 18556
{

	// Fields
	public string name; // 0x10
	public UIModeSettingAttributeController.<>c__DisplayClass23_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x27FC810 Offset: 0x27FC810 VA: 0x27FC810
	public void .ctor() { }

	// RVA: 0x27FD098 Offset: 0x27FD098 VA: 0x27FD098
	internal bool <CheckVaild>b__0(NEFHMBFIPBK data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitOneFrameUpdateAnchors>d__30 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18557
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIModeSettingAttributeController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x27FCE20 Offset: 0x27FCE20 VA: 0x27FCE20
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x27FD138 Offset: 0x27FD138 VA: 0x27FD138 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x27FD13C Offset: 0x27FD13C VA: 0x27FD13C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x27FD29C Offset: 0x27FD29C VA: 0x27FD29C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x27FD2A4 Offset: 0x27FD2A4 VA: 0x27FD2A4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x27FD2E4 Offset: 0x27FD2E4 VA: 0x27FD2E4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
