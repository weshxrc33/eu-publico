// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCGrenadeWeaponRepItem // TypeDefIndex: 13991
{

	// Fields
	public const int PROP_ID_GRENADEMINDAMAGE = -311000;
	public const int PROP_ID_GRENADEMAXDAMAGE = -311001;
	public const int PROP_ID_GRENADERANGE = -311002;
	public const int PROP_ID_GRENADETHROWSPEED = -311003;
	public const int PROP_ID_GRENADEEXPLOSIONTIME = -311004;
	public const int PROP_ID_GRENADERATIOSELF = -311005;
	public const int PROP_ID_GRENADERATIOTEAMMATE = -311006;
	public const int PROP_ID_GRENADERATIOVEHICLE = -311007;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnGrenadeMinDamageChangeEvent; // 0x18
	public Action<int> OnGrenadeMaxDamageChangeEvent; // 0x20
	public Action<float> OnGrenadeRangeChangeEvent; // 0x28
	public Action<float> OnGrenadeThrowSpeedChangeEvent; // 0x30
	public Action<float> OnGrenadeExplosionTimeChangeEvent; // 0x38
	public Action<float> OnGrenadeRatioSelfChangeEvent; // 0x40
	public Action<float> OnGrenadeRatioTeammateChangeEvent; // 0x48
	public Action<float> OnGrenadeRatioVehicleChangeEvent; // 0x50
	[CompilerGenerated]
	private int <GrenadeMinDamage>k__BackingField; // 0x58
	[CompilerGenerated]
	private int <GrenadeMaxDamage>k__BackingField; // 0x5C
	[CompilerGenerated]
	private float <GrenadeRange>k__BackingField; // 0x60
	[CompilerGenerated]
	private float <GrenadeThrowSpeed>k__BackingField; // 0x64
	[CompilerGenerated]
	private float <GrenadeExplosionTime>k__BackingField; // 0x68
	[CompilerGenerated]
	private float <GrenadeRatioSelf>k__BackingField; // 0x6C
	[CompilerGenerated]
	private float <GrenadeRatioTeammate>k__BackingField; // 0x70
	[CompilerGenerated]
	private float <GrenadeRatioVehicle>k__BackingField; // 0x74
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x78

	// Properties
	public int GrenadeMinDamage { get; set; }
	public int GrenadeMaxDamage { get; set; }
	public float GrenadeRange { get; set; }
	public float GrenadeThrowSpeed { get; set; }
	public float GrenadeExplosionTime { get; set; }
	public float GrenadeRatioSelf { get; set; }
	public float GrenadeRatioTeammate { get; set; }
	public float GrenadeRatioVehicle { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7128188 Offset: 0x7128188 VA: 0x7128188
	public int get_GrenadeMinDamage() { }

	[CompilerGenerated]
	// RVA: 0x7128190 Offset: 0x7128190 VA: 0x7128190
	private void set_GrenadeMinDamage(int value) { }

	[CompilerGenerated]
	// RVA: 0x7128198 Offset: 0x7128198 VA: 0x7128198
	public int get_GrenadeMaxDamage() { }

	[CompilerGenerated]
	// RVA: 0x71281A0 Offset: 0x71281A0 VA: 0x71281A0
	private void set_GrenadeMaxDamage(int value) { }

	[CompilerGenerated]
	// RVA: 0x71281A8 Offset: 0x71281A8 VA: 0x71281A8
	public float get_GrenadeRange() { }

	[CompilerGenerated]
	// RVA: 0x71281B0 Offset: 0x71281B0 VA: 0x71281B0
	private void set_GrenadeRange(float value) { }

	[CompilerGenerated]
	// RVA: 0x71281B8 Offset: 0x71281B8 VA: 0x71281B8
	public float get_GrenadeThrowSpeed() { }

	[CompilerGenerated]
	// RVA: 0x71281C0 Offset: 0x71281C0 VA: 0x71281C0
	private void set_GrenadeThrowSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x71281C8 Offset: 0x71281C8 VA: 0x71281C8
	public float get_GrenadeExplosionTime() { }

	[CompilerGenerated]
	// RVA: 0x71281D0 Offset: 0x71281D0 VA: 0x71281D0
	private void set_GrenadeExplosionTime(float value) { }

	[CompilerGenerated]
	// RVA: 0x71281D8 Offset: 0x71281D8 VA: 0x71281D8
	public float get_GrenadeRatioSelf() { }

	[CompilerGenerated]
	// RVA: 0x71281E0 Offset: 0x71281E0 VA: 0x71281E0
	private void set_GrenadeRatioSelf(float value) { }

	[CompilerGenerated]
	// RVA: 0x71281E8 Offset: 0x71281E8 VA: 0x71281E8
	public float get_GrenadeRatioTeammate() { }

	[CompilerGenerated]
	// RVA: 0x71281F0 Offset: 0x71281F0 VA: 0x71281F0
	private void set_GrenadeRatioTeammate(float value) { }

	[CompilerGenerated]
	// RVA: 0x71281F8 Offset: 0x71281F8 VA: 0x71281F8
	public float get_GrenadeRatioVehicle() { }

	[CompilerGenerated]
	// RVA: 0x7128200 Offset: 0x7128200 VA: 0x7128200
	private void set_GrenadeRatioVehicle(float value) { }

	[CompilerGenerated]
	// RVA: 0x7128208 Offset: 0x7128208 VA: 0x7128208
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7128210 Offset: 0x7128210 VA: 0x7128210
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7128218 Offset: 0x7128218 VA: 0x7128218
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7128480 Offset: 0x7128480 VA: 0x7128480
	public void OnDestroy() { }

	// RVA: 0x71285E8 Offset: 0x71285E8 VA: 0x71285E8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
