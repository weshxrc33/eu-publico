// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCDrumMusicElementRepItem // TypeDefIndex: 13970
{

	// Fields
	public const int PROP_ID_MUSICELEMENTTYPE = -113000;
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
	// RVA: 0x6FC9D4C Offset: 0x6FC9D4C VA: 0x6FC9D4C
	public int get_MusicElementType() { }

	[CompilerGenerated]
	// RVA: 0x6FC9D54 Offset: 0x6FC9D54 VA: 0x6FC9D54
	private void set_MusicElementType(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FC9D5C Offset: 0x6FC9D5C VA: 0x6FC9D5C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FC9D64 Offset: 0x6FC9D64 VA: 0x6FC9D64
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FC9D6C Offset: 0x6FC9D6C VA: 0x6FC9D6C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FC9ECC Offset: 0x6FC9ECC VA: 0x6FC9ECC
	public void OnDestroy() { }

	// RVA: 0x6FC9FC4 Offset: 0x6FC9FC4 VA: 0x6FC9FC4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
