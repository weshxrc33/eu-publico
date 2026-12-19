// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCAlongPathMotionRepItem // TypeDefIndex: 13921
{

	// Fields
	public const int PROP_ID_TARGETENTITY = -431000;
	public const int PROP_ID_PATH = -431001;
	public const int PROP_ID_STYLE = -431002;
	public const int PROP_ID_SPEED = -431003;
	public const int PROP_ID_TANGENTFACING = -431004;
	public const int PROP_ID_ELAPSEDPERCENTAGE = -431005;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnTargetEntityChangeEvent; // 0x18
	public Action<string> OnPathChangeEvent; // 0x20
	public Action<int> OnStyleChangeEvent; // 0x28
	public Action<float> OnSpeedChangeEvent; // 0x30
	public Action<bool> OnTangentFacingChangeEvent; // 0x38
	public Action<float> OnElapsedPercentageChangeEvent; // 0x40
	[CompilerGenerated]
	private string <TargetEntity>k__BackingField; // 0x48
	[CompilerGenerated]
	private string <Path>k__BackingField; // 0x50
	[CompilerGenerated]
	private int <Style>k__BackingField; // 0x58
	[CompilerGenerated]
	private float <Speed>k__BackingField; // 0x5C
	[CompilerGenerated]
	private bool <TangentFacing>k__BackingField; // 0x60
	[CompilerGenerated]
	private float <ElapsedPercentage>k__BackingField; // 0x64
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x68

	// Properties
	public string TargetEntity { get; set; }
	public string Path { get; set; }
	public int Style { get; set; }
	public float Speed { get; set; }
	public bool TangentFacing { get; set; }
	public float ElapsedPercentage { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6DA3458 Offset: 0x6DA3458 VA: 0x6DA3458
	public string get_TargetEntity() { }

	[CompilerGenerated]
	// RVA: 0x6DA3460 Offset: 0x6DA3460 VA: 0x6DA3460
	private void set_TargetEntity(string value) { }

	[CompilerGenerated]
	// RVA: 0x6DA3468 Offset: 0x6DA3468 VA: 0x6DA3468
	public string get_Path() { }

	[CompilerGenerated]
	// RVA: 0x6DA3470 Offset: 0x6DA3470 VA: 0x6DA3470
	private void set_Path(string value) { }

	[CompilerGenerated]
	// RVA: 0x6DA3478 Offset: 0x6DA3478 VA: 0x6DA3478
	public int get_Style() { }

	[CompilerGenerated]
	// RVA: 0x6DA3480 Offset: 0x6DA3480 VA: 0x6DA3480
	private void set_Style(int value) { }

	[CompilerGenerated]
	// RVA: 0x6DA3488 Offset: 0x6DA3488 VA: 0x6DA3488
	public float get_Speed() { }

	[CompilerGenerated]
	// RVA: 0x6DA3490 Offset: 0x6DA3490 VA: 0x6DA3490
	private void set_Speed(float value) { }

	[CompilerGenerated]
	// RVA: 0x6DA3498 Offset: 0x6DA3498 VA: 0x6DA3498
	public bool get_TangentFacing() { }

	[CompilerGenerated]
	// RVA: 0x6DA34A0 Offset: 0x6DA34A0 VA: 0x6DA34A0
	private void set_TangentFacing(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6DA34A8 Offset: 0x6DA34A8 VA: 0x6DA34A8
	public float get_ElapsedPercentage() { }

	[CompilerGenerated]
	// RVA: 0x6DA34B0 Offset: 0x6DA34B0 VA: 0x6DA34B0
	private void set_ElapsedPercentage(float value) { }

	[CompilerGenerated]
	// RVA: 0x6DA34B8 Offset: 0x6DA34B8 VA: 0x6DA34B8
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6DA34C0 Offset: 0x6DA34C0 VA: 0x6DA34C0
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6DA34C8 Offset: 0x6DA34C8 VA: 0x6DA34C8
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6DA3708 Offset: 0x6DA3708 VA: 0x6DA3708
	public void OnDestroy() { }

	// RVA: 0x6DA3850 Offset: 0x6DA3850 VA: 0x6DA3850
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
