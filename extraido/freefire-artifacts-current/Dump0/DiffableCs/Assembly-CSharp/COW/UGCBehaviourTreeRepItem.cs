// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCBehaviourTreeRepItem // TypeDefIndex: 13937
{

	// Fields
	public const int PROP_ID_TICKINTERVAL = -290000;
	public const int PROP_ID_DEBUG = -290001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnTickIntervalChangeEvent; // 0x18
	public Action<bool> OnDebugChangeEvent; // 0x20
	[CompilerGenerated]
	private int <TickInterval>k__BackingField; // 0x28
	[CompilerGenerated]
	private bool <Debug>k__BackingField; // 0x2C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x30

	// Properties
	public int TickInterval { get; set; }
	public bool Debug { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EAED88 Offset: 0x6EAED88 VA: 0x6EAED88
	public int get_TickInterval() { }

	[CompilerGenerated]
	// RVA: 0x6EAED90 Offset: 0x6EAED90 VA: 0x6EAED90
	private void set_TickInterval(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EAED98 Offset: 0x6EAED98 VA: 0x6EAED98
	public bool get_Debug() { }

	[CompilerGenerated]
	// RVA: 0x6EAEDA0 Offset: 0x6EAEDA0 VA: 0x6EAEDA0
	private void set_Debug(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6EAEDA8 Offset: 0x6EAEDA8 VA: 0x6EAEDA8
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EAEDB0 Offset: 0x6EAEDB0 VA: 0x6EAEDB0
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EAEDB8 Offset: 0x6EAEDB8 VA: 0x6EAEDB8
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EAEF48 Offset: 0x6EAEF48 VA: 0x6EAEF48
	public void OnDestroy() { }

	// RVA: 0x6EAF050 Offset: 0x6EAF050 VA: 0x6EAF050
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
