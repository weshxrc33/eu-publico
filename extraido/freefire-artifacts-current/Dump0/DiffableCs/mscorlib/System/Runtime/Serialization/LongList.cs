// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization
[Serializable]
internal class LongList // TypeDefIndex: 40750
{

	// Fields
	private long[] m_values; // 0x10
	private int m_count; // 0x18
	private int m_totalItems; // 0x1C
	private int m_currentItem; // 0x20

	// Properties
	internal int Count { get; }
	internal long Current { get; }

	// Methods

	// RVA: 0x8A37860 Offset: 0x8A37860 VA: 0x8A37860
	internal void .ctor() { }

	// RVA: 0x8A37C6C Offset: 0x8A37C6C VA: 0x8A37C6C
	internal void .ctor(int startingSize) { }

	// RVA: 0x8A378D4 Offset: 0x8A378D4 VA: 0x8A378D4
	internal void Add(long value) { }

	// RVA: 0x8A37D80 Offset: 0x8A37D80 VA: 0x8A37D80
	internal int get_Count() { }

	// RVA: 0x8A353E0 Offset: 0x8A353E0 VA: 0x8A353E0
	internal void StartEnumeration() { }

	// RVA: 0x8A35430 Offset: 0x8A35430 VA: 0x8A35430
	internal bool MoveNext() { }

	// RVA: 0x8A353EC Offset: 0x8A353EC VA: 0x8A353EC
	internal long get_Current() { }

	// RVA: 0x8A37734 Offset: 0x8A37734 VA: 0x8A37734
	internal bool RemoveElement(long value) { }

	// RVA: 0x8A37CE4 Offset: 0x8A37CE4 VA: 0x8A37CE4
	private void EnlargeArray() { }
}
