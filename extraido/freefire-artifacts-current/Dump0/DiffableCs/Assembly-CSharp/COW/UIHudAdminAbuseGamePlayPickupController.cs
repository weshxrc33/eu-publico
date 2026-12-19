// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseGamePlayPickupController : UIBaseController // TypeDefIndex: 15742
{

	// Fields
	private object m_InputOwnerMatch; // 0xB0
	private bool m_PanelInputInitialized; // 0xB8
	private const int MaxPickupTypeCount = 3;
	private const string SaveFailedTipKey = "T_56_D_ADMINABUSE_TIP29";
	private NJNJIKMMBGK m_EditingPreset; // 0xC0
	private readonly Dictionary<int, UIBaseScene.AsyncUICreationRequest> m_ItemCreates; // 0xC8
	private UIHudAdminAbuseGamePlayPickupView m_View; // 0xD0
	private UIToggleButtonGroup m_PlayerSelectGroup; // 0xD8
	private readonly List<PIGKOBJBJMP> m_SelectedPickups; // 0xE0
	private readonly List<UIHudAdminAbuseGamePlayPickupItemController> m_Items; // 0xE8
	private UIHudAdminAbusePickupSelectionController m_PickupSelectionController; // 0xF0
	private UIHudAdminAbuseGamePlayTargetSelectionController m_TargetSelectionController; // 0xF8
	private KCJACPDJNPE m_TargetSelect; // 0x100
	private HMGPJFPFGNN m_SelectedPlayerID; // 0x108

	// Methods

	// RVA: 0x1A92340 Offset: 0x1A92340 VA: 0x1A92340
	public static ResourceID GetResourceID() { }

	// RVA: 0x1A923EC Offset: 0x1A923EC VA: 0x1A923EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1A929B8 Offset: 0x1A929B8 VA: 0x1A929B8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1A92A30 Offset: 0x1A92A30 VA: 0x1A92A30
	public void SavePanelInput(int panel) { }

	// RVA: 0x1A92F80 Offset: 0x1A92F80 VA: 0x1A92F80
	public void RestorePanelInput(int panel) { }

	// RVA: 0x1A93D18 Offset: 0x1A93D18 VA: 0x1A93D18
	public void SetViewData() { }

	// RVA: 0x1A94254 Offset: 0x1A94254 VA: 0x1A94254
	public bool IsConditionMet() { }

	// RVA: 0x1A94398 Offset: 0x1A94398 VA: 0x1A94398
	public bool OnConfirmExecute() { }

	// RVA: 0x1A94C70 Offset: 0x1A94C70 VA: 0x1A94C70
	public bool OnSaveAsPreset() { }

	// RVA: 0x1A951CC Offset: 0x1A951CC VA: 0x1A951CC
	public bool ApplySavedPreset(NJNJIKMMBGK preset) { }

	// RVA: 0x1A955EC Offset: 0x1A955EC VA: 0x1A955EC
	public bool ApplyTargetPlayer(HMGPJFPFGNN playerID, string playerName) { }

	// RVA: 0x1A9598C Offset: 0x1A9598C VA: 0x1A9598C
	public bool IsTargetPlayerSelected(HMGPJFPFGNN playerID) { }

	// RVA: 0x1A95AC4 Offset: 0x1A95AC4 VA: 0x1A95AC4
	public void OnPanelHide() { }

	// RVA: 0x1A95B34 Offset: 0x1A95B34 VA: 0x1A95B34
	private void OnEditButtonClick() { }

	// RVA: 0x1A95EEC Offset: 0x1A95EEC VA: 0x1A95EEC
	private void RegisterPickupSelectionWithPanel() { }

	// RVA: 0x1A96260 Offset: 0x1A96260 VA: 0x1A96260
	private void OnPickupsSelected(List<PIGKOBJBJMP> configs) { }

	// RVA: 0x1A93330 Offset: 0x1A93330 VA: 0x1A93330
	private void RenderSelectedPickups() { }

	// RVA: 0x1A96684 Offset: 0x1A96684 VA: 0x1A96684
	private UIHudAdminAbuseGamePlayPickupItemController GetOrCreateItem(int index) { }

	// RVA: 0x1A93F84 Offset: 0x1A93F84 VA: 0x1A93F84
	private void HideUnusedItems(int activeCount) { }

	// RVA: 0x1A96F90 Offset: 0x1A96F90 VA: 0x1A96F90
	private void OnPickupDeleted(PIGKOBJBJMP config) { }

	// RVA: 0x1A96580 Offset: 0x1A96580 VA: 0x1A96580
	private bool ContainsPickup(uint itemID) { }

	// RVA: 0x1A96054 Offset: 0x1A96054 VA: 0x1A96054
	private List<uint> GetSelectedItemIDs() { }

	// RVA: 0x1A940F0 Offset: 0x1A940F0 VA: 0x1A940F0
	private void RefreshPickupCount() { }

	// RVA: 0x1A935E8 Offset: 0x1A935E8 VA: 0x1A935E8
	private void RefreshTargetButtons(AFDNBPBJHOH manager) { }

	// RVA: 0x1A97464 Offset: 0x1A97464 VA: 0x1A97464
	private void OnPlayerTargetSelected(UIToggleButton selectedButton) { }

	// RVA: 0x1A97724 Offset: 0x1A97724 VA: 0x1A97724
	private void HideTargetName() { }

	// RVA: 0x1A97884 Offset: 0x1A97884 VA: 0x1A97884
	private void OnTargetButtonClick() { }

	// RVA: 0x1A948C0 Offset: 0x1A948C0 VA: 0x1A948C0
	private void ShowTargetSelection() { }

	// RVA: 0x1A92E4C Offset: 0x1A92E4C VA: 0x1A92E4C
	private void HideTargetSelection() { }

	// RVA: 0x1A978DC Offset: 0x1A978DC VA: 0x1A978DC
	private void OnTargetPlayerConfirmed(TargetSelectionPlayerData playerData) { }

	// RVA: 0x1A92D58 Offset: 0x1A92D58 VA: 0x1A92D58
	private void HidePickupSelection() { }

	// RVA: 0x1A970D0 Offset: 0x1A970D0 VA: 0x1A970D0
	private UIToggleButton[] GetTargetButtons() { }

	// RVA: 0x1A9727C Offset: 0x1A9727C VA: 0x1A9727C
	private static bool ContainsTarget(IList<uint> targets, KCJACPDJNPE target) { }

	// RVA: 0x1A97B58 Offset: 0x1A97B58 VA: 0x1A97B58
	public void .ctor() { }

	// RVA: 0x1A97CF8 Offset: 0x1A97CF8 VA: 0x1A97CF8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1A97D00 Offset: 0x1A97D00 VA: 0x1A97D00
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 15740
{

	// Fields
	public UIHudAdminAbuseGamePlayPickupController <>4__this; // 0x10
	public NJNJIKMMBGK editingPreset; // 0x18

	// Methods

	// RVA: 0x1A951C4 Offset: 0x1A951C4 VA: 0x1A951C4
	public void .ctor() { }

	// RVA: 0x1A97D08 Offset: 0x1A97D08 VA: 0x1A97D08
	internal void <OnSaveAsPreset>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass31_0 // TypeDefIndex: 15741
{

	// Fields
	public UIHudAdminAbuseGamePlayPickupController <>4__this; // 0x10
	public int index; // 0x18

	// Methods

	// RVA: 0x1A96F88 Offset: 0x1A96F88 VA: 0x1A96F88
	public void .ctor() { }

	// RVA: 0x1A97D40 Offset: 0x1A97D40 VA: 0x1A97D40
	internal bool <GetOrCreateItem>b__0() { }

	// RVA: 0x1A97E1C Offset: 0x1A97E1C VA: 0x1A97E1C
	internal void <GetOrCreateItem>b__1(UIBaseController created) { }
}
