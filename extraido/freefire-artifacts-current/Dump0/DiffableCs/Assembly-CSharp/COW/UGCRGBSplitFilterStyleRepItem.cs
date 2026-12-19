// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCRGBSplitFilterStyleRepItem // TypeDefIndex: 14100
{

	// Fields
	public const int PROP_ID_SPLITOFFSET = -484000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnSplitOffsetChangeEvent; // 0x18
	[CompilerGenerated]
	private float <SplitOffset>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public float SplitOffset { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7798CB4 Offset: 0x7798CB4 VA: 0x7798CB4
	public float get_SplitOffset() { }

	[CompilerGenerated]
	// RVA: 0x7798CBC Offset: 0x7798CBC VA: 0x7798CBC
	private void set_SplitOffset(float value) { }

	[CompilerGenerated]
	// RVA: 0x7798CC4 Offset: 0x7798CC4 VA: 0x7798CC4
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7798CCC Offset: 0x7798CCC VA: 0x7798CCC
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7798CD4 Offset: 0x7798CD4 VA: 0x7798CD4
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7798E34 Offset: 0x7798E34 VA: 0x7798E34
	public void OnDestroy() { }

	// RVA: 0x7798F2C Offset: 0x7798F2C VA: 0x7798F2C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
