// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCGrenadeSmokeRepItem // TypeDefIndex: 13990
{

	// Fields
	public const int PROP_ID_RANGE = -192000;
	public const int PROP_ID_THROWSPEED = -192001;
	public const int PROP_ID_EXPLOSIONTIME = -192002;
	public const int PROP_ID_EFFECTTIME = -192003;
	public const int PROP_ID_ASSETCONFIGID = -192004;
	public const int PROP_ID_OVERLOADBYPLAYERWEAPONSKIN = -192005;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnRangeChangeEvent; // 0x18
	public Action<float> OnThrowSpeedChangeEvent; // 0x20
	public Action<float> OnExplosionTimeChangeEvent; // 0x28
	public Action<float> OnEffectTimeChangeEvent; // 0x30
	public Action<int> OnAssetConfigIDChangeEvent; // 0x38
	public Action<bool> OnOverloadByPlayerWeaponSkinChangeEvent; // 0x40
	[CompilerGenerated]
	private float <Range>k__BackingField; // 0x48
	[CompilerGenerated]
	private float <ThrowSpeed>k__BackingField; // 0x4C
	[CompilerGenerated]
	private float <ExplosionTime>k__BackingField; // 0x50
	[CompilerGenerated]
	private float <EffectTime>k__BackingField; // 0x54
	[CompilerGenerated]
	private int <AssetConfigID>k__BackingField; // 0x58
	[CompilerGenerated]
	private bool <OverloadByPlayerWeaponSkin>k__BackingField; // 0x5C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x60

	// Properties
	public float Range { get; set; }
	public float ThrowSpeed { get; set; }
	public float ExplosionTime { get; set; }
	public float EffectTime { get; set; }
	public int AssetConfigID { get; set; }
	public bool OverloadByPlayerWeaponSkin { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7127BD4 Offset: 0x7127BD4 VA: 0x7127BD4
	public float get_Range() { }

	[CompilerGenerated]
	// RVA: 0x7127BDC Offset: 0x7127BDC VA: 0x7127BDC
	private void set_Range(float value) { }

	[CompilerGenerated]
	// RVA: 0x7127BE4 Offset: 0x7127BE4 VA: 0x7127BE4
	public float get_ThrowSpeed() { }

	[CompilerGenerated]
	// RVA: 0x7127BEC Offset: 0x7127BEC VA: 0x7127BEC
	private void set_ThrowSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x7127BF4 Offset: 0x7127BF4 VA: 0x7127BF4
	public float get_ExplosionTime() { }

	[CompilerGenerated]
	// RVA: 0x7127BFC Offset: 0x7127BFC VA: 0x7127BFC
	private void set_ExplosionTime(float value) { }

	[CompilerGenerated]
	// RVA: 0x7127C04 Offset: 0x7127C04 VA: 0x7127C04
	public float get_EffectTime() { }

	[CompilerGenerated]
	// RVA: 0x7127C0C Offset: 0x7127C0C VA: 0x7127C0C
	private void set_EffectTime(float value) { }

	[CompilerGenerated]
	// RVA: 0x7127C14 Offset: 0x7127C14 VA: 0x7127C14
	public int get_AssetConfigID() { }

	[CompilerGenerated]
	// RVA: 0x7127C1C Offset: 0x7127C1C VA: 0x7127C1C
	private void set_AssetConfigID(int value) { }

	[CompilerGenerated]
	// RVA: 0x7127C24 Offset: 0x7127C24 VA: 0x7127C24
	public bool get_OverloadByPlayerWeaponSkin() { }

	[CompilerGenerated]
	// RVA: 0x7127C2C Offset: 0x7127C2C VA: 0x7127C2C
	private void set_OverloadByPlayerWeaponSkin(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7127C34 Offset: 0x7127C34 VA: 0x7127C34
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7127C3C Offset: 0x7127C3C VA: 0x7127C3C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7127C44 Offset: 0x7127C44 VA: 0x7127C44
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7127E64 Offset: 0x7127E64 VA: 0x7127E64
	public void OnDestroy() { }

	// RVA: 0x7127FAC Offset: 0x7127FAC VA: 0x7127FAC
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
