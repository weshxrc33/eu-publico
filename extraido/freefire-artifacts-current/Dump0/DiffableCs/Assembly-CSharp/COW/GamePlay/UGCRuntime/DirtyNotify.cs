// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class DirtyNotify : IDirtyNotify // TypeDefIndex: 38350
{

	// Fields
	private Dictionary<DirtyNotify.DirtyNotifyKey, DirtyNotify.DirtyNotifyData> handlerMap; // 0x10
	private DirtyNotify.DirtyNotifyData[] handlerSnapshot; // 0x18

	// Methods

	// RVA: 0x6F82554 Offset: 0x6F82554 VA: 0x6F82554 Slot: 4
	public void AddDirtyNotify(string entityID, long propID, DirtyNotifyHandle handler) { }

	// RVA: 0x6F827C0 Offset: 0x6F827C0 VA: 0x6F827C0 Slot: 5
	public void RemoveDirtyNotify(string entityID, long propID) { }

	// RVA: 0x6F829D0 Offset: 0x6F829D0 VA: 0x6F829D0 Slot: 6
	public void CleanDirtyNotify() { }

	// RVA: 0x6F82C3C Offset: 0x6F82C3C VA: 0x6F82C3C Slot: 7
	public void NotifyDirty(object value) { }

	// RVA: 0x6F82E64 Offset: 0x6F82E64 VA: 0x6F82E64
	public int GetDirtyNotifyCount() { }

	// RVA: 0x6F82EF8 Offset: 0x6F82EF8 VA: 0x6F82EF8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class DirtyNotifyKey : IEquatable<DirtyNotify.DirtyNotifyKey> // TypeDefIndex: 38348
{

	// Fields
	public readonly string EntityID; // 0x10
	public readonly long PropID; // 0x18

	// Methods

	// RVA: 0x6F82770 Offset: 0x6F82770 VA: 0x6F82770
	public void .ctor(string entityID, long propID) { }

	[IDTag(0)]
	// RVA: 0x6F82F00 Offset: 0x6F82F00 VA: 0x6F82F00 Slot: 4
	public bool Equals(DirtyNotify.DirtyNotifyKey other) { }

	[IDTag(1)]
	// RVA: 0x6F82F9C Offset: 0x6F82F9C VA: 0x6F82F9C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x6F830E0 Offset: 0x6F830E0 VA: 0x6F830E0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x6F83188 Offset: 0x6F83188 VA: 0x6F83188
	public bool <>iFixBaseProxy_Equals(object P0) { }

	// RVA: 0x6F83190 Offset: 0x6F83190 VA: 0x6F83190
	public int <>iFixBaseProxy_GetHashCode() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class DirtyNotifyData // TypeDefIndex: 38349
{

	// Fields
	public string EntityID; // 0x10
	public long PropID; // 0x18
	public DirtyNotifyHandle Handler; // 0x20

	// Methods

	// RVA: 0x6F82DC0 Offset: 0x6F82DC0 VA: 0x6F82DC0
	public void Invoke(object value) { }

	// RVA: 0x6F8295C Offset: 0x6F8295C VA: 0x6F8295C
	public void Clear() { }

	// RVA: 0x6F827B8 Offset: 0x6F827B8 VA: 0x6F827B8
	public void .ctor() { }
}
