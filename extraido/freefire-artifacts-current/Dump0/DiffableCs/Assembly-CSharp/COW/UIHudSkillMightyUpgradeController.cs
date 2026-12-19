// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSkillMightyUpgradeController : UIBaseController, INotifyHudConfigChanged // TypeDefIndex: 22036
{

	// Fields
	private const float FLY_EFFECT_DURATION = 1;
	private const float HIT_VFX_DURATION = 1;
	private const float HIT_LOOP_VFX_DURATION = 1;
	private static readonly ResourceID FLY_EFFECT_RESID; // 0x0
	private UIHudSkillMightyUpgradeView m_View; // 0xB0
	private float m_LastReminderTime; // 0xB8
	private bool m_IsShowing; // 0xBC
	private PMKODBIEEFG m_SkillPowerUpItem; // 0xC0
	private GameObject m_FlyEffectGo; // 0xC8
	private uint m_FlyEffectLoadTicket; // 0xD0
	private EntityVisualEffectManager m_VfxMgr; // 0xD8

	// Properties
	private EntityVisualEffectManager VfxMgr { get; }

	// Methods

	// RVA: 0x38DCC84 Offset: 0x38DCC84 VA: 0x38DCC84
	private EntityVisualEffectManager get_VfxMgr() { }

	// RVA: 0x38DCD14 Offset: 0x38DCD14 VA: 0x38DCD14
	public static ResourceID GetResourceID() { }

	// RVA: 0x38DCDC8 Offset: 0x38DCDC8 VA: 0x38DCDC8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38DCF44 Offset: 0x38DCF44 VA: 0x38DCF44 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x38DD530 Offset: 0x38DD530 VA: 0x38DD530 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x38DD59C Offset: 0x38DD59C VA: 0x38DD59C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x38DD62C Offset: 0x38DD62C VA: 0x38DD62C
	private void OnSkillPowerUpItemChanged(UiSkillPowerupItemChangedContext ctx) { }

	// RVA: 0x38DD6F4 Offset: 0x38DD6F4 VA: 0x38DD6F4
	private void StartFlyInEffect() { }

	// RVA: 0x38DDD28 Offset: 0x38DDD28 VA: 0x38DDD28
	private void OnFlyInEffectLoaded(uint ticket, bool success, Object obj) { }

	// RVA: 0x38DE230 Offset: 0x38DE230 VA: 0x38DE230
	private void OnFlyInEffectFinished() { }

	// RVA: 0x38DDC2C Offset: 0x38DDC2C VA: 0x38DDC2C
	private static Transform TryGetHudVfxParent() { }

	// RVA: 0x38DD9C4 Offset: 0x38DD9C4 VA: 0x38DD9C4
	private Nullable<Vector3> TryGetFlyStartWorldPos() { }

	// RVA: 0x38DD2D4 Offset: 0x38DD2D4 VA: 0x38DD2D4
	private void CancelFlyInEffect() { }

	// RVA: 0x38DDB88 Offset: 0x38DDB88 VA: 0x38DDB88
	private void ShowUpgradeButton() { }

	// RVA: 0x38DD8A4 Offset: 0x38DD8A4 VA: 0x38DD8A4
	private void HideUpgradeButton() { }

	// RVA: 0x38DE52C Offset: 0x38DE52C VA: 0x38DE52C
	private void OnUpgradeBtnClick() { }

	// RVA: 0x38DE778 Offset: 0x38DE778 VA: 0x38DE778
	private void OnLocalPlayerDead() { }

	// RVA: 0x38DE7D8 Offset: 0x38DE7D8 VA: 0x38DE7D8
	private void OnLocalPlayerAlive() { }

	// RVA: 0x38DE854 Offset: 0x38DE854 VA: 0x38DE854
	private void Update() { }

	// RVA: 0x38DE394 Offset: 0x38DE394 VA: 0x38DE394
	private void PlayHitVfx() { }

	// RVA: 0x38DE9D4 Offset: 0x38DE9D4 VA: 0x38DE9D4
	private void PlayHitLoopVfx() { }

	// RVA: 0x38DEB6C Offset: 0x38DEB6C VA: 0x38DEB6C Slot: 56
	public void NotifyHudConfigChanged(HudConfigItem config) { }

	// RVA: 0x38DEBD0 Offset: 0x38DEBD0 VA: 0x38DEBD0
	public void .ctor() { }

	// RVA: 0x38DEC58 Offset: 0x38DEC58 VA: 0x38DEC58
	private static void .cctor() { }

	// RVA: 0x38DECD8 Offset: 0x38DECD8 VA: 0x38DECD8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38DECE0 Offset: 0x38DECE0 VA: 0x38DECE0
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x38DECE8 Offset: 0x38DECE8 VA: 0x38DECE8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x38DECF0 Offset: 0x38DECF0 VA: 0x38DECF0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
