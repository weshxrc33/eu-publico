// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCWalletRepItem // TypeDefIndex: 14165
{

	// Fields
	public const int PROP_ID_CONTENT = -90000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<List<object>> OnContentChangeEvent; // 0x18
	[CompilerGenerated]
	private List<object> <Content>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public List<object> Content { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77B31CC Offset: 0x77B31CC VA: 0x77B31CC
	public List<object> get_Content() { }

	[CompilerGenerated]
	// RVA: 0x77B31D4 Offset: 0x77B31D4 VA: 0x77B31D4
	private void set_Content(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77B31DC Offset: 0x77B31DC VA: 0x77B31DC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77B31E4 Offset: 0x77B31E4 VA: 0x77B31E4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77B31EC Offset: 0x77B31EC VA: 0x77B31EC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77B3368 Offset: 0x77B3368 VA: 0x77B3368
	public void OnDestroy() { }

	// RVA: 0x77B3460 Offset: 0x77B3460 VA: 0x77B3460
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
