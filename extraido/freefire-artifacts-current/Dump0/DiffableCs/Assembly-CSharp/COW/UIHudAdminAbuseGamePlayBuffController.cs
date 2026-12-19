// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseGamePlayBuffController : UIBaseController, IAdminAbuseBuffItemHost // TypeDefIndex: 15719
{

	// Fields
	private NJNJIKMMBGK m_PendingPreset; // 0xB0
	private int m_PendingPresetItemIndex; // 0xB8
	private object m_InputOwnerMatch; // 0xC0
	private bool m_PanelInputInitialized; // 0xC8
	private bool m_InputRestored; // 0xC9
	private readonly Dictionary<int, UIBaseScene.AsyncUICreationRequest> m_ItemCreates; // 0xD0
	private uint m_ItemCreationGeneration; // 0xD8
	private UIHudAdminAbuseGamePlayBuffView m_View; // 0xE0
	private readonly List<UIHudAdminAbuseGamePlayBuffItemController> m_Items; // 0xE8
	private readonly List<List<POJCIMBAGHL>> m_Groups; // 0xF0
	private readonly List<List<POJCIMBAGHL>> m_DegreeGroups; // 0xF8
	private UIHudAdminAbuseGamePlayBuffItemController m_SelectedItem; // 0x100
	private UIHudAdminAbuseGamePlayTargetSelectionController m_TargetSelectionController; // 0x108
	private KCJACPDJNPE m_TargetSelect; // 0x110
	private HMGPJFPFGNN m_SelectedPlayerID; // 0x118
	private UIToggleButtonGroup m_DurationSelectGroup; // 0x130
	private int m_DegreeIndex; // 0x138
	private int m_DurationIndex; // 0x13C
	private NJNJIKMMBGK m_EditingPreset; // 0x140
	private bool m_ViewBuilt; // 0x148
	private bool m_ViewDirty; // 0x149
	private readonly Dictionary<UIToggleButton, UILabel[]> m_ToggleLabels; // 0x150
	private readonly List<UIHudAdminAbuseGamePlayBuffController.RaycastDepthEntry> m_RaycastDepthEntryPool; // 0x158
	private readonly List<UIHudAdminAbuseGamePlayBuffController.RaycastDepthEntry> m_SortedRaycastDepthEntries; // 0x160
	private int m_RaycastDepthEntryUsedCount; // 0x168
	private static readonly Comparison<UIHudAdminAbuseGamePlayBuffController.RaycastDepthEntry> s_RaycastDepthComparer; // 0x0

	// Methods

	// RVA: 0x1A72900 Offset: 0x1A72900 VA: 0x1A72900
	public static ResourceID GetResourceID() { }

	// RVA: 0x1A729AC Offset: 0x1A729AC VA: 0x1A729AC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1A73F10 Offset: 0x1A73F10 VA: 0x1A73F10 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1A74324 Offset: 0x1A74324 VA: 0x1A74324
	public void InvalidateViewData() { }

	// RVA: 0x1A740C8 Offset: 0x1A740C8 VA: 0x1A740C8
	public void SavePanelInput(int panel) { }

	// RVA: 0x1A74A34 Offset: 0x1A74A34 VA: 0x1A74A34
	public void RestorePanelInput(int panel) { }

	// RVA: 0x1A745A8 Offset: 0x1A745A8 VA: 0x1A745A8
	public void SetViewData() { }

	[IDTag(1)]
	// RVA: 0x1A7789C Offset: 0x1A7789C VA: 0x1A7789C Slot: 56
	public void SelectBuffItem(UIHudAdminAbuseGamePlayBuffItemController item) { }

	[IDTag(0)]
	// RVA: 0x1A7531C Offset: 0x1A7531C VA: 0x1A7531C
	private void SelectBuffItem(UIHudAdminAbuseGamePlayBuffItemController item, bool userInitiated) { }

	// RVA: 0x1A73B50 Offset: 0x1A73B50 VA: 0x1A73B50
	private void BindPresetCancellation(UIToggleButton[] buttons) { }

	// RVA: 0x1A7453C Offset: 0x1A7453C VA: 0x1A7453C
	private void ClearPendingPreset() { }

	// RVA: 0x1A77AD0 Offset: 0x1A77AD0 VA: 0x1A77AD0
	private void OnItemCreationFailed(int index) { }

	// RVA: 0x1A7795C Offset: 0x1A7795C VA: 0x1A7795C
	private void OnUserInputChanged() { }

	// RVA: 0x1A761A4 Offset: 0x1A761A4 VA: 0x1A761A4
	private void NotifyOnGoingHint() { }

	// RVA: 0x1A77B8C Offset: 0x1A77B8C VA: 0x1A77B8C
	public bool ApplySavedPreset(NJNJIKMMBGK preset) { }

	// RVA: 0x1A78248 Offset: 0x1A78248 VA: 0x1A78248
	public bool OnConfirmExecute() { }

	// RVA: 0x1A78C40 Offset: 0x1A78C40 VA: 0x1A78C40
	public bool OnSaveAsPreset() { }

	// RVA: 0x1A78FC8 Offset: 0x1A78FC8 VA: 0x1A78FC8
	public bool ApplyTargetPlayer(HMGPJFPFGNN playerID, string playerName) { }

	// RVA: 0x1A794B0 Offset: 0x1A794B0 VA: 0x1A794B0
	public bool IsTargetPlayerSelected(HMGPJFPFGNN playerID) { }

	// RVA: 0x1A795E8 Offset: 0x1A795E8 VA: 0x1A795E8
	public void OnPanelHide() { }

	// RVA: 0x1A79790 Offset: 0x1A79790 VA: 0x1A79790 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1A788A8 Offset: 0x1A788A8 VA: 0x1A788A8
	private void ShowTargetSelection() { }

	// RVA: 0x1A7969C Offset: 0x1A7969C VA: 0x1A7969C
	private void HideTargetSelection() { }

	// RVA: 0x1A79850 Offset: 0x1A79850 VA: 0x1A79850
	private void OnTargetPlayerConfirmed(TargetSelectionPlayerData playerData) { }

	// RVA: 0x1A7647C Offset: 0x1A7647C VA: 0x1A7647C
	private void BuildGroups(IList<POJCIMBAGHL> configs) { }

	// RVA: 0x1A79A04 Offset: 0x1A79A04 VA: 0x1A79A04
	private void BuildDegreeGroups(IList<POJCIMBAGHL> configs) { }

	// RVA: 0x1A79E78 Offset: 0x1A79E78 VA: 0x1A79E78
	private static float GetValue1(POJCIMBAGHL config) { }

	// RVA: 0x1A79F28 Offset: 0x1A79F28 VA: 0x1A79F28
	private static int CompareBuffConfig(POJCIMBAGHL left, POJCIMBAGHL right) { }

	// RVA: 0x1A76A5C Offset: 0x1A76A5C VA: 0x1A76A5C
	private UIHudAdminAbuseGamePlayBuffItemController GetOrCreateItem(int index) { }

	// RVA: 0x1A79FE4 Offset: 0x1A79FE4 VA: 0x1A79FE4
	private void OnBuffIconConClicked(GameObject go) { }

	// RVA: 0x1A7AAF4 Offset: 0x1A7AAF4 VA: 0x1A7AAF4
	private static int CompareRaycastDepthEntry(UIHudAdminAbuseGamePlayBuffController.RaycastDepthEntry left, UIHudAdminAbuseGamePlayBuffController.RaycastDepthEntry right) { }

	// RVA: 0x1A7AB64 Offset: 0x1A7AB64 VA: 0x1A7AB64
	private UIHudAdminAbuseGamePlayBuffController.RaycastDepthEntry GetRaycastDepthEntry() { }

	// RVA: 0x1A7ACD8 Offset: 0x1A7ACD8 VA: 0x1A7ACD8
	private void ResetRaycastDepthEntries() { }

	// RVA: 0x1A74274 Offset: 0x1A74274 VA: 0x1A74274
	private void ClearRaycastDepthCache() { }

	// RVA: 0x1A7A5BC Offset: 0x1A7A5BC VA: 0x1A7A5BC
	private UIHudAdminAbuseGamePlayBuffItemController RaycastForClickedItem() { }

	// RVA: 0x1A7AE94 Offset: 0x1A7AE94 VA: 0x1A7AE94
	private UIHudAdminAbuseGamePlayBuffItemController RaycastForClickedItemInternal() { }

	// RVA: 0x1A7C06C Offset: 0x1A7C06C VA: 0x1A7C06C
	private static bool IsWithinPanelClipping(GameObject hitGo, Vector3 worldPoint) { }

	// RVA: 0x1A76310 Offset: 0x1A76310 VA: 0x1A76310
	private void HideUnusedItems(int activeCount) { }

	// RVA: 0x1A7751C Offset: 0x1A7751C VA: 0x1A7751C
	private void RefreshDegreeButtons(IList<POJCIMBAGHL> categoryConfigs, int selectedDurationIndex) { }

	// RVA: 0x1A7C430 Offset: 0x1A7C430 VA: 0x1A7C430
	private void RepositionTable() { }

	// RVA: 0x1A75818 Offset: 0x1A75818 VA: 0x1A75818
	private void RefreshDurationButtons(IList<POJCIMBAGHL> degreeConfigs, int selectedDurationIndex) { }

	// RVA: 0x1A755E4 Offset: 0x1A755E4 VA: 0x1A755E4
	private static List<int> GetDurationList(IList<POJCIMBAGHL> degreeConfigs) { }

	// RVA: 0x1A7504C Offset: 0x1A7504C VA: 0x1A7504C
	private bool TryGetSelectedBuffConfig(out POJCIMBAGHL selectedConfig, out int duration) { }

	// RVA: 0x1A75BC0 Offset: 0x1A75BC0 VA: 0x1A75BC0
	private void RefreshTargetButtons(AFDNBPBJHOH manager) { }

	// RVA: 0x1A7C9A8 Offset: 0x1A7C9A8 VA: 0x1A7C9A8
	private void OnDegreeSelected(UIToggleButton selectedButton) { }

	// RVA: 0x1A7CB1C Offset: 0x1A7CB1C VA: 0x1A7CB1C
	private void OnDurationSelected(UIToggleButton selectedButton) { }

	// RVA: 0x1A7CC40 Offset: 0x1A7CC40 VA: 0x1A7CC40
	private void OnPlayerTargetSelected(UIToggleButton selectedButton) { }

	// RVA: 0x1A73EB4 Offset: 0x1A73EB4 VA: 0x1A73EB4
	private void HideTargetName() { }

	// RVA: 0x1A79288 Offset: 0x1A79288 VA: 0x1A79288
	private void SetPlayerTargetVisible(bool visible) { }

	// RVA: 0x1A7CE7C Offset: 0x1A7CE7C VA: 0x1A7CE7C
	private void OnTargetButtonClick() { }

	// RVA: 0x1A73480 Offset: 0x1A73480 VA: 0x1A73480
	private UIToggleButton[] GetDegreeButtons() { }

	// RVA: 0x1A739A4 Offset: 0x1A739A4 VA: 0x1A739A4
	private UIToggleButton[] GetDurationButtons() { }

	// RVA: 0x1A73D08 Offset: 0x1A73D08 VA: 0x1A73D08
	private UIToggleButton[] GetTargetButtons() { }

	// RVA: 0x1A7C7DC Offset: 0x1A7C7DC VA: 0x1A7C7DC
	private static bool ContainsTarget(IList<uint> targets, KCJACPDJNPE target) { }

	// RVA: 0x1A7362C Offset: 0x1A7362C VA: 0x1A7362C
	private void CacheToggleLabels(UIToggleButton[] buttons, UILabel[] selectedLabels, UILabel[] unselectedLabels) { }

	// RVA: 0x1A7C224 Offset: 0x1A7C224 VA: 0x1A7C224
	private void SetToggleText(UIToggleButton toggle, string text) { }

	// RVA: 0x1A7C638 Offset: 0x1A7C638 VA: 0x1A7C638
	private static string FormatDuration(int duration) { }

	// RVA: 0x1A7CED4 Offset: 0x1A7CED4 VA: 0x1A7CED4
	public void .ctor() { }

	// RVA: 0x1A7D16C Offset: 0x1A7D16C VA: 0x1A7D16C
	private static void .cctor() { }

	// RVA: 0x1A7D208 Offset: 0x1A7D208 VA: 0x1A7D208
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1A7D210 Offset: 0x1A7D210 VA: 0x1A7D210
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1A7D218 Offset: 0x1A7D218 VA: 0x1A7D218
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class RaycastDepthEntry // TypeDefIndex: 15716
{

	// Fields
	public int depth; // 0x10
	public Vector3 point; // 0x14
	public GameObject go; // 0x20

	// Methods

	// RVA: 0x1A7ADE4 Offset: 0x1A7ADE4 VA: 0x1A7ADE4
	public void Clear() { }

	// RVA: 0x1A7ACD0 Offset: 0x1A7ACD0 VA: 0x1A7ACD0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass42_0 // TypeDefIndex: 15717
{

	// Fields
	public UIHudAdminAbuseGamePlayBuffController <>4__this; // 0x10
	public NJNJIKMMBGK editingPreset; // 0x18

	// Methods

	// RVA: 0x1A78FC0 Offset: 0x1A78FC0 VA: 0x1A78FC0
	public void .ctor() { }

	// RVA: 0x1A7D220 Offset: 0x1A7D220 VA: 0x1A7D220
	internal void <OnSaveAsPreset>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass54_0 // TypeDefIndex: 15718
{

	// Fields
	public UIHudAdminAbuseGamePlayBuffController <>4__this; // 0x10
	public uint generation; // 0x18
	public bool finished; // 0x1C
	public UIBaseScene.AsyncUICreationRequest creation; // 0x20
	public int index; // 0x28

	// Methods

	// RVA: 0x1A79FDC Offset: 0x1A79FDC VA: 0x1A79FDC
	public void .ctor() { }

	// RVA: 0x1A7D258 Offset: 0x1A7D258 VA: 0x1A7D258
	internal bool <GetOrCreateItem>b__0() { }

	// RVA: 0x1A7D360 Offset: 0x1A7D360 VA: 0x1A7D360
	internal void <GetOrCreateItem>b__1(UIBaseController created) { }
}
