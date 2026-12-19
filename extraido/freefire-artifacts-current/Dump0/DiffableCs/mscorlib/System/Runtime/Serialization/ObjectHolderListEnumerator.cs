// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization
internal class ObjectHolderListEnumerator // TypeDefIndex: 40752
{

	// Fields
	private bool m_isFixupEnumerator; // 0x10
	private ObjectHolderList m_list; // 0x18
	private int m_startingVersion; // 0x20
	private int m_currPos; // 0x24

	// Properties
	internal ObjectHolder Current { get; }

	// Methods

	// RVA: 0x8A37F94 Offset: 0x8A37F94 VA: 0x8A37F94
	internal void .ctor(ObjectHolderList list, bool isFixupEnumerator) { }

	// RVA: 0x8A369E8 Offset: 0x8A369E8 VA: 0x8A369E8
	internal bool MoveNext() { }

	// RVA: 0x8A36990 Offset: 0x8A36990 VA: 0x8A36990
	internal ObjectHolder get_Current() { }
}
