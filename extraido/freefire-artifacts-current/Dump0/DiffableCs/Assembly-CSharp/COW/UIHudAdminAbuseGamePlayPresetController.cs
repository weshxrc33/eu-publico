// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseGamePlayPresetController : UIHudAdminAbuseGamePlaySubPanelBase, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 15748
{

	// Fields
	private const string ExecutionSuccessTipKey = "T_56_D_ADMINABUSE_TIP30";
	private const string PresetUnavailableTipKey = "T_56_D_ADMINABUSE_TIP31";
	private UIHudAdminAbuseGamePlayPresetView m_View; // 0xB0
	private readonly List<JBLCLFCNFAK> m_RecommendPresets; // 0xB8
	private readonly List<UIHudAdminAbuseGamePlayPresetItemController> m_RecommendItems; // 0xC0
	private UIHudAdminAbuseGamePlayPresetItemController m_SelectedItem; // 0xC8
	private JBLCLFCNFAK m_SelectedPreset; // 0xD0
	private bool m_RecommendInited; // 0xD8
	private Coroutine m_ExecutionAnimationCoroutine; // 0xE0
	private float m_RefreshAnimationEndTime; // 0xE8
	private string m_ExecutionTargetPlayerName; // 0xF0
	private readonly List<NJNJIKMMBGK> m_SavedPresets; // 0xF8
	private int m_SelectedSavedIndex; // 0x100
	private bool m_SavedRefreshPending; // 0x104
	private UIHudAdminAbuseGamePlayPresetController.EExecutionResultSource m_ExecutionResultSource; // 0x108

	// Properties
	public JBLCLFCNFAK SelectedPreset { get; }

	// Methods

	// RVA: 0x1A983CC Offset: 0x1A983CC VA: 0x1A983CC
	public JBLCLFCNFAK get_SelectedPreset() { }

	// RVA: 0x1A98424 Offset: 0x1A98424 VA: 0x1A98424
	public static ResourceID GetResourceID() { }

	// RVA: 0x1A984D0 Offset: 0x1A984D0 VA: 0x1A984D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1A98D8C Offset: 0x1A98D8C VA: 0x1A98D8C
	private void OnCabinWaitingEnd() { }

	// RVA: 0x1A98DEC Offset: 0x1A98DEC VA: 0x1A98DEC Slot: 56
	protected override void OnPanelShow() { }

	// RVA: 0x1A99874 Offset: 0x1A99874 VA: 0x1A99874 Slot: 57
	protected override void OnPanelHide() { }

	// RVA: 0x1A9990C Offset: 0x1A9990C VA: 0x1A9990C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1A99978 Offset: 0x1A99978 VA: 0x1A99978
	private void OnExecutionTargetConfirmed(uint targetPlayerID) { }

	// RVA: 0x1A99A24 Offset: 0x1A99A24 VA: 0x1A99A24
	public void SelectPreset(UIHudAdminAbuseGamePlayPresetItemController item) { }

	// RVA: 0x1A99BD8 Offset: 0x1A99BD8 VA: 0x1A99BD8
	public void ClearSelectedPreset() { }

	// RVA: 0x1A98A10 Offset: 0x1A98A10 VA: 0x1A98A10
	private void RefreshPresetExecuteBtnState() { }

	// RVA: 0x1A99CDC Offset: 0x1A99CDC VA: 0x1A99CDC
	private void OnRefreshBtnClick() { }

	// RVA: 0x1A99D6C Offset: 0x1A99D6C VA: 0x1A99D6C
	private void OnRecommendBtnClick() { }

	// RVA: 0x1A99EEC Offset: 0x1A99EEC VA: 0x1A99EEC
	private void OnSavedBtnClick() { }

	// RVA: 0x1A99F90 Offset: 0x1A99F90 VA: 0x1A99F90 Slot: 62
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1A9A068 Offset: 0x1A9A068 VA: 0x1A9A068 Slot: 63
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1A9A14C Offset: 0x1A9A14C VA: 0x1A9A14C Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1A9A334 Offset: 0x1A9A334 VA: 0x1A9A334 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1A9A1E8 Offset: 0x1A9A1E8 VA: 0x1A9A1E8
	private void RefreshOnGoingHints() { }

	// RVA: 0x1A9A394 Offset: 0x1A9A394 VA: 0x1A9A394
	private void Update() { }

	// RVA: 0x1A9A52C Offset: 0x1A9A52C VA: 0x1A9A52C
	public bool IsSavedSelected(int index) { }

	// RVA: 0x1A9A5A8 Offset: 0x1A9A5A8 VA: 0x1A9A5A8
	public void SelectSavedPreset(int index) { }

	// RVA: 0x1A9A7EC Offset: 0x1A9A7EC VA: 0x1A9A7EC
	public void EditSavedPreset(NJNJIKMMBGK preset) { }

	// RVA: 0x1A9A960 Offset: 0x1A9A960 VA: 0x1A9A960
	public void DeleteSavedPreset(int index) { }

	// RVA: 0x1A99364 Offset: 0x1A99364 VA: 0x1A99364
	private void RefreshSaved() { }

	// RVA: 0x1A9A668 Offset: 0x1A9A668 VA: 0x1A9A668
	private void RefreshSavedSelectedState() { }

	// RVA: 0x1A98BC0 Offset: 0x1A98BC0 VA: 0x1A98BC0
	private void RefreshSavedExecuteBtnState() { }

	// RVA: 0x1A9AD1C Offset: 0x1A9AD1C VA: 0x1A9AD1C
	private void OnSavedExecuteBtnClick() { }

	// RVA: 0x1A9B7B8 Offset: 0x1A9B7B8 VA: 0x1A9B7B8
	private void OnExecuteBtnClick() { }

	[IteratorStateMachine]
	// RVA: 0x1A9BC50 Offset: 0x1A9BC50 VA: 0x1A9BC50
	private IEnumerator PlayRecommendExecutionAnimationCO(JBLCLFCNFAK preset) { }

	// RVA: 0x1A9BD20 Offset: 0x1A9BD20 VA: 0x1A9BD20
	private void ShowRecommendExecutionResult(JBLCLFCNFAK preset) { }

	// RVA: 0x1A9BF58 Offset: 0x1A9BF58 VA: 0x1A9BF58
	private void ShowSavedExecutionResult(NJNJIKMMBGK config) { }

	// RVA: 0x1A9C058 Offset: 0x1A9C058 VA: 0x1A9C058 Slot: 61
	protected override void OnAfterExecutionResult() { }

	// RVA: 0x1A9BE80 Offset: 0x1A9BE80 VA: 0x1A9BE80
	private static string GetTargetSelectText(KCJACPDJNPE targetSelect) { }

	// RVA: 0x1A9B758 Offset: 0x1A9B758 VA: 0x1A9B758
	private static bool RequiresPayload(IGODHBIMNNH skillType) { }

	// RVA: 0x1A9B2E0 Offset: 0x1A9B2E0 VA: 0x1A9B2E0
	private static object BuildPayload(AFDNBPBJHOH manager, IGODHBIMNNH skillType, KCJACPDJNPE targetSelect, int duration, NLFBGKKJJOD paramData) { }

	// RVA: 0x1A98F9C Offset: 0x1A98F9C VA: 0x1A98F9C
	private void RefreshRecommend(bool playAnimation, bool refreshData = false) { }

	// RVA: 0x1A9C150 Offset: 0x1A9C150 VA: 0x1A9C150
	private UIHudAdminAbuseGamePlayPresetItemController GetOrCreateItem(int index) { }

	// RVA: 0x1A9C41C Offset: 0x1A9C41C VA: 0x1A9C41C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1A9C58C Offset: 0x1A9C58C VA: 0x1A9C58C
	private void <OnUIInit>b__19_0() { }

	[CompilerGenerated]
	// RVA: 0x1A9C5B0 Offset: 0x1A9C5B0 VA: 0x1A9C5B0
	private void <OnSavedExecuteBtnClick>b__44_0(GDCEBPEOFIK result) { }

	// RVA: 0x1A9C694 Offset: 0x1A9C694 VA: 0x1A9C694
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1A9C69C Offset: 0x1A9C69C VA: 0x1A9C69C
	public void <>iFixBaseProxy_OnPanelShow() { }

	// RVA: 0x1A9C6A4 Offset: 0x1A9C6A4 VA: 0x1A9C6A4
	public void <>iFixBaseProxy_OnPanelHide() { }

	// RVA: 0x1A9C6AC Offset: 0x1A9C6AC VA: 0x1A9C6AC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1A9C6B4 Offset: 0x1A9C6B4 VA: 0x1A9C6B4
	public void <>iFixBaseProxy_OnAfterExecutionResult() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EExecutionResultSource // TypeDefIndex: 15744
{

	// Fields
	public int value__; // 0x0
	public const UIHudAdminAbuseGamePlayPresetController.EExecutionResultSource None = 0;
	public const UIHudAdminAbuseGamePlayPresetController.EExecutionResultSource Recommend = 1;
	public const UIHudAdminAbuseGamePlayPresetController.EExecutionResultSource Saved = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_0 // TypeDefIndex: 15745
{

	// Fields
	public NJNJIKMMBGK deletePreset; // 0x10

	// Methods

	// RVA: 0x1A9C6BC Offset: 0x1A9C6BC VA: 0x1A9C6BC
	public void .ctor() { }

	// RVA: 0x1A9C6C4 Offset: 0x1A9C6C4 VA: 0x1A9C6C4
	internal void <DeleteSavedPreset>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass45_0 // TypeDefIndex: 15746
{

	// Fields
	public AFDNBPBJHOH manager; // 0x10
	public UIHudAdminAbuseGamePlayPresetController <>4__this; // 0x18
	public JBLCLFCNFAK selectedPreset; // 0x20

	// Methods

	// RVA: 0x1A9C880 Offset: 0x1A9C880 VA: 0x1A9C880
	public void .ctor() { }

	// RVA: 0x1A9C888 Offset: 0x1A9C888 VA: 0x1A9C888
	internal void <OnExecuteBtnClick>b__0(GDCEBPEOFIK result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayRecommendExecutionAnimationCO>d__46 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15747
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudAdminAbuseGamePlayPresetController <>4__this; // 0x20
	public JBLCLFCNFAK preset; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1A9C960 Offset: 0x1A9C960 VA: 0x1A9C960
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1A9C98C Offset: 0x1A9C98C VA: 0x1A9C98C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1A9C990 Offset: 0x1A9C990 VA: 0x1A9C990 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1A9CD94 Offset: 0x1A9CD94 VA: 0x1A9CD94 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1A9CD9C Offset: 0x1A9CD9C VA: 0x1A9CD9C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1A9CDDC Offset: 0x1A9CDDC VA: 0x1A9CDDC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
