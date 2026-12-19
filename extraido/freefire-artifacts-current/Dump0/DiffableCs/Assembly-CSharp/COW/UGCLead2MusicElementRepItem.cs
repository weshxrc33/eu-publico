// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCLead2MusicElementRepItem // TypeDefIndex: 14030
{

	// Fields
	public const int PROP_ID_MUSICELEMENTTYPE = -115000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnMusicElementTypeChangeEvent; // 0x18
	[CompilerGenerated]
	private int <MusicElementType>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public int MusicElementType { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x725118C Offset: 0x725118C VA: 0x725118C
	public int get_MusicElementType() { }

	[CompilerGenerated]
	// RVA: 0x7251194 Offset: 0x7251194 VA: 0x7251194
	private void set_MusicElementType(int value) { }

	[CompilerGenerated]
	// RVA: 0x725119C Offset: 0x725119C VA: 0x725119C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x72511A4 Offset: 0x72511A4 VA: 0x72511A4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x72511AC Offset: 0x72511AC VA: 0x72511AC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x725130C Offset: 0x725130C VA: 0x725130C
	public void OnDestroy() { }

	// RVA: 0x7251404 Offset: 0x7251404 VA: 0x7251404
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
