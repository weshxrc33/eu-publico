// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCVehicleRepItem // TypeDefIndex: 14160
{

	// Fields
	public const int PROP_ID_ENGINETORQUE = -56000;
	public const int PROP_ID_BRAKETORQUE = -56001;
	public const int PROP_ID_HIGHSPEEDSTEERANGLE = -56002;
	public const int PROP_ID_HIGHSPEEDSTEERANGLEATSPEED = -56003;
	public const int PROP_ID_MAXSPEED = -56004;
	public const int PROP_ID_IDLEBRAKEINPUT = -56005;
	public const int PROP_ID_CRASHMESSFACTOR = -56006;
	public const int PROP_ID_CRASHMAXSPEED = -56007;
	public const int PROP_ID_CRASHMINDAMAGE = -56008;
	public const int PROP_ID_CRASHMAXDAMAGE = -56009;
	public const int PROP_ID_EXPLODEDELAY = -56010;
	public const int PROP_ID_EXPLODERANGE = -56011;
	public const int PROP_ID_EXPLODEDAMAGE = -56012;
	public const int PROP_ID_BURNTIME = -56013;
	public const int PROP_ID_BURNDAMAGE = -56014;
	public const int PROP_ID_BURNINTERVAL = -56015;
	public const int PROP_ID_HP = -56016;
	public const int PROP_ID_DRIVER = -56017;
	public const int PROP_ID_PASSENGERS = -56018;
	public const int PROP_ID_VEHICLESKINID = -56019;
	public const int PROP_ID_OVERLOADBYPLAYERSKIN = -56020;
	public const int PROP_ID_MAXHP = -56021;
	public const int PROP_ID_CURRENTHP = -56022;
	public const int PROP_ID_OVERDRIVEENABLE = -56023;
	public const int PROP_ID_OVERDRIVECD = -56024;
	public const int PROP_ID_OVERDRIVEACCTIME = -56025;
	public const int PROP_ID_OVERDRIVEACCMAXSPEED = -56026;
	public const int PROP_ID_OVERDRIVEDECTIME = -56027;
	public const int PROP_ID_OVERDRIVEDECMAXSPEED = -56028;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnEngineTorqueChangeEvent; // 0x18
	public Action<float> OnBrakeTorqueChangeEvent; // 0x20
	public Action<float> OnHighSpeedSteerAngleChangeEvent; // 0x28
	public Action<float> OnHighSpeedSteerAngleAtspeedChangeEvent; // 0x30
	public Action<float> OnMaxSpeedChangeEvent; // 0x38
	public Action<float> OnIdleBrakeInputChangeEvent; // 0x40
	public Action<float> OnCrashMessFactorChangeEvent; // 0x48
	public Action<float> OnCrashMaxSpeedChangeEvent; // 0x50
	public Action<float> OnCrashMinDamageChangeEvent; // 0x58
	public Action<float> OnCrashMaxDamageChangeEvent; // 0x60
	public Action<float> OnExplodeDelayChangeEvent; // 0x68
	public Action<float> OnExplodeRangeChangeEvent; // 0x70
	public Action<int> OnExplodeDamageChangeEvent; // 0x78
	public Action<float> OnBurnTimeChangeEvent; // 0x80
	public Action<int> OnBurnDamageChangeEvent; // 0x88
	public Action<float> OnBurnIntervalChangeEvent; // 0x90
	public Action<int> OnHPChangeEvent; // 0x98
	public Action<int> OnVehicleSkinIDChangeEvent; // 0xA0
	public Action<bool> OnOverloadByPlayerSkinChangeEvent; // 0xA8
	public Action<int> OnMaxHPChangeEvent; // 0xB0
	public Action<int> OnCurrentHPChangeEvent; // 0xB8
	public Action<bool> OnOverdriveEnableChangeEvent; // 0xC0
	public Action<float> OnOverdriveCDChangeEvent; // 0xC8
	public Action<float> OnOverdriveAccTimeChangeEvent; // 0xD0
	public Action<float> OnOverdriveAccMaxSpeedChangeEvent; // 0xD8
	public Action<float> OnOverdriveDecTimeChangeEvent; // 0xE0
	public Action<float> OnOverdriveDecMaxSpeedChangeEvent; // 0xE8
	[CompilerGenerated]
	private float <EngineTorque>k__BackingField; // 0xF0
	[CompilerGenerated]
	private float <BrakeTorque>k__BackingField; // 0xF4
	[CompilerGenerated]
	private float <HighSpeedSteerAngle>k__BackingField; // 0xF8
	[CompilerGenerated]
	private float <HighSpeedSteerAngleAtspeed>k__BackingField; // 0xFC
	[CompilerGenerated]
	private float <MaxSpeed>k__BackingField; // 0x100
	[CompilerGenerated]
	private float <IdleBrakeInput>k__BackingField; // 0x104
	[CompilerGenerated]
	private float <CrashMessFactor>k__BackingField; // 0x108
	[CompilerGenerated]
	private float <CrashMaxSpeed>k__BackingField; // 0x10C
	[CompilerGenerated]
	private float <CrashMinDamage>k__BackingField; // 0x110
	[CompilerGenerated]
	private float <CrashMaxDamage>k__BackingField; // 0x114
	[CompilerGenerated]
	private float <ExplodeDelay>k__BackingField; // 0x118
	[CompilerGenerated]
	private float <ExplodeRange>k__BackingField; // 0x11C
	[CompilerGenerated]
	private int <ExplodeDamage>k__BackingField; // 0x120
	[CompilerGenerated]
	private float <BurnTime>k__BackingField; // 0x124
	[CompilerGenerated]
	private int <BurnDamage>k__BackingField; // 0x128
	[CompilerGenerated]
	private float <BurnInterval>k__BackingField; // 0x12C
	[CompilerGenerated]
	private int <HP>k__BackingField; // 0x130
	[CompilerGenerated]
	private int <VehicleSkinID>k__BackingField; // 0x134
	[CompilerGenerated]
	private bool <OverloadByPlayerSkin>k__BackingField; // 0x138
	[CompilerGenerated]
	private int <MaxHP>k__BackingField; // 0x13C
	[CompilerGenerated]
	private int <CurrentHP>k__BackingField; // 0x140
	[CompilerGenerated]
	private bool <OverdriveEnable>k__BackingField; // 0x144
	[CompilerGenerated]
	private float <OverdriveCD>k__BackingField; // 0x148
	[CompilerGenerated]
	private float <OverdriveAccTime>k__BackingField; // 0x14C
	[CompilerGenerated]
	private float <OverdriveAccMaxSpeed>k__BackingField; // 0x150
	[CompilerGenerated]
	private float <OverdriveDecTime>k__BackingField; // 0x154
	[CompilerGenerated]
	private float <OverdriveDecMaxSpeed>k__BackingField; // 0x158
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x160

	// Properties
	public float EngineTorque { get; set; }
	public float BrakeTorque { get; set; }
	public float HighSpeedSteerAngle { get; set; }
	public float HighSpeedSteerAngleAtspeed { get; set; }
	public float MaxSpeed { get; set; }
	public float IdleBrakeInput { get; set; }
	public float CrashMessFactor { get; set; }
	public float CrashMaxSpeed { get; set; }
	public float CrashMinDamage { get; set; }
	public float CrashMaxDamage { get; set; }
	public float ExplodeDelay { get; set; }
	public float ExplodeRange { get; set; }
	public int ExplodeDamage { get; set; }
	public float BurnTime { get; set; }
	public int BurnDamage { get; set; }
	public float BurnInterval { get; set; }
	public int HP { get; set; }
	public int VehicleSkinID { get; set; }
	public bool OverloadByPlayerSkin { get; set; }
	public int MaxHP { get; set; }
	public int CurrentHP { get; set; }
	public bool OverdriveEnable { get; set; }
	public float OverdriveCD { get; set; }
	public float OverdriveAccTime { get; set; }
	public float OverdriveAccMaxSpeed { get; set; }
	public float OverdriveDecTime { get; set; }
	public float OverdriveDecMaxSpeed { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77B0F34 Offset: 0x77B0F34 VA: 0x77B0F34
	public float get_EngineTorque() { }

	[CompilerGenerated]
	// RVA: 0x77B0F3C Offset: 0x77B0F3C VA: 0x77B0F3C
	private void set_EngineTorque(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B0F44 Offset: 0x77B0F44 VA: 0x77B0F44
	public float get_BrakeTorque() { }

	[CompilerGenerated]
	// RVA: 0x77B0F4C Offset: 0x77B0F4C VA: 0x77B0F4C
	private void set_BrakeTorque(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B0F54 Offset: 0x77B0F54 VA: 0x77B0F54
	public float get_HighSpeedSteerAngle() { }

	[CompilerGenerated]
	// RVA: 0x77B0F5C Offset: 0x77B0F5C VA: 0x77B0F5C
	private void set_HighSpeedSteerAngle(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B0F64 Offset: 0x77B0F64 VA: 0x77B0F64
	public float get_HighSpeedSteerAngleAtspeed() { }

	[CompilerGenerated]
	// RVA: 0x77B0F6C Offset: 0x77B0F6C VA: 0x77B0F6C
	private void set_HighSpeedSteerAngleAtspeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B0F74 Offset: 0x77B0F74 VA: 0x77B0F74
	public float get_MaxSpeed() { }

	[CompilerGenerated]
	// RVA: 0x77B0F7C Offset: 0x77B0F7C VA: 0x77B0F7C
	private void set_MaxSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B0F84 Offset: 0x77B0F84 VA: 0x77B0F84
	public float get_IdleBrakeInput() { }

	[CompilerGenerated]
	// RVA: 0x77B0F8C Offset: 0x77B0F8C VA: 0x77B0F8C
	private void set_IdleBrakeInput(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B0F94 Offset: 0x77B0F94 VA: 0x77B0F94
	public float get_CrashMessFactor() { }

	[CompilerGenerated]
	// RVA: 0x77B0F9C Offset: 0x77B0F9C VA: 0x77B0F9C
	private void set_CrashMessFactor(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B0FA4 Offset: 0x77B0FA4 VA: 0x77B0FA4
	public float get_CrashMaxSpeed() { }

	[CompilerGenerated]
	// RVA: 0x77B0FAC Offset: 0x77B0FAC VA: 0x77B0FAC
	private void set_CrashMaxSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B0FB4 Offset: 0x77B0FB4 VA: 0x77B0FB4
	public float get_CrashMinDamage() { }

	[CompilerGenerated]
	// RVA: 0x77B0FBC Offset: 0x77B0FBC VA: 0x77B0FBC
	private void set_CrashMinDamage(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B0FC4 Offset: 0x77B0FC4 VA: 0x77B0FC4
	public float get_CrashMaxDamage() { }

	[CompilerGenerated]
	// RVA: 0x77B0FCC Offset: 0x77B0FCC VA: 0x77B0FCC
	private void set_CrashMaxDamage(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B0FD4 Offset: 0x77B0FD4 VA: 0x77B0FD4
	public float get_ExplodeDelay() { }

	[CompilerGenerated]
	// RVA: 0x77B0FDC Offset: 0x77B0FDC VA: 0x77B0FDC
	private void set_ExplodeDelay(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B0FE4 Offset: 0x77B0FE4 VA: 0x77B0FE4
	public float get_ExplodeRange() { }

	[CompilerGenerated]
	// RVA: 0x77B0FEC Offset: 0x77B0FEC VA: 0x77B0FEC
	private void set_ExplodeRange(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B0FF4 Offset: 0x77B0FF4 VA: 0x77B0FF4
	public int get_ExplodeDamage() { }

	[CompilerGenerated]
	// RVA: 0x77B0FFC Offset: 0x77B0FFC VA: 0x77B0FFC
	private void set_ExplodeDamage(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B1004 Offset: 0x77B1004 VA: 0x77B1004
	public float get_BurnTime() { }

	[CompilerGenerated]
	// RVA: 0x77B100C Offset: 0x77B100C VA: 0x77B100C
	private void set_BurnTime(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B1014 Offset: 0x77B1014 VA: 0x77B1014
	public int get_BurnDamage() { }

	[CompilerGenerated]
	// RVA: 0x77B101C Offset: 0x77B101C VA: 0x77B101C
	private void set_BurnDamage(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B1024 Offset: 0x77B1024 VA: 0x77B1024
	public float get_BurnInterval() { }

	[CompilerGenerated]
	// RVA: 0x77B102C Offset: 0x77B102C VA: 0x77B102C
	private void set_BurnInterval(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B1034 Offset: 0x77B1034 VA: 0x77B1034
	public int get_HP() { }

	[CompilerGenerated]
	// RVA: 0x77B103C Offset: 0x77B103C VA: 0x77B103C
	private void set_HP(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B1044 Offset: 0x77B1044 VA: 0x77B1044
	public int get_VehicleSkinID() { }

	[CompilerGenerated]
	// RVA: 0x77B104C Offset: 0x77B104C VA: 0x77B104C
	private void set_VehicleSkinID(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B1054 Offset: 0x77B1054 VA: 0x77B1054
	public bool get_OverloadByPlayerSkin() { }

	[CompilerGenerated]
	// RVA: 0x77B105C Offset: 0x77B105C VA: 0x77B105C
	private void set_OverloadByPlayerSkin(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77B1064 Offset: 0x77B1064 VA: 0x77B1064
	public int get_MaxHP() { }

	[CompilerGenerated]
	// RVA: 0x77B106C Offset: 0x77B106C VA: 0x77B106C
	private void set_MaxHP(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B1074 Offset: 0x77B1074 VA: 0x77B1074
	public int get_CurrentHP() { }

	[CompilerGenerated]
	// RVA: 0x77B107C Offset: 0x77B107C VA: 0x77B107C
	private void set_CurrentHP(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B1084 Offset: 0x77B1084 VA: 0x77B1084
	public bool get_OverdriveEnable() { }

	[CompilerGenerated]
	// RVA: 0x77B108C Offset: 0x77B108C VA: 0x77B108C
	private void set_OverdriveEnable(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77B1094 Offset: 0x77B1094 VA: 0x77B1094
	public float get_OverdriveCD() { }

	[CompilerGenerated]
	// RVA: 0x77B109C Offset: 0x77B109C VA: 0x77B109C
	private void set_OverdriveCD(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B10A4 Offset: 0x77B10A4 VA: 0x77B10A4
	public float get_OverdriveAccTime() { }

	[CompilerGenerated]
	// RVA: 0x77B10AC Offset: 0x77B10AC VA: 0x77B10AC
	private void set_OverdriveAccTime(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B10B4 Offset: 0x77B10B4 VA: 0x77B10B4
	public float get_OverdriveAccMaxSpeed() { }

	[CompilerGenerated]
	// RVA: 0x77B10BC Offset: 0x77B10BC VA: 0x77B10BC
	private void set_OverdriveAccMaxSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B10C4 Offset: 0x77B10C4 VA: 0x77B10C4
	public float get_OverdriveDecTime() { }

	[CompilerGenerated]
	// RVA: 0x77B10CC Offset: 0x77B10CC VA: 0x77B10CC
	private void set_OverdriveDecTime(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B10D4 Offset: 0x77B10D4 VA: 0x77B10D4
	public float get_OverdriveDecMaxSpeed() { }

	[CompilerGenerated]
	// RVA: 0x77B10DC Offset: 0x77B10DC VA: 0x77B10DC
	private void set_OverdriveDecMaxSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B10E4 Offset: 0x77B10E4 VA: 0x77B10E4
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77B10EC Offset: 0x77B10EC VA: 0x77B10EC
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77B10F8 Offset: 0x77B10F8 VA: 0x77B10F8
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77B15FC Offset: 0x77B15FC VA: 0x77B15FC
	public void OnDestroy() { }

	// RVA: 0x77B1894 Offset: 0x77B1894 VA: 0x77B1894
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
