// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Meta
[DefaultMember("Item")]
internal class BasicDict : FastAccessContainer, IEnumerable // TypeDefIndex: 43539
{

	// Fields
	private Dictionary<int, object> m_Dict; // 0x10

	// Properties
	public object Item { get; }

	// Methods

	// RVA: 0x8C46908 Offset: 0x8C46908 VA: 0x8C46908 Slot: 4
	public object get_Item(int index) { }

	// RVA: 0x8C46BA0 Offset: 0x8C46BA0 VA: 0x8C46BA0
	public void .ctor() { }

	// RVA: 0x8C46C2C Offset: 0x8C46C2C VA: 0x8C46C2C Slot: 5
	public int Add(object value) { }

	// RVA: 0x8C46DA8 Offset: 0x8C46DA8 VA: 0x8C46DA8 Slot: 6
	public int IndexOf(RuntimeTypeModel.MatchPredicate predicate, object ctx) { }

	// RVA: 0x8C46FDC Offset: 0x8C46FDC VA: 0x8C46FDC Slot: 7
	public IEnumerator GetEnumerator() { }
}

// Dll : protobuf-net.dll
// Namespace: 
public struct BasicDictEnumerator : IEnumerator // TypeDefIndex: 43538
{

	// Fields
	private readonly Dictionary<int, object> dict; // 0x0
	private int index; // 0x8

	// Properties
	public object Current { get; }

	// Methods

	// RVA: 0x8C4705C Offset: 0x8C4705C VA: 0x8C4705C
	public void .ctor(Dictionary<int, object> d) { }

	// RVA: 0x8C470F4 Offset: 0x8C470F4 VA: 0x8C470F4 Slot: 5
	public object get_Current() { }

	// RVA: 0x8C471A4 Offset: 0x8C471A4 VA: 0x8C471A4 Slot: 4
	public bool MoveNext() { }

	// RVA: 0x8C472AC Offset: 0x8C472AC VA: 0x8C472AC Slot: 6
	public void Reset() { }
}
