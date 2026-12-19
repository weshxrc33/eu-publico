// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization
internal class ObjectHolderList // TypeDefIndex: 40751
{

	// Fields
	internal ObjectHolder[] m_values; // 0x10
	internal int m_count; // 0x18

	// Properties
	internal int Version { get; }
	internal int Count { get; }

	// Methods

	// RVA: 0x8A32D64 Offset: 0x8A32D64 VA: 0x8A32D64
	internal void .ctor() { }

	// RVA: 0x8A37D88 Offset: 0x8A37D88 VA: 0x8A37D88
	internal void .ctor(int startingSize) { }

	// RVA: 0x8A37E00 Offset: 0x8A37E00 VA: 0x8A37E00 Slot: 4
	internal virtual void Add(ObjectHolder value) { }

	// RVA: 0x8A368F8 Offset: 0x8A368F8 VA: 0x8A368F8
	internal ObjectHolderListEnumerator GetFixupEnumerator() { }

	// RVA: 0x8A37EF8 Offset: 0x8A37EF8 VA: 0x8A37EF8
	private void EnlargeArray() { }

	// RVA: 0x8A37FF8 Offset: 0x8A37FF8 VA: 0x8A37FF8
	internal int get_Version() { }

	// RVA: 0x8A38000 Offset: 0x8A38000 VA: 0x8A38000
	internal int get_Count() { }
}
