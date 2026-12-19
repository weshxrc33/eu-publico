// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDHexMainButtonController : UIBaseController // TypeDefIndex: 16914
{

	// Fields
	public const uint VISIBILITY_STATE_HEXBRCanReviveWhenDead = 268435456;
	private UIHUDHexMainButtonView m_View; // 0xB0
	private uint m_UpgradeHintVfxHolder; // 0xB8
	private bool m_IsBuildPanelVisible; // 0xBC
	private bool m_CanShowWhenDead; // 0xBD
	private bool m_IsReadOnlyDeathObserver; // 0xBE
	private const string UpgradeHintEffectResName = "UIFX_UIHUDHEXBRBUILDCARD_BTN";
	private const float DefaultHypeValuePerLevel = 1000;

	// Methods

	// RVA: 0x1FB10BC Offset: 0x1FB10BC VA: 0x1FB10BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1FB1170 Offset: 0x1FB1170 VA: 0x1FB1170 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1FB1B4C Offset: 0x1FB1B4C VA: 0x1FB1B4C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1FB1C38 Offset: 0x1FB1C38 VA: 0x1FB1C38 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1FB1D60 Offset: 0x1FB1D60 VA: 0x1FB1D60 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1FB1DCC Offset: 0x1FB1DCC VA: 0x1FB1DCC
	private void Update() { }

	// RVA: 0x1FB1A9C Offset: 0x1FB1A9C VA: 0x1FB1A9C
	private void RefreshDeadVisibility() { }

	// RVA: 0x1FB21C4 Offset: 0x1FB21C4 VA: 0x1FB21C4
	private void OnReviveZoneChanged() { }

	// RVA: 0x1FB1F50 Offset: 0x1FB1F50 VA: 0x1FB1F50
	private bool CanShowWhenLocalPlayerDead() { }

	// RVA: 0x1FB1E2C Offset: 0x1FB1E2C VA: 0x1FB1E2C
	private bool IsReadOnlyDeathObserverState() { }

	// RVA: 0x1FB222C Offset: 0x1FB222C VA: 0x1FB222C
	private Player GetDeathObserverTargetPlayer() { }

	// RVA: 0x1FB2330 Offset: 0x1FB2330 VA: 0x1FB2330
	public void SetViewData() { }

	// RVA: 0x1FB2388 Offset: 0x1FB2388 VA: 0x1FB2388
	private Player GetBuildOwnerPlayer() { }

	// RVA: 0x1FB1BC0 Offset: 0x1FB1BC0 VA: 0x1FB1BC0
	private void RefreshView() { }

	// RVA: 0x1FB173C Offset: 0x1FB173C VA: 0x1FB173C
	private void SyncBuildPanelVisible() { }

	// RVA: 0x1FB24BC Offset: 0x1FB24BC VA: 0x1FB24BC
	private void RefreshLevelBadge() { }

	// RVA: 0x1FB18E0 Offset: 0x1FB18E0 VA: 0x1FB18E0
	private void RefreshLevelBadgeIcon() { }

	// RVA: 0x1FB1A04 Offset: 0x1FB1A04 VA: 0x1FB1A04
	private void RefreshLevelBadgeCommon2() { }

	// RVA: 0x1FB27D8 Offset: 0x1FB27D8 VA: 0x1FB27D8
	private void RefreshProgress() { }

	// RVA: 0x1FB2EEC Offset: 0x1FB2EEC VA: 0x1FB2EEC
	private float GetCurrentLevelProgress() { }

	// RVA: 0x1FB2DE8 Offset: 0x1FB2DE8 VA: 0x1FB2DE8
	private bool IsAtMaxLevel() { }

	// RVA: 0x1FB2D00 Offset: 0x1FB2D00 VA: 0x1FB2D00
	private bool HasPendingUpgrade() { }

	// RVA: 0x1FB29E8 Offset: 0x1FB29E8 VA: 0x1FB29E8
	private void RefreshUpgradeHintEffect() { }

	// RVA: 0x1FB31BC Offset: 0x1FB31BC VA: 0x1FB31BC
	private void AttachUpgradeHintEffect() { }

	// RVA: 0x1FB1CA4 Offset: 0x1FB1CA4 VA: 0x1FB1CA4
	private void DetachUpgradeHintEffect() { }

	// RVA: 0x1FB3080 Offset: 0x1FB3080 VA: 0x1FB3080
	private bool CanUpgrade() { }

	// RVA: 0x1FB2A64 Offset: 0x1FB2A64 VA: 0x1FB2A64
	private ushort GetMaxSelectedLevel(Dictionary<byte, uint> selectedBuilds) { }

	// RVA: 0x1FB2C28 Offset: 0x1FB2C28 VA: 0x1FB2C28
	private byte GetPendingLevel(List<MHHNLEJBAJL> pendingBuilds) { }

	// RVA: 0x1FB340C Offset: 0x1FB340C VA: 0x1FB340C
	private void OnBtnLevelBadgeClick() { }

	// RVA: 0x1FB351C Offset: 0x1FB351C VA: 0x1FB351C
	private void OnBuildInfoChanged() { }

	// RVA: 0x1FB3584 Offset: 0x1FB3584 VA: 0x1FB3584
	private void OnHypeValueChange(ushort value, ushort value1) { }

	// RVA: 0x1FB3600 Offset: 0x1FB3600 VA: 0x1FB3600
	private void OnHypeLevelChange(ushort newLevel, bool isLevelUp) { }

	// RVA: 0x1FB3694 Offset: 0x1FB3694 VA: 0x1FB3694
	private void OnMaxHypeValueChange(ushort value) { }

	// RVA: 0x1FB36FC Offset: 0x1FB36FC VA: 0x1FB36FC
	private void OnMaxHypeLevelChange(ushort value) { }

	// RVA: 0x1FB376C Offset: 0x1FB376C VA: 0x1FB376C
	private void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x1FB37DC Offset: 0x1FB37DC VA: 0x1FB37DC
	private void OnQuitRevive(uint playerId) { }

	// RVA: 0x1FB3928 Offset: 0x1FB3928 VA: 0x1FB3928
	private void OnBuildPanelVisibleChanged(bool flag) { }

	// RVA: 0x1FB39A4 Offset: 0x1FB39A4 VA: 0x1FB39A4
	public void .ctor() { }

	// RVA: 0x1FB3A3C Offset: 0x1FB3A3C VA: 0x1FB3A3C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1FB3A44 Offset: 0x1FB3A44 VA: 0x1FB3A44
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1FB3A4C Offset: 0x1FB3A4C VA: 0x1FB3A4C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1FB3A54 Offset: 0x1FB3A54 VA: 0x1FB3A54
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
