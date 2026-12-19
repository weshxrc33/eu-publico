// Dll : protobuf-net.dll
// Namespace: ProtoBuf
internal sealed class NetObjectCache // TypeDefIndex: 43474
{

	// Fields
	private MutableList underlyingList; // 0x10
	private object rootObject; // 0x18
	private int trapStartIndex; // 0x20
	private Dictionary<string, int> stringKeys; // 0x28
	private Dictionary<object, int> objectKeys; // 0x30

	// Properties
	private MutableList List { get; }

	// Methods

	// RVA: 0x8C1BCE8 Offset: 0x8C1BCE8 VA: 0x8C1BCE8
	private MutableList get_List() { }

	// RVA: 0x8C19090 Offset: 0x8C19090 VA: 0x8C19090
	internal object GetKeyedObject(int key) { }

	// RVA: 0x8C19468 Offset: 0x8C19468 VA: 0x8C19468
	internal void SetKeyedObject(int key, object value) { }

	// RVA: 0x8C19CC4 Offset: 0x8C19CC4 VA: 0x8C19CC4
	internal int AddObjectKey(object value, out bool existing) { }

	// RVA: 0x8C1BD70 Offset: 0x8C1BD70 VA: 0x8C1BD70
	internal void RegisterTrappedObject(object value) { }

	// RVA: 0x8C1BE24 Offset: 0x8C1BE24 VA: 0x8C1BE24
	internal void Clear() { }

	// RVA: 0x8C1BECC Offset: 0x8C1BECC VA: 0x8C1BECC
	public void .ctor() { }
}

// Dll : protobuf-net.dll
// Namespace: 
private sealed class ReferenceComparer : IEqualityComparer<object> // TypeDefIndex: 43473
{

	// Fields
	public static readonly NetObjectCache.ReferenceComparer Default; // 0x0

	// Methods

	// RVA: 0x8C1BED4 Offset: 0x8C1BED4 VA: 0x8C1BED4
	private void .ctor() { }

	// RVA: 0x8C1BEDC Offset: 0x8C1BEDC VA: 0x8C1BEDC Slot: 4
	private bool System.Collections.Generic.IEqualityComparer<System.Object>.Equals(object x, object y) { }

	// RVA: 0x8C1BEE8 Offset: 0x8C1BEE8 VA: 0x8C1BEE8 Slot: 5
	private int System.Collections.Generic.IEqualityComparer<System.Object>.GetHashCode(object obj) { }

	// RVA: 0x8C1BEF4 Offset: 0x8C1BEF4 VA: 0x8C1BEF4
	private static void .cctor() { }
}
