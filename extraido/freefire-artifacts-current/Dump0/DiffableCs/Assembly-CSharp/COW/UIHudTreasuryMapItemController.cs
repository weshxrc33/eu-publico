// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudTreasuryMapItemController : UIBaseController // TypeDefIndex: 22159
{

	// Fields
	private UIHudTreasuryMapItemView m_View; // 0xB0
	public static readonly Color TreasuryBgCanOpen; // 0x0
	public static readonly Color TreasuryIconCanOpen; // 0x10
	public static readonly Color TreasuryBgWaitOpenByMission; // 0x20
	public static readonly Color TreasuryIconWaitOpenByMission; // 0x30
	public static readonly Color TreasuryBgOpened; // 0x40
	public static readonly Color TreasuryIconOpened; // 0x50
	public static readonly Color TreasuryProgressNormal; // 0x60
	public static readonly Color TreasuryProgressRed; // 0x70
	public static readonly Color TreasuryLandCollapseGradientTop; // 0x80
	public static readonly Color TreasuryLandCollapseGradientBottom; // 0x90
	private int m_CurrentCountDown; // 0xB8
	private MutableString m_CountStr; // 0xC0
	private EUIHudTreasuryMapState m_State; // 0xC8
	private LevelTreasury m_Treasury; // 0xD0
	private const string LandCollapseTreasuryVfxResName = "UIFX_WL26_TREASURY";
	private bool m_IsInLandCollapseRegion; // 0xD8
	private VisualInstanceHolder m_LandCollapseVfxHolder; // 0xE0
	private bool m_UseLandCollapseGradient; // 0xE8
	private bool m_CountdownAppearanceValid; // 0xE9
	private bool m_CountdownWasMissionTreasury; // 0xEA
	private bool m_CountdownWasOpened; // 0xEB
	private bool m_CountdownUsedLandCollapseGradient; // 0xEC
	private GameObject m_ShadowBg; // 0xF0
	private bool m_WasTreasuryOpened; // 0xF8
	private UIBasicSprite.ApplyGradient m_OriginalBgGradient; // 0xFC
	private Color m_OriginalBgGradientTop; // 0x100
	private Color m_OriginalBgGradientBottom; // 0x110
	private const float m_VfxMaxWeight = 118;
	private float m_VfxScale; // 0x120
	private bool m_InTriggerAllIsEnemy; // 0x124
	private VisualInstanceHolder m_SelfScanningBlueVfxHolder; // 0x128
	private VisualInstanceHolder m_EnemyScanningRedVfxHolder; // 0x130
	private VisualInstanceHolder m_InTriggerAllIsEnemyVfx; // 0x138
	private uint m_UpgradeVfxDelayCall; // 0x140

	// Properties
	public bool UsesLandCollapseSkin { get; }
	public bool IsTreasuryOpened { get; }

	// Methods

	// RVA: 0x396AC2C Offset: 0x396AC2C VA: 0x396AC2C
	public bool get_UsesLandCollapseSkin() { }

	// RVA: 0x396AC84 Offset: 0x396AC84 VA: 0x396AC84
	public bool get_IsTreasuryOpened() { }

	// RVA: 0x396AD7C Offset: 0x396AD7C VA: 0x396AD7C
	public static ResourceID GetResourceID() { }

	// RVA: 0x396AE28 Offset: 0x396AE28 VA: 0x396AE28 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x396AE88 Offset: 0x396AE88 VA: 0x396AE88
	public static bool DontDestroy() { }

	// RVA: 0x396AED4 Offset: 0x396AED4 VA: 0x396AED4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x396B090 Offset: 0x396B090 VA: 0x396B090 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x396BAD8 Offset: 0x396BAD8 VA: 0x396BAD8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x396BD68 Offset: 0x396BD68 VA: 0x396BD68
	public void SetData(float scale) { }

	// RVA: 0x396BDE0 Offset: 0x396BDE0 VA: 0x396BDE0
	private void Update() { }

	// RVA: 0x396C5F8 Offset: 0x396C5F8 VA: 0x396C5F8
	public void SetInfo(EUIHudTreasuryMapState state, LevelTreasury levelTreasury) { }

	// RVA: 0x396B7BC Offset: 0x396B7BC VA: 0x396B7BC
	private void RefreshLandCollapseSkin(bool forceRefresh = false) { }

	// RVA: 0x396D6C0 Offset: 0x396D6C0 VA: 0x396D6C0
	private void LogLandCollapseSkinState(bool hasSetting, bool wl26Enabled, bool hasManager, int regionID) { }

	// RVA: 0x396B3C8 Offset: 0x396B3C8 VA: 0x396B3C8
	private void RestoreTreasuryBg() { }

	// RVA: 0x396D3D4 Offset: 0x396D3D4 VA: 0x396D3D4
	private void RefreshLandCollapseVfx(bool isInLandCollapseRegion) { }

	// RVA: 0x396D754 Offset: 0x396D754 VA: 0x396D754
	private void ReleaseLandCollapseVfx() { }

	// RVA: 0x396A874 Offset: 0x396A874 VA: 0x396A874
	public static string GetTreasuryBgSpriteName(LevelTreasury treasury, EUIHudTreasuryMapState state) { }

	// RVA: 0x396C24C Offset: 0x396C24C VA: 0x396C24C
	private void RefreshCountdownColors(bool forceRefresh = false) { }

	// RVA: 0x396D7D8 Offset: 0x396D7D8 VA: 0x396D7D8
	private void OnObserverChanged(ObserverSwitchContext ctx) { }

	// RVA: 0x396D90C Offset: 0x396D90C VA: 0x396D90C
	private void OnSpectatorChanged(UiSpectatorSelfAndTeammateInfoToggleContext ctx) { }

	// RVA: 0x396D994 Offset: 0x396D994 VA: 0x396D994
	private void OnTreasuryUpgraded(uint treasuryID) { }

	// RVA: 0x396DD08 Offset: 0x396DD08 VA: 0x396DD08
	public bool CheckPositionInArea(Vector3 position) { }

	// RVA: 0x396BC2C Offset: 0x396BC2C VA: 0x396BC2C
	private void TryReleaseAllVfxHolders(bool releaseLandCollapseVfx = true) { }

	// RVA: 0x396D2A0 Offset: 0x396D2A0 VA: 0x396D2A0
	private void SetVfxScale() { }

	// RVA: 0x396DE14 Offset: 0x396DE14 VA: 0x396DE14
	public uint GetLevelObjectID() { }

	// RVA: 0x396DEE4 Offset: 0x396DEE4 VA: 0x396DEE4
	private void InTriggerAllIsEnemyChanged(uint id, uint boolValue) { }

	// RVA: 0x396D128 Offset: 0x396D128 VA: 0x396D128
	private void ShowAllIsEnemyVfx(bool show) { }

	// RVA: 0x396DFB4 Offset: 0x396DFB4 VA: 0x396DFB4
	private void ShowUpgradeVFX() { }

	// RVA: 0x396E038 Offset: 0x396E038 VA: 0x396E038
	public void .ctor() { }

	// RVA: 0x396E0C0 Offset: 0x396E0C0 VA: 0x396E0C0
	private static void .cctor() { }

	// RVA: 0x396E224 Offset: 0x396E224 VA: 0x396E224
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x396E22C Offset: 0x396E22C VA: 0x396E22C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x396E234 Offset: 0x396E234 VA: 0x396E234
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x396E23C Offset: 0x396E23C VA: 0x396E23C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
