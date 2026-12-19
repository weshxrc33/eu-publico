// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
[DefaultMember("Item")]
public class SerializedList : ISerializableValue, IList, ICollection, IEnumerable // TypeDefIndex: 33656
{

	// Fields
	private List<SerializedGraph> serializedMaps; // 0x10

	// Properties
	public byte Type { get; }
	public int Count { get; }
	public SerializedGraph Item { get; }
	public bool IsFixedSize { get; }
	public bool IsReadOnly { get; }
	private object System.Collections.IList.Item { get; set; }
	public bool IsSynchronized { get; }
	public object SyncRoot { get; }

	// Methods

	// RVA: 0x5A150F4 Offset: 0x5A150F4 VA: 0x5A150F4 Slot: 4
	public byte get_Type() { }

	// RVA: 0x5A14FE8 Offset: 0x5A14FE8 VA: 0x5A14FE8 Slot: 19
	public int get_Count() { }

	// RVA: 0x5A110D8 Offset: 0x5A110D8 VA: 0x5A110D8
	public void .ctor() { }

	// RVA: 0x5A15154 Offset: 0x5A15154 VA: 0x5A15154
	public void .ctor(int capacity) { }

	[IDTag(0)]
	// RVA: 0x5A151F0 Offset: 0x5A151F0 VA: 0x5A151F0
	public void Add(SerializedGraph value) { }

	[IDTag(0)]
	// RVA: 0x5A15300 Offset: 0x5A15300 VA: 0x5A15300
	public void Insert(int index, SerializedGraph value) { }

	// RVA: 0x5A15414 Offset: 0x5A15414 VA: 0x5A15414 Slot: 17
	public void RemoveAt(int index) { }

	// RVA: 0x5A14ED4 Offset: 0x5A14ED4 VA: 0x5A14ED4
	public SerializedGraph get_Item(int index) { }

	// RVA: 0x5A15520 Offset: 0x5A15520 VA: 0x5A15520 Slot: 5
	public void Serialize(BinaryWriter writer) { }

	// RVA: 0x5A157E8 Offset: 0x5A157E8 VA: 0x5A157E8 Slot: 6
	public void Deserialize(BinaryReader reader) { }

	// RVA: 0x5A15A64 Offset: 0x5A15A64 VA: 0x5A15A64 Slot: 13
	public bool get_IsFixedSize() { }

	// RVA: 0x5A15AC0 Offset: 0x5A15AC0 VA: 0x5A15AC0 Slot: 12
	public bool get_IsReadOnly() { }

	// RVA: 0x5A15B1C Offset: 0x5A15B1C VA: 0x5A15B1C Slot: 7
	private object System.Collections.IList.get_Item(int index) { }

	// RVA: 0x5A15C38 Offset: 0x5A15C38 VA: 0x5A15C38 Slot: 8
	private void System.Collections.IList.set_Item(int index, object value) { }

	[IDTag(1)]
	// RVA: 0x5A15DA4 Offset: 0x5A15DA4 VA: 0x5A15DA4 Slot: 9
	public int Add(object value) { }

	// RVA: 0x5A15F18 Offset: 0x5A15F18 VA: 0x5A15F18 Slot: 11
	public void Clear() { }

	// RVA: 0x5A15FC8 Offset: 0x5A15FC8 VA: 0x5A15FC8 Slot: 10
	public bool Contains(object value) { }

	// RVA: 0x5A160B8 Offset: 0x5A160B8 VA: 0x5A160B8 Slot: 14
	public int IndexOf(object value) { }

	[IDTag(1)]
	// RVA: 0x5A161A8 Offset: 0x5A161A8 VA: 0x5A161A8 Slot: 15
	public void Insert(int index, object value) { }

	// RVA: 0x5A162A4 Offset: 0x5A162A4 VA: 0x5A162A4 Slot: 16
	public void Remove(object value) { }

	// RVA: 0x5A16394 Offset: 0x5A16394 VA: 0x5A16394 Slot: 18
	public void CopyTo(Array array, int index) { }

	// RVA: 0x5A1646C Offset: 0x5A1646C VA: 0x5A1646C Slot: 21
	public bool get_IsSynchronized() { }

	// RVA: 0x5A164C8 Offset: 0x5A164C8 VA: 0x5A164C8 Slot: 20
	public object get_SyncRoot() { }

	// RVA: 0x5A16528 Offset: 0x5A16528 VA: 0x5A16528 Slot: 22
	public IEnumerator GetEnumerator() { }
}
