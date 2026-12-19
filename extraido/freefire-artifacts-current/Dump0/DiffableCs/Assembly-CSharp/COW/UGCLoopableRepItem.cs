// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCLoopableRepItem // TypeDefIndex: 14037
{

	// Fields
	public const int PROP_ID_ISLOOP = -332000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnIsLoopChangeEvent; // 0x18
	[CompilerGenerated]
	private int <IsLoop>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public int IsLoop { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x725325C Offset: 0x725325C VA: 0x725325C
	public int get_IsLoop() { }

	[CompilerGenerated]
	// RVA: 0x7253264 Offset: 0x7253264 VA: 0x7253264
	private void set_IsLoop(int value) { }

	[CompilerGenerated]
	// RVA: 0x725326C Offset: 0x725326C VA: 0x725326C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7253274 Offset: 0x7253274 VA: 0x7253274
	private void set_UGCEntityID(string value) { }

	// RVA: 0x725327C Offset: 0x725327C VA: 0x725327C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x72533DC Offset: 0x72533DC VA: 0x72533DC
	public void OnDestroy() { }

	// RVA: 0x72534D4 Offset: 0x72534D4 VA: 0x72534D4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
