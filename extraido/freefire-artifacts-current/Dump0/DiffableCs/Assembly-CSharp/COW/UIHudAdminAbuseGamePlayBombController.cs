// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseGamePlayBombController : UIBaseController // TypeDefIndex: 15715
{

	// Fields
	private object m_InputOwnerMatch; // 0xB0
	private bool m_PanelInputInitialized; // 0xB8
	private const string SaveFailedTipKey = "T_56_D_ADMINABUSE_TIP29";
	private NJNJIKMMBGK m_EditingPreset; // 0xC0
	private UIHudAdminAbuseGamePlayBombView m_View; // 0xC8
	private UIToggleButtonGroup m_PlayerSelectGroup; // 0xD0
	private UIHudAdminAbuseGamePlayTargetSelectionController m_TargetSelectionController; // 0xD8
	private KCJACPDJNPE m_TargetSelect; // 0xE0
	private HMGPJFPFGNN m_SelectedPlayerID; // 0xE8

	// Methods

	// RVA: 0x1A6F660 Offset: 0x1A6F660 VA: 0x1A6F660
	public static ResourceID GetResourceID() { }

	// RVA: 0x1A6F70C Offset: 0x1A6F70C VA: 0x1A6F70C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1A6FC90 Offset: 0x1A6FC90 VA: 0x1A6FC90 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1A6FD00 Offset: 0x1A6FD00 VA: 0x1A6FD00
	public void SavePanelInput(int panel) { }

	// RVA: 0x1A6FF48 Offset: 0x1A6FF48 VA: 0x1A6FF48
	public void RestorePanelInput(int panel) { }

	// RVA: 0x1A706F8 Offset: 0x1A706F8 VA: 0x1A706F8
	public void SetViewData() { }

	// RVA: 0x1A707E4 Offset: 0x1A707E4 VA: 0x1A707E4
	public bool IsConditionMet() { }

	// RVA: 0x1A70B84 Offset: 0x1A70B84 VA: 0x1A70B84
	public bool OnConfirmExecute() { }

	// RVA: 0x1A713A0 Offset: 0x1A713A0 VA: 0x1A713A0
	public bool OnSaveAsPreset() { }

	// RVA: 0x1A71684 Offset: 0x1A71684 VA: 0x1A71684
	public bool ApplySavedPreset(NJNJIKMMBGK preset) { }

	// RVA: 0x1A718AC Offset: 0x1A718AC VA: 0x1A718AC
	public bool ApplyTargetPlayer(HMGPJFPFGNN playerID, string playerName) { }

	// RVA: 0x1A71CA8 Offset: 0x1A71CA8 VA: 0x1A71CA8
	public bool IsTargetPlayerSelected(HMGPJFPFGNN playerID) { }

	// RVA: 0x1A71DDC Offset: 0x1A71DDC VA: 0x1A71DDC
	public void OnPanelHide() { }

	// RVA: 0x1A71E44 Offset: 0x1A71E44 VA: 0x1A71E44 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1A70084 Offset: 0x1A70084 VA: 0x1A70084
	private void RefreshTargetButtons(AFDNBPBJHOH manager) { }

	// RVA: 0x1A72244 Offset: 0x1A72244 VA: 0x1A72244
	private void OnPlayerTargetSelected(UIToggleButton selectedButton) { }

	// RVA: 0x1A6FB3C Offset: 0x1A6FB3C VA: 0x1A6FB3C
	private void HideTargetName() { }

	// RVA: 0x1A7250C Offset: 0x1A7250C VA: 0x1A7250C
	private void OnTargetButtonClick() { }

	// RVA: 0x1A70FF8 Offset: 0x1A70FF8 VA: 0x1A70FF8
	private void ShowTargetSelection() { }

	// RVA: 0x1A6FE54 Offset: 0x1A6FE54 VA: 0x1A6FE54
	private void HideTargetSelection() { }

	// RVA: 0x1A72564 Offset: 0x1A72564 VA: 0x1A72564
	private void OnTargetPlayerConfirmed(TargetSelectionPlayerData playerData) { }

	// RVA: 0x1A70990 Offset: 0x1A70990 VA: 0x1A70990
	private bool IsPlayerAlive(HMGPJFPFGNN playerID) { }

	// RVA: 0x1A71EA8 Offset: 0x1A71EA8 VA: 0x1A71EA8
	private UIToggleButton[] GetTargetButtons() { }

	// RVA: 0x1A72054 Offset: 0x1A72054 VA: 0x1A72054
	private bool ContainsTarget(IList<uint> targets, KCJACPDJNPE target) { }

	// RVA: 0x1A727F8 Offset: 0x1A727F8 VA: 0x1A727F8
	public void .ctor() { }

	// RVA: 0x1A728B0 Offset: 0x1A728B0 VA: 0x1A728B0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1A728B8 Offset: 0x1A728B8 VA: 0x1A728B8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1A728C0 Offset: 0x1A728C0 VA: 0x1A728C0
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 15714
{

	// Fields
	public UIHudAdminAbuseGamePlayBombController <>4__this; // 0x10
	public NJNJIKMMBGK editingPreset; // 0x18

	// Methods

	// RVA: 0x1A7167C Offset: 0x1A7167C VA: 0x1A7167C
	public void .ctor() { }

	// RVA: 0x1A728C8 Offset: 0x1A728C8 VA: 0x1A728C8
	internal void <OnSaveAsPreset>b__0() { }
}
