// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudFireController : UIHudButtonBaseController, IUIHUDBridgeUGC // TypeDefIndex: 21374
{

	// Fields
	private UIHudFireView m_View; // 0xB8
	private bool m_HasRegistedButton; // 0xC0
	private Vector3 m_DefaultPos; // 0xC4
	private const string SPRITE_ICON_FIRE = "UI_btn_fire";
	private const string SPRITE_ICON_GRENADE = "UI_icon_Grenade";
	private const string SPRITE_ICON_CAMPFIRE = "UI_btn_Bonfire";
	private const string SPRITE_ICON_CAREPACKAGE = "UI_icon_AirdropBar";
	private const string SPRITE_ICON_ICEWALL = "UI_icon_GlooShield";
	private const string SPRITE_ICON_LANDMINE = "UI_icon_Landmine";
	private const string SPRITE_ICON_FIREWORK = "UI_Icon_fireworks";
	private const string SPRITE_ICON_GRAPPLINGHOOK = "UI_icon_GrapplingHook";
	private const string SPRITE_ICON_MINISENTRY = "UI_icon_MiniSentryGun";
	private const string SPRITE_ICON_REDENVELOPE = "UI_icon_Bonus_Tree";
	private const string SPRITE_ICON_FLASH = "UI_icon_EW_Flash";
	private const string SPRITE_ICON_WATERBALL = "UI_icon_waterball";
	private const string SPRITE_ICON_CANCEL_CHARGE = "UI_settle_Close";
	private const string SPRITE_ICON_PAINTSPRAYER = "Icon_paintsprayer_second_year_hud";
	private const string SPRITE_ICON_DUMMY = "UI_icon_DUMMY_2";
	private const string SPRITE_ICON_LIGHTSTICK = "UI_btn_lightstick";
	private const string SPRITE_ICON_SKATEBOARD_JUMP = "UI_icon_hoverboard_jump";
	private const string SPRITE_ICON_SMOKE_GRENADE = "UI_icon_SmokeBomb";
	private const string SPRITE_ICON_BIGTOY_GRENADE = "UI_Icon_dice";
	private const string SPRITE_ICON_REAPER_SICKLE = "UI_CfD_btn_Kill";
	private const string SPRITE_ICON_MAGNETICFIELD = "UI_icon_MagneticField";
	private const string SPRITE_ICON_FROZENGRENADE = "UI_icon_ice_grenade";
	private const string SPRITE_ICON_SNOWBALL = "Icon_HUD_Snowball";
	private const string SPRITE_ICON_FLAMEFLASK = "FF_ingame_hud_LWSO_Molotov";
	private const string SPRITE_ICON_SMOKEFLASK = "FF_ingame_hud_LWSO_Poison";
	private const string SPRITE_ICON_DREAMLANDBOY_PET_FIRE = "ui_icon_skill_DreamlandBoy";
	private const string SPRITE_ICON_BALLOONGENERATE = "UI_btn_GenerateBalloon";
	private const string SPRITE_ICON_DEICEWALL = "UI_icon_Grenade_Countericewall";
	private const string SPRITE_ICON_JUMPPAD = "UI_icon_JumpBoard";
	private const string SPRITE_ICON_Catapult = "UI_Icon_PropCatapult";
	private const string SPRITE_ICON_Teleport = "UI_icon_PortalsforPersonal";
	private const string SPRITE_ICON_TeamGather = "UI_icon_TeamAggregator";
	private const string SPRITE_ICON_TELESCOPE = "FF_UI_Pet_Flyingcreature_icon";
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
	private const string SPRITE_ICON_FORCEFIELD_GRENADE = "UI_btn_CoinGrenade";
	private const string SPRITE_ICON_MeteoritesSummonItem = "FF_UI_NIP26_GP_Icon_airdrop";
	private const string CARRY_BATTLE_ATTACK_BTN_EFFECT = "UIFX_NINTH_SOCIALLOBBY_UIHUDFIRE_ATTACKBTN_LOOP";
	private const string CARRY_BATTLE_ATTACK_BTN_EFFECT_FIRST = "UIFX_NINTH_SOCIALLOBBY_UIHUDFIRE_ATTACKBTN_FRISTLOOP";
	private const string ACTION_CANCEL_FIRE = "Action8";
	private const string ACTION_FIRE = "Action1";
	private const string ACTION_SKATEBOARD_JUMP = "Action5";
	private string m_strButtonAction; // 0xD0
	private Vector3 m_StartPos; // 0xD8
	private float iconScale; // 0xE4
	public const uint VISIBILITY_STATE_IIVFloatingLand = 268435456;
	public const uint VISIBILITY_STATE_DANCEPOOL = 268435456;
	public const uint VISIBILITY_STATE_CARRY = 268435456;
	public const uint VISIBILITY_STATE_FOLLOWDRIVER = 134217728;
	private BitArrayBoolean m_IsVisible; // 0xE8
	public const uint ParachutingVehicleVisible = 1;
	public const uint AuxAimingVisible = 2;
	public const uint VehicleCanFire = 4;
	public const uint StealthCanFire = 8;
	private float m_BGRangeRadius; // 0xF0
	private float multiscale; // 0xF4
	private uint m_DamageBuffFlag; // 0xF8
	private float m_CdTime; // 0xFC
	private float m_LeftTime; // 0x100
	private Color m_SpriteNormalInitColor; // 0x104
	public static Color COLOR_GREY; // 0x0
	private float m_nextBalloonCoolDownTime; // 0x114
	private BitArrayBoolean m_IsDisable; // 0x118
	public const uint UGCDisable = 1;
	public const uint InvincibleDisable = 2;
	public const uint VehicleFireDisable = 4;
	private VisualInstanceHolder m_KisameEnableUI; // 0x120
	private VisualInstanceHolder m_FireBonusUIFXHolder; // 0x128
	private string m_FireIconBackSprite; // 0x130
	private UIAtlas m_FireIconBackAtlas; // 0x138
	private uint m_CustomItemUIEffectTicket; // 0x140
	private uint m_CarryBattleAttackBtnEffectTicket; // 0x144
	private bool m_CarryBattleAttackBtnShowingFirst; // 0x148

	// Methods

	// RVA: 0x3503FA8 Offset: 0x3503FA8 VA: 0x3503FA8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3504054 Offset: 0x3504054 VA: 0x3504054 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x35040B4 Offset: 0x35040B4 VA: 0x35040B4
	public static bool DontDestroy() { }

	// RVA: 0x3504100 Offset: 0x3504100 VA: 0x3504100 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x350427C Offset: 0x350427C VA: 0x350427C Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x35053B4 Offset: 0x35053B4 VA: 0x35053B4
	private void OnLobbySocialHudStateChanged(bool visible) { }

	// RVA: 0x3505428 Offset: 0x3505428 VA: 0x3505428
	private void OnContFireChange(bool b) { }

	// RVA: 0x3505564 Offset: 0x3505564 VA: 0x3505564 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x350611C Offset: 0x350611C VA: 0x350611C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3506710 Offset: 0x3506710 VA: 0x3506710
	private void OnWeaponReloadEnd() { }

	// RVA: 0x35067D4 Offset: 0x35067D4 VA: 0x35067D4
	private void OnReloadSpeedChangeAvailable(WeaponReloadSpeedChangeAvailableContext ctx) { }

	// RVA: 0x35068CC Offset: 0x35068CC VA: 0x35068CC
	private void OnWeaponReloadSpeedChanged(float value, bool isLocalPlayer) { }

	// RVA: 0x35069B8 Offset: 0x35069B8 VA: 0x35069B8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3506338 Offset: 0x3506338 VA: 0x3506338
	private void UpdateAxisTouchingThroughArea() { }

	// RVA: 0x3506C98 Offset: 0x3506C98 VA: 0x3506C98
	private void OnLocalPlayerAdd() { }

	// RVA: 0x3506F7C Offset: 0x3506F7C VA: 0x3506F7C
	private void UpdateKisameShark() { }

	// RVA: 0x35071B0 Offset: 0x35071B0 VA: 0x35071B0
	private void UpdateFireBonus() { }

	// RVA: 0x3507510 Offset: 0x3507510 VA: 0x3507510
	private void UpdateDisableFire() { }

	// RVA: 0x35050A4 Offset: 0x35050A4 VA: 0x35050A4
	private void OnFollowDriverStateChanged() { }

	// RVA: 0x3507684 Offset: 0x3507684 VA: 0x3507684
	private void OnCarryStateChanged() { }

	// RVA: 0x35077D4 Offset: 0x35077D4 VA: 0x35077D4
	private void Update() { }

	// RVA: 0x3508370 Offset: 0x3508370 VA: 0x3508370
	private bool ShowDamageBuffGO() { }

	// RVA: 0x35085F4 Offset: 0x35085F4 VA: 0x35085F4 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x3508590 Offset: 0x3508590 VA: 0x3508590
	private void ActiveFirePosition(bool v) { }

	// RVA: 0x3508724 Offset: 0x3508724 VA: 0x3508724
	private void OnGetOnOffSkateboard(PlayerGetOnOrOffSkateboardContext data) { }

	// RVA: 0x350A984 Offset: 0x350A984 VA: 0x350A984
	private void OnLocalPlayerSkateboardJumpCd(float cd) { }

	// RVA: 0x350AA74 Offset: 0x350AA74 VA: 0x350AA74
	private void OnLobbySocialSetFireHud(UiLobbySocialPrivilegeSetFireHudContext ctx) { }

	// RVA: 0x350AADC Offset: 0x350AADC VA: 0x350AADC
	public void RefreshLobbySocialAreaFireHud() { }

	// RVA: 0x350AB98 Offset: 0x350AB98 VA: 0x350AB98
	private void ResetLobbySocialAreaFireHudAlpha() { }

	// RVA: 0x350AEF0 Offset: 0x350AEF0 VA: 0x350AEF0
	private void OnChargeStateChange(bool data) { }

	// RVA: 0x35091E8 Offset: 0x35091E8 VA: 0x35091E8
	private void OnShowNewItemFire(UiNewitemOnHandContext ctx) { }

	// RVA: 0x350B430 Offset: 0x350B430 VA: 0x350B430
	private void TrySetWeaponSpriteNormalFromConfig(LLKBKJNHFAO weapon) { }

	// RVA: 0x350B4CC Offset: 0x350B4CC VA: 0x350B4CC
	private void TryShowItemCustomUIEffect(LGDPEFPFOBK itemOnHand) { }

	// RVA: 0x350B6DC Offset: 0x350B6DC VA: 0x350B6DC
	private void TryShowOrHideItemCustomUIEffect(bool isShow) { }

	// RVA: 0x3505FA8 Offset: 0x3505FA8 VA: 0x3505FA8
	private void RecyleItemCustomUIEffect() { }

	// RVA: 0x350B7C0 Offset: 0x350B7C0 VA: 0x350B7C0
	private uint SpawnEffectByVisualEffectManager(ResourceID resID) { }

	// RVA: 0x3505260 Offset: 0x3505260 VA: 0x3505260
	private void RefreshCarryBattleAttackBtnEffect() { }

	// RVA: 0x350BA24 Offset: 0x350BA24 VA: 0x350BA24
	private void TryShowCarryBattleAttackBtnEffect(bool showFirst) { }

	// RVA: 0x350605C Offset: 0x350605C VA: 0x350605C
	private void RecycleCarryBattleAttackBtnEffect() { }

	// RVA: 0x350B8E0 Offset: 0x350B8E0 VA: 0x350B8E0
	private bool HasCarryBattleFireBtnBeenUsed(Player lp) { }

	// RVA: 0x350BC54 Offset: 0x350BC54 VA: 0x350BC54
	private void TryRecordCarryBattleFireBtnAndSwitchEffect() { }

	// RVA: 0x350B5AC Offset: 0x350B5AC VA: 0x350B5AC
	private void TryShowWeaponCustomUIEffect(LLKBKJNHFAO weapon) { }

	// RVA: 0x350BE24 Offset: 0x350BE24 VA: 0x350BE24
	private void OnCannonStateChange(bool flag) { }

	// RVA: 0x3508BA0 Offset: 0x3508BA0 VA: 0x3508BA0
	private void ChangeAtlas(LGDPEFPFOBK itemOnHand) { }

	// RVA: 0x350BFC0 Offset: 0x350BFC0 VA: 0x350BFC0
	private void OnHudSettingChanged() { }

	// RVA: 0x350C020 Offset: 0x350C020 VA: 0x350C020
	private void OnShowSelf(bool flag) { }

	// RVA: 0x350C35C Offset: 0x350C35C VA: 0x350C35C
	private void OnAuxAimVisibleChanged(bool param) { }

	// RVA: 0x350C3CC Offset: 0x350C3CC VA: 0x350C3CC
	private void OnVehicleCanFireStateChanged(bool canFire) { }

	// RVA: 0x350C454 Offset: 0x350C454 VA: 0x350C454
	private bool IsAllowedVehiclePassengerItemOnHand() { }

	// RVA: 0x350B100 Offset: 0x350B100 VA: 0x350B100
	private void RefreshVehiclePassengerCanFireState() { }

	// RVA: 0x350C5D0 Offset: 0x350C5D0 VA: 0x350C5D0
	private void OnSpectatorOBChange(StartObserveTargetContext ctx) { }

	// RVA: 0x350C090 Offset: 0x350C090 VA: 0x350C090
	private void SetVisible(uint flag, bool bVisible) { }

	// RVA: 0x350C764 Offset: 0x350C764 VA: 0x350C764 Slot: 34
	protected override void OnUIActiveGroupSwitch(UInt128 activeGroup) { }

	// RVA: 0x350C98C Offset: 0x350C98C VA: 0x350C98C
	private void OnAimingEnemy() { }

	// RVA: 0x350CA78 Offset: 0x350CA78 VA: 0x350CA78
	private void OnAimingEnemyInForceTutorial(int value) { }

	// RVA: 0x350CB7C Offset: 0x350CB7C VA: 0x350CB7C
	public void OnReaperTransform(bool toReaper) { }

	// RVA: 0x350CCEC Offset: 0x350CCEC VA: 0x350CCEC
	public void FireIconChangeWithoutItem(ResourceID spriteRes) { }

	// RVA: 0x350CE9C Offset: 0x350CE9C VA: 0x350CE9C
	private void OnMiniPhaseChanged(uint id) { }

	// RVA: 0x3505008 Offset: 0x3505008 VA: 0x3505008
	private void HideCdBar() { }

	// RVA: 0x3508AF0 Offset: 0x3508AF0 VA: 0x3508AF0
	private void ShowCdBar(float cd, float remain) { }

	// RVA: 0x350CF10 Offset: 0x350CF10 VA: 0x350CF10
	private void OnBuildingGunIndexChange(int value) { }

	// RVA: 0x350AD84 Offset: 0x350AD84 VA: 0x350AD84
	private void RefreshItemFire() { }

	// RVA: 0x350CF78 Offset: 0x350CF78 VA: 0x350CF78
	private void UpdateDamageBuff(UiHudShowFireDamageBuffContext ctx) { }

	// RVA: 0x350D084 Offset: 0x350D084 VA: 0x350D084
	private void OnInfectionShowTutorial(uint id) { }

	// RVA: 0x350D1E0 Offset: 0x350D1E0 VA: 0x350D1E0
	private void OnShootGuideTutorial(int value) { }

	// RVA: 0x350D2E0 Offset: 0x350D2E0 VA: 0x350D2E0 Slot: 58
	protected override void OnBtnClick() { }

	// RVA: 0x350D344 Offset: 0x350D344 VA: 0x350D344
	private bool IsBalloonGeneratorOnHand(LGDPEFPFOBK itemOnHand) { }

	// RVA: 0x350B2AC Offset: 0x350B2AC VA: 0x350B2AC
	private void CheckBalloonGenCDOnWeaponChange(LGDPEFPFOBK itemOnHand) { }

	// RVA: 0x350D50C Offset: 0x350D50C VA: 0x350D50C
	private bool IsChargeGunNotChargingOnHand() { }

	// RVA: 0x350D6A4 Offset: 0x350D6A4 VA: 0x350D6A4 Slot: 56
	protected override void OnBtnDown() { }

	// RVA: 0x350DB2C Offset: 0x350DB2C VA: 0x350DB2C Slot: 57
	protected override void OnBtnUp() { }

	// RVA: 0x350DAD0 Offset: 0x350DAD0 VA: 0x350DAD0
	private void TryStopPlayerSkillMysterymanOnBtnDown() { }

	// RVA: 0x3506DE4 Offset: 0x3506DE4 VA: 0x3506DE4
	public void ProcessUGCAttackStatus(Player.FDPFGOFGNMI status) { }

	// RVA: 0x350DC00 Offset: 0x350DC00 VA: 0x350DC00
	private void OnVerticalCameraModeChanged(bool isVertical) { }

	// RVA: 0x350DD48 Offset: 0x350DD48 VA: 0x350DD48
	private void OnPersonalShopUpgradeBuffChange() { }

	// RVA: 0x350DDA8 Offset: 0x350DDA8 VA: 0x350DDA8
	public void .ctor() { }

	// RVA: 0x350DE8C Offset: 0x350DE8C VA: 0x350DE8C
	private static void .cctor() { }

	// RVA: 0x350DEEC Offset: 0x350DEEC VA: 0x350DEEC
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x350DEF4 Offset: 0x350DEF4 VA: 0x350DEF4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x350DEFC Offset: 0x350DEFC VA: 0x350DEFC
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x350DF04 Offset: 0x350DF04 VA: 0x350DF04
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x350DF0C Offset: 0x350DF0C VA: 0x350DF0C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x350DF14 Offset: 0x350DF14 VA: 0x350DF14
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x350DF1C Offset: 0x350DF1C VA: 0x350DF1C
	public void <>iFixBaseProxy_OnUIActiveGroupSwitch(UInt128 P0) { }

	// RVA: 0x350DF24 Offset: 0x350DF24 VA: 0x350DF24
	public void <>iFixBaseProxy_OnBtnClick() { }

	// RVA: 0x350DF2C Offset: 0x350DF2C VA: 0x350DF2C
	public void <>iFixBaseProxy_OnBtnDown() { }

	// RVA: 0x350DF34 Offset: 0x350DF34 VA: 0x350DF34
	public void <>iFixBaseProxy_OnBtnUp() { }
}
