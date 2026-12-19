// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public sealed class UGCReusableEntityPoolContext // TypeDefIndex: 38546
{

	// Fields
	[CompilerGenerated]
	private EUGCReusableEntityResourceKind <ResourceKind>k__BackingField; // 0x10
	[CompilerGenerated]
	private string <ResourceID>k__BackingField; // 0x18
	public readonly List<string> EntityIDList; // 0x20
	[CompilerGenerated]
	private int <RefCount>k__BackingField; // 0x28
	[CompilerGenerated]
	private int <ActiveLeaseCount>k__BackingField; // 0x2C
	[CompilerGenerated]
	private int <PendingCreateCount>k__BackingField; // 0x30
	[CompilerGenerated]
	private int <Capacity>k__BackingField; // 0x34
	internal readonly Queue<UGCReusableEntityPoolContext.AcquireRequest> PendingCallbacks; // 0x38
	internal bool Dispatching; // 0x40
	internal readonly HashSet<string> BorrowedEntityIDs; // 0x48
	internal int NextEntityIndex; // 0x50

	// Properties
	public EUGCReusableEntityResourceKind ResourceKind { get; set; }
	public string ResourceID { get; set; }
	public int RefCount { get; set; }
	public int ActiveLeaseCount { get; set; }
	public int PendingCreateCount { get; set; }
	public int Capacity { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7074D18 Offset: 0x7074D18 VA: 0x7074D18
	public EUGCReusableEntityResourceKind get_ResourceKind() { }

	[CompilerGenerated]
	// RVA: 0x7074D20 Offset: 0x7074D20 VA: 0x7074D20
	private void set_ResourceKind(EUGCReusableEntityResourceKind value) { }

	[CompilerGenerated]
	// RVA: 0x7074D28 Offset: 0x7074D28 VA: 0x7074D28
	public string get_ResourceID() { }

	[CompilerGenerated]
	// RVA: 0x7074D30 Offset: 0x7074D30 VA: 0x7074D30
	private void set_ResourceID(string value) { }

	[CompilerGenerated]
	// RVA: 0x7074D38 Offset: 0x7074D38 VA: 0x7074D38
	public int get_RefCount() { }

	[CompilerGenerated]
	// RVA: 0x7074D40 Offset: 0x7074D40 VA: 0x7074D40
	internal void set_RefCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x7074D48 Offset: 0x7074D48 VA: 0x7074D48
	public int get_ActiveLeaseCount() { }

	[CompilerGenerated]
	// RVA: 0x7074D50 Offset: 0x7074D50 VA: 0x7074D50
	internal void set_ActiveLeaseCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x7074D58 Offset: 0x7074D58 VA: 0x7074D58
	public int get_PendingCreateCount() { }

	[CompilerGenerated]
	// RVA: 0x7074D60 Offset: 0x7074D60 VA: 0x7074D60
	internal void set_PendingCreateCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x7074D68 Offset: 0x7074D68 VA: 0x7074D68
	public int get_Capacity() { }

	[CompilerGenerated]
	// RVA: 0x7074D70 Offset: 0x7074D70 VA: 0x7074D70
	internal void set_Capacity(int value) { }

	// RVA: 0x7074D78 Offset: 0x7074D78 VA: 0x7074D78
	internal void .ctor(EUGCReusableEntityResourceKind resourceKind, string resourceID, int capacity) { }

	// RVA: 0x7074EDC Offset: 0x7074EDC VA: 0x7074EDC
	internal bool Matches(UGCReusableEntityPoolKey key) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal struct AcquireRequest // TypeDefIndex: 38545
{

	// Fields
	public Func<UGCLogicEntity, GameObject, bool> Prepare; // 0x0
	public Action<string, GameObject> Callback; // 0x8
}
