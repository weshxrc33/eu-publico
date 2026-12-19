// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCLead3MusicElementRepItem // TypeDefIndex: 14031
{

	// Fields
	public const int PROP_ID_MUSICELEMENTTYPE = -116000;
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
	// RVA: 0x725150C Offset: 0x725150C VA: 0x725150C
	public int get_MusicElementType() { }

	[CompilerGenerated]
	// RVA: 0x7251514 Offset: 0x7251514 VA: 0x7251514
	private void set_MusicElementType(int value) { }

	[CompilerGenerated]
	// RVA: 0x725151C Offset: 0x725151C VA: 0x725151C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7251524 Offset: 0x7251524 VA: 0x7251524
	private void set_UGCEntityID(string value) { }

	// RVA: 0x725152C Offset: 0x725152C VA: 0x725152C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x725168C Offset: 0x725168C VA: 0x725168C
	public void OnDestroy() { }

	// RVA: 0x7251784 Offset: 0x7251784 VA: 0x7251784
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
