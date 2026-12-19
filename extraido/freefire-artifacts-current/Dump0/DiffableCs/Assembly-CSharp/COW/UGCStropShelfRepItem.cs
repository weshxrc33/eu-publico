// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCStropShelfRepItem // TypeDefIndex: 14125
{

	// Fields
	public const int PROP_ID_SPEED = -207000;
	public const int PROP_ID_STARTPOSITION = -207001;
	public const int PROP_ID_ENDPOSITION = -207002;
	public const int PROP_ID_STROPID = -207003;
	public const int PROP_ID_GROUPID = -207004;
	public const int PROP_ID_ISEND = -207005;
	public const int PROP_ID_STARTPOSITIONVEC3 = -207006;
	public const int PROP_ID_ENDPOSITIONVEC3 = -207007;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnSpeedChangeEvent; // 0x18
	public Action<string> OnStartPositionChangeEvent; // 0x20
	public Action<string> OnEndPositionChangeEvent; // 0x28
	public Action<int> OnStropIDChangeEvent; // 0x30
	public Action<int> OnGroupIDChangeEvent; // 0x38
	public Action<bool> OnIsEndChangeEvent; // 0x40
	public Action<Vector3> OnStartPositionVec3ChangeEvent; // 0x48
	public Action<Vector3> OnEndPositionVec3ChangeEvent; // 0x50
	[CompilerGenerated]
	private float <Speed>k__BackingField; // 0x58
	[CompilerGenerated]
	private string <StartPosition>k__BackingField; // 0x60
	[CompilerGenerated]
	private string <EndPosition>k__BackingField; // 0x68
	[CompilerGenerated]
	private int <StropID>k__BackingField; // 0x70
	[CompilerGenerated]
	private int <GroupID>k__BackingField; // 0x74
	[CompilerGenerated]
	private bool <IsEnd>k__BackingField; // 0x78
	[CompilerGenerated]
	private Vector3 <StartPositionVec3>k__BackingField; // 0x7C
	[CompilerGenerated]
	private Vector3 <EndPositionVec3>k__BackingField; // 0x88
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x98

	// Properties
	public float Speed { get; set; }
	public string StartPosition { get; set; }
	public string EndPosition { get; set; }
	public int StropID { get; set; }
	public int GroupID { get; set; }
	public bool IsEnd { get; set; }
	public Vector3 StartPositionVec3 { get; set; }
	public Vector3 EndPositionVec3 { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77A2670 Offset: 0x77A2670 VA: 0x77A2670
	public float get_Speed() { }

	[CompilerGenerated]
	// RVA: 0x77A2678 Offset: 0x77A2678 VA: 0x77A2678
	private void set_Speed(float value) { }

	[CompilerGenerated]
	// RVA: 0x77A2680 Offset: 0x77A2680 VA: 0x77A2680
	public string get_StartPosition() { }

	[CompilerGenerated]
	// RVA: 0x77A2688 Offset: 0x77A2688 VA: 0x77A2688
	private void set_StartPosition(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A2690 Offset: 0x77A2690 VA: 0x77A2690
	public string get_EndPosition() { }

	[CompilerGenerated]
	// RVA: 0x77A2698 Offset: 0x77A2698 VA: 0x77A2698
	private void set_EndPosition(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A26A0 Offset: 0x77A26A0 VA: 0x77A26A0
	public int get_StropID() { }

	[CompilerGenerated]
	// RVA: 0x77A26A8 Offset: 0x77A26A8 VA: 0x77A26A8
	private void set_StropID(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A26B0 Offset: 0x77A26B0 VA: 0x77A26B0
	public int get_GroupID() { }

	[CompilerGenerated]
	// RVA: 0x77A26B8 Offset: 0x77A26B8 VA: 0x77A26B8
	private void set_GroupID(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A26C0 Offset: 0x77A26C0 VA: 0x77A26C0
	public bool get_IsEnd() { }

	[CompilerGenerated]
	// RVA: 0x77A26C8 Offset: 0x77A26C8 VA: 0x77A26C8
	private void set_IsEnd(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A26D0 Offset: 0x77A26D0 VA: 0x77A26D0
	public Vector3 get_StartPositionVec3() { }

	[CompilerGenerated]
	// RVA: 0x77A26DC Offset: 0x77A26DC VA: 0x77A26DC
	private void set_StartPositionVec3(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x77A26E8 Offset: 0x77A26E8 VA: 0x77A26E8
	public Vector3 get_EndPositionVec3() { }

	[CompilerGenerated]
	// RVA: 0x77A26F4 Offset: 0x77A26F4 VA: 0x77A26F4
	private void set_EndPositionVec3(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x77A2700 Offset: 0x77A2700 VA: 0x77A2700
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77A2708 Offset: 0x77A2708 VA: 0x77A2708
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77A2710 Offset: 0x77A2710 VA: 0x77A2710
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77A29A0 Offset: 0x77A29A0 VA: 0x77A29A0
	public void OnDestroy() { }

	// RVA: 0x77A2B08 Offset: 0x77A2B08 VA: 0x77A2B08
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
