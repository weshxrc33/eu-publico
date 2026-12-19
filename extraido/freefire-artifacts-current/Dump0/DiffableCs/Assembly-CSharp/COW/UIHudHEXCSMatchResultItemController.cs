// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudHEXCSMatchResultItemController : UIHudTeamBattleMatchResultItemController // TypeDefIndex: 17832
{

	// Fields
	private const int BuildIconCount = 2;
	private readonly List<UIHUDHEXBRBuildIconController> m_BuildIcons; // 0x310
	private readonly List<IHexBuildCardInfo> m_BuildCards; // 0x318
	private UIHexBRBuildTipsController m_BuildTips; // 0x320
	private UIClickMask m_BuildTipsClickMask; // 0x328

	// Methods

	// RVA: 0x246D984 Offset: 0x246D984 VA: 0x246D984
	public static ResourceID GetResourceID() { }

	// RVA: 0x246DA30 Offset: 0x246DA30 VA: 0x246DA30 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x246DB94 Offset: 0x246DB94 VA: 0x246DB94 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x246DD20 Offset: 0x246DD20 VA: 0x246DD20 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x246DD8C Offset: 0x246DD8C VA: 0x246DD8C Slot: 78
	protected override void OnSetPlayerData(TeammateStats data, bool single) { }

	// RVA: 0x246DE28 Offset: 0x246DE28 VA: 0x246DE28
	private void ClearBadges() { }

	// RVA: 0x246E03C Offset: 0x246E03C VA: 0x246E03C
	private void UpdateBuildInfo(TeammateStats data) { }

	// RVA: 0x246E634 Offset: 0x246E634 VA: 0x246E634
	private void OnBuildBtnClick() { }

	// RVA: 0x246EB60 Offset: 0x246EB60 VA: 0x246EB60
	private void OnBuildIconClick(GameObject go) { }

	// RVA: 0x246E694 Offset: 0x246E694 VA: 0x246E694
	private void ToggleBuildTips() { }

	// RVA: 0x246DC00 Offset: 0x246DC00 VA: 0x246DC00
	private void CloseBuildTips() { }

	// RVA: 0x246EBC8 Offset: 0x246EBC8 VA: 0x246EBC8
	public void .ctor() { }

	// RVA: 0x246ECA8 Offset: 0x246ECA8 VA: 0x246ECA8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x246ECB0 Offset: 0x246ECB0 VA: 0x246ECB0
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x246ECB8 Offset: 0x246ECB8 VA: 0x246ECB8
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x246ECC0 Offset: 0x246ECC0 VA: 0x246ECC0
	public void <>iFixBaseProxy_OnSetPlayerData(TeammateStats P0, bool P1) { }
}
