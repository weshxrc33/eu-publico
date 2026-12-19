// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization
[Serializable]
internal class FixupHolderList // TypeDefIndex: 40749
{

	// Fields
	internal FixupHolder[] m_values; // 0x10
	internal int m_count; // 0x18

	// Methods

	// RVA: 0x8A377D4 Offset: 0x8A377D4 VA: 0x8A377D4
	internal void .ctor() { }

	// RVA: 0x8A37A30 Offset: 0x8A37A30 VA: 0x8A37A30
	internal void .ctor(int startingSize) { }

	// RVA: 0x8A37AA8 Offset: 0x8A37AA8 VA: 0x8A37AA8 Slot: 4
	internal virtual void Add(FixupHolder fixup) { }

	// RVA: 0x8A37BD0 Offset: 0x8A37BD0 VA: 0x8A37BD0
	private void EnlargeArray() { }
}
