// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseGamePlayRewardController : UIBaseController // TypeDefIndex: 21099
{

	// Fields
	private object m_InputOwnerMatch; // 0xB0
	private bool m_PanelInputInitialized; // 0xB8
	private const int MaxRewardCount = 2;
	private const string SaveFailedTipKey = "T_56_D_ADMINABUSE_TIP29";
	private UIHudAdminAbuseGamePlayRewardView m_View; // 0xC0
	private UIToggleButtonGroup m_PlayerSelectGroup; // 0xC8
	private readonly List<GEEPPNFKBFO> m_SelectedRewards; // 0xD0
	private readonly List<UIHudAdminAbuseGamePlayRewardController.RewardItemDisplay> m_RewardItems; // 0xD8
	private UIHudAdminAbuseGamePlayRewardSelectionController m_RewardSelectionController; // 0xE0
	private UIHudAdminAbuseGamePlayTargetSelectionController m_TargetSelectionController; // 0xE8
	private KCJACPDJNPE m_TargetSelect; // 0xF0
	private HMGPJFPFGNN m_SelectedPlayerID; // 0xF8
	private NJNJIKMMBGK m_EditingPreset; // 0x110

	// Methods

	// RVA: 0x33E3630 Offset: 0x33E3630 VA: 0x33E3630
	public static ResourceID GetResourceID() { }

	// RVA: 0x33E36E4 Offset: 0x33E36E4 VA: 0x33E36E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33E3ABC Offset: 0x33E3ABC VA: 0x33E3ABC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x33E3B3C Offset: 0x33E3B3C VA: 0x33E3B3C
	public void SavePanelInput(int panel) { }

	// RVA: 0x33E40A4 Offset: 0x33E40A4 VA: 0x33E40A4
	public void RestorePanelInput(int panel) { }

	// RVA: 0x33E4FA0 Offset: 0x33E4FA0 VA: 0x33E4FA0
	public void SetViewData() { }

	// RVA: 0x33E5200 Offset: 0x33E5200 VA: 0x33E5200
	public bool IsConditionMet() { }

	// RVA: 0x33E5340 Offset: 0x33E5340 VA: 0x33E5340
	public bool OnConfirmExecute() { }

	// RVA: 0x33E5D9C Offset: 0x33E5D9C VA: 0x33E5D9C
	public bool OnSaveAsPreset() { }

	// RVA: 0x33E6060 Offset: 0x33E6060 VA: 0x33E6060
	public static bool IsSpecifiedTargetAllowed() { }

	// RVA: 0x33E63D4 Offset: 0x33E63D4 VA: 0x33E63D4
	public bool ApplyTargetPlayer(HMGPJFPFGNN playerID, string playerName) { }

	// RVA: 0x33E6778 Offset: 0x33E6778 VA: 0x33E6778
	public bool ApplySavedPreset(NJNJIKMMBGK preset) { }

	// RVA: 0x33E69D8 Offset: 0x33E69D8 VA: 0x33E69D8
	public bool IsTargetPlayerSelected(HMGPJFPFGNN playerID) { }

	// RVA: 0x33E6B0C Offset: 0x33E6B0C VA: 0x33E6B0C
	public void OnPanelHide() { }

	// RVA: 0x33E5674 Offset: 0x33E5674 VA: 0x33E5674
	private void OnEditButtonClick() { }

	// RVA: 0x33E6B7C Offset: 0x33E6B7C VA: 0x33E6B7C
	private void OnRewardsSelected(List<int> selectedIndexes) { }

	// RVA: 0x33E46B8 Offset: 0x33E46B8 VA: 0x33E46B8
	private void RenderSelectedRewards() { }

	// RVA: 0x33E6FB4 Offset: 0x33E6FB4 VA: 0x33E6FB4
	private UIHudAdminAbuseGamePlayRewardController.RewardItemDisplay GetOrCreateRewardItem(int index) { }

	// RVA: 0x33E74F0 Offset: 0x33E74F0 VA: 0x33E74F0
	private void OnRewardDeleted(GEEPPNFKBFO config) { }

	// RVA: 0x33E3ECC Offset: 0x33E3ECC VA: 0x33E3ECC
	private List<uint> GetSelectedRewardIDs() { }

	// RVA: 0x33E4240 Offset: 0x33E4240 VA: 0x33E4240
	private bool ApplySelectedRewardIDs(IList<uint> rewardIDs) { }

	// RVA: 0x33E6848 Offset: 0x33E6848 VA: 0x33E6848
	private bool ApplyTargetSelect(KCJACPDJNPE targetSelect) { }

	// RVA: 0x33E6ECC Offset: 0x33E6ECC VA: 0x33E6ECC
	private bool ContainsReward(uint rewardID) { }

	// RVA: 0x33E73F8 Offset: 0x33E73F8 VA: 0x33E73F8
	private static BaseItemInfo CreateItemInfo(GEEPPNFKBFO config) { }

	// RVA: 0x33E49B4 Offset: 0x33E49B4 VA: 0x33E49B4
	private void RefreshTargetButtons(AFDNBPBJHOH manager) { }

	// RVA: 0x33E77D8 Offset: 0x33E77D8 VA: 0x33E77D8
	private void OnPlayerTargetSelected(UIToggleButton selectedButton) { }

	// RVA: 0x33E7A4C Offset: 0x33E7A4C VA: 0x33E7A4C
	private void HideTargetName() { }

	// RVA: 0x33E7B24 Offset: 0x33E7B24 VA: 0x33E7B24
	private void OnTargetButtonClick() { }

	// RVA: 0x33E59F4 Offset: 0x33E59F4 VA: 0x33E59F4
	private void ShowTargetSelection() { }

	// RVA: 0x33E7B84 Offset: 0x33E7B84 VA: 0x33E7B84
	private void OnTargetPlayerConfirmed(TargetSelectionPlayerData playerData) { }

	// RVA: 0x33E3CE4 Offset: 0x33E3CE4 VA: 0x33E3CE4
	private void HideRewardSelection() { }

	// RVA: 0x33E3DD8 Offset: 0x33E3DD8 VA: 0x33E3DD8
	private void HideTargetSelection() { }

	// RVA: 0x33E7624 Offset: 0x33E7624 VA: 0x33E7624
	private UIToggleButton[] GetTargetButtons() { }

	// RVA: 0x33E6208 Offset: 0x33E6208 VA: 0x33E6208
	private static bool ContainsTarget(IList<uint> targets, KCJACPDJNPE target) { }

	// RVA: 0x33E7D3C Offset: 0x33E7D3C VA: 0x33E7D3C
	public void .ctor() { }

	// RVA: 0x33E7E84 Offset: 0x33E7E84 VA: 0x33E7E84
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33E7E8C Offset: 0x33E7E8C VA: 0x33E7E8C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RewardItemDisplay // TypeDefIndex: 21096
{

	// Fields
	public GameObject Root; // 0x10
	public UIStandardItemMiniController ItemController; // 0x18
	public UIButton DeleteButton; // 0x20
	public GEEPPNFKBFO Config; // 0x28

	// Methods

	// RVA: 0x33E74E8 Offset: 0x33E74E8 VA: 0x33E74E8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 21097
{

	// Fields
	public UIHudAdminAbuseGamePlayRewardController <>4__this; // 0x10
	public NJNJIKMMBGK editingPreset; // 0x18

	// Methods

	// RVA: 0x33E6058 Offset: 0x33E6058 VA: 0x33E6058
	public void .ctor() { }

	// RVA: 0x33E7E94 Offset: 0x33E7E94 VA: 0x33E7E94
	internal void <OnSaveAsPreset>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass31_0 // TypeDefIndex: 21098
{

	// Fields
	public UIHudAdminAbuseGamePlayRewardController <>4__this; // 0x10
	public UIHudAdminAbuseGamePlayRewardController.RewardItemDisplay item; // 0x18

	// Methods

	// RVA: 0x33E74E0 Offset: 0x33E74E0 VA: 0x33E74E0
	public void .ctor() { }

	// RVA: 0x33E7ECC Offset: 0x33E7ECC VA: 0x33E7ECC
	internal void <GetOrCreateRewardItem>b__0() { }
}
