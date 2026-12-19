// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCBuffGenRepItem // TypeDefIndex: 13940
{

	// Fields
	public const int PROP_ID_BUFFGENTYPE = -58000;
	public const int PROP_ID_BUFFGENTIME = -58001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnBuffGenTypeChangeEvent; // 0x18
	public Action<int> OnBuffGenTimeChangeEvent; // 0x20
	[CompilerGenerated]
	private int <BuffGenType>k__BackingField; // 0x28
	[CompilerGenerated]
	private int <BuffGenTime>k__BackingField; // 0x2C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x30

	// Properties
	public int BuffGenType { get; set; }
	public int BuffGenTime { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EAF814 Offset: 0x6EAF814 VA: 0x6EAF814
	public int get_BuffGenType() { }

	[CompilerGenerated]
	// RVA: 0x6EAF81C Offset: 0x6EAF81C VA: 0x6EAF81C
	private void set_BuffGenType(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EAF824 Offset: 0x6EAF824 VA: 0x6EAF824
	public int get_BuffGenTime() { }

	[CompilerGenerated]
	// RVA: 0x6EAF82C Offset: 0x6EAF82C VA: 0x6EAF82C
	private void set_BuffGenTime(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EAF834 Offset: 0x6EAF834 VA: 0x6EAF834
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EAF83C Offset: 0x6EAF83C VA: 0x6EAF83C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EAF844 Offset: 0x6EAF844 VA: 0x6EAF844
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EAF9C8 Offset: 0x6EAF9C8 VA: 0x6EAF9C8
	public void OnDestroy() { }

	// RVA: 0x6EAFAD0 Offset: 0x6EAFAD0 VA: 0x6EAFAD0
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
