// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCCarRepItem // TypeDefIndex: 13945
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
	[CompilerGenerated]
	private float <EngineTorque>k__BackingField; // 0x68
	[CompilerGenerated]
	private float <BrakeTorque>k__BackingField; // 0x6C
	[CompilerGenerated]
	private float <HighSpeedSteerAngle>k__BackingField; // 0x70
	[CompilerGenerated]
	private float <HighSpeedSteerAngleAtspeed>k__BackingField; // 0x74
	[CompilerGenerated]
	private float <MaxSpeed>k__BackingField; // 0x78
	[CompilerGenerated]
	private float <IdleBrakeInput>k__BackingField; // 0x7C
	[CompilerGenerated]
	private float <CrashMessFactor>k__BackingField; // 0x80
	[CompilerGenerated]
	private float <CrashMaxSpeed>k__BackingField; // 0x84
	[CompilerGenerated]
	private float <CrashMinDamage>k__BackingField; // 0x88
	[CompilerGenerated]
	private float <CrashMaxDamage>k__BackingField; // 0x8C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x90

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
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EB1660 Offset: 0x6EB1660 VA: 0x6EB1660
	public float get_EngineTorque() { }

	[CompilerGenerated]
	// RVA: 0x6EB1668 Offset: 0x6EB1668 VA: 0x6EB1668
	private void set_EngineTorque(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EB1670 Offset: 0x6EB1670 VA: 0x6EB1670
	public float get_BrakeTorque() { }

	[CompilerGenerated]
	// RVA: 0x6EB1678 Offset: 0x6EB1678 VA: 0x6EB1678
	private void set_BrakeTorque(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EB1680 Offset: 0x6EB1680 VA: 0x6EB1680
	public float get_HighSpeedSteerAngle() { }

	[CompilerGenerated]
	// RVA: 0x6EB1688 Offset: 0x6EB1688 VA: 0x6EB1688
	private void set_HighSpeedSteerAngle(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EB1690 Offset: 0x6EB1690 VA: 0x6EB1690
	public float get_HighSpeedSteerAngleAtspeed() { }

	[CompilerGenerated]
	// RVA: 0x6EB1698 Offset: 0x6EB1698 VA: 0x6EB1698
	private void set_HighSpeedSteerAngleAtspeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EB16A0 Offset: 0x6EB16A0 VA: 0x6EB16A0
	public float get_MaxSpeed() { }

	[CompilerGenerated]
	// RVA: 0x6EB16A8 Offset: 0x6EB16A8 VA: 0x6EB16A8
	private void set_MaxSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EB16B0 Offset: 0x6EB16B0 VA: 0x6EB16B0
	public float get_IdleBrakeInput() { }

	[CompilerGenerated]
	// RVA: 0x6EB16B8 Offset: 0x6EB16B8 VA: 0x6EB16B8
	private void set_IdleBrakeInput(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EB16C0 Offset: 0x6EB16C0 VA: 0x6EB16C0
	public float get_CrashMessFactor() { }

	[CompilerGenerated]
	// RVA: 0x6EB16C8 Offset: 0x6EB16C8 VA: 0x6EB16C8
	private void set_CrashMessFactor(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EB16D0 Offset: 0x6EB16D0 VA: 0x6EB16D0
	public float get_CrashMaxSpeed() { }

	[CompilerGenerated]
	// RVA: 0x6EB16D8 Offset: 0x6EB16D8 VA: 0x6EB16D8
	private void set_CrashMaxSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EB16E0 Offset: 0x6EB16E0 VA: 0x6EB16E0
	public float get_CrashMinDamage() { }

	[CompilerGenerated]
	// RVA: 0x6EB16E8 Offset: 0x6EB16E8 VA: 0x6EB16E8
	private void set_CrashMinDamage(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EB16F0 Offset: 0x6EB16F0 VA: 0x6EB16F0
	public float get_CrashMaxDamage() { }

	[CompilerGenerated]
	// RVA: 0x6EB16F8 Offset: 0x6EB16F8 VA: 0x6EB16F8
	private void set_CrashMaxDamage(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EB1700 Offset: 0x6EB1700 VA: 0x6EB1700
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EB1708 Offset: 0x6EB1708 VA: 0x6EB1708
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EB1710 Offset: 0x6EB1710 VA: 0x6EB1710
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EB19B4 Offset: 0x6EB19B4 VA: 0x6EB19B4
	public void OnDestroy() { }

	// RVA: 0x6EB1B3C Offset: 0x6EB1B3C VA: 0x6EB1B3C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
