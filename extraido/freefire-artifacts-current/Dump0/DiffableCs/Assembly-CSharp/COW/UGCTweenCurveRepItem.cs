// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTweenCurveRepItem // TypeDefIndex: 14142
{

	// Fields
	public const int PROP_ID_CONTROLPOINTS = -196000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<List<object>> OnControlPointsChangeEvent; // 0x18
	[CompilerGenerated]
	private List<object> <ControlPoints>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public List<object> ControlPoints { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77A998C Offset: 0x77A998C VA: 0x77A998C
	public List<object> get_ControlPoints() { }

	[CompilerGenerated]
	// RVA: 0x77A9994 Offset: 0x77A9994 VA: 0x77A9994
	private void set_ControlPoints(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77A999C Offset: 0x77A999C VA: 0x77A999C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77A99A4 Offset: 0x77A99A4 VA: 0x77A99A4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77A99AC Offset: 0x77A99AC VA: 0x77A99AC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77A9B28 Offset: 0x77A9B28 VA: 0x77A9B28
	public void OnDestroy() { }

	// RVA: 0x77A9C20 Offset: 0x77A9C20 VA: 0x77A9C20
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
