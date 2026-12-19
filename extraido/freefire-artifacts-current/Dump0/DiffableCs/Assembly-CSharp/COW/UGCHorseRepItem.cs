// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCHorseRepItem // TypeDefIndex: 13997
{

	// Fields
	public const int PROP_ID_MODEL = -471000;
	public const int PROP_ID_WALKMAXSPEEDSCALE = -471001;
	public const int PROP_ID_INWATERMAXSPEEDSCALE = -471002;
	public const int PROP_ID_HORSEJUMPHEIGHT = -471003;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnModelChangeEvent; // 0x18
	public Action<float> OnWalkMaxSpeedScaleChangeEvent; // 0x20
	public Action<float> OnInWaterMaxSpeedScaleChangeEvent; // 0x28
	public Action<float> OnHorseJumpHeightChangeEvent; // 0x30
	[CompilerGenerated]
	private int <Model>k__BackingField; // 0x38
	[CompilerGenerated]
	private float <WalkMaxSpeedScale>k__BackingField; // 0x3C
	[CompilerGenerated]
	private float <InWaterMaxSpeedScale>k__BackingField; // 0x40
	[CompilerGenerated]
	private float <HorseJumpHeight>k__BackingField; // 0x44
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x48

	// Properties
	public int Model { get; set; }
	public float WalkMaxSpeedScale { get; set; }
	public float InWaterMaxSpeedScale { get; set; }
	public float HorseJumpHeight { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x712A2FC Offset: 0x712A2FC VA: 0x712A2FC
	public int get_Model() { }

	[CompilerGenerated]
	// RVA: 0x712A304 Offset: 0x712A304 VA: 0x712A304
	private void set_Model(int value) { }

	[CompilerGenerated]
	// RVA: 0x712A30C Offset: 0x712A30C VA: 0x712A30C
	public float get_WalkMaxSpeedScale() { }

	[CompilerGenerated]
	// RVA: 0x712A314 Offset: 0x712A314 VA: 0x712A314
	private void set_WalkMaxSpeedScale(float value) { }

	[CompilerGenerated]
	// RVA: 0x712A31C Offset: 0x712A31C VA: 0x712A31C
	public float get_InWaterMaxSpeedScale() { }

	[CompilerGenerated]
	// RVA: 0x712A324 Offset: 0x712A324 VA: 0x712A324
	private void set_InWaterMaxSpeedScale(float value) { }

	[CompilerGenerated]
	// RVA: 0x712A32C Offset: 0x712A32C VA: 0x712A32C
	public float get_HorseJumpHeight() { }

	[CompilerGenerated]
	// RVA: 0x712A334 Offset: 0x712A334 VA: 0x712A334
	private void set_HorseJumpHeight(float value) { }

	[CompilerGenerated]
	// RVA: 0x712A33C Offset: 0x712A33C VA: 0x712A33C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x712A344 Offset: 0x712A344 VA: 0x712A344
	private void set_UGCEntityID(string value) { }

	// RVA: 0x712A34C Offset: 0x712A34C VA: 0x712A34C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x712A524 Offset: 0x712A524 VA: 0x712A524
	public void OnDestroy() { }

	// RVA: 0x712A64C Offset: 0x712A64C VA: 0x712A64C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
