// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCMusicElementRepItem // TypeDefIndex: 14059
{

	// Fields
	public const int PROP_ID_MUSICELEMENTTYPE = -64000;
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
	// RVA: 0x77766D8 Offset: 0x77766D8 VA: 0x77766D8
	public int get_MusicElementType() { }

	[CompilerGenerated]
	// RVA: 0x77766E0 Offset: 0x77766E0 VA: 0x77766E0
	private void set_MusicElementType(int value) { }

	[CompilerGenerated]
	// RVA: 0x77766E8 Offset: 0x77766E8 VA: 0x77766E8
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77766F0 Offset: 0x77766F0 VA: 0x77766F0
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77766F8 Offset: 0x77766F8 VA: 0x77766F8
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7776854 Offset: 0x7776854 VA: 0x7776854
	public void OnDestroy() { }

	// RVA: 0x777694C Offset: 0x777694C VA: 0x777694C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
