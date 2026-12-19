// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCLead1MusicElementRepItem // TypeDefIndex: 14029
{

	// Fields
	public const int PROP_ID_MUSICELEMENTTYPE = -114000;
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
	// RVA: 0x7250E0C Offset: 0x7250E0C VA: 0x7250E0C
	public int get_MusicElementType() { }

	[CompilerGenerated]
	// RVA: 0x7250E14 Offset: 0x7250E14 VA: 0x7250E14
	private void set_MusicElementType(int value) { }

	[CompilerGenerated]
	// RVA: 0x7250E1C Offset: 0x7250E1C VA: 0x7250E1C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7250E24 Offset: 0x7250E24 VA: 0x7250E24
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7250E2C Offset: 0x7250E2C VA: 0x7250E2C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7250F8C Offset: 0x7250F8C VA: 0x7250F8C
	public void OnDestroy() { }

	// RVA: 0x7251084 Offset: 0x7251084 VA: 0x7251084
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
