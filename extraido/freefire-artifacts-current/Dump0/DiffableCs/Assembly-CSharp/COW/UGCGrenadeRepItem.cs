// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCGrenadeRepItem // TypeDefIndex: 13989
{

	// Fields
	public const int PROP_ID_OWNER = -174000;
	public const int PROP_ID_MINDAMAGE = -174001;
	public const int PROP_ID_MAXDAMAGE = -174002;
	public const int PROP_ID_RANGE = -174003;
	public const int PROP_ID_THROWSPEED = -174004;
	public const int PROP_ID_EXPLOSIONTIME = -174005;
	public const int PROP_ID_RATIOSELF = -174006;
	public const int PROP_ID_RATIOTEAMMATE = -174007;
	public const int PROP_ID_RATIOVEHICLE = -174008;
	public const int PROP_ID_ASSETCONFIGID = -174009;
	public const int PROP_ID_OVERLOADBYPLAYERWEAPONSKIN = -174010;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnMinDamageChangeEvent; // 0x18
	public Action<int> OnMaxDamageChangeEvent; // 0x20
	public Action<float> OnRangeChangeEvent; // 0x28
	public Action<float> OnThrowSpeedChangeEvent; // 0x30
	public Action<float> OnExplosionTimeChangeEvent; // 0x38
	public Action<float> OnRatioSelfChangeEvent; // 0x40
	public Action<float> OnRatioTeammateChangeEvent; // 0x48
	public Action<float> OnRatioVehicleChangeEvent; // 0x50
	public Action<int> OnAssetConfigIDChangeEvent; // 0x58
	public Action<bool> OnOverloadByPlayerWeaponSkinChangeEvent; // 0x60
	[CompilerGenerated]
	private int <MinDamage>k__BackingField; // 0x68
	[CompilerGenerated]
	private int <MaxDamage>k__BackingField; // 0x6C
	[CompilerGenerated]
	private float <Range>k__BackingField; // 0x70
	[CompilerGenerated]
	private float <ThrowSpeed>k__BackingField; // 0x74
	[CompilerGenerated]
	private float <ExplosionTime>k__BackingField; // 0x78
	[CompilerGenerated]
	private float <RatioSelf>k__BackingField; // 0x7C
	[CompilerGenerated]
	private float <RatioTeammate>k__BackingField; // 0x80
	[CompilerGenerated]
	private float <RatioVehicle>k__BackingField; // 0x84
	[CompilerGenerated]
	private int <AssetConfigID>k__BackingField; // 0x88
	[CompilerGenerated]
	private bool <OverloadByPlayerWeaponSkin>k__BackingField; // 0x8C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x90

	// Properties
	public int MinDamage { get; set; }
	public int MaxDamage { get; set; }
	public float Range { get; set; }
	public float ThrowSpeed { get; set; }
	public float ExplosionTime { get; set; }
	public float RatioSelf { get; set; }
	public float RatioTeammate { get; set; }
	public float RatioVehicle { get; set; }
	public int AssetConfigID { get; set; }
	public bool OverloadByPlayerWeaponSkin { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7127458 Offset: 0x7127458 VA: 0x7127458
	public int get_MinDamage() { }

	[CompilerGenerated]
	// RVA: 0x7127460 Offset: 0x7127460 VA: 0x7127460
	private void set_MinDamage(int value) { }

	[CompilerGenerated]
	// RVA: 0x7127468 Offset: 0x7127468 VA: 0x7127468
	public int get_MaxDamage() { }

	[CompilerGenerated]
	// RVA: 0x7127470 Offset: 0x7127470 VA: 0x7127470
	private void set_MaxDamage(int value) { }

	[CompilerGenerated]
	// RVA: 0x7127478 Offset: 0x7127478 VA: 0x7127478
	public float get_Range() { }

	[CompilerGenerated]
	// RVA: 0x7127480 Offset: 0x7127480 VA: 0x7127480
	private void set_Range(float value) { }

	[CompilerGenerated]
	// RVA: 0x7127488 Offset: 0x7127488 VA: 0x7127488
	public float get_ThrowSpeed() { }

	[CompilerGenerated]
	// RVA: 0x7127490 Offset: 0x7127490 VA: 0x7127490
	private void set_ThrowSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x7127498 Offset: 0x7127498 VA: 0x7127498
	public float get_ExplosionTime() { }

	[CompilerGenerated]
	// RVA: 0x71274A0 Offset: 0x71274A0 VA: 0x71274A0
	private void set_ExplosionTime(float value) { }

	[CompilerGenerated]
	// RVA: 0x71274A8 Offset: 0x71274A8 VA: 0x71274A8
	public float get_RatioSelf() { }

	[CompilerGenerated]
	// RVA: 0x71274B0 Offset: 0x71274B0 VA: 0x71274B0
	private void set_RatioSelf(float value) { }

	[CompilerGenerated]
	// RVA: 0x71274B8 Offset: 0x71274B8 VA: 0x71274B8
	public float get_RatioTeammate() { }

	[CompilerGenerated]
	// RVA: 0x71274C0 Offset: 0x71274C0 VA: 0x71274C0
	private void set_RatioTeammate(float value) { }

	[CompilerGenerated]
	// RVA: 0x71274C8 Offset: 0x71274C8 VA: 0x71274C8
	public float get_RatioVehicle() { }

	[CompilerGenerated]
	// RVA: 0x71274D0 Offset: 0x71274D0 VA: 0x71274D0
	private void set_RatioVehicle(float value) { }

	[CompilerGenerated]
	// RVA: 0x71274D8 Offset: 0x71274D8 VA: 0x71274D8
	public int get_AssetConfigID() { }

	[CompilerGenerated]
	// RVA: 0x71274E0 Offset: 0x71274E0 VA: 0x71274E0
	private void set_AssetConfigID(int value) { }

	[CompilerGenerated]
	// RVA: 0x71274E8 Offset: 0x71274E8 VA: 0x71274E8
	public bool get_OverloadByPlayerWeaponSkin() { }

	[CompilerGenerated]
	// RVA: 0x71274F0 Offset: 0x71274F0 VA: 0x71274F0
	private void set_OverloadByPlayerWeaponSkin(bool value) { }

	[CompilerGenerated]
	// RVA: 0x71274F8 Offset: 0x71274F8 VA: 0x71274F8
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7127500 Offset: 0x7127500 VA: 0x7127500
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7127508 Offset: 0x7127508 VA: 0x7127508
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x71277BC Offset: 0x71277BC VA: 0x71277BC
	public void OnDestroy() { }

	// RVA: 0x7127944 Offset: 0x7127944 VA: 0x7127944
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
