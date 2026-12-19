// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPlayableSelfRelativeRepItem // TypeDefIndex: 14077
{

	// Fields
	public const int PROP_ID_TARGETENTITY = -330000;
	public const int PROP_ID_PROPID = -330001;
	public const int PROP_ID_DELTA = -330002;
	public const int PROP_ID_STYLE = -330003;
	public const int PROP_ID_DURATION = -330004;
	public const int PROP_ID_CONTROLPOINTS = -330005;
	public const int PROP_ID_STARTTICKCOUNT = -330007;
	public const int PROP_ID_DELTAVALUE = -330008;
	public const int PROP_ID_ELAPSEDPERCENTAGE = -330009;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnTargetEntityChangeEvent; // 0x18
	public Action<long> OnPropIDChangeEvent; // 0x20
	public Action<List<object>> OnDeltaChangeEvent; // 0x28
	public Action<int> OnStyleChangeEvent; // 0x30
	public Action<float> OnDurationChangeEvent; // 0x38
	public Action<List<object>> OnControlPointsChangeEvent; // 0x40
	public Action<int> OnStartTickCountChangeEvent; // 0x48
	public Action<object> OnDeltaValueChangeEvent; // 0x50
	public Action<float> OnElapsedPercentageChangeEvent; // 0x58
	[CompilerGenerated]
	private string <TargetEntity>k__BackingField; // 0x60
	[CompilerGenerated]
	private long <PropID>k__BackingField; // 0x68
	[CompilerGenerated]
	private List<object> <Delta>k__BackingField; // 0x70
	[CompilerGenerated]
	private int <Style>k__BackingField; // 0x78
	[CompilerGenerated]
	private float <Duration>k__BackingField; // 0x7C
	[CompilerGenerated]
	private List<object> <ControlPoints>k__BackingField; // 0x80
	[CompilerGenerated]
	private int <StartTickCount>k__BackingField; // 0x88
	[CompilerGenerated]
	private object <DeltaValue>k__BackingField; // 0x90
	[CompilerGenerated]
	private float <ElapsedPercentage>k__BackingField; // 0x98
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xA0

	// Properties
	public string TargetEntity { get; set; }
	public long PropID { get; set; }
	public List<object> Delta { get; set; }
	public int Style { get; set; }
	public float Duration { get; set; }
	public List<object> ControlPoints { get; set; }
	public int StartTickCount { get; set; }
	public object DeltaValue { get; set; }
	public float ElapsedPercentage { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x777C4C8 Offset: 0x777C4C8 VA: 0x777C4C8
	public string get_TargetEntity() { }

	[CompilerGenerated]
	// RVA: 0x777C4D0 Offset: 0x777C4D0 VA: 0x777C4D0
	private void set_TargetEntity(string value) { }

	[CompilerGenerated]
	// RVA: 0x777C4D8 Offset: 0x777C4D8 VA: 0x777C4D8
	public long get_PropID() { }

	[CompilerGenerated]
	// RVA: 0x777C4E0 Offset: 0x777C4E0 VA: 0x777C4E0
	private void set_PropID(long value) { }

	[CompilerGenerated]
	// RVA: 0x777C4E8 Offset: 0x777C4E8 VA: 0x777C4E8
	public List<object> get_Delta() { }

	[CompilerGenerated]
	// RVA: 0x777C4F0 Offset: 0x777C4F0 VA: 0x777C4F0
	private void set_Delta(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x777C4F8 Offset: 0x777C4F8 VA: 0x777C4F8
	public int get_Style() { }

	[CompilerGenerated]
	// RVA: 0x777C500 Offset: 0x777C500 VA: 0x777C500
	private void set_Style(int value) { }

	[CompilerGenerated]
	// RVA: 0x777C508 Offset: 0x777C508 VA: 0x777C508
	public float get_Duration() { }

	[CompilerGenerated]
	// RVA: 0x777C510 Offset: 0x777C510 VA: 0x777C510
	private void set_Duration(float value) { }

	[CompilerGenerated]
	// RVA: 0x777C518 Offset: 0x777C518 VA: 0x777C518
	public List<object> get_ControlPoints() { }

	[CompilerGenerated]
	// RVA: 0x777C520 Offset: 0x777C520 VA: 0x777C520
	private void set_ControlPoints(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x777C528 Offset: 0x777C528 VA: 0x777C528
	public int get_StartTickCount() { }

	[CompilerGenerated]
	// RVA: 0x777C530 Offset: 0x777C530 VA: 0x777C530
	private void set_StartTickCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x777C538 Offset: 0x777C538 VA: 0x777C538
	public object get_DeltaValue() { }

	[CompilerGenerated]
	// RVA: 0x777C540 Offset: 0x777C540 VA: 0x777C540
	private void set_DeltaValue(object value) { }

	[CompilerGenerated]
	// RVA: 0x777C548 Offset: 0x777C548 VA: 0x777C548
	public float get_ElapsedPercentage() { }

	[CompilerGenerated]
	// RVA: 0x777C550 Offset: 0x777C550 VA: 0x777C550
	private void set_ElapsedPercentage(float value) { }

	[CompilerGenerated]
	// RVA: 0x777C558 Offset: 0x777C558 VA: 0x777C558
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x777C560 Offset: 0x777C560 VA: 0x777C560
	private void set_UGCEntityID(string value) { }

	// RVA: 0x777C568 Offset: 0x777C568 VA: 0x777C568
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x777C838 Offset: 0x777C838 VA: 0x777C838
	public void OnDestroy() { }

	// RVA: 0x777C9B0 Offset: 0x777C9B0 VA: 0x777C9B0
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
