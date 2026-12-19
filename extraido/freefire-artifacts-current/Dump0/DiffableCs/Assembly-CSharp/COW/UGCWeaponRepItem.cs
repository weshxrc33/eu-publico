// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCWeaponRepItem // TypeDefIndex: 14169
{

	// Fields
	public const int PROP_ID_DAMAGE = -79000;
	public const int PROP_ID_RANGE = -79001;
	public const int PROP_ID_FIREINTERVAL = -79002;
	public const int PROP_ID_AMMOCLIPSIZE = -79003;
	public const int PROP_ID_INITIALCLIPCOUNT = -79004;
	public const int PROP_ID_BITEARMOR = -79005;
	public const int PROP_ID_FULLDAMAGEDISTANCE = -79006;
	public const int PROP_ID_MINDAMAGEDISTANCE = -79007;
	public const int PROP_ID_MINDAMAGE = -79008;
	public const int PROP_ID_SCATTERNUM = -79009;
	public const int PROP_ID_SCATTERMAX = -79010;
	public const int PROP_ID_WEAPONITEMID = -79011;
	public const int PROP_ID_REPEATFIREINTERVAL = -79012;
	public const int PROP_ID_OWNER = -79013;
	public const int PROP_ID_COSTAMMO = -79014;
	public const int PROP_ID_COMBINETYPE = -79015;
	public const int PROP_ID_ARMORDESTROY = -79016;
	public const int PROP_ID_PLAYERSPEEDFACTOR = -79017;
	public const int PROP_ID_DAMAGERATIOBODY = -79018;
	public const int PROP_ID_DAMAGERATIOHEAD = -79019;
	public const int PROP_ID_DAMAGELIMBBODY = -79020;
	public const int PROP_ID_EXTRADAMAGERATE = -79021;
	public const int PROP_ID_VISIBLEONBACK = -79022;
	public const int PROP_ID_KNOCKDOWNDAMAGE = -79023;
	public const int PROP_ID_ONCEAMMO = -79024;
	public const int PROP_ID_RELOADSPEED = -79025;
	public const int PROP_ID_AMMOINCLIP = -79026;
	public const int PROP_ID_WEAPONSKINID = -79027;
	public const int PROP_ID_OVERLOADBYPLAYERWEAPONSKIN = -79028;
	public const int PROP_ID_ENABLEWEAPONSKINPROP = -79029;
	public const int PROP_ID_SCATTERSPEED = -79030;
	public const int PROP_ID_SCATTERRECOVERSPEED = -79031;
	public const int PROP_ID_PLAYERSPEEDFACTORFIRING = -79032;
	public const int PROP_ID_SCATTERMOVE = -79033;
	public const int PROP_ID_ORIGINWEAPONTYPE = -79034;
	public const int PROP_ID_AMMOTYPE = -79035;
	public const int PROP_ID_FIRETYPE = -79036;
	public const int PROP_ID_ISSINGLESHOT = -79037;
	public const int PROP_ID_ISSILENCE = -79038;
	public const int PROP_ID_SPEEDWHILEAIMING = -79039;
	public const int PROP_ID_SWITCHWEAPONTIME = -79040;
	public const int PROP_ID_PRESWITCHWEAPONTIME = -79041;
	public const int PROP_ID_POSTSWITCHWEAPONTIME = -79042;
	public const int PROP_ID_SCOPETRANSITIONTIME = -79043;
	public const int PROP_ID_ENABLEAPPEARANCEOVERRIDE = -79044;
	public const int PROP_ID_DISPLAYNAME = -79045;
	public const int PROP_ID_FIRSTPERSONMODEL = -79046;
	public const int PROP_ID_THIRDPERSONMODEL = -79047;
	public const int PROP_ID_BACKMODEL = -79048;
	public const int PROP_ID_PICKUPMODEL = -79049;
	public const int PROP_ID_BACKPACKICON = -79050;
	public const int PROP_ID_SLOTICON = -79051;
	public const int PROP_ID_KILLICON = -79052;
	public const int PROP_ID_FIREAUDIOID = -79053;
	public const int PROP_ID_CLIPINAUDIOID = -79054;
	public const int PROP_ID_CLIPOUTAUDIOID = -79055;
	public const int PROP_ID_CHANGEWEAPONAUDIOID = -79056;
	public const int PROP_ID_GUNTRACEMATERIAL = -79057;
	public const int PROP_ID_FIREEFFECT = -79058;
	public const int PROP_ID_HITEFFECT = -79059;
	public const int PROP_ID_PICKUPICON = -79060;
	public const int PROP_ID_ISFIRESOUNDLOOP = -79061;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnDamageChangeEvent; // 0x18
	public Action<float> OnRangeChangeEvent; // 0x20
	public Action<float> OnFireIntervalChangeEvent; // 0x28
	public Action<int> OnAmmoClipSizeChangeEvent; // 0x30
	public Action<int> OnInitialClipCountChangeEvent; // 0x38
	public Action<float> OnBiteArmorChangeEvent; // 0x40
	public Action<float> OnFullDamageDistanceChangeEvent; // 0x48
	public Action<float> OnMinDamageDistanceChangeEvent; // 0x50
	public Action<int> OnMinDamageChangeEvent; // 0x58
	public Action<float> OnScatterNumChangeEvent; // 0x60
	public Action<float> OnScatterMaxChangeEvent; // 0x68
	public Action<int> OnWeaponItemIDChangeEvent; // 0x70
	public Action<float> OnRepeatFireIntervalChangeEvent; // 0x78
	public Action<bool> OnCostAmmoChangeEvent; // 0x80
	public Action<int> OnCombineTypeChangeEvent; // 0x88
	public Action<float> OnArmordestroyChangeEvent; // 0x90
	public Action<float> OnPlayerSpeedFactorChangeEvent; // 0x98
	public Action<float> OnDamageRatioBodyChangeEvent; // 0xA0
	public Action<float> OnDamageRatioHeadChangeEvent; // 0xA8
	public Action<float> OnDamageLimbBodyChangeEvent; // 0xB0
	public Action<float> OnExtraDamageRateChangeEvent; // 0xB8
	public Action<bool> OnVisibleOnBackChangeEvent; // 0xC0
	public Action<int> OnKnockDownDamageChangeEvent; // 0xC8
	public Action<int> OnOnceAmmoChangeEvent; // 0xD0
	public Action<float> OnReloadSpeedChangeEvent; // 0xD8
	public Action<int> OnAmmoInClipChangeEvent; // 0xE0
	public Action<int> OnWeaponSkinIDChangeEvent; // 0xE8
	public Action<bool> OnOverloadByPlayerWeaponSkinChangeEvent; // 0xF0
	public Action<bool> OnEnableWeaponSkinPropChangeEvent; // 0xF8
	public Action<float> OnScatterSpeedChangeEvent; // 0x100
	public Action<float> OnScatterRecoverSpeedChangeEvent; // 0x108
	public Action<float> OnPlayerSpeedFactorFiringChangeEvent; // 0x110
	public Action<float> OnScatterMoveChangeEvent; // 0x118
	public Action<int> OnOriginWeaponTypeChangeEvent; // 0x120
	public Action<int> OnAmmoTypeChangeEvent; // 0x128
	public Action<int> OnFireTypeChangeEvent; // 0x130
	public Action<bool> OnIsSingleShotChangeEvent; // 0x138
	public Action<bool> OnIsSilenceChangeEvent; // 0x140
	public Action<float> OnSpeedWhileAimingChangeEvent; // 0x148
	public Action<float> OnSwitchWeaponTimeChangeEvent; // 0x150
	public Action<float> OnPreSwitchWeaponTimeChangeEvent; // 0x158
	public Action<float> OnPostSwitchWeaponTimeChangeEvent; // 0x160
	public Action<float> OnScopeTransitionTimeChangeEvent; // 0x168
	public Action<bool> OnEnableAppearanceOverrideChangeEvent; // 0x170
	public Action<object> OnDisplayNameChangeEvent; // 0x178
	public Action<string> OnFirstPersonModelChangeEvent; // 0x180
	public Action<string> OnThirdPersonModelChangeEvent; // 0x188
	public Action<string> OnBackModelChangeEvent; // 0x190
	public Action<string> OnPickupModelChangeEvent; // 0x198
	public Action<string> OnBackpackIconChangeEvent; // 0x1A0
	public Action<string> OnSlotIconChangeEvent; // 0x1A8
	public Action<string> OnKillIconChangeEvent; // 0x1B0
	public Action<string> OnFireAudioIDChangeEvent; // 0x1B8
	public Action<string> OnClipInAudioIDChangeEvent; // 0x1C0
	public Action<string> OnClipOutAudioIDChangeEvent; // 0x1C8
	public Action<string> OnChangeWeaponAudioIDChangeEvent; // 0x1D0
	public Action<string> OnGunTraceMaterialChangeEvent; // 0x1D8
	public Action<string> OnFireEffectChangeEvent; // 0x1E0
	public Action<string> OnHitEffectChangeEvent; // 0x1E8
	public Action<string> OnPickupIconChangeEvent; // 0x1F0
	public Action<bool> OnIsFireSoundLoopChangeEvent; // 0x1F8
	[CompilerGenerated]
	private int <Damage>k__BackingField; // 0x200
	[CompilerGenerated]
	private float <Range>k__BackingField; // 0x204
	[CompilerGenerated]
	private float <FireInterval>k__BackingField; // 0x208
	[CompilerGenerated]
	private int <AmmoClipSize>k__BackingField; // 0x20C
	[CompilerGenerated]
	private int <InitialClipCount>k__BackingField; // 0x210
	[CompilerGenerated]
	private float <BiteArmor>k__BackingField; // 0x214
	[CompilerGenerated]
	private float <FullDamageDistance>k__BackingField; // 0x218
	[CompilerGenerated]
	private float <MinDamageDistance>k__BackingField; // 0x21C
	[CompilerGenerated]
	private int <MinDamage>k__BackingField; // 0x220
	[CompilerGenerated]
	private float <ScatterNum>k__BackingField; // 0x224
	[CompilerGenerated]
	private float <ScatterMax>k__BackingField; // 0x228
	[CompilerGenerated]
	private int <WeaponItemID>k__BackingField; // 0x22C
	[CompilerGenerated]
	private float <RepeatFireInterval>k__BackingField; // 0x230
	[CompilerGenerated]
	private bool <CostAmmo>k__BackingField; // 0x234
	[CompilerGenerated]
	private int <CombineType>k__BackingField; // 0x238
	[CompilerGenerated]
	private float <Armordestroy>k__BackingField; // 0x23C
	[CompilerGenerated]
	private float <PlayerSpeedFactor>k__BackingField; // 0x240
	[CompilerGenerated]
	private float <DamageRatioBody>k__BackingField; // 0x244
	[CompilerGenerated]
	private float <DamageRatioHead>k__BackingField; // 0x248
	[CompilerGenerated]
	private float <DamageLimbBody>k__BackingField; // 0x24C
	[CompilerGenerated]
	private float <ExtraDamageRate>k__BackingField; // 0x250
	[CompilerGenerated]
	private bool <VisibleOnBack>k__BackingField; // 0x254
	[CompilerGenerated]
	private int <KnockDownDamage>k__BackingField; // 0x258
	[CompilerGenerated]
	private int <OnceAmmo>k__BackingField; // 0x25C
	[CompilerGenerated]
	private float <ReloadSpeed>k__BackingField; // 0x260
	[CompilerGenerated]
	private int <AmmoInClip>k__BackingField; // 0x264
	[CompilerGenerated]
	private int <WeaponSkinID>k__BackingField; // 0x268
	[CompilerGenerated]
	private bool <OverloadByPlayerWeaponSkin>k__BackingField; // 0x26C
	[CompilerGenerated]
	private bool <EnableWeaponSkinProp>k__BackingField; // 0x26D
	[CompilerGenerated]
	private float <ScatterSpeed>k__BackingField; // 0x270
	[CompilerGenerated]
	private float <ScatterRecoverSpeed>k__BackingField; // 0x274
	[CompilerGenerated]
	private float <PlayerSpeedFactorFiring>k__BackingField; // 0x278
	[CompilerGenerated]
	private float <ScatterMove>k__BackingField; // 0x27C
	[CompilerGenerated]
	private int <OriginWeaponType>k__BackingField; // 0x280
	[CompilerGenerated]
	private int <AmmoType>k__BackingField; // 0x284
	[CompilerGenerated]
	private int <FireType>k__BackingField; // 0x288
	[CompilerGenerated]
	private bool <IsSingleShot>k__BackingField; // 0x28C
	[CompilerGenerated]
	private bool <IsSilence>k__BackingField; // 0x28D
	[CompilerGenerated]
	private float <SpeedWhileAiming>k__BackingField; // 0x290
	[CompilerGenerated]
	private float <SwitchWeaponTime>k__BackingField; // 0x294
	[CompilerGenerated]
	private float <PreSwitchWeaponTime>k__BackingField; // 0x298
	[CompilerGenerated]
	private float <PostSwitchWeaponTime>k__BackingField; // 0x29C
	[CompilerGenerated]
	private float <ScopeTransitionTime>k__BackingField; // 0x2A0
	[CompilerGenerated]
	private bool <EnableAppearanceOverride>k__BackingField; // 0x2A4
	[CompilerGenerated]
	private object <DisplayName>k__BackingField; // 0x2A8
	[CompilerGenerated]
	private string <FirstPersonModel>k__BackingField; // 0x2B0
	[CompilerGenerated]
	private string <ThirdPersonModel>k__BackingField; // 0x2B8
	[CompilerGenerated]
	private string <BackModel>k__BackingField; // 0x2C0
	[CompilerGenerated]
	private string <PickupModel>k__BackingField; // 0x2C8
	[CompilerGenerated]
	private string <BackpackIcon>k__BackingField; // 0x2D0
	[CompilerGenerated]
	private string <SlotIcon>k__BackingField; // 0x2D8
	[CompilerGenerated]
	private string <KillIcon>k__BackingField; // 0x2E0
	[CompilerGenerated]
	private string <FireAudioID>k__BackingField; // 0x2E8
	[CompilerGenerated]
	private string <ClipInAudioID>k__BackingField; // 0x2F0
	[CompilerGenerated]
	private string <ClipOutAudioID>k__BackingField; // 0x2F8
	[CompilerGenerated]
	private string <ChangeWeaponAudioID>k__BackingField; // 0x300
	[CompilerGenerated]
	private string <GunTraceMaterial>k__BackingField; // 0x308
	[CompilerGenerated]
	private string <FireEffect>k__BackingField; // 0x310
	[CompilerGenerated]
	private string <HitEffect>k__BackingField; // 0x318
	[CompilerGenerated]
	private string <PickupIcon>k__BackingField; // 0x320
	[CompilerGenerated]
	private bool <IsFireSoundLoop>k__BackingField; // 0x328
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x330

	// Properties
	public int Damage { get; set; }
	public float Range { get; set; }
	public float FireInterval { get; set; }
	public int AmmoClipSize { get; set; }
	public int InitialClipCount { get; set; }
	public float BiteArmor { get; set; }
	public float FullDamageDistance { get; set; }
	public float MinDamageDistance { get; set; }
	public int MinDamage { get; set; }
	public float ScatterNum { get; set; }
	public float ScatterMax { get; set; }
	public int WeaponItemID { get; set; }
	public float RepeatFireInterval { get; set; }
	public bool CostAmmo { get; set; }
	public int CombineType { get; set; }
	public float Armordestroy { get; set; }
	public float PlayerSpeedFactor { get; set; }
	public float DamageRatioBody { get; set; }
	public float DamageRatioHead { get; set; }
	public float DamageLimbBody { get; set; }
	public float ExtraDamageRate { get; set; }
	public bool VisibleOnBack { get; set; }
	public int KnockDownDamage { get; set; }
	public int OnceAmmo { get; set; }
	public float ReloadSpeed { get; set; }
	public int AmmoInClip { get; set; }
	public int WeaponSkinID { get; set; }
	public bool OverloadByPlayerWeaponSkin { get; set; }
	public bool EnableWeaponSkinProp { get; set; }
	public float ScatterSpeed { get; set; }
	public float ScatterRecoverSpeed { get; set; }
	public float PlayerSpeedFactorFiring { get; set; }
	public float ScatterMove { get; set; }
	public int OriginWeaponType { get; set; }
	public int AmmoType { get; set; }
	public int FireType { get; set; }
	public bool IsSingleShot { get; set; }
	public bool IsSilence { get; set; }
	public float SpeedWhileAiming { get; set; }
	public float SwitchWeaponTime { get; set; }
	public float PreSwitchWeaponTime { get; set; }
	public float PostSwitchWeaponTime { get; set; }
	public float ScopeTransitionTime { get; set; }
	public bool EnableAppearanceOverride { get; set; }
	public object DisplayName { get; set; }
	public string FirstPersonModel { get; set; }
	public string ThirdPersonModel { get; set; }
	public string BackModel { get; set; }
	public string PickupModel { get; set; }
	public string BackpackIcon { get; set; }
	public string SlotIcon { get; set; }
	public string KillIcon { get; set; }
	public string FireAudioID { get; set; }
	public string ClipInAudioID { get; set; }
	public string ClipOutAudioID { get; set; }
	public string ChangeWeaponAudioID { get; set; }
	public string GunTraceMaterial { get; set; }
	public string FireEffect { get; set; }
	public string HitEffect { get; set; }
	public string PickupIcon { get; set; }
	public bool IsFireSoundLoop { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77B4140 Offset: 0x77B4140 VA: 0x77B4140
	public int get_Damage() { }

	[CompilerGenerated]
	// RVA: 0x77B4148 Offset: 0x77B4148 VA: 0x77B4148
	private void set_Damage(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B4150 Offset: 0x77B4150 VA: 0x77B4150
	public float get_Range() { }

	[CompilerGenerated]
	// RVA: 0x77B4158 Offset: 0x77B4158 VA: 0x77B4158
	private void set_Range(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B4160 Offset: 0x77B4160 VA: 0x77B4160
	public float get_FireInterval() { }

	[CompilerGenerated]
	// RVA: 0x77B4168 Offset: 0x77B4168 VA: 0x77B4168
	private void set_FireInterval(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B4170 Offset: 0x77B4170 VA: 0x77B4170
	public int get_AmmoClipSize() { }

	[CompilerGenerated]
	// RVA: 0x77B4178 Offset: 0x77B4178 VA: 0x77B4178
	private void set_AmmoClipSize(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B4180 Offset: 0x77B4180 VA: 0x77B4180
	public int get_InitialClipCount() { }

	[CompilerGenerated]
	// RVA: 0x77B4188 Offset: 0x77B4188 VA: 0x77B4188
	private void set_InitialClipCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B4190 Offset: 0x77B4190 VA: 0x77B4190
	public float get_BiteArmor() { }

	[CompilerGenerated]
	// RVA: 0x77B4198 Offset: 0x77B4198 VA: 0x77B4198
	private void set_BiteArmor(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B41A0 Offset: 0x77B41A0 VA: 0x77B41A0
	public float get_FullDamageDistance() { }

	[CompilerGenerated]
	// RVA: 0x77B41A8 Offset: 0x77B41A8 VA: 0x77B41A8
	private void set_FullDamageDistance(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B41B0 Offset: 0x77B41B0 VA: 0x77B41B0
	public float get_MinDamageDistance() { }

	[CompilerGenerated]
	// RVA: 0x77B41B8 Offset: 0x77B41B8 VA: 0x77B41B8
	private void set_MinDamageDistance(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B41C0 Offset: 0x77B41C0 VA: 0x77B41C0
	public int get_MinDamage() { }

	[CompilerGenerated]
	// RVA: 0x77B41C8 Offset: 0x77B41C8 VA: 0x77B41C8
	private void set_MinDamage(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B41D0 Offset: 0x77B41D0 VA: 0x77B41D0
	public float get_ScatterNum() { }

	[CompilerGenerated]
	// RVA: 0x77B41D8 Offset: 0x77B41D8 VA: 0x77B41D8
	private void set_ScatterNum(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B41E0 Offset: 0x77B41E0 VA: 0x77B41E0
	public float get_ScatterMax() { }

	[CompilerGenerated]
	// RVA: 0x77B41E8 Offset: 0x77B41E8 VA: 0x77B41E8
	private void set_ScatterMax(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B41F0 Offset: 0x77B41F0 VA: 0x77B41F0
	public int get_WeaponItemID() { }

	[CompilerGenerated]
	// RVA: 0x77B41F8 Offset: 0x77B41F8 VA: 0x77B41F8
	private void set_WeaponItemID(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B4200 Offset: 0x77B4200 VA: 0x77B4200
	public float get_RepeatFireInterval() { }

	[CompilerGenerated]
	// RVA: 0x77B4208 Offset: 0x77B4208 VA: 0x77B4208
	private void set_RepeatFireInterval(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B4210 Offset: 0x77B4210 VA: 0x77B4210
	public bool get_CostAmmo() { }

	[CompilerGenerated]
	// RVA: 0x77B4218 Offset: 0x77B4218 VA: 0x77B4218
	private void set_CostAmmo(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77B4220 Offset: 0x77B4220 VA: 0x77B4220
	public int get_CombineType() { }

	[CompilerGenerated]
	// RVA: 0x77B4228 Offset: 0x77B4228 VA: 0x77B4228
	private void set_CombineType(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B4230 Offset: 0x77B4230 VA: 0x77B4230
	public float get_Armordestroy() { }

	[CompilerGenerated]
	// RVA: 0x77B4238 Offset: 0x77B4238 VA: 0x77B4238
	private void set_Armordestroy(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B4240 Offset: 0x77B4240 VA: 0x77B4240
	public float get_PlayerSpeedFactor() { }

	[CompilerGenerated]
	// RVA: 0x77B4248 Offset: 0x77B4248 VA: 0x77B4248
	private void set_PlayerSpeedFactor(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B4250 Offset: 0x77B4250 VA: 0x77B4250
	public float get_DamageRatioBody() { }

	[CompilerGenerated]
	// RVA: 0x77B4258 Offset: 0x77B4258 VA: 0x77B4258
	private void set_DamageRatioBody(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B4260 Offset: 0x77B4260 VA: 0x77B4260
	public float get_DamageRatioHead() { }

	[CompilerGenerated]
	// RVA: 0x77B4268 Offset: 0x77B4268 VA: 0x77B4268
	private void set_DamageRatioHead(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B4270 Offset: 0x77B4270 VA: 0x77B4270
	public float get_DamageLimbBody() { }

	[CompilerGenerated]
	// RVA: 0x77B4278 Offset: 0x77B4278 VA: 0x77B4278
	private void set_DamageLimbBody(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B4280 Offset: 0x77B4280 VA: 0x77B4280
	public float get_ExtraDamageRate() { }

	[CompilerGenerated]
	// RVA: 0x77B4288 Offset: 0x77B4288 VA: 0x77B4288
	private void set_ExtraDamageRate(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B4290 Offset: 0x77B4290 VA: 0x77B4290
	public bool get_VisibleOnBack() { }

	[CompilerGenerated]
	// RVA: 0x77B4298 Offset: 0x77B4298 VA: 0x77B4298
	private void set_VisibleOnBack(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77B42A0 Offset: 0x77B42A0 VA: 0x77B42A0
	public int get_KnockDownDamage() { }

	[CompilerGenerated]
	// RVA: 0x77B42A8 Offset: 0x77B42A8 VA: 0x77B42A8
	private void set_KnockDownDamage(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B42B0 Offset: 0x77B42B0 VA: 0x77B42B0
	public int get_OnceAmmo() { }

	[CompilerGenerated]
	// RVA: 0x77B42B8 Offset: 0x77B42B8 VA: 0x77B42B8
	private void set_OnceAmmo(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B42C0 Offset: 0x77B42C0 VA: 0x77B42C0
	public float get_ReloadSpeed() { }

	[CompilerGenerated]
	// RVA: 0x77B42C8 Offset: 0x77B42C8 VA: 0x77B42C8
	private void set_ReloadSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B42D0 Offset: 0x77B42D0 VA: 0x77B42D0
	public int get_AmmoInClip() { }

	[CompilerGenerated]
	// RVA: 0x77B42D8 Offset: 0x77B42D8 VA: 0x77B42D8
	private void set_AmmoInClip(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B42E0 Offset: 0x77B42E0 VA: 0x77B42E0
	public int get_WeaponSkinID() { }

	[CompilerGenerated]
	// RVA: 0x77B42E8 Offset: 0x77B42E8 VA: 0x77B42E8
	private void set_WeaponSkinID(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B42F0 Offset: 0x77B42F0 VA: 0x77B42F0
	public bool get_OverloadByPlayerWeaponSkin() { }

	[CompilerGenerated]
	// RVA: 0x77B42F8 Offset: 0x77B42F8 VA: 0x77B42F8
	private void set_OverloadByPlayerWeaponSkin(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77B4300 Offset: 0x77B4300 VA: 0x77B4300
	public bool get_EnableWeaponSkinProp() { }

	[CompilerGenerated]
	// RVA: 0x77B4308 Offset: 0x77B4308 VA: 0x77B4308
	private void set_EnableWeaponSkinProp(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77B4310 Offset: 0x77B4310 VA: 0x77B4310
	public float get_ScatterSpeed() { }

	[CompilerGenerated]
	// RVA: 0x77B4318 Offset: 0x77B4318 VA: 0x77B4318
	private void set_ScatterSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B4320 Offset: 0x77B4320 VA: 0x77B4320
	public float get_ScatterRecoverSpeed() { }

	[CompilerGenerated]
	// RVA: 0x77B4328 Offset: 0x77B4328 VA: 0x77B4328
	private void set_ScatterRecoverSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B4330 Offset: 0x77B4330 VA: 0x77B4330
	public float get_PlayerSpeedFactorFiring() { }

	[CompilerGenerated]
	// RVA: 0x77B4338 Offset: 0x77B4338 VA: 0x77B4338
	private void set_PlayerSpeedFactorFiring(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B4340 Offset: 0x77B4340 VA: 0x77B4340
	public float get_ScatterMove() { }

	[CompilerGenerated]
	// RVA: 0x77B4348 Offset: 0x77B4348 VA: 0x77B4348
	private void set_ScatterMove(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B4350 Offset: 0x77B4350 VA: 0x77B4350
	public int get_OriginWeaponType() { }

	[CompilerGenerated]
	// RVA: 0x77B4358 Offset: 0x77B4358 VA: 0x77B4358
	private void set_OriginWeaponType(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B4360 Offset: 0x77B4360 VA: 0x77B4360
	public int get_AmmoType() { }

	[CompilerGenerated]
	// RVA: 0x77B4368 Offset: 0x77B4368 VA: 0x77B4368
	private void set_AmmoType(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B4370 Offset: 0x77B4370 VA: 0x77B4370
	public int get_FireType() { }

	[CompilerGenerated]
	// RVA: 0x77B4378 Offset: 0x77B4378 VA: 0x77B4378
	private void set_FireType(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B4380 Offset: 0x77B4380 VA: 0x77B4380
	public bool get_IsSingleShot() { }

	[CompilerGenerated]
	// RVA: 0x77B4388 Offset: 0x77B4388 VA: 0x77B4388
	private void set_IsSingleShot(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77B4390 Offset: 0x77B4390 VA: 0x77B4390
	public bool get_IsSilence() { }

	[CompilerGenerated]
	// RVA: 0x77B4398 Offset: 0x77B4398 VA: 0x77B4398
	private void set_IsSilence(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77B43A0 Offset: 0x77B43A0 VA: 0x77B43A0
	public float get_SpeedWhileAiming() { }

	[CompilerGenerated]
	// RVA: 0x77B43A8 Offset: 0x77B43A8 VA: 0x77B43A8
	private void set_SpeedWhileAiming(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B43B0 Offset: 0x77B43B0 VA: 0x77B43B0
	public float get_SwitchWeaponTime() { }

	[CompilerGenerated]
	// RVA: 0x77B43B8 Offset: 0x77B43B8 VA: 0x77B43B8
	private void set_SwitchWeaponTime(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B43C0 Offset: 0x77B43C0 VA: 0x77B43C0
	public float get_PreSwitchWeaponTime() { }

	[CompilerGenerated]
	// RVA: 0x77B43C8 Offset: 0x77B43C8 VA: 0x77B43C8
	private void set_PreSwitchWeaponTime(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B43D0 Offset: 0x77B43D0 VA: 0x77B43D0
	public float get_PostSwitchWeaponTime() { }

	[CompilerGenerated]
	// RVA: 0x77B43D8 Offset: 0x77B43D8 VA: 0x77B43D8
	private void set_PostSwitchWeaponTime(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B43E0 Offset: 0x77B43E0 VA: 0x77B43E0
	public float get_ScopeTransitionTime() { }

	[CompilerGenerated]
	// RVA: 0x77B43E8 Offset: 0x77B43E8 VA: 0x77B43E8
	private void set_ScopeTransitionTime(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B43F0 Offset: 0x77B43F0 VA: 0x77B43F0
	public bool get_EnableAppearanceOverride() { }

	[CompilerGenerated]
	// RVA: 0x77B43F8 Offset: 0x77B43F8 VA: 0x77B43F8
	private void set_EnableAppearanceOverride(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77B4400 Offset: 0x77B4400 VA: 0x77B4400
	public object get_DisplayName() { }

	[CompilerGenerated]
	// RVA: 0x77B4408 Offset: 0x77B4408 VA: 0x77B4408
	private void set_DisplayName(object value) { }

	[CompilerGenerated]
	// RVA: 0x77B4414 Offset: 0x77B4414 VA: 0x77B4414
	public string get_FirstPersonModel() { }

	[CompilerGenerated]
	// RVA: 0x77B441C Offset: 0x77B441C VA: 0x77B441C
	private void set_FirstPersonModel(string value) { }

	[CompilerGenerated]
	// RVA: 0x77B4428 Offset: 0x77B4428 VA: 0x77B4428
	public string get_ThirdPersonModel() { }

	[CompilerGenerated]
	// RVA: 0x77B4430 Offset: 0x77B4430 VA: 0x77B4430
	private void set_ThirdPersonModel(string value) { }

	[CompilerGenerated]
	// RVA: 0x77B443C Offset: 0x77B443C VA: 0x77B443C
	public string get_BackModel() { }

	[CompilerGenerated]
	// RVA: 0x77B4444 Offset: 0x77B4444 VA: 0x77B4444
	private void set_BackModel(string value) { }

	[CompilerGenerated]
	// RVA: 0x77B4450 Offset: 0x77B4450 VA: 0x77B4450
	public string get_PickupModel() { }

	[CompilerGenerated]
	// RVA: 0x77B4458 Offset: 0x77B4458 VA: 0x77B4458
	private void set_PickupModel(string value) { }

	[CompilerGenerated]
	// RVA: 0x77B4464 Offset: 0x77B4464 VA: 0x77B4464
	public string get_BackpackIcon() { }

	[CompilerGenerated]
	// RVA: 0x77B446C Offset: 0x77B446C VA: 0x77B446C
	private void set_BackpackIcon(string value) { }

	[CompilerGenerated]
	// RVA: 0x77B4478 Offset: 0x77B4478 VA: 0x77B4478
	public string get_SlotIcon() { }

	[CompilerGenerated]
	// RVA: 0x77B4480 Offset: 0x77B4480 VA: 0x77B4480
	private void set_SlotIcon(string value) { }

	[CompilerGenerated]
	// RVA: 0x77B448C Offset: 0x77B448C VA: 0x77B448C
	public string get_KillIcon() { }

	[CompilerGenerated]
	// RVA: 0x77B4494 Offset: 0x77B4494 VA: 0x77B4494
	private void set_KillIcon(string value) { }

	[CompilerGenerated]
	// RVA: 0x77B44A0 Offset: 0x77B44A0 VA: 0x77B44A0
	public string get_FireAudioID() { }

	[CompilerGenerated]
	// RVA: 0x77B44A8 Offset: 0x77B44A8 VA: 0x77B44A8
	private void set_FireAudioID(string value) { }

	[CompilerGenerated]
	// RVA: 0x77B44B4 Offset: 0x77B44B4 VA: 0x77B44B4
	public string get_ClipInAudioID() { }

	[CompilerGenerated]
	// RVA: 0x77B44BC Offset: 0x77B44BC VA: 0x77B44BC
	private void set_ClipInAudioID(string value) { }

	[CompilerGenerated]
	// RVA: 0x77B44C8 Offset: 0x77B44C8 VA: 0x77B44C8
	public string get_ClipOutAudioID() { }

	[CompilerGenerated]
	// RVA: 0x77B44D0 Offset: 0x77B44D0 VA: 0x77B44D0
	private void set_ClipOutAudioID(string value) { }

	[CompilerGenerated]
	// RVA: 0x77B44DC Offset: 0x77B44DC VA: 0x77B44DC
	public string get_ChangeWeaponAudioID() { }

	[CompilerGenerated]
	// RVA: 0x77B44E4 Offset: 0x77B44E4 VA: 0x77B44E4
	private void set_ChangeWeaponAudioID(string value) { }

	[CompilerGenerated]
	// RVA: 0x77B44F0 Offset: 0x77B44F0 VA: 0x77B44F0
	public string get_GunTraceMaterial() { }

	[CompilerGenerated]
	// RVA: 0x77B44F8 Offset: 0x77B44F8 VA: 0x77B44F8
	private void set_GunTraceMaterial(string value) { }

	[CompilerGenerated]
	// RVA: 0x77B4504 Offset: 0x77B4504 VA: 0x77B4504
	public string get_FireEffect() { }

	[CompilerGenerated]
	// RVA: 0x77B450C Offset: 0x77B450C VA: 0x77B450C
	private void set_FireEffect(string value) { }

	[CompilerGenerated]
	// RVA: 0x77B4518 Offset: 0x77B4518 VA: 0x77B4518
	public string get_HitEffect() { }

	[CompilerGenerated]
	// RVA: 0x77B4520 Offset: 0x77B4520 VA: 0x77B4520
	private void set_HitEffect(string value) { }

	[CompilerGenerated]
	// RVA: 0x77B452C Offset: 0x77B452C VA: 0x77B452C
	public string get_PickupIcon() { }

	[CompilerGenerated]
	// RVA: 0x77B4534 Offset: 0x77B4534 VA: 0x77B4534
	private void set_PickupIcon(string value) { }

	[CompilerGenerated]
	// RVA: 0x77B4540 Offset: 0x77B4540 VA: 0x77B4540
	public bool get_IsFireSoundLoop() { }

	[CompilerGenerated]
	// RVA: 0x77B4548 Offset: 0x77B4548 VA: 0x77B4548
	private void set_IsFireSoundLoop(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77B4550 Offset: 0x77B4550 VA: 0x77B4550
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77B4558 Offset: 0x77B4558 VA: 0x77B4558
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77B4564 Offset: 0x77B4564 VA: 0x77B4564
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77B5004 Offset: 0x77B5004 VA: 0x77B5004
	public void OnDestroy() { }

	// RVA: 0x77B54BC Offset: 0x77B54BC VA: 0x77B54BC
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
