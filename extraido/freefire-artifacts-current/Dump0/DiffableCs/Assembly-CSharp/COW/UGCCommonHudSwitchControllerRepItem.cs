// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCCommonHudSwitchControllerRepItem // TypeDefIndex: 13956
{

	// Fields
	public const int PROP_ID_CROUCH = -248000;
	public const int PROP_ID_CREEP = -248001;
	public const int PROP_ID_JUMP = -248002;
	public const int PROP_ID_FIRE = -248003;
	public const int PROP_ID_MOVINGJOYSTICK = -248004;
	public const int PROP_ID_TEAMMATESINFO = -248005;
	public const int PROP_ID_ATTACKGRENADE = -248006;
	public const int PROP_ID_DEFENCEGRENADE = -248007;
	public const int PROP_ID_SPEEDUP = -248008;
	public const int PROP_ID_KILLINGTIPS = -248009;
	public const int PROP_ID_WEAPONHUD = -248010;
	public const int PROP_ID_MINMAPHUD = -248011;
	public const int PROP_ID_BAGHUD = -248012;
	public const int PROP_ID_MEDICALPROPSHUD = -248013;
	public const int PROP_ID_EMOTIONHUD = -248014;
	public const int PROP_ID_QUICKCHATHUD = -248015;
	public const int PROP_ID_PICKUPLISTHUD = -248016;
	public const int PROP_ID_QUICKCHATSHOWHUD = -248017;
	public const int PROP_ID_HPITEMHUD = -248018;
	public const int PROP_ID_EPITEMHUD = -248019;
	public const int PROP_ID_ARMORHUD = -248020;
	public const int PROP_ID_RELOADBTNHUD = -248021;
	public const int PROP_ID_SWEAPWEAPONQUICKBTNHUD = -248022;
	public const int PROP_ID_SPEAKERBTNHUD = -248023;
	public const int PROP_ID_MICROPHONEBTNHUD = -248024;
	public const int PROP_ID_MARKBTNHUD = -248025;
	public const int PROP_ID_SETTINGSBTNHUD = -248026;
	public const int PROP_ID_SIGNALICOHUD = -248027;
	public const int PROP_ID_ACTIVESKILLBTNHUD = -248028;
	public const int PROP_ID_CROSSHAIRSHUD = -248029;
	public const int PROP_ID_PASSIVESKILLHUD = -248030;
	public const int PROP_ID_FPPINSPECTIONHUD = -248031;
	public const int PROP_ID_HELPUPHUD = -248032;
	public const int PROP_ID_RESCUREHUD = -248033;
	public const int PROP_ID_ATTACK2HUD = -248034;
	public const int PROP_ID_COMBINEWEAPONHUD = -248035;
	public const int PROP_ID_SWIMMINGSURFHUD = -248036;
	public const int PROP_ID_ACTIONHUD = -248037;
	public const int PROP_ID_TAKEPHOTOHUD = -248038;
	public const int PROP_ID_PULLTHEPIN = -248039;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnCrouchChangeEvent; // 0x18
	public Action<int> OnCreepChangeEvent; // 0x20
	public Action<int> OnJumpChangeEvent; // 0x28
	public Action<int> OnFireChangeEvent; // 0x30
	public Action<int> OnMovingJoystickChangeEvent; // 0x38
	public Action<int> OnTeammatesInfoChangeEvent; // 0x40
	public Action<int> OnAttackGrenadeChangeEvent; // 0x48
	public Action<int> OnDefenceGrenadeChangeEvent; // 0x50
	public Action<int> OnSpeedupChangeEvent; // 0x58
	public Action<int> OnKillingTipsChangeEvent; // 0x60
	public Action<int> OnWeaponHUDChangeEvent; // 0x68
	public Action<int> OnMinMapHUDChangeEvent; // 0x70
	public Action<int> OnBagHUDChangeEvent; // 0x78
	public Action<int> OnMedicalPropsHUDChangeEvent; // 0x80
	public Action<int> OnEmotionHUDChangeEvent; // 0x88
	public Action<int> OnQuickChatHUDChangeEvent; // 0x90
	public Action<int> OnPickupListHUDChangeEvent; // 0x98
	public Action<int> OnQuickChatShowHUDChangeEvent; // 0xA0
	public Action<int> OnHPItemHUDChangeEvent; // 0xA8
	public Action<int> OnEPItemHUDChangeEvent; // 0xB0
	public Action<int> OnArmorHUDChangeEvent; // 0xB8
	public Action<int> OnReloadBtnHUDChangeEvent; // 0xC0
	public Action<int> OnSweapWeaponQuickBtnHUDChangeEvent; // 0xC8
	public Action<int> OnSpeakerBtnHUDChangeEvent; // 0xD0
	public Action<int> OnMicroPhoneBtnHUDChangeEvent; // 0xD8
	public Action<int> OnMarkBtnHUDChangeEvent; // 0xE0
	public Action<int> OnSettingsBtnHUDChangeEvent; // 0xE8
	public Action<int> OnSignalIcoHUDChangeEvent; // 0xF0
	public Action<int> OnActiveSkillBtnHUDChangeEvent; // 0xF8
	public Action<int> OnCrosshairsHUDChangeEvent; // 0x100
	public Action<int> OnPassiveSkillHUDChangeEvent; // 0x108
	public Action<int> OnFPPInspectionHUDChangeEvent; // 0x110
	public Action<int> OnHelpUpHudChangeEvent; // 0x118
	public Action<int> OnRescureHudChangeEvent; // 0x120
	public Action<int> OnAttack2HudChangeEvent; // 0x128
	public Action<int> OnCombineWeaponHudChangeEvent; // 0x130
	public Action<int> OnSwimmingSurfHudChangeEvent; // 0x138
	public Action<int> OnActionHudChangeEvent; // 0x140
	public Action<int> OnTakePhotoHudChangeEvent; // 0x148
	public Action<int> OnPullThePinChangeEvent; // 0x150
	[CompilerGenerated]
	private int <Crouch>k__BackingField; // 0x158
	[CompilerGenerated]
	private int <Creep>k__BackingField; // 0x15C
	[CompilerGenerated]
	private int <Jump>k__BackingField; // 0x160
	[CompilerGenerated]
	private int <Fire>k__BackingField; // 0x164
	[CompilerGenerated]
	private int <MovingJoystick>k__BackingField; // 0x168
	[CompilerGenerated]
	private int <TeammatesInfo>k__BackingField; // 0x16C
	[CompilerGenerated]
	private int <AttackGrenade>k__BackingField; // 0x170
	[CompilerGenerated]
	private int <DefenceGrenade>k__BackingField; // 0x174
	[CompilerGenerated]
	private int <Speedup>k__BackingField; // 0x178
	[CompilerGenerated]
	private int <KillingTips>k__BackingField; // 0x17C
	[CompilerGenerated]
	private int <WeaponHUD>k__BackingField; // 0x180
	[CompilerGenerated]
	private int <MinMapHUD>k__BackingField; // 0x184
	[CompilerGenerated]
	private int <BagHUD>k__BackingField; // 0x188
	[CompilerGenerated]
	private int <MedicalPropsHUD>k__BackingField; // 0x18C
	[CompilerGenerated]
	private int <EmotionHUD>k__BackingField; // 0x190
	[CompilerGenerated]
	private int <QuickChatHUD>k__BackingField; // 0x194
	[CompilerGenerated]
	private int <PickupListHUD>k__BackingField; // 0x198
	[CompilerGenerated]
	private int <QuickChatShowHUD>k__BackingField; // 0x19C
	[CompilerGenerated]
	private int <HPItemHUD>k__BackingField; // 0x1A0
	[CompilerGenerated]
	private int <EPItemHUD>k__BackingField; // 0x1A4
	[CompilerGenerated]
	private int <ArmorHUD>k__BackingField; // 0x1A8
	[CompilerGenerated]
	private int <ReloadBtnHUD>k__BackingField; // 0x1AC
	[CompilerGenerated]
	private int <SweapWeaponQuickBtnHUD>k__BackingField; // 0x1B0
	[CompilerGenerated]
	private int <SpeakerBtnHUD>k__BackingField; // 0x1B4
	[CompilerGenerated]
	private int <MicroPhoneBtnHUD>k__BackingField; // 0x1B8
	[CompilerGenerated]
	private int <MarkBtnHUD>k__BackingField; // 0x1BC
	[CompilerGenerated]
	private int <SettingsBtnHUD>k__BackingField; // 0x1C0
	[CompilerGenerated]
	private int <SignalIcoHUD>k__BackingField; // 0x1C4
	[CompilerGenerated]
	private int <ActiveSkillBtnHUD>k__BackingField; // 0x1C8
	[CompilerGenerated]
	private int <CrosshairsHUD>k__BackingField; // 0x1CC
	[CompilerGenerated]
	private int <PassiveSkillHUD>k__BackingField; // 0x1D0
	[CompilerGenerated]
	private int <FPPInspectionHUD>k__BackingField; // 0x1D4
	[CompilerGenerated]
	private int <HelpUpHud>k__BackingField; // 0x1D8
	[CompilerGenerated]
	private int <RescureHud>k__BackingField; // 0x1DC
	[CompilerGenerated]
	private int <Attack2Hud>k__BackingField; // 0x1E0
	[CompilerGenerated]
	private int <CombineWeaponHud>k__BackingField; // 0x1E4
	[CompilerGenerated]
	private int <SwimmingSurfHud>k__BackingField; // 0x1E8
	[CompilerGenerated]
	private int <ActionHud>k__BackingField; // 0x1EC
	[CompilerGenerated]
	private int <TakePhotoHud>k__BackingField; // 0x1F0
	[CompilerGenerated]
	private int <PullThePin>k__BackingField; // 0x1F4
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x1F8

	// Properties
	public int Crouch { get; set; }
	public int Creep { get; set; }
	public int Jump { get; set; }
	public int Fire { get; set; }
	public int MovingJoystick { get; set; }
	public int TeammatesInfo { get; set; }
	public int AttackGrenade { get; set; }
	public int DefenceGrenade { get; set; }
	public int Speedup { get; set; }
	public int KillingTips { get; set; }
	public int WeaponHUD { get; set; }
	public int MinMapHUD { get; set; }
	public int BagHUD { get; set; }
	public int MedicalPropsHUD { get; set; }
	public int EmotionHUD { get; set; }
	public int QuickChatHUD { get; set; }
	public int PickupListHUD { get; set; }
	public int QuickChatShowHUD { get; set; }
	public int HPItemHUD { get; set; }
	public int EPItemHUD { get; set; }
	public int ArmorHUD { get; set; }
	public int ReloadBtnHUD { get; set; }
	public int SweapWeaponQuickBtnHUD { get; set; }
	public int SpeakerBtnHUD { get; set; }
	public int MicroPhoneBtnHUD { get; set; }
	public int MarkBtnHUD { get; set; }
	public int SettingsBtnHUD { get; set; }
	public int SignalIcoHUD { get; set; }
	public int ActiveSkillBtnHUD { get; set; }
	public int CrosshairsHUD { get; set; }
	public int PassiveSkillHUD { get; set; }
	public int FPPInspectionHUD { get; set; }
	public int HelpUpHud { get; set; }
	public int RescureHud { get; set; }
	public int Attack2Hud { get; set; }
	public int CombineWeaponHud { get; set; }
	public int SwimmingSurfHud { get; set; }
	public int ActionHud { get; set; }
	public int TakePhotoHud { get; set; }
	public int PullThePin { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EB514C Offset: 0x6EB514C VA: 0x6EB514C
	public int get_Crouch() { }

	[CompilerGenerated]
	// RVA: 0x6EB5154 Offset: 0x6EB5154 VA: 0x6EB5154
	private void set_Crouch(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB515C Offset: 0x6EB515C VA: 0x6EB515C
	public int get_Creep() { }

	[CompilerGenerated]
	// RVA: 0x6EB5164 Offset: 0x6EB5164 VA: 0x6EB5164
	private void set_Creep(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB516C Offset: 0x6EB516C VA: 0x6EB516C
	public int get_Jump() { }

	[CompilerGenerated]
	// RVA: 0x6EB5174 Offset: 0x6EB5174 VA: 0x6EB5174
	private void set_Jump(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB517C Offset: 0x6EB517C VA: 0x6EB517C
	public int get_Fire() { }

	[CompilerGenerated]
	// RVA: 0x6EB5184 Offset: 0x6EB5184 VA: 0x6EB5184
	private void set_Fire(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB518C Offset: 0x6EB518C VA: 0x6EB518C
	public int get_MovingJoystick() { }

	[CompilerGenerated]
	// RVA: 0x6EB5194 Offset: 0x6EB5194 VA: 0x6EB5194
	private void set_MovingJoystick(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB519C Offset: 0x6EB519C VA: 0x6EB519C
	public int get_TeammatesInfo() { }

	[CompilerGenerated]
	// RVA: 0x6EB51A4 Offset: 0x6EB51A4 VA: 0x6EB51A4
	private void set_TeammatesInfo(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB51AC Offset: 0x6EB51AC VA: 0x6EB51AC
	public int get_AttackGrenade() { }

	[CompilerGenerated]
	// RVA: 0x6EB51B4 Offset: 0x6EB51B4 VA: 0x6EB51B4
	private void set_AttackGrenade(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB51BC Offset: 0x6EB51BC VA: 0x6EB51BC
	public int get_DefenceGrenade() { }

	[CompilerGenerated]
	// RVA: 0x6EB51C4 Offset: 0x6EB51C4 VA: 0x6EB51C4
	private void set_DefenceGrenade(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB51CC Offset: 0x6EB51CC VA: 0x6EB51CC
	public int get_Speedup() { }

	[CompilerGenerated]
	// RVA: 0x6EB51D4 Offset: 0x6EB51D4 VA: 0x6EB51D4
	private void set_Speedup(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB51DC Offset: 0x6EB51DC VA: 0x6EB51DC
	public int get_KillingTips() { }

	[CompilerGenerated]
	// RVA: 0x6EB51E4 Offset: 0x6EB51E4 VA: 0x6EB51E4
	private void set_KillingTips(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB51EC Offset: 0x6EB51EC VA: 0x6EB51EC
	public int get_WeaponHUD() { }

	[CompilerGenerated]
	// RVA: 0x6EB51F4 Offset: 0x6EB51F4 VA: 0x6EB51F4
	private void set_WeaponHUD(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB51FC Offset: 0x6EB51FC VA: 0x6EB51FC
	public int get_MinMapHUD() { }

	[CompilerGenerated]
	// RVA: 0x6EB5204 Offset: 0x6EB5204 VA: 0x6EB5204
	private void set_MinMapHUD(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB520C Offset: 0x6EB520C VA: 0x6EB520C
	public int get_BagHUD() { }

	[CompilerGenerated]
	// RVA: 0x6EB5214 Offset: 0x6EB5214 VA: 0x6EB5214
	private void set_BagHUD(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB521C Offset: 0x6EB521C VA: 0x6EB521C
	public int get_MedicalPropsHUD() { }

	[CompilerGenerated]
	// RVA: 0x6EB5224 Offset: 0x6EB5224 VA: 0x6EB5224
	private void set_MedicalPropsHUD(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB522C Offset: 0x6EB522C VA: 0x6EB522C
	public int get_EmotionHUD() { }

	[CompilerGenerated]
	// RVA: 0x6EB5234 Offset: 0x6EB5234 VA: 0x6EB5234
	private void set_EmotionHUD(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB523C Offset: 0x6EB523C VA: 0x6EB523C
	public int get_QuickChatHUD() { }

	[CompilerGenerated]
	// RVA: 0x6EB5244 Offset: 0x6EB5244 VA: 0x6EB5244
	private void set_QuickChatHUD(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB524C Offset: 0x6EB524C VA: 0x6EB524C
	public int get_PickupListHUD() { }

	[CompilerGenerated]
	// RVA: 0x6EB5254 Offset: 0x6EB5254 VA: 0x6EB5254
	private void set_PickupListHUD(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB525C Offset: 0x6EB525C VA: 0x6EB525C
	public int get_QuickChatShowHUD() { }

	[CompilerGenerated]
	// RVA: 0x6EB5264 Offset: 0x6EB5264 VA: 0x6EB5264
	private void set_QuickChatShowHUD(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB526C Offset: 0x6EB526C VA: 0x6EB526C
	public int get_HPItemHUD() { }

	[CompilerGenerated]
	// RVA: 0x6EB5274 Offset: 0x6EB5274 VA: 0x6EB5274
	private void set_HPItemHUD(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB527C Offset: 0x6EB527C VA: 0x6EB527C
	public int get_EPItemHUD() { }

	[CompilerGenerated]
	// RVA: 0x6EB5284 Offset: 0x6EB5284 VA: 0x6EB5284
	private void set_EPItemHUD(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB528C Offset: 0x6EB528C VA: 0x6EB528C
	public int get_ArmorHUD() { }

	[CompilerGenerated]
	// RVA: 0x6EB5294 Offset: 0x6EB5294 VA: 0x6EB5294
	private void set_ArmorHUD(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB529C Offset: 0x6EB529C VA: 0x6EB529C
	public int get_ReloadBtnHUD() { }

	[CompilerGenerated]
	// RVA: 0x6EB52A4 Offset: 0x6EB52A4 VA: 0x6EB52A4
	private void set_ReloadBtnHUD(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB52AC Offset: 0x6EB52AC VA: 0x6EB52AC
	public int get_SweapWeaponQuickBtnHUD() { }

	[CompilerGenerated]
	// RVA: 0x6EB52B4 Offset: 0x6EB52B4 VA: 0x6EB52B4
	private void set_SweapWeaponQuickBtnHUD(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB52BC Offset: 0x6EB52BC VA: 0x6EB52BC
	public int get_SpeakerBtnHUD() { }

	[CompilerGenerated]
	// RVA: 0x6EB52C4 Offset: 0x6EB52C4 VA: 0x6EB52C4
	private void set_SpeakerBtnHUD(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB52CC Offset: 0x6EB52CC VA: 0x6EB52CC
	public int get_MicroPhoneBtnHUD() { }

	[CompilerGenerated]
	// RVA: 0x6EB52D4 Offset: 0x6EB52D4 VA: 0x6EB52D4
	private void set_MicroPhoneBtnHUD(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB52DC Offset: 0x6EB52DC VA: 0x6EB52DC
	public int get_MarkBtnHUD() { }

	[CompilerGenerated]
	// RVA: 0x6EB52E4 Offset: 0x6EB52E4 VA: 0x6EB52E4
	private void set_MarkBtnHUD(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB52EC Offset: 0x6EB52EC VA: 0x6EB52EC
	public int get_SettingsBtnHUD() { }

	[CompilerGenerated]
	// RVA: 0x6EB52F4 Offset: 0x6EB52F4 VA: 0x6EB52F4
	private void set_SettingsBtnHUD(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB52FC Offset: 0x6EB52FC VA: 0x6EB52FC
	public int get_SignalIcoHUD() { }

	[CompilerGenerated]
	// RVA: 0x6EB5304 Offset: 0x6EB5304 VA: 0x6EB5304
	private void set_SignalIcoHUD(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB530C Offset: 0x6EB530C VA: 0x6EB530C
	public int get_ActiveSkillBtnHUD() { }

	[CompilerGenerated]
	// RVA: 0x6EB5314 Offset: 0x6EB5314 VA: 0x6EB5314
	private void set_ActiveSkillBtnHUD(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB531C Offset: 0x6EB531C VA: 0x6EB531C
	public int get_CrosshairsHUD() { }

	[CompilerGenerated]
	// RVA: 0x6EB5324 Offset: 0x6EB5324 VA: 0x6EB5324
	private void set_CrosshairsHUD(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB532C Offset: 0x6EB532C VA: 0x6EB532C
	public int get_PassiveSkillHUD() { }

	[CompilerGenerated]
	// RVA: 0x6EB5334 Offset: 0x6EB5334 VA: 0x6EB5334
	private void set_PassiveSkillHUD(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB533C Offset: 0x6EB533C VA: 0x6EB533C
	public int get_FPPInspectionHUD() { }

	[CompilerGenerated]
	// RVA: 0x6EB5344 Offset: 0x6EB5344 VA: 0x6EB5344
	private void set_FPPInspectionHUD(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB534C Offset: 0x6EB534C VA: 0x6EB534C
	public int get_HelpUpHud() { }

	[CompilerGenerated]
	// RVA: 0x6EB5354 Offset: 0x6EB5354 VA: 0x6EB5354
	private void set_HelpUpHud(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB535C Offset: 0x6EB535C VA: 0x6EB535C
	public int get_RescureHud() { }

	[CompilerGenerated]
	// RVA: 0x6EB5364 Offset: 0x6EB5364 VA: 0x6EB5364
	private void set_RescureHud(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB536C Offset: 0x6EB536C VA: 0x6EB536C
	public int get_Attack2Hud() { }

	[CompilerGenerated]
	// RVA: 0x6EB5374 Offset: 0x6EB5374 VA: 0x6EB5374
	private void set_Attack2Hud(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB537C Offset: 0x6EB537C VA: 0x6EB537C
	public int get_CombineWeaponHud() { }

	[CompilerGenerated]
	// RVA: 0x6EB5384 Offset: 0x6EB5384 VA: 0x6EB5384
	private void set_CombineWeaponHud(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB538C Offset: 0x6EB538C VA: 0x6EB538C
	public int get_SwimmingSurfHud() { }

	[CompilerGenerated]
	// RVA: 0x6EB5394 Offset: 0x6EB5394 VA: 0x6EB5394
	private void set_SwimmingSurfHud(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB539C Offset: 0x6EB539C VA: 0x6EB539C
	public int get_ActionHud() { }

	[CompilerGenerated]
	// RVA: 0x6EB53A4 Offset: 0x6EB53A4 VA: 0x6EB53A4
	private void set_ActionHud(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB53AC Offset: 0x6EB53AC VA: 0x6EB53AC
	public int get_TakePhotoHud() { }

	[CompilerGenerated]
	// RVA: 0x6EB53B4 Offset: 0x6EB53B4 VA: 0x6EB53B4
	private void set_TakePhotoHud(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB53BC Offset: 0x6EB53BC VA: 0x6EB53BC
	public int get_PullThePin() { }

	[CompilerGenerated]
	// RVA: 0x6EB53C4 Offset: 0x6EB53C4 VA: 0x6EB53C4
	private void set_PullThePin(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB53CC Offset: 0x6EB53CC VA: 0x6EB53CC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EB53D4 Offset: 0x6EB53D4 VA: 0x6EB53D4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EB53E0 Offset: 0x6EB53E0 VA: 0x6EB53E0
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EB5AC4 Offset: 0x6EB5AC4 VA: 0x6EB5AC4
	public void OnDestroy() { }

	// RVA: 0x6EB5E2C Offset: 0x6EB5E2C VA: 0x6EB5E2C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
