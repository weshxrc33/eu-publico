// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudTreasuryMarkShowController : UIBaseController // TypeDefIndex: 22160
{

	// Fields
	private TreasuryMarkShowView m_View; // 0xB0
	private int m_CurrentCountDown; // 0xB8
	private MutableString m_CountStr; // 0xC0
	private EUIHudTreasuryMapState m_State; // 0xC8
	private LevelTreasury m_Treasury; // 0xD0
	private bool m_UseLandCollapseGradient; // 0xD8
	private GameObject m_ShadowBg; // 0xE0
	private UIBasicSprite.ApplyGradient m_OriginalBgGradient; // 0xE8
	private Color m_OriginalBgGradientTop; // 0xEC
	private Color m_OriginalBgGradientBottom; // 0xFC

	// Methods

	// RVA: 0x396E244 Offset: 0x396E244 VA: 0x396E244
	public static ResourceID GetResourceID() { }

	// RVA: 0x396E2F0 Offset: 0x396E2F0 VA: 0x396E2F0 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x396E350 Offset: 0x396E350 VA: 0x396E350 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x396E500 Offset: 0x396E500 VA: 0x396E500 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x396EF28 Offset: 0x396EF28 VA: 0x396EF28 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x396EFFC Offset: 0x396EFFC VA: 0x396EFFC
	private void Update() { }

	// RVA: 0x396F6E0 Offset: 0x396F6E0 VA: 0x396F6E0
	public void SetInfo(EUIHudTreasuryMapState state, LevelTreasury levelTreasury) { }

	// RVA: 0x396EC54 Offset: 0x396EC54 VA: 0x396EC54
	private void RefreshLandCollapseSkin(bool forceRefresh = false) { }

	// RVA: 0x396E7E0 Offset: 0x396E7E0 VA: 0x396E7E0
	private void RestoreTreasuryBg() { }

	// RVA: 0x396F3CC Offset: 0x396F3CC VA: 0x396F3CC
	private void RefreshCountdownColors() { }

	// RVA: 0x396FCA0 Offset: 0x396FCA0 VA: 0x396FCA0
	public void OnTreasuryUpgraded(uint treasuryID) { }

	// RVA: 0x396FDC0 Offset: 0x396FDC0 VA: 0x396FDC0
	private void OnObserverChanged(ObserverSwitchContext ctx) { }

	// RVA: 0x396FEC0 Offset: 0x396FEC0 VA: 0x396FEC0
	private void OnSpectatorChanged(UiSpectatorSelfAndTeammateInfoToggleContext ctx) { }

	// RVA: 0x396FF48 Offset: 0x396FF48 VA: 0x396FF48
	public void .ctor() { }

	// RVA: 0x396FFD0 Offset: 0x396FFD0 VA: 0x396FFD0
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x396FFD8 Offset: 0x396FFD8 VA: 0x396FFD8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x396FFE0 Offset: 0x396FFE0 VA: 0x396FFE0
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x396FFE8 Offset: 0x396FFE8 VA: 0x396FFE8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
