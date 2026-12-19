// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTrainingPlayerRepItem // TypeDefIndex: 14139
{

	// Fields
	public const int PROP_ID_HP = -459000;
	public const int PROP_ID_HPMAX = -459001;
	public const int PROP_ID_HELMETLEVEL = -459002;
	public const int PROP_ID_VESTLEVEL = -459003;
	public const int PROP_ID_MOVEMODE = -459004;
	public const int PROP_ID_ONLYHEADSHOT = -459005;
	public const int PROP_ID_POSITION = -459006;
	public const int PROP_ID_MOVESPEED = -459007;
	public const int PROP_ID_INITDIRECTION = -459008;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnHPChangeEvent; // 0x18
	public Action<int> OnHPMaxChangeEvent; // 0x20
	public Action<int> OnHelmetLevelChangeEvent; // 0x28
	public Action<int> OnVestLevelChangeEvent; // 0x30
	public Action<int> OnMoveModeChangeEvent; // 0x38
	public Action<bool> OnOnlyHeadshotChangeEvent; // 0x40
	public Action<Vector3> OnPositionChangeEvent; // 0x48
	public Action<float> OnMoveSpeedChangeEvent; // 0x50
	public Action<Vector3> OnInitDirectionChangeEvent; // 0x58
	[CompilerGenerated]
	private int <HP>k__BackingField; // 0x60
	[CompilerGenerated]
	private int <HPMax>k__BackingField; // 0x64
	[CompilerGenerated]
	private int <HelmetLevel>k__BackingField; // 0x68
	[CompilerGenerated]
	private int <VestLevel>k__BackingField; // 0x6C
	[CompilerGenerated]
	private int <MoveMode>k__BackingField; // 0x70
	[CompilerGenerated]
	private bool <OnlyHeadshot>k__BackingField; // 0x74
	[CompilerGenerated]
	private Vector3 <Position>k__BackingField; // 0x78
	[CompilerGenerated]
	private float <MoveSpeed>k__BackingField; // 0x84
	[CompilerGenerated]
	private Vector3 <InitDirection>k__BackingField; // 0x88
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x98

	// Properties
	public int HP { get; set; }
	public int HPMax { get; set; }
	public int HelmetLevel { get; set; }
	public int VestLevel { get; set; }
	public int MoveMode { get; set; }
	public bool OnlyHeadshot { get; set; }
	public Vector3 Position { get; set; }
	public float MoveSpeed { get; set; }
	public Vector3 InitDirection { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77A8438 Offset: 0x77A8438 VA: 0x77A8438
	public int get_HP() { }

	[CompilerGenerated]
	// RVA: 0x77A8440 Offset: 0x77A8440 VA: 0x77A8440
	private void set_HP(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A8448 Offset: 0x77A8448 VA: 0x77A8448
	public int get_HPMax() { }

	[CompilerGenerated]
	// RVA: 0x77A8450 Offset: 0x77A8450 VA: 0x77A8450
	private void set_HPMax(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A8458 Offset: 0x77A8458 VA: 0x77A8458
	public int get_HelmetLevel() { }

	[CompilerGenerated]
	// RVA: 0x77A8460 Offset: 0x77A8460 VA: 0x77A8460
	private void set_HelmetLevel(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A8468 Offset: 0x77A8468 VA: 0x77A8468
	public int get_VestLevel() { }

	[CompilerGenerated]
	// RVA: 0x77A8470 Offset: 0x77A8470 VA: 0x77A8470
	private void set_VestLevel(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A8478 Offset: 0x77A8478 VA: 0x77A8478
	public int get_MoveMode() { }

	[CompilerGenerated]
	// RVA: 0x77A8480 Offset: 0x77A8480 VA: 0x77A8480
	private void set_MoveMode(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A8488 Offset: 0x77A8488 VA: 0x77A8488
	public bool get_OnlyHeadshot() { }

	[CompilerGenerated]
	// RVA: 0x77A8490 Offset: 0x77A8490 VA: 0x77A8490
	private void set_OnlyHeadshot(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A8498 Offset: 0x77A8498 VA: 0x77A8498
	public Vector3 get_Position() { }

	[CompilerGenerated]
	// RVA: 0x77A84A4 Offset: 0x77A84A4 VA: 0x77A84A4
	private void set_Position(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x77A84B0 Offset: 0x77A84B0 VA: 0x77A84B0
	public float get_MoveSpeed() { }

	[CompilerGenerated]
	// RVA: 0x77A84B8 Offset: 0x77A84B8 VA: 0x77A84B8
	private void set_MoveSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x77A84C0 Offset: 0x77A84C0 VA: 0x77A84C0
	public Vector3 get_InitDirection() { }

	[CompilerGenerated]
	// RVA: 0x77A84CC Offset: 0x77A84CC VA: 0x77A84CC
	private void set_InitDirection(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x77A84D8 Offset: 0x77A84D8 VA: 0x77A84D8
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77A84E0 Offset: 0x77A84E0 VA: 0x77A84E0
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77A84E8 Offset: 0x77A84E8 VA: 0x77A84E8
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77A877C Offset: 0x77A877C VA: 0x77A877C
	public void OnDestroy() { }

	// RVA: 0x77A88F4 Offset: 0x77A88F4 VA: 0x77A88F4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
