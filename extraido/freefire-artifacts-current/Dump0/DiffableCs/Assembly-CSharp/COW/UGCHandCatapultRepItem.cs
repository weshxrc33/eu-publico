// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCHandCatapultRepItem // TypeDefIndex: 13992
{

	// Fields
	public const int PROP_ID_HORIZONTALMINANGLE = -360000;
	public const int PROP_ID_HORIZONTALMAXANGLE = -360001;
	public const int PROP_ID_VERTICALMINANGLE = -360002;
	public const int PROP_ID_VERTICALMAXANGLE = -360003;
	public const int PROP_ID_SPEED = -360004;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnHorizontalMinAngleChangeEvent; // 0x18
	public Action<float> OnHorizontalMaxAngleChangeEvent; // 0x20
	public Action<float> OnVerticalMinAngleChangeEvent; // 0x28
	public Action<float> OnVerticalMaxAngleChangeEvent; // 0x30
	public Action<float> OnSpeedChangeEvent; // 0x38
	[CompilerGenerated]
	private float <HorizontalMinAngle>k__BackingField; // 0x40
	[CompilerGenerated]
	private float <HorizontalMaxAngle>k__BackingField; // 0x44
	[CompilerGenerated]
	private float <VerticalMinAngle>k__BackingField; // 0x48
	[CompilerGenerated]
	private float <VerticalMaxAngle>k__BackingField; // 0x4C
	[CompilerGenerated]
	private float <Speed>k__BackingField; // 0x50
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x58

	// Properties
	public float HorizontalMinAngle { get; set; }
	public float HorizontalMaxAngle { get; set; }
	public float VerticalMinAngle { get; set; }
	public float VerticalMaxAngle { get; set; }
	public float Speed { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7128820 Offset: 0x7128820 VA: 0x7128820
	public float get_HorizontalMinAngle() { }

	[CompilerGenerated]
	// RVA: 0x7128828 Offset: 0x7128828 VA: 0x7128828
	private void set_HorizontalMinAngle(float value) { }

	[CompilerGenerated]
	// RVA: 0x7128830 Offset: 0x7128830 VA: 0x7128830
	public float get_HorizontalMaxAngle() { }

	[CompilerGenerated]
	// RVA: 0x7128838 Offset: 0x7128838 VA: 0x7128838
	private void set_HorizontalMaxAngle(float value) { }

	[CompilerGenerated]
	// RVA: 0x7128840 Offset: 0x7128840 VA: 0x7128840
	public float get_VerticalMinAngle() { }

	[CompilerGenerated]
	// RVA: 0x7128848 Offset: 0x7128848 VA: 0x7128848
	private void set_VerticalMinAngle(float value) { }

	[CompilerGenerated]
	// RVA: 0x7128850 Offset: 0x7128850 VA: 0x7128850
	public float get_VerticalMaxAngle() { }

	[CompilerGenerated]
	// RVA: 0x7128858 Offset: 0x7128858 VA: 0x7128858
	private void set_VerticalMaxAngle(float value) { }

	[CompilerGenerated]
	// RVA: 0x7128860 Offset: 0x7128860 VA: 0x7128860
	public float get_Speed() { }

	[CompilerGenerated]
	// RVA: 0x7128868 Offset: 0x7128868 VA: 0x7128868
	private void set_Speed(float value) { }

	[CompilerGenerated]
	// RVA: 0x7128870 Offset: 0x7128870 VA: 0x7128870
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7128878 Offset: 0x7128878 VA: 0x7128878
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7128880 Offset: 0x7128880 VA: 0x7128880
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7128A7C Offset: 0x7128A7C VA: 0x7128A7C
	public void OnDestroy() { }

	// RVA: 0x7128BB4 Offset: 0x7128BB4 VA: 0x7128BB4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
