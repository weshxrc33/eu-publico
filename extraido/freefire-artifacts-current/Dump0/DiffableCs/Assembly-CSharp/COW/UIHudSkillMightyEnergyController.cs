// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSkillMightyEnergyController : UIBaseController // TypeDefIndex: 22035
{

	// Fields
	private const string ENERGY_FULL_TIPS_LOC_KEY_WITH_POWERUP = "T_54_U_Ninth_GP_SkillMighty_FULL2";
	private const string ENERGY_FULL_TIPS_LOC_KEY_WITHOUT_POWERUP = "T_54_U_Ninth_GP_SkillMighty_FULL1";
	private const string ENERGY_FULL_TIPS_UI_RES = "UIHUDACTIVITYTWEENTIPS_NINTH_GP_SKILLMIGHTY";
	private const float ENERGY_GROW_VFX_DURATION = 1;
	private const float ENERGY_FULL_VFX_DURATION = 1;
	private UIHudSkillMightyEnergyView m_View; // 0xB0
	private bool m_IsEnergyFull; // 0xB8
	private EntityVisualEffectManager m_VfxMgr; // 0xC0

	// Properties
	private EntityVisualEffectManager VfxMgr { get; }

	// Methods

	// RVA: 0x38DB5D0 Offset: 0x38DB5D0 VA: 0x38DB5D0
	private EntityVisualEffectManager get_VfxMgr() { }

	// RVA: 0x38DB660 Offset: 0x38DB660 VA: 0x38DB660
	public static ResourceID GetResourceID() { }

	// RVA: 0x38DB714 Offset: 0x38DB714 VA: 0x38DB714 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38DB890 Offset: 0x38DB890 VA: 0x38DB890 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x38DB918 Offset: 0x38DB918 VA: 0x38DB918 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x38DBC68 Offset: 0x38DBC68 VA: 0x38DBC68
	private void OnAddLocalPlayer() { }

	// RVA: 0x38DBCC8 Offset: 0x38DBCC8 VA: 0x38DBCC8
	private void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x38DBD30 Offset: 0x38DBD30 VA: 0x38DBD30
	private void OnEnergyChanged(uint oldValue, uint newValue) { }

	// RVA: 0x38DBADC Offset: 0x38DBADC VA: 0x38DBADC
	public void RefreshEnergy() { }

	// RVA: 0x38DBDD0 Offset: 0x38DBDD0 VA: 0x38DBDD0
	private void UpdateFill(uint energy) { }

	// RVA: 0x38DC968 Offset: 0x38DC968 VA: 0x38DC968
	public void SetSide(bool showOnRight) { }

	// RVA: 0x38DCA84 Offset: 0x38DCA84 VA: 0x38DCA84
	public bool TryGetFillSpriteWorldPosition(out Vector3 worldPosition) { }

	// RVA: 0x38DBFFC Offset: 0x38DBFFC VA: 0x38DBFFC
	private void PlayEnergyGrowVfx() { }

	// RVA: 0x38DC718 Offset: 0x38DC718 VA: 0x38DC718
	private void PlayEnergyFullVfx() { }

	// RVA: 0x38DC254 Offset: 0x38DC254 VA: 0x38DC254
	private void ShowEnergyFullBannerTips() { }

	// RVA: 0x38DCBE4 Offset: 0x38DCBE4 VA: 0x38DCBE4
	public void .ctor() { }

	// RVA: 0x38DCC6C Offset: 0x38DCC6C VA: 0x38DCC6C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38DCC74 Offset: 0x38DCC74 VA: 0x38DCC74
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x38DCC7C Offset: 0x38DCC7C VA: 0x38DCC7C
	public void <>iFixBaseProxy_OnUIReInit() { }
}
