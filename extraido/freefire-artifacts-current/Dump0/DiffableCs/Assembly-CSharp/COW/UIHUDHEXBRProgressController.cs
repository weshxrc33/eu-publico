// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDHEXBRProgressController : UIBaseController // TypeDefIndex: 16908
{

	// Fields
	public const uint VISIBILITY_STATE_HEXBRCanReviveWhenDead = 268435456;
	private UIHUDHEXBRBuildPanelController m_BuildPanelCtrl; // 0xB0
	private UIHUDHEXBRBonusPanelController m_BonusPanelCtrl; // 0xB8
	private bool m_CanShowWhenDead; // 0xC0
	private bool m_IsReadOnlyDeathObserver; // 0xC1
	private Player m_HEXCSAutoOpenPlayer; // 0xC8
	private ushort m_HEXCSAutoOpenedRound; // 0xD0

	// Methods

	// RVA: 0x1FA5D50 Offset: 0x1FA5D50 VA: 0x1FA5D50
	public static ResourceID GetResourceID() { }

	// RVA: 0x1FA5E04 Offset: 0x1FA5E04 VA: 0x1FA5E04 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1FA63C0 Offset: 0x1FA63C0 VA: 0x1FA63C0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1FA64D4 Offset: 0x1FA64D4 VA: 0x1FA64D4
	public void SetViewData() { }

	// RVA: 0x1FA6894 Offset: 0x1FA6894 VA: 0x1FA6894
	private void Update() { }

	// RVA: 0x1FA61D4 Offset: 0x1FA61D4 VA: 0x1FA61D4
	private void RefreshDeadVisibility() { }

	// RVA: 0x1FA6CF0 Offset: 0x1FA6CF0 VA: 0x1FA6CF0
	private void OnReviveZoneChanged() { }

	// RVA: 0x1FA6A84 Offset: 0x1FA6A84 VA: 0x1FA6A84
	private bool CanShowWhenLocalPlayerDead() { }

	// RVA: 0x1FA6960 Offset: 0x1FA6960 VA: 0x1FA6960
	private bool IsReadOnlyDeathObserverState() { }

	// RVA: 0x1FA6D50 Offset: 0x1FA6D50 VA: 0x1FA6D50
	private Player GetDeathObserverTargetPlayer() { }

	// RVA: 0x1FA6E54 Offset: 0x1FA6E54 VA: 0x1FA6E54
	public bool IsBuildPanelVisible() { }

	// RVA: 0x1FA6F38 Offset: 0x1FA6F38 VA: 0x1FA6F38
	private void NotifyBuildPanelVisibleChanged(bool visible) { }

	// RVA: 0x1FA7008 Offset: 0x1FA7008 VA: 0x1FA7008
	private void OpenBuildPanel(bool forceEnterAnim = false) { }

	// RVA: 0x1FA7488 Offset: 0x1FA7488 VA: 0x1FA7488
	private void OpenBonusPanel() { }

	// RVA: 0x1FA77A0 Offset: 0x1FA77A0 VA: 0x1FA77A0
	private void OnOpenBuildPanel() { }

	// RVA: 0x1FA7974 Offset: 0x1FA7974 VA: 0x1FA7974
	private void OnOpenBonusPanel() { }

	// RVA: 0x1FA79D4 Offset: 0x1FA79D4 VA: 0x1FA79D4
	private void OnPendingAttributeUpdate() { }

	// RVA: 0x1FA652C Offset: 0x1FA652C VA: 0x1FA652C
	private void TryAutoOpenBuildPanelInCabin() { }

	// RVA: 0x1FA7804 Offset: 0x1FA7804 VA: 0x1FA7804
	private void TryOpenBuildPanel(bool forceEnterAnim = false) { }

	// RVA: 0x1FA7A34 Offset: 0x1FA7A34 VA: 0x1FA7A34
	private void OnLocalPlayerBeHit(LocalplayerBehitContext ctx) { }

	// RVA: 0x1FA7D14 Offset: 0x1FA7D14 VA: 0x1FA7D14
	private void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x1FA7D7C Offset: 0x1FA7D7C VA: 0x1FA7D7C
	private void OnQuitRevive(uint playerId) { }

	// RVA: 0x1FA7EC8 Offset: 0x1FA7EC8 VA: 0x1FA7EC8
	private void OnBuildPanelHide() { }

	// RVA: 0x1FA7F24 Offset: 0x1FA7F24 VA: 0x1FA7F24
	public void .ctor() { }

	// RVA: 0x1FA7FBC Offset: 0x1FA7FBC VA: 0x1FA7FBC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1FA7FC4 Offset: 0x1FA7FC4 VA: 0x1FA7FC4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
