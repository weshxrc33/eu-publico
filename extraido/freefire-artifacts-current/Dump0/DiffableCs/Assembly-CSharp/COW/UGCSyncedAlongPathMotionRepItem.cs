// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCSyncedAlongPathMotionRepItem // TypeDefIndex: 14128
{

	// Fields
	public const int PROP_ID_TARGETENTITY = -507000;
	public const int PROP_ID_PATH = -507001;
	public const int PROP_ID_STYLE = -507002;
	public const int PROP_ID_CURVE = -507003;
	public const int PROP_ID_DURATION = -507004;
	public const int PROP_ID_TANGENTFACING = -507005;
	public const int PROP_ID_ELAPSEDPERCENTAGE = -507006;
	public const int PROP_ID_STARTTICKCOUNT = -507007;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnTargetEntityChangeEvent; // 0x18
	public Action<string> OnPathChangeEvent; // 0x20
	public Action<int> OnStyleChangeEvent; // 0x28
	public Action<List<object>> OnCurveChangeEvent; // 0x30
	public Action<float> OnDurationChangeEvent; // 0x38
	public Action<bool> OnTangentFacingChangeEvent; // 0x40
	public Action<float> OnElapsedPercentageChangeEvent; // 0x48
	public Action<int> OnStartTickCountChangeEvent; // 0x50
	[CompilerGenerated]
	private string <TargetEntity>k__BackingField; // 0x58
	[CompilerGenerated]
	private string <Path>k__BackingField; // 0x60
	[CompilerGenerated]
	private int <Style>k__BackingField; // 0x68
	[CompilerGenerated]
	private List<object> <Curve>k__BackingField; // 0x70
	[CompilerGenerated]
	private float <Duration>k__BackingField; // 0x78
	[CompilerGenerated]
	private bool <TangentFacing>k__BackingField; // 0x7C
	[CompilerGenerated]
	private float <ElapsedPercentage>k__BackingField; // 0x80
	[CompilerGenerated]
	private int <StartTickCount>k__BackingField; // 0x84
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x88

	// Properties
	public string TargetEntity { get; set; }
	public string Path { get; set; }
	public int Style { get; set; }
	public List<object> Curve { get; set; }
	public float Duration { get; set; }
	public bool TangentFacing { get; set; }
	public float ElapsedPercentage { get; set; }
	public int StartTickCount { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77A3710 Offset: 0x77A3710 VA: 0x77A3710
	public string get_TargetEntity() { }

	[CompilerGenerated]
	// RVA: 0x77A3718 Offset: 0x77A3718 VA: 0x77A3718
	private void set_TargetEntity(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A3720 Offset: 0x77A3720 VA: 0x77A3720
	public string get_Path() { }

	[CompilerGenerated]
	// RVA: 0x77A3728 Offset: 0x77A3728 VA: 0x77A3728
	private void set_Path(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A3730 Offset: 0x77A3730 VA: 0x77A3730
	public int get_Style() { }

	[CompilerGenerated]
	// RVA: 0x77A3738 Offset: 0x77A3738 VA: 0x77A3738
	private void set_Style(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A3740 Offset: 0x77A3740 VA: 0x77A3740
	public List<object> get_Curve() { }

	[CompilerGenerated]
	// RVA: 0x77A3748 Offset: 0x77A3748 VA: 0x77A3748
	private void set_Curve(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77A3750 Offset: 0x77A3750 VA: 0x77A3750
	public float get_Duration() { }

	[CompilerGenerated]
	// RVA: 0x77A3758 Offset: 0x77A3758 VA: 0x77A3758
	private void set_Duration(float value) { }

	[CompilerGenerated]
	// RVA: 0x77A3760 Offset: 0x77A3760 VA: 0x77A3760
	public bool get_TangentFacing() { }

	[CompilerGenerated]
	// RVA: 0x77A3768 Offset: 0x77A3768 VA: 0x77A3768
	private void set_TangentFacing(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A3770 Offset: 0x77A3770 VA: 0x77A3770
	public float get_ElapsedPercentage() { }

	[CompilerGenerated]
	// RVA: 0x77A3778 Offset: 0x77A3778 VA: 0x77A3778
	private void set_ElapsedPercentage(float value) { }

	[CompilerGenerated]
	// RVA: 0x77A3780 Offset: 0x77A3780 VA: 0x77A3780
	public int get_StartTickCount() { }

	[CompilerGenerated]
	// RVA: 0x77A3788 Offset: 0x77A3788 VA: 0x77A3788
	private void set_StartTickCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A3790 Offset: 0x77A3790 VA: 0x77A3790
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77A3798 Offset: 0x77A3798 VA: 0x77A3798
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77A37A0 Offset: 0x77A37A0 VA: 0x77A37A0
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77A3A38 Offset: 0x77A3A38 VA: 0x77A3A38
	public void OnDestroy() { }

	// RVA: 0x77A3BA0 Offset: 0x77A3BA0 VA: 0x77A3BA0
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
