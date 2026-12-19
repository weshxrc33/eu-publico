// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCMoveObjectRepItem // TypeDefIndex: 14057
{

	// Fields
	public const int PROP_ID_MOTIONTYPE = -59000;
	public const int PROP_ID_MOTIONVALUEX = -59001;
	public const int PROP_ID_MOTIONVALUEY = -59002;
	public const int PROP_ID_MOTIONVALUEZ = -59003;
	public const int PROP_ID_MOTIONTIME = -59004;
	public const int PROP_ID_STAYTIME = -59005;
	public const int PROP_ID_ISRESET = -59006;
	public const int PROP_ID_EXTRABASEINFOINSTANCEID = -59007;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnMotionTypeChangeEvent; // 0x18
	public Action<int> OnMotionValueXChangeEvent; // 0x20
	public Action<int> OnMotionValueYChangeEvent; // 0x28
	public Action<int> OnMotionValueZChangeEvent; // 0x30
	public Action<int> OnMotionTimeChangeEvent; // 0x38
	public Action<int> OnStayTimeChangeEvent; // 0x40
	public Action<bool> OnIsResetChangeEvent; // 0x48
	public Action<int> OnExtraBaseInfoInstanceIdChangeEvent; // 0x50
	[CompilerGenerated]
	private int <MotionType>k__BackingField; // 0x58
	[CompilerGenerated]
	private int <MotionValueX>k__BackingField; // 0x5C
	[CompilerGenerated]
	private int <MotionValueY>k__BackingField; // 0x60
	[CompilerGenerated]
	private int <MotionValueZ>k__BackingField; // 0x64
	[CompilerGenerated]
	private int <MotionTime>k__BackingField; // 0x68
	[CompilerGenerated]
	private int <StayTime>k__BackingField; // 0x6C
	[CompilerGenerated]
	private bool <IsReset>k__BackingField; // 0x70
	[CompilerGenerated]
	private int <ExtraBaseInfoInstanceId>k__BackingField; // 0x74
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x78

	// Properties
	public int MotionType { get; set; }
	public int MotionValueX { get; set; }
	public int MotionValueY { get; set; }
	public int MotionValueZ { get; set; }
	public int MotionTime { get; set; }
	public int StayTime { get; set; }
	public bool IsReset { get; set; }
	public int ExtraBaseInfoInstanceId { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7775050 Offset: 0x7775050 VA: 0x7775050
	public int get_MotionType() { }

	[CompilerGenerated]
	// RVA: 0x7775058 Offset: 0x7775058 VA: 0x7775058
	private void set_MotionType(int value) { }

	[CompilerGenerated]
	// RVA: 0x7775060 Offset: 0x7775060 VA: 0x7775060
	public int get_MotionValueX() { }

	[CompilerGenerated]
	// RVA: 0x7775068 Offset: 0x7775068 VA: 0x7775068
	private void set_MotionValueX(int value) { }

	[CompilerGenerated]
	// RVA: 0x7775070 Offset: 0x7775070 VA: 0x7775070
	public int get_MotionValueY() { }

	[CompilerGenerated]
	// RVA: 0x7775078 Offset: 0x7775078 VA: 0x7775078
	private void set_MotionValueY(int value) { }

	[CompilerGenerated]
	// RVA: 0x7775080 Offset: 0x7775080 VA: 0x7775080
	public int get_MotionValueZ() { }

	[CompilerGenerated]
	// RVA: 0x7775088 Offset: 0x7775088 VA: 0x7775088
	private void set_MotionValueZ(int value) { }

	[CompilerGenerated]
	// RVA: 0x7775090 Offset: 0x7775090 VA: 0x7775090
	public int get_MotionTime() { }

	[CompilerGenerated]
	// RVA: 0x7775098 Offset: 0x7775098 VA: 0x7775098
	private void set_MotionTime(int value) { }

	[CompilerGenerated]
	// RVA: 0x77750A0 Offset: 0x77750A0 VA: 0x77750A0
	public int get_StayTime() { }

	[CompilerGenerated]
	// RVA: 0x77750A8 Offset: 0x77750A8 VA: 0x77750A8
	private void set_StayTime(int value) { }

	[CompilerGenerated]
	// RVA: 0x77750B0 Offset: 0x77750B0 VA: 0x77750B0
	public bool get_IsReset() { }

	[CompilerGenerated]
	// RVA: 0x77750B8 Offset: 0x77750B8 VA: 0x77750B8
	private void set_IsReset(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77750C0 Offset: 0x77750C0 VA: 0x77750C0
	public int get_ExtraBaseInfoInstanceId() { }

	[CompilerGenerated]
	// RVA: 0x77750C8 Offset: 0x77750C8 VA: 0x77750C8
	private void set_ExtraBaseInfoInstanceId(int value) { }

	[CompilerGenerated]
	// RVA: 0x77750D0 Offset: 0x77750D0 VA: 0x77750D0
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77750D8 Offset: 0x77750D8 VA: 0x77750D8
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77750E0 Offset: 0x77750E0 VA: 0x77750E0
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x777533C Offset: 0x777533C VA: 0x777533C
	public void OnDestroy() { }

	// RVA: 0x77754A4 Offset: 0x77754A4 VA: 0x77754A4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
