// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseGamePlayShapeController : UIBaseController, IAdminAbuseBuffItemHost // TypeDefIndex: 15758
{

	// Fields
	private NJNJIKMMBGK m_PendingPreset; // 0xB0
	private int m_PendingPresetItemIndex; // 0xB8
	private readonly Dictionary<int, UIBaseScene.AsyncUICreationRequest> m_ItemCreates; // 0xC0
	private uint m_ItemCreationGeneration; // 0xC8
	private object m_InputOwnerMatch; // 0xD0
	private bool m_PanelInputInitialized; // 0xD8
	private bool m_InputRestored; // 0xD9
	private static readonly string[] ShapeMultipleKeys; // 0x0
	private const string SaveFailedTipKey = "T_56_D_ADMINABUSE_TIP29";
	private NJNJIKMMBGK m_EditingPreset; // 0xE0
	private UIHudAdminAbuseGamePlayShapeView m_View; // 0xE8
	private readonly List<UIHudAdminAbuseGamePlayBuffItemController> m_Items; // 0xF0
	private readonly List<UIHudAdminAbuseGamePlayShapeController.ShapeBuffGroup> m_Groups; // 0xF8
	private readonly List<float> m_Multiples; // 0x100
	private readonly List<UIHudAdminAbuseGamePlayShapeController.ShapeBuffOption> m_DurationOptions; // 0x108
	private UIHudAdminAbuseGamePlayBuffItemController m_SelectedItem; // 0x110
	private UIHudAdminAbuseGamePlayShapeController.ShapeBuffGroup m_SelectedGroup; // 0x118
	private UIHudAdminAbuseGamePlayTargetSelectionController m_TargetSelectionController; // 0x120
	private KCJACPDJNPE m_TargetSelect; // 0x128
	private HMGPJFPFGNN m_SelectedPlayerID; // 0x130
	private int m_DurationIndex; // 0x148
	private bool m_ViewBuilt; // 0x14C
	private bool m_ViewDirty; // 0x14D

	// Methods

	// RVA: 0x1AA2550 Offset: 0x1AA2550 VA: 0x1AA2550
	public static ResourceID GetResourceID() { }

	// RVA: 0x1AA25FC Offset: 0x1AA25FC VA: 0x1AA25FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1AA304C Offset: 0x1AA304C VA: 0x1AA304C
	public void InvalidateViewData() { }

	// RVA: 0x1AA32D0 Offset: 0x1AA32D0 VA: 0x1AA32D0
	public void SavePanelInput(int panel) { }

	// RVA: 0x1AA37F0 Offset: 0x1AA37F0 VA: 0x1AA37F0
	public void RestorePanelInput(int panel) { }

	// RVA: 0x1AA4E00 Offset: 0x1AA4E00 VA: 0x1AA4E00 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1AA3488 Offset: 0x1AA3488 VA: 0x1AA3488
	public void SetViewData() { }

	[IDTag(1)]
	// RVA: 0x1AA6378 Offset: 0x1AA6378 VA: 0x1AA6378 Slot: 56
	public void SelectBuffItem(UIHudAdminAbuseGamePlayBuffItemController item) { }

	[IDTag(0)]
	// RVA: 0x1AA3E94 Offset: 0x1AA3E94 VA: 0x1AA3E94
	private void SelectBuffItem(UIHudAdminAbuseGamePlayBuffItemController item, bool userInitiated) { }

	// RVA: 0x1AA2B7C Offset: 0x1AA2B7C VA: 0x1AA2B7C
	private void BindPresetCancellation(UIToggleButton[] buttons) { }

	// RVA: 0x1AA3264 Offset: 0x1AA3264 VA: 0x1AA3264
	private void ClearPendingPreset() { }

	// RVA: 0x1AA6498 Offset: 0x1AA6498 VA: 0x1AA6498
	private void OnItemCreationFailed(int index) { }

	// RVA: 0x1AA63E0 Offset: 0x1AA63E0 VA: 0x1AA63E0
	private void OnUserInputChanged() { }

	// RVA: 0x1AA4E68 Offset: 0x1AA4E68 VA: 0x1AA4E68
	private void NotifyOnGoingHint() { }

	// RVA: 0x1AA6554 Offset: 0x1AA6554 VA: 0x1AA6554
	public bool OnConfirmExecute() { }

	// RVA: 0x1AA6F94 Offset: 0x1AA6F94 VA: 0x1AA6F94
	public bool OnSaveAsPreset() { }

	// RVA: 0x1AA73B0 Offset: 0x1AA73B0 VA: 0x1AA73B0
	public bool ApplySavedPreset(NJNJIKMMBGK preset) { }

	// RVA: 0x1AA7A00 Offset: 0x1AA7A00 VA: 0x1AA7A00
	public bool ApplyTargetPlayer(HMGPJFPFGNN playerID, string playerName) { }

	// RVA: 0x1AA7E6C Offset: 0x1AA7E6C VA: 0x1AA7E6C
	public bool IsTargetPlayerSelected(HMGPJFPFGNN playerID) { }

	// RVA: 0x1AA7FA0 Offset: 0x1AA7FA0 VA: 0x1AA7FA0
	public void OnPanelHide() { }

	// RVA: 0x1AA8054 Offset: 0x1AA8054 VA: 0x1AA8054 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1AA57E4 Offset: 0x1AA57E4 VA: 0x1AA57E4
	private void BuildGroups(IList<POJCIMBAGHL> configs) { }

	// RVA: 0x1AA87EC Offset: 0x1AA87EC VA: 0x1AA87EC
	private static int CompareBuffConfig(POJCIMBAGHL left, POJCIMBAGHL right) { }

	// RVA: 0x1AA5EC8 Offset: 0x1AA5EC8 VA: 0x1AA5EC8
	private UIHudAdminAbuseGamePlayBuffItemController GetOrCreateItem(int index) { }

	// RVA: 0x1AA4FF0 Offset: 0x1AA4FF0 VA: 0x1AA4FF0
	private void HideUnusedItems(int activeCount) { }

	// RVA: 0x1AA515C Offset: 0x1AA515C VA: 0x1AA515C
	private void RefreshMultipleButtons(IList<UIHudAdminAbuseGamePlayShapeController.ShapeBuffOption> options, int selectedDurationIndex) { }

	// RVA: 0x1AA4210 Offset: 0x1AA4210 VA: 0x1AA4210
	private void RefreshDurationButtons(Nullable<float> multiple, int selectedDurationIndex) { }

	// RVA: 0x1AA93D8 Offset: 0x1AA93D8 VA: 0x1AA93D8
	private void OnMultipleSelected(UIToggleButton selectedButton) { }

	// RVA: 0x1AA4854 Offset: 0x1AA4854 VA: 0x1AA4854
	private void RefreshTargetButtons(AFDNBPBJHOH manager) { }

	// RVA: 0x1AA9744 Offset: 0x1AA9744 VA: 0x1AA9744
	private void OnDurationSelected(UIToggleButton selectedButton) { }

	// RVA: 0x1AA9868 Offset: 0x1AA9868 VA: 0x1AA9868
	private void OnPlayerTargetSelected(UIToggleButton selectedButton) { }

	// RVA: 0x1AA6C04 Offset: 0x1AA6C04 VA: 0x1AA6C04
	private void ShowTargetSelection() { }

	// RVA: 0x1AA7C48 Offset: 0x1AA7C48 VA: 0x1AA7C48
	private void HideTargetSelection() { }

	// RVA: 0x1AA9A88 Offset: 0x1AA9A88 VA: 0x1AA9A88
	private void OnTargetPlayerConfirmed(TargetSelectionPlayerData playerData) { }

	// RVA: 0x1AA7D3C Offset: 0x1AA7D3C VA: 0x1AA7D3C
	private void ShowTargetPlayerName(HMGPJFPFGNN playerID, string playerName) { }

	// RVA: 0x1AA2A10 Offset: 0x1AA2A10 VA: 0x1AA2A10
	private UIToggleButton[] GetDurationButtons() { }

	// RVA: 0x1AA2EE0 Offset: 0x1AA2EE0 VA: 0x1AA2EE0
	private UIToggleButton[] GetMultipleButtons() { }

	// RVA: 0x1AA2D34 Offset: 0x1AA2D34 VA: 0x1AA2D34
	private UIToggleButton[] GetTargetButtons() { }

	// RVA: 0x1AA9578 Offset: 0x1AA9578 VA: 0x1AA9578
	private static bool ContainsTarget(IList<uint> targets, KCJACPDJNPE target) { }

	// RVA: 0x1AA8BF8 Offset: 0x1AA8BF8 VA: 0x1AA8BF8
	private static void SetToggleText(UIToggleButton toggle, string text) { }

	// RVA: 0x1AA8E78 Offset: 0x1AA8E78 VA: 0x1AA8E78
	private static void ResetToggleButtons(UIToggleButton[] buttons) { }

	// RVA: 0x1AA8104 Offset: 0x1AA8104 VA: 0x1AA8104
	private static bool TryCreateShapeBuffOption(POJCIMBAGHL config, out UIHudAdminAbuseGamePlayShapeController.ShapeBuffOption option) { }

	// RVA: 0x1AA9B50 Offset: 0x1AA9B50 VA: 0x1AA9B50
	private static bool TryConvertDuration(float source, out int duration) { }

	// RVA: 0x1AA9CFC Offset: 0x1AA9CFC VA: 0x1AA9CFC
	private static bool TryParseShapeMultiple(string paramsJson, out float multiple) { }

	// RVA: 0x1AA88A8 Offset: 0x1AA88A8 VA: 0x1AA88A8
	private static bool ContainsMultiple(IList<float> multiples, float target) { }

	// RVA: 0x1AA8F34 Offset: 0x1AA8F34 VA: 0x1AA8F34
	private static bool ContainsDuration(IList<UIHudAdminAbuseGamePlayShapeController.ShapeBuffOption> options, int duration) { }

	// RVA: 0x1AA419C Offset: 0x1AA419C VA: 0x1AA419C
	private static bool IsSameMultiple(float left, float right) { }

	// RVA: 0x1AA8AFC Offset: 0x1AA8AFC VA: 0x1AA8AFC
	private static string FormatMultiple(float multiple) { }

	// RVA: 0x1AA9198 Offset: 0x1AA9198 VA: 0x1AA9198
	private static string FormatDuration(int duration) { }

	// RVA: 0x1AAA13C Offset: 0x1AAA13C VA: 0x1AAA13C
	public void .ctor() { }

	// RVA: 0x1AAA384 Offset: 0x1AAA384 VA: 0x1AAA384
	private static void .cctor() { }

	// RVA: 0x1AAA4CC Offset: 0x1AAA4CC VA: 0x1AAA4CC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1AAA4D4 Offset: 0x1AAA4D4 VA: 0x1AAA4D4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1AAA4DC Offset: 0x1AAA4DC VA: 0x1AAA4DC
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class ShapeBuffOption // TypeDefIndex: 15754
{

	// Fields
	public POJCIMBAGHL Config; // 0x10
	public int Duration; // 0x18
	public float Multiple; // 0x1C

	// Methods

	// RVA: 0x1AAA134 Offset: 0x1AAA134 VA: 0x1AAA134
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class ShapeBuffGroup // TypeDefIndex: 15755
{

	// Fields
	public readonly List<POJCIMBAGHL> Configs; // 0x10
	public readonly List<UIHudAdminAbuseGamePlayShapeController.ShapeBuffOption> Options; // 0x18

	// Methods

	// RVA: 0x1AA870C Offset: 0x1AA870C VA: 0x1AA870C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_0 // TypeDefIndex: 15756
{

	// Fields
	public UIHudAdminAbuseGamePlayShapeController <>4__this; // 0x10
	public NJNJIKMMBGK editingPreset; // 0x18

	// Methods

	// RVA: 0x1AA73A8 Offset: 0x1AA73A8 VA: 0x1AA73A8
	public void .ctor() { }

	// RVA: 0x1AAA4E4 Offset: 0x1AAA4E4 VA: 0x1AAA4E4
	internal void <OnSaveAsPreset>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass48_0 // TypeDefIndex: 15757
{

	// Fields
	public UIHudAdminAbuseGamePlayShapeController <>4__this; // 0x10
	public uint generation; // 0x18
	public bool finished; // 0x1C
	public UIBaseScene.AsyncUICreationRequest creation; // 0x20
	public int index; // 0x28

	// Methods

	// RVA: 0x1AA88A0 Offset: 0x1AA88A0 VA: 0x1AA88A0
	public void .ctor() { }

	// RVA: 0x1AAA51C Offset: 0x1AAA51C VA: 0x1AAA51C
	internal bool <GetOrCreateItem>b__0() { }

	// RVA: 0x1AAA624 Offset: 0x1AAA624 VA: 0x1AAA624
	internal void <GetOrCreateItem>b__1(UIBaseController created) { }
}
