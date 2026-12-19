// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCHelicopterRepItem // TypeDefIndex: 13994
{

	// Fields
	public const int PROP_ID_FORWARDSPEED = -411000;
	public const int PROP_ID_BACKWARDSPEED = -411001;
	public const int PROP_ID_UPSPEED = -411002;
	public const int PROP_ID_DOWNSPEED = -411003;
	public const int PROP_ID_GRENADEMINDAMAGE = -411004;
	public const int PROP_ID_GRENADEMAXDAMAGE = -411005;
	public const int PROP_ID_GRENADERANGE = -411006;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnForwardSpeedChangeEvent; // 0x18
	public Action<float> OnBackwardSpeedChangeEvent; // 0x20
	public Action<float> OnUpSpeedChangeEvent; // 0x28
	public Action<float> OnDownSpeedChangeEvent; // 0x30
	public Action<int> OnGrenadeMinDamageChangeEvent; // 0x38
	public Action<int> OnGrenadeMaxDamageChangeEvent; // 0x40
	public Action<float> OnGrenadeRangeChangeEvent; // 0x48
	[CompilerGenerated]
	private float <ForwardSpeed>k__BackingField; // 0x50
	[CompilerGenerated]
	private float <BackwardSpeed>k__BackingField; // 0x54
	[CompilerGenerated]
	private float <UpSpeed>k__BackingField; // 0x58
	[CompilerGenerated]
	private float <DownSpeed>k__BackingField; // 0x5C
	[CompilerGenerated]
	private int <GrenadeMinDamage>k__BackingField; // 0x60
	[CompilerGenerated]
	private int <GrenadeMaxDamage>k__BackingField; // 0x64
	[CompilerGenerated]
	private float <GrenadeRange>k__BackingField; // 0x68
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x70

	// Properties
	public float ForwardSpeed { get; set; }
	public float BackwardSpeed { get; set; }
	public float UpSpeed { get; set; }
	public float DownSpeed { get; set; }
	public int GrenadeMinDamage { get; set; }
	public int GrenadeMaxDamage { get; set; }
	public float GrenadeRange { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x71291AC Offset: 0x71291AC VA: 0x71291AC
	public float get_ForwardSpeed() { }

	[CompilerGenerated]
	// RVA: 0x71291B4 Offset: 0x71291B4 VA: 0x71291B4
	private void set_ForwardSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x71291BC Offset: 0x71291BC VA: 0x71291BC
	public float get_BackwardSpeed() { }

	[CompilerGenerated]
	// RVA: 0x71291C4 Offset: 0x71291C4 VA: 0x71291C4
	private void set_BackwardSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x71291CC Offset: 0x71291CC VA: 0x71291CC
	public float get_UpSpeed() { }

	[CompilerGenerated]
	// RVA: 0x71291D4 Offset: 0x71291D4 VA: 0x71291D4
	private void set_UpSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x71291DC Offset: 0x71291DC VA: 0x71291DC
	public float get_DownSpeed() { }

	[CompilerGenerated]
	// RVA: 0x71291E4 Offset: 0x71291E4 VA: 0x71291E4
	private void set_DownSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x71291EC Offset: 0x71291EC VA: 0x71291EC
	public int get_GrenadeMinDamage() { }

	[CompilerGenerated]
	// RVA: 0x71291F4 Offset: 0x71291F4 VA: 0x71291F4
	private void set_GrenadeMinDamage(int value) { }

	[CompilerGenerated]
	// RVA: 0x71291FC Offset: 0x71291FC VA: 0x71291FC
	public int get_GrenadeMaxDamage() { }

	[CompilerGenerated]
	// RVA: 0x7129204 Offset: 0x7129204 VA: 0x7129204
	private void set_GrenadeMaxDamage(int value) { }

	[CompilerGenerated]
	// RVA: 0x712920C Offset: 0x712920C VA: 0x712920C
	public float get_GrenadeRange() { }

	[CompilerGenerated]
	// RVA: 0x7129214 Offset: 0x7129214 VA: 0x7129214
	private void set_GrenadeRange(float value) { }

	[CompilerGenerated]
	// RVA: 0x712921C Offset: 0x712921C VA: 0x712921C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7129224 Offset: 0x7129224 VA: 0x7129224
	private void set_UGCEntityID(string value) { }

	// RVA: 0x712922C Offset: 0x712922C VA: 0x712922C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7129470 Offset: 0x7129470 VA: 0x7129470
	public void OnDestroy() { }

	// RVA: 0x71295C8 Offset: 0x71295C8 VA: 0x71295C8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
