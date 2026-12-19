// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCAttachmentRepItem // TypeDefIndex: 13929
{

	// Fields
	public const int PROP_ID_RANGE = -318000;
	public const int PROP_ID_FULLDAMAGEDISTANCE = -318001;
	public const int PROP_ID_MINDAMAGEDISTANCE = -318002;
	public const int PROP_ID_AMMOCLIPSIZE = -318003;
	public const int PROP_ID_FIREINTERVAL = -318004;
	public const int PROP_ID_RELOADSPEED = -318005;
	public const int PROP_ID_FASTAUTORELOADSPEED = -318006;
	public const int PROP_ID_SCATTERSPEED = -318007;
	public const int PROP_ID_SCATTERSPEEDCROUCHCREEP = -318008;
	public const int PROP_ID_SCATTERMAX = -318009;
	public const int PROP_ID_PLAYERSPEEDFACTORAIMING = -318010;
	public const int PROP_ID_SIGHTAMPLIFYRATIO = -318011;
	public const int PROP_ID_SIGHTFOVAMPLIFYRATIO = -318012;
	public const int PROP_ID_SIGHTUIACTIONRATIO = -318013;
	public const int PROP_ID_SIGHTUIACTIONEXPAND = -318014;
	public const int PROP_ID_SIGHTUIACTIONRECOVERY = -318015;
	public const int PROP_ID_SIGHTSHOOTMINDAMAGE = -318016;
	public const int PROP_ID_SIGHTAIMASSIST = -318017;
	public const int PROP_ID_SIGHTAIMASSISTSNAPRANGE = -318018;
	public const int PROP_ID_SIGHTAIMASSISTDISTFALLOFF = -318019;
	public const int PROP_ID_SIGHTAIMASSISTDISTPRIORITY = -318020;
	public const int PROP_ID_SIGHTAIMASSISTDISTPRIOMIN = -318021;
	public const int PROP_ID_SIGHTAIMASSISTDISTPRIOMAX = -318022;
	public const int PROP_ID_SIGHTAIMASSISTDISTPRIOCOEF = -318023;
	public const int PROP_ID_SIGHTROTSENSITIVENESS = -318024;
	public const int PROP_ID_SHRINKSPEED = -318025;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnRangeChangeEvent; // 0x18
	public Action<float> OnFullDamageDistanceChangeEvent; // 0x20
	public Action<float> OnMinDamageDistanceChangeEvent; // 0x28
	public Action<int> OnAmmoClipSizeChangeEvent; // 0x30
	public Action<float> OnFireIntervalChangeEvent; // 0x38
	public Action<float> OnReloadSpeedChangeEvent; // 0x40
	public Action<float> OnFastAutoReloadSpeedChangeEvent; // 0x48
	public Action<float> OnScatterSpeedChangeEvent; // 0x50
	public Action<float> OnScatterSpeedCrouchCreepChangeEvent; // 0x58
	public Action<float> OnScatterMaxChangeEvent; // 0x60
	public Action<float> OnPlayerSpeedFactorAimingChangeEvent; // 0x68
	public Action<int> OnSightAmplifyRatioChangeEvent; // 0x70
	public Action<float> OnSightFOVAmplifyRatioChangeEvent; // 0x78
	public Action<float> OnSightUiActionRatioChangeEvent; // 0x80
	public Action<float> OnSightUiActionExpandChangeEvent; // 0x88
	public Action<float> OnSightUiActionRecoveryChangeEvent; // 0x90
	public Action<int> OnSightShootMinDamageChangeEvent; // 0x98
	public Action<bool> OnSightAimAssistChangeEvent; // 0xA0
	public Action<float> OnSightAimAssistSnapRangeChangeEvent; // 0xA8
	public Action<float> OnSightAimAssistDistFalloffChangeEvent; // 0xB0
	public Action<bool> OnSightAimAssistDistpriorityChangeEvent; // 0xB8
	public Action<float> OnSightAimAssistDistprioMinChangeEvent; // 0xC0
	public Action<float> OnSightAimAssistDistprioMaxChangeEvent; // 0xC8
	public Action<float> OnSightAimAssistDistprioCoefChangeEvent; // 0xD0
	public Action<float> OnSightRotSensitivenessChangeEvent; // 0xD8
	public Action<float> OnShrinkSpeedChangeEvent; // 0xE0
	[CompilerGenerated]
	private float <Range>k__BackingField; // 0xE8
	[CompilerGenerated]
	private float <FullDamageDistance>k__BackingField; // 0xEC
	[CompilerGenerated]
	private float <MinDamageDistance>k__BackingField; // 0xF0
	[CompilerGenerated]
	private int <AmmoClipSize>k__BackingField; // 0xF4
	[CompilerGenerated]
	private float <FireInterval>k__BackingField; // 0xF8
	[CompilerGenerated]
	private float <ReloadSpeed>k__BackingField; // 0xFC
	[CompilerGenerated]
	private float <FastAutoReloadSpeed>k__BackingField; // 0x100
	[CompilerGenerated]
	private float <ScatterSpeed>k__BackingField; // 0x104
	[CompilerGenerated]
	private float <ScatterSpeedCrouchCreep>k__BackingField; // 0x108
	[CompilerGenerated]
	private float <ScatterMax>k__BackingField; // 0x10C
	[CompilerGenerated]
	private float <PlayerSpeedFactorAiming>k__BackingField; // 0x110
	[CompilerGenerated]
	private int <SightAmplifyRatio>k__BackingField; // 0x114
	[CompilerGenerated]
	private float <SightFOVAmplifyRatio>k__BackingField; // 0x118
	[CompilerGenerated]
	private float <SightUiActionRatio>k__BackingField; // 0x11C
	[CompilerGenerated]
	private float <SightUiActionExpand>k__BackingField; // 0x120
	[CompilerGenerated]
	private float <SightUiActionRecovery>k__BackingField; // 0x124
	[CompilerGenerated]
	private int <SightShootMinDamage>k__BackingField; // 0x128
	[CompilerGenerated]
	private bool <SightAimAssist>k__BackingField; // 0x12C
	[CompilerGenerated]
	private float <SightAimAssistSnapRange>k__BackingField; // 0x130
	[CompilerGenerated]
	private float <SightAimAssistDistFalloff>k__BackingField; // 0x134
	[CompilerGenerated]
	private bool <SightAimAssistDistpriority>k__BackingField; // 0x138
	[CompilerGenerated]
	private float <SightAimAssistDistprioMin>k__BackingField; // 0x13C
	[CompilerGenerated]
	private float <SightAimAssistDistprioMax>k__BackingField; // 0x140
	[CompilerGenerated]
	private float <SightAimAssistDistprioCoef>k__BackingField; // 0x144
	[CompilerGenerated]
	private float <SightRotSensitiveness>k__BackingField; // 0x148
	[CompilerGenerated]
	private float <ShrinkSpeed>k__BackingField; // 0x14C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x150

	// Properties
	public float Range { get; set; }
	public float FullDamageDistance { get; set; }
	public float MinDamageDistance { get; set; }
	public int AmmoClipSize { get; set; }
	public float FireInterval { get; set; }
	public float ReloadSpeed { get; set; }
	public float FastAutoReloadSpeed { get; set; }
	public float ScatterSpeed { get; set; }
	public float ScatterSpeedCrouchCreep { get; set; }
	public float ScatterMax { get; set; }
	public float PlayerSpeedFactorAiming { get; set; }
	public int SightAmplifyRatio { get; set; }
	public float SightFOVAmplifyRatio { get; set; }
	public float SightUiActionRatio { get; set; }
	public float SightUiActionExpand { get; set; }
	public float SightUiActionRecovery { get; set; }
	public int SightShootMinDamage { get; set; }
	public bool SightAimAssist { get; set; }
	public float SightAimAssistSnapRange { get; set; }
	public float SightAimAssistDistFalloff { get; set; }
	public bool SightAimAssistDistpriority { get; set; }
	public float SightAimAssistDistprioMin { get; set; }
	public float SightAimAssistDistprioMax { get; set; }
	public float SightAimAssistDistprioCoef { get; set; }
	public float SightRotSensitiveness { get; set; }
	public float ShrinkSpeed { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EAC074 Offset: 0x6EAC074 VA: 0x6EAC074
	public float get_Range() { }

	[CompilerGenerated]
	// RVA: 0x6EAC07C Offset: 0x6EAC07C VA: 0x6EAC07C
	private void set_Range(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAC084 Offset: 0x6EAC084 VA: 0x6EAC084
	public float get_FullDamageDistance() { }

	[CompilerGenerated]
	// RVA: 0x6EAC08C Offset: 0x6EAC08C VA: 0x6EAC08C
	private void set_FullDamageDistance(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAC094 Offset: 0x6EAC094 VA: 0x6EAC094
	public float get_MinDamageDistance() { }

	[CompilerGenerated]
	// RVA: 0x6EAC09C Offset: 0x6EAC09C VA: 0x6EAC09C
	private void set_MinDamageDistance(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAC0A4 Offset: 0x6EAC0A4 VA: 0x6EAC0A4
	public int get_AmmoClipSize() { }

	[CompilerGenerated]
	// RVA: 0x6EAC0AC Offset: 0x6EAC0AC VA: 0x6EAC0AC
	private void set_AmmoClipSize(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EAC0B4 Offset: 0x6EAC0B4 VA: 0x6EAC0B4
	public float get_FireInterval() { }

	[CompilerGenerated]
	// RVA: 0x6EAC0BC Offset: 0x6EAC0BC VA: 0x6EAC0BC
	private void set_FireInterval(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAC0C4 Offset: 0x6EAC0C4 VA: 0x6EAC0C4
	public float get_ReloadSpeed() { }

	[CompilerGenerated]
	// RVA: 0x6EAC0CC Offset: 0x6EAC0CC VA: 0x6EAC0CC
	private void set_ReloadSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAC0D4 Offset: 0x6EAC0D4 VA: 0x6EAC0D4
	public float get_FastAutoReloadSpeed() { }

	[CompilerGenerated]
	// RVA: 0x6EAC0DC Offset: 0x6EAC0DC VA: 0x6EAC0DC
	private void set_FastAutoReloadSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAC0E4 Offset: 0x6EAC0E4 VA: 0x6EAC0E4
	public float get_ScatterSpeed() { }

	[CompilerGenerated]
	// RVA: 0x6EAC0EC Offset: 0x6EAC0EC VA: 0x6EAC0EC
	private void set_ScatterSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAC0F4 Offset: 0x6EAC0F4 VA: 0x6EAC0F4
	public float get_ScatterSpeedCrouchCreep() { }

	[CompilerGenerated]
	// RVA: 0x6EAC0FC Offset: 0x6EAC0FC VA: 0x6EAC0FC
	private void set_ScatterSpeedCrouchCreep(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAC104 Offset: 0x6EAC104 VA: 0x6EAC104
	public float get_ScatterMax() { }

	[CompilerGenerated]
	// RVA: 0x6EAC10C Offset: 0x6EAC10C VA: 0x6EAC10C
	private void set_ScatterMax(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAC114 Offset: 0x6EAC114 VA: 0x6EAC114
	public float get_PlayerSpeedFactorAiming() { }

	[CompilerGenerated]
	// RVA: 0x6EAC11C Offset: 0x6EAC11C VA: 0x6EAC11C
	private void set_PlayerSpeedFactorAiming(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAC124 Offset: 0x6EAC124 VA: 0x6EAC124
	public int get_SightAmplifyRatio() { }

	[CompilerGenerated]
	// RVA: 0x6EAC12C Offset: 0x6EAC12C VA: 0x6EAC12C
	private void set_SightAmplifyRatio(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EAC134 Offset: 0x6EAC134 VA: 0x6EAC134
	public float get_SightFOVAmplifyRatio() { }

	[CompilerGenerated]
	// RVA: 0x6EAC13C Offset: 0x6EAC13C VA: 0x6EAC13C
	private void set_SightFOVAmplifyRatio(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAC144 Offset: 0x6EAC144 VA: 0x6EAC144
	public float get_SightUiActionRatio() { }

	[CompilerGenerated]
	// RVA: 0x6EAC14C Offset: 0x6EAC14C VA: 0x6EAC14C
	private void set_SightUiActionRatio(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAC154 Offset: 0x6EAC154 VA: 0x6EAC154
	public float get_SightUiActionExpand() { }

	[CompilerGenerated]
	// RVA: 0x6EAC15C Offset: 0x6EAC15C VA: 0x6EAC15C
	private void set_SightUiActionExpand(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAC164 Offset: 0x6EAC164 VA: 0x6EAC164
	public float get_SightUiActionRecovery() { }

	[CompilerGenerated]
	// RVA: 0x6EAC16C Offset: 0x6EAC16C VA: 0x6EAC16C
	private void set_SightUiActionRecovery(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAC174 Offset: 0x6EAC174 VA: 0x6EAC174
	public int get_SightShootMinDamage() { }

	[CompilerGenerated]
	// RVA: 0x6EAC17C Offset: 0x6EAC17C VA: 0x6EAC17C
	private void set_SightShootMinDamage(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EAC184 Offset: 0x6EAC184 VA: 0x6EAC184
	public bool get_SightAimAssist() { }

	[CompilerGenerated]
	// RVA: 0x6EAC18C Offset: 0x6EAC18C VA: 0x6EAC18C
	private void set_SightAimAssist(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6EAC194 Offset: 0x6EAC194 VA: 0x6EAC194
	public float get_SightAimAssistSnapRange() { }

	[CompilerGenerated]
	// RVA: 0x6EAC19C Offset: 0x6EAC19C VA: 0x6EAC19C
	private void set_SightAimAssistSnapRange(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAC1A4 Offset: 0x6EAC1A4 VA: 0x6EAC1A4
	public float get_SightAimAssistDistFalloff() { }

	[CompilerGenerated]
	// RVA: 0x6EAC1AC Offset: 0x6EAC1AC VA: 0x6EAC1AC
	private void set_SightAimAssistDistFalloff(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAC1B4 Offset: 0x6EAC1B4 VA: 0x6EAC1B4
	public bool get_SightAimAssistDistpriority() { }

	[CompilerGenerated]
	// RVA: 0x6EAC1BC Offset: 0x6EAC1BC VA: 0x6EAC1BC
	private void set_SightAimAssistDistpriority(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6EAC1C4 Offset: 0x6EAC1C4 VA: 0x6EAC1C4
	public float get_SightAimAssistDistprioMin() { }

	[CompilerGenerated]
	// RVA: 0x6EAC1CC Offset: 0x6EAC1CC VA: 0x6EAC1CC
	private void set_SightAimAssistDistprioMin(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAC1D4 Offset: 0x6EAC1D4 VA: 0x6EAC1D4
	public float get_SightAimAssistDistprioMax() { }

	[CompilerGenerated]
	// RVA: 0x6EAC1DC Offset: 0x6EAC1DC VA: 0x6EAC1DC
	private void set_SightAimAssistDistprioMax(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAC1E4 Offset: 0x6EAC1E4 VA: 0x6EAC1E4
	public float get_SightAimAssistDistprioCoef() { }

	[CompilerGenerated]
	// RVA: 0x6EAC1EC Offset: 0x6EAC1EC VA: 0x6EAC1EC
	private void set_SightAimAssistDistprioCoef(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAC1F4 Offset: 0x6EAC1F4 VA: 0x6EAC1F4
	public float get_SightRotSensitiveness() { }

	[CompilerGenerated]
	// RVA: 0x6EAC1FC Offset: 0x6EAC1FC VA: 0x6EAC1FC
	private void set_SightRotSensitiveness(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAC204 Offset: 0x6EAC204 VA: 0x6EAC204
	public float get_ShrinkSpeed() { }

	[CompilerGenerated]
	// RVA: 0x6EAC20C Offset: 0x6EAC20C VA: 0x6EAC20C
	private void set_ShrinkSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAC214 Offset: 0x6EAC214 VA: 0x6EAC214
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EAC21C Offset: 0x6EAC21C VA: 0x6EAC21C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EAC228 Offset: 0x6EAC228 VA: 0x6EAC228
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EAC714 Offset: 0x6EAC714 VA: 0x6EAC714
	public void OnDestroy() { }

	// RVA: 0x6EAC99C Offset: 0x6EAC99C VA: 0x6EAC99C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
