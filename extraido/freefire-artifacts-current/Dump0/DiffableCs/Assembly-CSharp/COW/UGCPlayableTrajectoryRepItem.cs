// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPlayableTrajectoryRepItem // TypeDefIndex: 14078
{

	// Fields
	public const int PROP_ID_TARGETENTITY = -210000;
	public const int PROP_ID_INITIALVELOCITY = -210001;
	public const int PROP_ID_ACCELERATION = -210002;
	public const int PROP_ID_MAXDISPLACEMENT = -210003;
	public const int PROP_ID_INITIALWORLDPOS = -210004;
	public const int PROP_ID_STARTTICKCOUNT = -210006;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnTargetEntityChangeEvent; // 0x18
	public Action<Vector3> OnInitialVelocityChangeEvent; // 0x20
	public Action<Vector3> OnAccelerationChangeEvent; // 0x28
	public Action<float> OnMaxDisplacementChangeEvent; // 0x30
	public Action<Vector3> OnInitialWorldPosChangeEvent; // 0x38
	public Action<int> OnStartTickCountChangeEvent; // 0x40
	[CompilerGenerated]
	private string <TargetEntity>k__BackingField; // 0x48
	[CompilerGenerated]
	private Vector3 <InitialVelocity>k__BackingField; // 0x50
	[CompilerGenerated]
	private Vector3 <Acceleration>k__BackingField; // 0x5C
	[CompilerGenerated]
	private float <MaxDisplacement>k__BackingField; // 0x68
	[CompilerGenerated]
	private Vector3 <InitialWorldPos>k__BackingField; // 0x6C
	[CompilerGenerated]
	private int <StartTickCount>k__BackingField; // 0x78
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x80

	// Properties
	public string TargetEntity { get; set; }
	public Vector3 InitialVelocity { get; set; }
	public Vector3 Acceleration { get; set; }
	public float MaxDisplacement { get; set; }
	public Vector3 InitialWorldPos { get; set; }
	public int StartTickCount { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x777CCD8 Offset: 0x777CCD8 VA: 0x777CCD8
	public string get_TargetEntity() { }

	[CompilerGenerated]
	// RVA: 0x777CCE0 Offset: 0x777CCE0 VA: 0x777CCE0
	private void set_TargetEntity(string value) { }

	[CompilerGenerated]
	// RVA: 0x777CCE8 Offset: 0x777CCE8 VA: 0x777CCE8
	public Vector3 get_InitialVelocity() { }

	[CompilerGenerated]
	// RVA: 0x777CCF4 Offset: 0x777CCF4 VA: 0x777CCF4
	private void set_InitialVelocity(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x777CD00 Offset: 0x777CD00 VA: 0x777CD00
	public Vector3 get_Acceleration() { }

	[CompilerGenerated]
	// RVA: 0x777CD0C Offset: 0x777CD0C VA: 0x777CD0C
	private void set_Acceleration(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x777CD18 Offset: 0x777CD18 VA: 0x777CD18
	public float get_MaxDisplacement() { }

	[CompilerGenerated]
	// RVA: 0x777CD20 Offset: 0x777CD20 VA: 0x777CD20
	private void set_MaxDisplacement(float value) { }

	[CompilerGenerated]
	// RVA: 0x777CD28 Offset: 0x777CD28 VA: 0x777CD28
	public Vector3 get_InitialWorldPos() { }

	[CompilerGenerated]
	// RVA: 0x777CD34 Offset: 0x777CD34 VA: 0x777CD34
	private void set_InitialWorldPos(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x777CD40 Offset: 0x777CD40 VA: 0x777CD40
	public int get_StartTickCount() { }

	[CompilerGenerated]
	// RVA: 0x777CD48 Offset: 0x777CD48 VA: 0x777CD48
	private void set_StartTickCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x777CD50 Offset: 0x777CD50 VA: 0x777CD50
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x777CD58 Offset: 0x777CD58 VA: 0x777CD58
	private void set_UGCEntityID(string value) { }

	// RVA: 0x777CD60 Offset: 0x777CD60 VA: 0x777CD60
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x777CF9C Offset: 0x777CF9C VA: 0x777CF9C
	public void OnDestroy() { }

	// RVA: 0x777D0E4 Offset: 0x777D0E4 VA: 0x777D0E4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
