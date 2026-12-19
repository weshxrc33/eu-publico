// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCSimpleRenderRepItem // TypeDefIndex: 14110
{

	// Fields
	public const int PROP_ID_RESUUID = -184000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnResUUIDChangeEvent; // 0x18
	[CompilerGenerated]
	private string <ResUUID>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public string ResUUID { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x779CB74 Offset: 0x779CB74 VA: 0x779CB74
	public string get_ResUUID() { }

	[CompilerGenerated]
	// RVA: 0x779CB7C Offset: 0x779CB7C VA: 0x779CB7C
	private void set_ResUUID(string value) { }

	[CompilerGenerated]
	// RVA: 0x779CB84 Offset: 0x779CB84 VA: 0x779CB84
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x779CB8C Offset: 0x779CB8C VA: 0x779CB8C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x779CB94 Offset: 0x779CB94 VA: 0x779CB94
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x779CD10 Offset: 0x779CD10 VA: 0x779CD10
	public void OnDestroy() { }

	// RVA: 0x779CE08 Offset: 0x779CE08 VA: 0x779CE08
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
