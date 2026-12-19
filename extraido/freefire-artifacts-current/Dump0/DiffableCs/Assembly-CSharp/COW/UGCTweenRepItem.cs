// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTweenRepItem // TypeDefIndex: 14143
{

	// Fields
	public const int PROP_ID_TARGETENTITY = -203000;
	public const int PROP_ID_PROPID = -203001;
	public const int PROP_ID_SRCVAL = -203002;
	public const int PROP_ID_DESTVAL = -203003;
	public const int PROP_ID_STYLE = -203004;
	public const int PROP_ID_CURVE = -203005;
	public const int PROP_ID_DURATION = -203006;
	public const int PROP_ID_REVERSE = -203007;
	public const int PROP_ID_CONTROLPOINTS = -203008;
	public const int PROP_ID_STARTTICKCOUNT = -203010;
	public const int PROP_ID_STARTVALUE = -203011;
	public const int PROP_ID_ENDVALUE = -203012;
	public const int PROP_ID_ELAPSEDPERCENTAGE = -203013;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnTargetEntityChangeEvent; // 0x18
	public Action<long> OnPropIDChangeEvent; // 0x20
	public Action<List<object>> OnSrcValChangeEvent; // 0x28
	public Action<List<object>> OnDestValChangeEvent; // 0x30
	public Action<int> OnStyleChangeEvent; // 0x38
	public Action<string> OnCurveChangeEvent; // 0x40
	public Action<float> OnDurationChangeEvent; // 0x48
	public Action<bool> OnReverseChangeEvent; // 0x50
	public Action<List<object>> OnControlPointsChangeEvent; // 0x58
	public Action<int> OnStartTickCountChangeEvent; // 0x60
	public Action<object> OnStartValueChangeEvent; // 0x68
	public Action<object> OnEndValueChangeEvent; // 0x70
	public Action<float> OnElapsedPercentageChangeEvent; // 0x78
	[CompilerGenerated]
	private string <TargetEntity>k__BackingField; // 0x80
	[CompilerGenerated]
	private long <PropID>k__BackingField; // 0x88
	[CompilerGenerated]
	private List<object> <SrcVal>k__BackingField; // 0x90
	[CompilerGenerated]
	private List<object> <DestVal>k__BackingField; // 0x98
	[CompilerGenerated]
	private int <Style>k__BackingField; // 0xA0
	[CompilerGenerated]
	private string <Curve>k__BackingField; // 0xA8
	[CompilerGenerated]
	private float <Duration>k__BackingField; // 0xB0
	[CompilerGenerated]
	private bool <Reverse>k__BackingField; // 0xB4
	[CompilerGenerated]
	private List<object> <ControlPoints>k__BackingField; // 0xB8
	[CompilerGenerated]
	private int <StartTickCount>k__BackingField; // 0xC0
	[CompilerGenerated]
	private object <StartValue>k__BackingField; // 0xC8
	[CompilerGenerated]
	private object <EndValue>k__BackingField; // 0xD0
	[CompilerGenerated]
	private float <ElapsedPercentage>k__BackingField; // 0xD8
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xE0

	// Properties
	public string TargetEntity { get; set; }
	public long PropID { get; set; }
	public List<object> SrcVal { get; set; }
	public List<object> DestVal { get; set; }
	public int Style { get; set; }
	public string Curve { get; set; }
	public float Duration { get; set; }
	public bool Reverse { get; set; }
	public List<object> ControlPoints { get; set; }
	public int StartTickCount { get; set; }
	public object StartValue { get; set; }
	public object EndValue { get; set; }
	public float ElapsedPercentage { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77A9D20 Offset: 0x77A9D20 VA: 0x77A9D20
	public string get_TargetEntity() { }

	[CompilerGenerated]
	// RVA: 0x77A9D28 Offset: 0x77A9D28 VA: 0x77A9D28
	private void set_TargetEntity(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A9D30 Offset: 0x77A9D30 VA: 0x77A9D30
	public long get_PropID() { }

	[CompilerGenerated]
	// RVA: 0x77A9D38 Offset: 0x77A9D38 VA: 0x77A9D38
	private void set_PropID(long value) { }

	[CompilerGenerated]
	// RVA: 0x77A9D40 Offset: 0x77A9D40 VA: 0x77A9D40
	public List<object> get_SrcVal() { }

	[CompilerGenerated]
	// RVA: 0x77A9D48 Offset: 0x77A9D48 VA: 0x77A9D48
	private void set_SrcVal(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77A9D50 Offset: 0x77A9D50 VA: 0x77A9D50
	public List<object> get_DestVal() { }

	[CompilerGenerated]
	// RVA: 0x77A9D58 Offset: 0x77A9D58 VA: 0x77A9D58
	private void set_DestVal(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77A9D60 Offset: 0x77A9D60 VA: 0x77A9D60
	public int get_Style() { }

	[CompilerGenerated]
	// RVA: 0x77A9D68 Offset: 0x77A9D68 VA: 0x77A9D68
	private void set_Style(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A9D70 Offset: 0x77A9D70 VA: 0x77A9D70
	public string get_Curve() { }

	[CompilerGenerated]
	// RVA: 0x77A9D78 Offset: 0x77A9D78 VA: 0x77A9D78
	private void set_Curve(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A9D80 Offset: 0x77A9D80 VA: 0x77A9D80
	public float get_Duration() { }

	[CompilerGenerated]
	// RVA: 0x77A9D88 Offset: 0x77A9D88 VA: 0x77A9D88
	private void set_Duration(float value) { }

	[CompilerGenerated]
	// RVA: 0x77A9D90 Offset: 0x77A9D90 VA: 0x77A9D90
	public bool get_Reverse() { }

	[CompilerGenerated]
	// RVA: 0x77A9D98 Offset: 0x77A9D98 VA: 0x77A9D98
	private void set_Reverse(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A9DA0 Offset: 0x77A9DA0 VA: 0x77A9DA0
	public List<object> get_ControlPoints() { }

	[CompilerGenerated]
	// RVA: 0x77A9DA8 Offset: 0x77A9DA8 VA: 0x77A9DA8
	private void set_ControlPoints(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77A9DB0 Offset: 0x77A9DB0 VA: 0x77A9DB0
	public int get_StartTickCount() { }

	[CompilerGenerated]
	// RVA: 0x77A9DB8 Offset: 0x77A9DB8 VA: 0x77A9DB8
	private void set_StartTickCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A9DC0 Offset: 0x77A9DC0 VA: 0x77A9DC0
	public object get_StartValue() { }

	[CompilerGenerated]
	// RVA: 0x77A9DC8 Offset: 0x77A9DC8 VA: 0x77A9DC8
	private void set_StartValue(object value) { }

	[CompilerGenerated]
	// RVA: 0x77A9DD0 Offset: 0x77A9DD0 VA: 0x77A9DD0
	public object get_EndValue() { }

	[CompilerGenerated]
	// RVA: 0x77A9DD8 Offset: 0x77A9DD8 VA: 0x77A9DD8
	private void set_EndValue(object value) { }

	[CompilerGenerated]
	// RVA: 0x77A9DE0 Offset: 0x77A9DE0 VA: 0x77A9DE0
	public float get_ElapsedPercentage() { }

	[CompilerGenerated]
	// RVA: 0x77A9DE8 Offset: 0x77A9DE8 VA: 0x77A9DE8
	private void set_ElapsedPercentage(float value) { }

	[CompilerGenerated]
	// RVA: 0x77A9DF0 Offset: 0x77A9DF0 VA: 0x77A9DF0
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77A9DF8 Offset: 0x77A9DF8 VA: 0x77A9DF8
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77A9E00 Offset: 0x77A9E00 VA: 0x77A9E00
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77AA194 Offset: 0x77AA194 VA: 0x77AA194
	public void OnDestroy() { }

	// RVA: 0x77AA34C Offset: 0x77AA34C VA: 0x77AA34C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
