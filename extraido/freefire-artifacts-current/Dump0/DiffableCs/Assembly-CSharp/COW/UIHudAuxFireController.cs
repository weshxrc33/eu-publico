// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAuxFireController : UIHudButtonBaseController, IUIHUDBridgeUGC // TypeDefIndex: 21122
{

	// Fields
	private UIHudAuxFireView m_View; // 0xB8
	private const string SPRITE_ICON_AUX_FIRE = "UI_btn_fire";
	private const string ACTION_CANCEL_FIRE = "Action8";
	private const string ACTION_AUX_FIRE = "ACTION_AUX_FIRE";
	private const string SPRITE_ICON_GRENADE = "UI_icon_Grenade";
	private const string SPRITE_ICON_CAMPFIRE = "UI_btn_Bonfire";
	private const string SPRITE_ICON_CAREPACKAGE = "UI_icon_AirdropBar";
	private const string SPRITE_ICON_ICEWALL = "UI_icon_GlooShield";
	private const string SPRITE_ICON_LANDMINE = "UI_icon_Landmine";
	private const string SPRITE_ICON_GRAPPLINGHOOK = "UI_icon_GrapplingHook";
	private const string SPRITE_ICON_MINISENTRY = "UI_icon_MiniSentryGun";
	private const string SPRITE_ICON_FLASH = "UI_icon_EW_Flash";
	private const string SPRITE_ICON_SMOKE = "UI_icon_SmokeBomb";
	private const string SPRITE_ICON_WATERBALL = "UI_icon_waterball";
	private const string SPRITE_ICON_CANCEL_CHARGE = "UI_settle_Close";
	private const string SPRITE_ICON_PAINTSPRAYER = "Icon_paintsprayer_second_year_hud";
	private const string SPRITE_ICON_DUMMY = "UI_icon_DUMMY_2";
	private const string SPRITE_ICON_Fireworks = "UI_Icon_fireworks";
	private const string SPRITE_ICON_DICE = "UI_Icon_dice";
	private const string SPRITE_ICON_MAGNETICFIELD = "UI_icon_MagneticField";
	private const string SPRITE_ICON_FROZENGRENADE = "UI_icon_ice_grenade";
	private const string SPRITE_ICON_SNOWBALL = "Icon_HUD_Snowball";
	private const string SPRITE_ICON_FLAMEFLASK = "FF_ingame_hud_LWSO_Molotov";
	private const string SPRITE_ICON_SMOKEFLASK = "FF_ingame_hud_LWSO_Poison";
	private const string SPRITE_ICON_DREAMLANDBOY_PET_FIRE = "ui_icon_skill_DreamlandBoy";
	private const string SPRITE_ICON_JUMPPAD = "UI_icon_JumpBoard";
	private const string SPRITE_ICON_Catapult = "UI_Icon_PropCatapult";
	private const string SPRITE_ICON_Teleport = "UI_icon_PortalsforPersonal";
	private const string SPRITE_ICON_TeamGather = "UI_icon_TeamAggregator";
	private const string SPRITE_ICON_TELESCOPE = "FF_UI_Pet_Flyingcreature_icon";
	private const string SPRITE_ICON_DEICEWALL = "UI_icon_Grenade_Countericewall";
	private const string SPRITE_ICON_PERSONALSHOP = "Ingame_Icon_Loadout3_TacticalStore";
	private const string SPRITE_ICON_MAPTHROWER = "Ingame_Icon_Loadout3_TacticalStore";
	private const string SPRITE_ICON_TEAMBUFFSUPPORTER = "Ingame_Icon_Loadout3_TeamEnhancer";
	private const string SPRITE_ICON_REINFORCEDANVIL = "Ingame_Icon_Loadout3_Reinforced";
	private const string SPRITE_ICON_VEHICLE_DROP = "UI_Icon_item_Vehicledrop";
	private const string SPRITE_ICON_HUD_SUPPLYBOX = "Icon_HUD_SupplyBox";
	private const string SPRITE_ICON_HUD_GAMEMISSION = "Icon_HUD_BountyDevice";
	private const string SPRITE_ICON_MULTIEXPLOSIVE = "UI_icon_Electric_grenade";
	private const string SPRITE_ICON_EMP = "UI_icon_Flash_EMP";
	private const string SPRITE_ICON_DART = "FF_ingame_hud_WL25_GP_Dart";
	private const string SPRITE_ICON_MeteoritesSummonItem = "FF_UI_NIP26_GP_Icon_airdrop";
	private ELeftFireSetting m_ShowTiming; // 0xC0
	private bool m_Sighting; // 0xC4
	private string m_strButtonAction; // 0xC8
	private Color m_BtnSpriteInitColor; // 0xD0
	public static Color COLOR_GREY; // 0x0
	private BitArrayBoolean m_IsVisible; // 0xE0
	public const uint AuxAimingVisible = 1;
	public const uint VISIBILITY_STATE_IIVFloatingLand = 268435456;
	private BitArrayBoolean m_IsDisable; // 0xE8
	public const uint UGCDisable = 1;
	public const uint InvincibleDisable = 2;

	// Methods

	// RVA: 0x33F95A8 Offset: 0x33F95A8 VA: 0x33F95A8
	public static ResourceID GetResourceID() { }

	// RVA: 0x33F9654 Offset: 0x33F9654 VA: 0x33F9654 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33FA018 Offset: 0x33FA018 VA: 0x33FA018
	private void InitIsNewUI() { }

	// RVA: 0x33FA150 Offset: 0x33FA150 VA: 0x33FA150 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x33FA8A4 Offset: 0x33FA8A4 VA: 0x33FA8A4
	private void OnContFireChange(bool b) { }

	// RVA: 0x33FA9E0 Offset: 0x33FA9E0 VA: 0x33FA9E0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x33FAFA8 Offset: 0x33FAFA8 VA: 0x33FAFA8
	private void OnShowNewItemFire(UiNewitemOnHandContext ctx) { }

	// RVA: 0x33FC530 Offset: 0x33FC530 VA: 0x33FC530
	private void TrySetWeaponSpriteNormalFromConfig(LLKBKJNHFAO weapon) { }

	// RVA: 0x33FC5D4 Offset: 0x33FC5D4 VA: 0x33FC5D4
	private void Update() { }

	// RVA: 0x33FC878 Offset: 0x33FC878 VA: 0x33FC878
	private void UpdateDisableFire() { }

	// RVA: 0x33FC9EC Offset: 0x33FC9EC VA: 0x33FC9EC
	private void OnBuildingGunIndexChange(int value) { }

	// RVA: 0x33FA730 Offset: 0x33FA730 VA: 0x33FA730
	private void RefreshItemFire() { }

	// RVA: 0x33FCA54 Offset: 0x33FCA54 VA: 0x33FCA54
	private void OnDragUseIceWall(bool flag) { }

	// RVA: 0x33FCC8C Offset: 0x33FCC8C VA: 0x33FCC8C
	private void OnChangeVisible(UiGrenadeCrosshairFireContext ctx) { }

	// RVA: 0x33FCD18 Offset: 0x33FCD18 VA: 0x33FCD18
	private void OnSightingStateChanged(UiSightingStateChangedContext ctx) { }

	// RVA: 0x33FD120 Offset: 0x33FD120 VA: 0x33FD120
	private void OnChargeStateChange(bool data) { }

	// RVA: 0x33FD6C0 Offset: 0x33FD6C0 VA: 0x33FD6C0 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x33FD7F4 Offset: 0x33FD7F4 VA: 0x33FD7F4
	private void ShowTutorialFiringWhenGunSightOpening() { }

	// RVA: 0x33FD8E0 Offset: 0x33FD8E0 VA: 0x33FD8E0 Slot: 60
	protected virtual void OnPlayerGetOnVehicle(uint playerId) { }

	// RVA: 0x33FD948 Offset: 0x33FD948 VA: 0x33FD948
	private void OnVehicleCanFireStateChanged(bool canFire) { }

	// RVA: 0x33FD9B0 Offset: 0x33FD9B0 VA: 0x33FD9B0
	private void OnPlayerGetOffVehicle(PlayerGetOffVehicleContext ctx) { }

	// RVA: 0x33FDAB4 Offset: 0x33FDAB4 VA: 0x33FDAB4
	private void OnHudSettingChange() { }

	// RVA: 0x33FA1D8 Offset: 0x33FA1D8 VA: 0x33FA1D8
	private void OnWeaponChange() { }

	// RVA: 0x33FA30C Offset: 0x33FA30C VA: 0x33FA30C
	private void UpdateShowTiming() { }

	// RVA: 0x33FDB1C Offset: 0x33FDB1C VA: 0x33FDB1C
	private void OnAuxAimVisibleChanged(bool param) { }

	// RVA: 0x33FDB8C Offset: 0x33FDB8C VA: 0x33FDB8C
	private void SetVisible(uint flag, bool bVisible) { }

	// RVA: 0x33FD548 Offset: 0x33FD548 VA: 0x33FD548
	private void UpdateChargeShowHide() { }

	// RVA: 0x33FA3C4 Offset: 0x33FA3C4 VA: 0x33FA3C4
	private void UpdateShowHide() { }

	// RVA: 0x33FDC54 Offset: 0x33FDC54 VA: 0x33FDC54
	private bool IsChargeGunNotChargingOnHand() { }

	// RVA: 0x33FDDEC Offset: 0x33FDDEC VA: 0x33FDDEC Slot: 56
	protected override void OnBtnDown() { }

	// RVA: 0x33FDED0 Offset: 0x33FDED0 VA: 0x33FDED0
	private void OnMiniPhaseChanged(uint id) { }

	// RVA: 0x33FDF44 Offset: 0x33FDF44 VA: 0x33FDF44
	private void OnLocalPlayerAdd() { }

	// RVA: 0x33FE088 Offset: 0x33FE088 VA: 0x33FE088
	public void ProcessUGCAttackStatus(Player.FDPFGOFGNMI status) { }

	// RVA: 0x33FE220 Offset: 0x33FE220 VA: 0x33FE220
	private void OnCannonStateChange(bool flag) { }

	// RVA: 0x33FE388 Offset: 0x33FE388 VA: 0x33FE388
	private void OnSpectatorOBChange(StartObserveTargetContext ctx) { }

	// RVA: 0x33FE51C Offset: 0x33FE51C VA: 0x33FE51C
	public void .ctor() { }

	// RVA: 0x33FE5EC Offset: 0x33FE5EC VA: 0x33FE5EC
	private static void .cctor() { }

	// RVA: 0x33FE64C Offset: 0x33FE64C VA: 0x33FE64C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33FE654 Offset: 0x33FE654 VA: 0x33FE654
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x33FE65C Offset: 0x33FE65C VA: 0x33FE65C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x33FE664 Offset: 0x33FE664 VA: 0x33FE664
	public void <>iFixBaseProxy_OnBtnDown() { }
}
