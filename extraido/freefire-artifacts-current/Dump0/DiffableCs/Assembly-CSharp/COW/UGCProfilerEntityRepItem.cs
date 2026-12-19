// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCProfilerEntityRepItem // TypeDefIndex: 14091
{

	// Fields
	public const int PROP_ID_SOURCEID = -475000;
	public const int PROP_ID_CODEID = -475001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnSourceIDChangeEvent; // 0x18
	public Action<string> OnCodeIDChangeEvent; // 0x20
	[CompilerGenerated]
	private string <SourceID>k__BackingField; // 0x28
	[CompilerGenerated]
	private string <CodeID>k__BackingField; // 0x30
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x38

	// Properties
	public string SourceID { get; set; }
	public string CodeID { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7795B00 Offset: 0x7795B00 VA: 0x7795B00
	public string get_SourceID() { }

	[CompilerGenerated]
	// RVA: 0x7795B08 Offset: 0x7795B08 VA: 0x7795B08
	private void set_SourceID(string value) { }

	[CompilerGenerated]
	// RVA: 0x7795B10 Offset: 0x7795B10 VA: 0x7795B10
	public string get_CodeID() { }

	[CompilerGenerated]
	// RVA: 0x7795B18 Offset: 0x7795B18 VA: 0x7795B18
	private void set_CodeID(string value) { }

	[CompilerGenerated]
	// RVA: 0x7795B20 Offset: 0x7795B20 VA: 0x7795B20
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7795B28 Offset: 0x7795B28 VA: 0x7795B28
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7795B30 Offset: 0x7795B30 VA: 0x7795B30
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7795CEC Offset: 0x7795CEC VA: 0x7795CEC
	public void OnDestroy() { }

	// RVA: 0x7795DF4 Offset: 0x7795DF4 VA: 0x7795DF4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
