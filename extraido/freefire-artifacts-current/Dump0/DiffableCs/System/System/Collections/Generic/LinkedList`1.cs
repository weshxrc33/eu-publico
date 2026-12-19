// Dll : System.dll
// Namespace: System.Collections.Generic
[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy]
[Serializable]
public class LinkedList<T> : ICollection<T>, IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T>, ISerializable, IDeserializationCallback // TypeDefIndex: 43284
{

	// Fields
	internal LinkedListNode<T> head; // 0x0
	internal int count; // 0x0
	internal int version; // 0x0
	private object _syncRoot; // 0x0
	private SerializationInfo _siInfo; // 0x0
	private const string VersionName = "Version";
	private const string CountName = "Count";
	private const string ValuesName = "Data";

	// Properties
	public int Count { get; }
	public LinkedListNode<T> First { get; }
	public LinkedListNode<T> Last { get; }
	private bool System.Collections.Generic.ICollection<T>.IsReadOnly { get; }
	private bool System.Collections.ICollection.IsSynchronized { get; }
	private object System.Collections.ICollection.SyncRoot { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8216FDC Offset: 0x8216FDC VA: 0x8216FDC
	|-LinkedList<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x8218D4C Offset: 0x8218D4C VA: 0x8218D4C
	|-LinkedList<object>..ctor
	|
	|-RVA: 0x821A9CC Offset: 0x821A9CC VA: 0x821A9CC
	|-LinkedList<ResourceID>..ctor
	|
	|-RVA: 0x821C5F8 Offset: 0x821C5F8 VA: 0x821C5F8
	|-LinkedList<uint>..ctor
	|
	|-RVA: 0x821E220 Offset: 0x821E220 VA: 0x821E220
	|-LinkedList<Vector2>..ctor
	|
	|-RVA: 0x821FE98 Offset: 0x821FE98 VA: 0x821FE98
	|-LinkedList<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x8223538 Offset: 0x8223538 VA: 0x8223538
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>..ctor
	*/

	// RVA: -1 Offset: -1
	protected void .ctor(SerializationInfo info, StreamingContext context) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8216FE4 Offset: 0x8216FE4 VA: 0x8216FE4
	|-LinkedList<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x8218D54 Offset: 0x8218D54 VA: 0x8218D54
	|-LinkedList<object>..ctor
	|
	|-RVA: 0x821A9D4 Offset: 0x821A9D4 VA: 0x821A9D4
	|-LinkedList<ResourceID>..ctor
	|
	|-RVA: 0x821C600 Offset: 0x821C600 VA: 0x821C600
	|-LinkedList<uint>..ctor
	|
	|-RVA: 0x821E228 Offset: 0x821E228 VA: 0x821E228
	|-LinkedList<Vector2>..ctor
	|
	|-RVA: 0x821FEA0 Offset: 0x821FEA0 VA: 0x821FEA0
	|-LinkedList<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x8223540 Offset: 0x8223540 VA: 0x8223540
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 17
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8217018 Offset: 0x8217018 VA: 0x8217018
	|-LinkedList<HMGPJFPFGNN>.get_Count
	|
	|-RVA: 0x8218D88 Offset: 0x8218D88 VA: 0x8218D88
	|-LinkedList<object>.get_Count
	|
	|-RVA: 0x821AA08 Offset: 0x821AA08 VA: 0x821AA08
	|-LinkedList<ResourceID>.get_Count
	|
	|-RVA: 0x821C634 Offset: 0x821C634 VA: 0x821C634
	|-LinkedList<uint>.get_Count
	|
	|-RVA: 0x821E25C Offset: 0x821E25C VA: 0x821E25C
	|-LinkedList<Vector2>.get_Count
	|
	|-RVA: 0x821FED4 Offset: 0x821FED4 VA: 0x821FED4
	|-LinkedList<__Il2CppFullySharedGenericType>.get_Count
	|
	|-RVA: 0x8223574 Offset: 0x8223574 VA: 0x8223574
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.get_Count
	*/

	// RVA: -1 Offset: -1
	public LinkedListNode<T> get_First() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8217020 Offset: 0x8217020 VA: 0x8217020
	|-LinkedList<HMGPJFPFGNN>.get_First
	|
	|-RVA: 0x8218D90 Offset: 0x8218D90 VA: 0x8218D90
	|-LinkedList<object>.get_First
	|
	|-RVA: 0x821AA10 Offset: 0x821AA10 VA: 0x821AA10
	|-LinkedList<ResourceID>.get_First
	|
	|-RVA: 0x821C63C Offset: 0x821C63C VA: 0x821C63C
	|-LinkedList<uint>.get_First
	|
	|-RVA: 0x821E264 Offset: 0x821E264 VA: 0x821E264
	|-LinkedList<Vector2>.get_First
	|
	|-RVA: 0x821FEDC Offset: 0x821FEDC VA: 0x821FEDC
	|-LinkedList<__Il2CppFullySharedGenericType>.get_First
	|
	|-RVA: 0x822357C Offset: 0x822357C VA: 0x822357C
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.get_First
	*/

	// RVA: -1 Offset: -1
	public LinkedListNode<T> get_Last() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8217028 Offset: 0x8217028 VA: 0x8217028
	|-LinkedList<HMGPJFPFGNN>.get_Last
	|
	|-RVA: 0x8218D98 Offset: 0x8218D98 VA: 0x8218D98
	|-LinkedList<object>.get_Last
	|
	|-RVA: 0x821AA18 Offset: 0x821AA18 VA: 0x821AA18
	|-LinkedList<ResourceID>.get_Last
	|
	|-RVA: 0x821C644 Offset: 0x821C644 VA: 0x821C644
	|-LinkedList<uint>.get_Last
	|
	|-RVA: 0x821E26C Offset: 0x821E26C VA: 0x821E26C
	|-LinkedList<Vector2>.get_Last
	|
	|-RVA: 0x821FEE4 Offset: 0x821FEE4 VA: 0x821FEE4
	|-LinkedList<__Il2CppFullySharedGenericType>.get_Last
	|
	|-RVA: 0x8223584 Offset: 0x8223584 VA: 0x8223584
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.get_Last
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8217040 Offset: 0x8217040 VA: 0x8217040
	|-LinkedList<HMGPJFPFGNN>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8218DB0 Offset: 0x8218DB0 VA: 0x8218DB0
	|-LinkedList<object>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x821AA30 Offset: 0x821AA30 VA: 0x821AA30
	|-LinkedList<ResourceID>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x821C65C Offset: 0x821C65C VA: 0x821C65C
	|-LinkedList<uint>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x821E284 Offset: 0x821E284 VA: 0x821E284
	|-LinkedList<Vector2>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x821FF48 Offset: 0x821FF48 VA: 0x821FF48
	|-LinkedList<__Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x822359C Offset: 0x822359C VA: 0x822359C
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private void System.Collections.Generic.ICollection<T>.Add(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8217048 Offset: 0x8217048 VA: 0x8217048
	|-LinkedList<HMGPJFPFGNN>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8218DB8 Offset: 0x8218DB8 VA: 0x8218DB8
	|-LinkedList<object>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x821AA38 Offset: 0x821AA38 VA: 0x821AA38
	|-LinkedList<ResourceID>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x821C664 Offset: 0x821C664 VA: 0x821C664
	|-LinkedList<uint>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x821E28C Offset: 0x821E28C VA: 0x821E28C
	|-LinkedList<Vector2>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x821FF50 Offset: 0x821FF50 VA: 0x821FF50
	|-LinkedList<__Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x82235A4 Offset: 0x82235A4 VA: 0x82235A4
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.System.Collections.Generic.ICollection<T>.Add
	*/

	// RVA: -1 Offset: -1
	public LinkedListNode<T> AddAfter(LinkedListNode<T> node, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x82170A8 Offset: 0x82170A8 VA: 0x82170A8
	|-LinkedList<HMGPJFPFGNN>.AddAfter
	|
	|-RVA: 0x8218E00 Offset: 0x8218E00 VA: 0x8218E00
	|-LinkedList<object>.AddAfter
	|
	|-RVA: 0x821AA80 Offset: 0x821AA80 VA: 0x821AA80
	|-LinkedList<ResourceID>.AddAfter
	|
	|-RVA: 0x821C6AC Offset: 0x821C6AC VA: 0x821C6AC
	|-LinkedList<uint>.AddAfter
	|
	|-RVA: 0x821E2E4 Offset: 0x821E2E4 VA: 0x821E2E4
	|-LinkedList<Vector2>.AddAfter
	|
	|-RVA: 0x82200F0 Offset: 0x82200F0 VA: 0x82200F0
	|-LinkedList<__Il2CppFullySharedGenericType>.AddAfter
	|
	|-RVA: 0x8223634 Offset: 0x8223634 VA: 0x8223634
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.AddAfter
	*/

	// RVA: -1 Offset: -1
	public LinkedListNode<T> AddBefore(LinkedListNode<T> node, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8217204 Offset: 0x8217204 VA: 0x8217204
	|-LinkedList<HMGPJFPFGNN>.AddBefore
	|
	|-RVA: 0x8218F40 Offset: 0x8218F40 VA: 0x8218F40
	|-LinkedList<object>.AddBefore
	|
	|-RVA: 0x821ABC0 Offset: 0x821ABC0 VA: 0x821ABC0
	|-LinkedList<ResourceID>.AddBefore
	|
	|-RVA: 0x821C7EC Offset: 0x821C7EC VA: 0x821C7EC
	|-LinkedList<uint>.AddBefore
	|
	|-RVA: 0x821E428 Offset: 0x821E428 VA: 0x821E428
	|-LinkedList<Vector2>.AddBefore
	|
	|-RVA: 0x82203F4 Offset: 0x82203F4 VA: 0x82203F4
	|-LinkedList<__Il2CppFullySharedGenericType>.AddBefore
	|
	|-RVA: 0x8223820 Offset: 0x8223820 VA: 0x8223820
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.AddBefore
	*/

	// RVA: -1 Offset: -1
	public LinkedListNode<T> AddFirst(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8217378 Offset: 0x8217378 VA: 0x8217378
	|-LinkedList<HMGPJFPFGNN>.AddFirst
	|
	|-RVA: 0x82190B0 Offset: 0x82190B0 VA: 0x82190B0
	|-LinkedList<object>.AddFirst
	|
	|-RVA: 0x821AD18 Offset: 0x821AD18 VA: 0x821AD18
	|-LinkedList<ResourceID>.AddFirst
	|
	|-RVA: 0x821C944 Offset: 0x821C944 VA: 0x821C944
	|-LinkedList<uint>.AddFirst
	|
	|-RVA: 0x821E584 Offset: 0x821E584 VA: 0x821E584
	|-LinkedList<Vector2>.AddFirst
	|
	|-RVA: 0x82206E0 Offset: 0x82206E0 VA: 0x82206E0
	|-LinkedList<__Il2CppFullySharedGenericType>.AddFirst
	|
	|-RVA: 0x8223A24 Offset: 0x8223A24 VA: 0x8223A24
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.AddFirst
	*/

	// RVA: -1 Offset: -1
	public void AddFirst(LinkedListNode<T> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8217504 Offset: 0x8217504 VA: 0x8217504
	|-LinkedList<HMGPJFPFGNN>.AddFirst
	|
	|-RVA: 0x8219238 Offset: 0x8219238 VA: 0x8219238
	|-LinkedList<object>.AddFirst
	|
	|-RVA: 0x821AE98 Offset: 0x821AE98 VA: 0x821AE98
	|-LinkedList<ResourceID>.AddFirst
	|
	|-RVA: 0x821CAC4 Offset: 0x821CAC4 VA: 0x821CAC4
	|-LinkedList<uint>.AddFirst
	|
	|-RVA: 0x821E6FC Offset: 0x821E6FC VA: 0x821E6FC
	|-LinkedList<Vector2>.AddFirst
	|
	|-RVA: 0x82209C0 Offset: 0x82209C0 VA: 0x82209C0
	|-LinkedList<__Il2CppFullySharedGenericType>.AddFirst
	|
	|-RVA: 0x8223C38 Offset: 0x8223C38 VA: 0x8223C38
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.AddFirst
	*/

	// RVA: -1 Offset: -1
	public LinkedListNode<T> AddLast(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x821760C Offset: 0x821760C VA: 0x821760C
	|-LinkedList<HMGPJFPFGNN>.AddLast
	|
	|-RVA: 0x8219340 Offset: 0x8219340 VA: 0x8219340
	|-LinkedList<object>.AddLast
	|
	|-RVA: 0x821AFA0 Offset: 0x821AFA0 VA: 0x821AFA0
	|-LinkedList<ResourceID>.AddLast
	|
	|-RVA: 0x821CBCC Offset: 0x821CBCC VA: 0x821CBCC
	|-LinkedList<uint>.AddLast
	|
	|-RVA: 0x821E804 Offset: 0x821E804 VA: 0x821E804
	|-LinkedList<Vector2>.AddLast
	|
	|-RVA: 0x8220B60 Offset: 0x8220B60 VA: 0x8220B60
	|-LinkedList<__Il2CppFullySharedGenericType>.AddLast
	|
	|-RVA: 0x8223D40 Offset: 0x8223D40 VA: 0x8223D40
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.AddLast
	*/

	// RVA: -1 Offset: -1
	public void AddLast(LinkedListNode<T> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8217788 Offset: 0x8217788 VA: 0x8217788
	|-LinkedList<HMGPJFPFGNN>.AddLast
	|
	|-RVA: 0x82194B8 Offset: 0x82194B8 VA: 0x82194B8
	|-LinkedList<object>.AddLast
	|
	|-RVA: 0x821B110 Offset: 0x821B110 VA: 0x821B110
	|-LinkedList<ResourceID>.AddLast
	|
	|-RVA: 0x821CD3C Offset: 0x821CD3C VA: 0x821CD3C
	|-LinkedList<uint>.AddLast
	|
	|-RVA: 0x821E96C Offset: 0x821E96C VA: 0x821E96C
	|-LinkedList<Vector2>.AddLast
	|
	|-RVA: 0x8220E2C Offset: 0x8220E2C VA: 0x8220E2C
	|-LinkedList<__Il2CppFullySharedGenericType>.AddLast
	|
	|-RVA: 0x8223F44 Offset: 0x8223F44 VA: 0x8223F44
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.AddLast
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8217880 Offset: 0x8217880 VA: 0x8217880
	|-LinkedList<HMGPJFPFGNN>.Clear
	|
	|-RVA: 0x82195B0 Offset: 0x82195B0 VA: 0x82195B0
	|-LinkedList<object>.Clear
	|
	|-RVA: 0x821B208 Offset: 0x821B208 VA: 0x821B208
	|-LinkedList<ResourceID>.Clear
	|
	|-RVA: 0x821CE34 Offset: 0x821CE34 VA: 0x821CE34
	|-LinkedList<uint>.Clear
	|
	|-RVA: 0x821EA64 Offset: 0x821EA64 VA: 0x821EA64
	|-LinkedList<Vector2>.Clear
	|
	|-RVA: 0x8220FB8 Offset: 0x8220FB8 VA: 0x8220FB8
	|-LinkedList<__Il2CppFullySharedGenericType>.Clear
	|
	|-RVA: 0x822403C Offset: 0x822403C VA: 0x822403C
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public bool Contains(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8217984 Offset: 0x8217984 VA: 0x8217984
	|-LinkedList<HMGPJFPFGNN>.Contains
	|
	|-RVA: 0x82196B4 Offset: 0x82196B4 VA: 0x82196B4
	|-LinkedList<object>.Contains
	|
	|-RVA: 0x821B30C Offset: 0x821B30C VA: 0x821B30C
	|-LinkedList<ResourceID>.Contains
	|
	|-RVA: 0x821CF38 Offset: 0x821CF38 VA: 0x821CF38
	|-LinkedList<uint>.Contains
	|
	|-RVA: 0x821EB68 Offset: 0x821EB68 VA: 0x821EB68
	|-LinkedList<Vector2>.Contains
	|
	|-RVA: 0x82210C4 Offset: 0x82210C4 VA: 0x82210C4
	|-LinkedList<__Il2CppFullySharedGenericType>.Contains
	|
	|-RVA: 0x8224140 Offset: 0x8224140 VA: 0x8224140
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public void CopyTo(T[] array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x82179EC Offset: 0x82179EC VA: 0x82179EC
	|-LinkedList<HMGPJFPFGNN>.CopyTo
	|
	|-RVA: 0x8219708 Offset: 0x8219708 VA: 0x8219708
	|-LinkedList<object>.CopyTo
	|
	|-RVA: 0x821B360 Offset: 0x821B360 VA: 0x821B360
	|-LinkedList<ResourceID>.CopyTo
	|
	|-RVA: 0x821CF8C Offset: 0x821CF8C VA: 0x821CF8C
	|-LinkedList<uint>.CopyTo
	|
	|-RVA: 0x821EBCC Offset: 0x821EBCC VA: 0x821EBCC
	|-LinkedList<Vector2>.CopyTo
	|
	|-RVA: 0x8221270 Offset: 0x8221270 VA: 0x8221270
	|-LinkedList<__Il2CppFullySharedGenericType>.CopyTo
	|
	|-RVA: 0x82241D8 Offset: 0x82241D8 VA: 0x82241D8
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.CopyTo
	*/

	// RVA: -1 Offset: -1
	public LinkedListNode<T> Find(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8217BE8 Offset: 0x8217BE8 VA: 0x8217BE8
	|-LinkedList<HMGPJFPFGNN>.Find
	|
	|-RVA: 0x8219904 Offset: 0x8219904 VA: 0x8219904
	|-LinkedList<object>.Find
	|
	|-RVA: 0x821B550 Offset: 0x821B550 VA: 0x821B550
	|-LinkedList<ResourceID>.Find
	|
	|-RVA: 0x821D17C Offset: 0x821D17C VA: 0x821D17C
	|-LinkedList<uint>.Find
	|
	|-RVA: 0x821EDBC Offset: 0x821EDBC VA: 0x821EDBC
	|-LinkedList<Vector2>.Find
	|
	|-RVA: 0x822160C Offset: 0x822160C VA: 0x822160C
	|-LinkedList<__Il2CppFullySharedGenericType>.Find
	|
	|-RVA: 0x82243F0 Offset: 0x82243F0 VA: 0x82243F0
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.Find
	*/

	// RVA: -1 Offset: -1
	public LinkedList.Enumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8217CD0 Offset: 0x8217CD0 VA: 0x8217CD0
	|-LinkedList<HMGPJFPFGNN>.GetEnumerator
	|
	|-RVA: 0x82199E4 Offset: 0x82199E4 VA: 0x82199E4
	|-LinkedList<object>.GetEnumerator
	|
	|-RVA: 0x821B5FC Offset: 0x821B5FC VA: 0x821B5FC
	|-LinkedList<ResourceID>.GetEnumerator
	|
	|-RVA: 0x821D224 Offset: 0x821D224 VA: 0x821D224
	|-LinkedList<uint>.GetEnumerator
	|
	|-RVA: 0x821EE78 Offset: 0x821EE78 VA: 0x821EE78
	|-LinkedList<Vector2>.GetEnumerator
	|
	|-RVA: 0x82219F8 Offset: 0x82219F8 VA: 0x82219F8
	|-LinkedList<__Il2CppFullySharedGenericType>.GetEnumerator
	|
	|-RVA: 0x82245BC Offset: 0x82245BC VA: 0x82245BC
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 11
	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8217D24 Offset: 0x8217D24 VA: 0x8217D24
	|-LinkedList<HMGPJFPFGNN>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8219A34 Offset: 0x8219A34 VA: 0x8219A34
	|-LinkedList<object>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x821B648 Offset: 0x821B648 VA: 0x821B648
	|-LinkedList<ResourceID>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x821D270 Offset: 0x821D270 VA: 0x821D270
	|-LinkedList<uint>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x821EEC4 Offset: 0x821EEC4 VA: 0x821EEC4
	|-LinkedList<Vector2>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8221AE0 Offset: 0x8221AE0 VA: 0x8221AE0
	|-LinkedList<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8224628 Offset: 0x8224628 VA: 0x8224628
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public bool Remove(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8217DE0 Offset: 0x8217DE0 VA: 0x8217DE0
	|-LinkedList<HMGPJFPFGNN>.Remove
	|
	|-RVA: 0x8219AE4 Offset: 0x8219AE4 VA: 0x8219AE4
	|-LinkedList<object>.Remove
	|
	|-RVA: 0x821B6EC Offset: 0x821B6EC VA: 0x821B6EC
	|-LinkedList<ResourceID>.Remove
	|
	|-RVA: 0x821D314 Offset: 0x821D314 VA: 0x821D314
	|-LinkedList<uint>.Remove
	|
	|-RVA: 0x821EF68 Offset: 0x821EF68 VA: 0x821EF68
	|-LinkedList<Vector2>.Remove
	|
	|-RVA: 0x8221C00 Offset: 0x8221C00 VA: 0x8221C00
	|-LinkedList<__Il2CppFullySharedGenericType>.Remove
	|
	|-RVA: 0x8224700 Offset: 0x8224700 VA: 0x8224700
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.Remove
	*/

	// RVA: -1 Offset: -1
	public void Remove(LinkedListNode<T> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8217E80 Offset: 0x8217E80 VA: 0x8217E80
	|-LinkedList<HMGPJFPFGNN>.Remove
	|
	|-RVA: 0x8219B70 Offset: 0x8219B70 VA: 0x8219B70
	|-LinkedList<object>.Remove
	|
	|-RVA: 0x821B778 Offset: 0x821B778 VA: 0x821B778
	|-LinkedList<ResourceID>.Remove
	|
	|-RVA: 0x821D3A0 Offset: 0x821D3A0 VA: 0x821D3A0
	|-LinkedList<uint>.Remove
	|
	|-RVA: 0x821F004 Offset: 0x821F004 VA: 0x821F004
	|-LinkedList<Vector2>.Remove
	|
	|-RVA: 0x8221E04 Offset: 0x8221E04 VA: 0x8221E04
	|-LinkedList<__Il2CppFullySharedGenericType>.Remove
	|
	|-RVA: 0x82247D0 Offset: 0x82247D0 VA: 0x82247D0
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.Remove
	*/

	// RVA: -1 Offset: -1
	public void RemoveFirst() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8217EF8 Offset: 0x8217EF8 VA: 0x8217EF8
	|-LinkedList<HMGPJFPFGNN>.RemoveFirst
	|
	|-RVA: 0x8219BE8 Offset: 0x8219BE8 VA: 0x8219BE8
	|-LinkedList<object>.RemoveFirst
	|
	|-RVA: 0x821B7F0 Offset: 0x821B7F0 VA: 0x821B7F0
	|-LinkedList<ResourceID>.RemoveFirst
	|
	|-RVA: 0x821D418 Offset: 0x821D418 VA: 0x821D418
	|-LinkedList<uint>.RemoveFirst
	|
	|-RVA: 0x821F07C Offset: 0x821F07C VA: 0x821F07C
	|-LinkedList<Vector2>.RemoveFirst
	|
	|-RVA: 0x8221EE4 Offset: 0x8221EE4 VA: 0x8221EE4
	|-LinkedList<__Il2CppFullySharedGenericType>.RemoveFirst
	|
	|-RVA: 0x8224848 Offset: 0x8224848 VA: 0x8224848
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.RemoveFirst
	*/

	// RVA: -1 Offset: -1
	public void RemoveLast() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8217F84 Offset: 0x8217F84 VA: 0x8217F84
	|-LinkedList<HMGPJFPFGNN>.RemoveLast
	|
	|-RVA: 0x8219C74 Offset: 0x8219C74 VA: 0x8219C74
	|-LinkedList<object>.RemoveLast
	|
	|-RVA: 0x821B87C Offset: 0x821B87C VA: 0x821B87C
	|-LinkedList<ResourceID>.RemoveLast
	|
	|-RVA: 0x821D4A4 Offset: 0x821D4A4 VA: 0x821D4A4
	|-LinkedList<uint>.RemoveLast
	|
	|-RVA: 0x821F108 Offset: 0x821F108 VA: 0x821F108
	|-LinkedList<Vector2>.RemoveLast
	|
	|-RVA: 0x8221FB0 Offset: 0x8221FB0 VA: 0x8221FB0
	|-LinkedList<__Il2CppFullySharedGenericType>.RemoveLast
	|
	|-RVA: 0x82248D4 Offset: 0x82248D4 VA: 0x82248D4
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.RemoveLast
	*/

	// RVA: -1 Offset: -1 Slot: 20
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8218014 Offset: 0x8218014 VA: 0x8218014
	|-LinkedList<HMGPJFPFGNN>.GetObjectData
	|
	|-RVA: 0x8219D04 Offset: 0x8219D04 VA: 0x8219D04
	|-LinkedList<object>.GetObjectData
	|
	|-RVA: 0x821B90C Offset: 0x821B90C VA: 0x821B90C
	|-LinkedList<ResourceID>.GetObjectData
	|
	|-RVA: 0x821D534 Offset: 0x821D534 VA: 0x821D534
	|-LinkedList<uint>.GetObjectData
	|
	|-RVA: 0x821F198 Offset: 0x821F198 VA: 0x821F198
	|-LinkedList<Vector2>.GetObjectData
	|
	|-RVA: 0x82220B0 Offset: 0x82220B0 VA: 0x82220B0
	|-LinkedList<__Il2CppFullySharedGenericType>.GetObjectData
	|
	|-RVA: 0x8224964 Offset: 0x8224964 VA: 0x8224964
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.GetObjectData
	*/

	// RVA: -1 Offset: -1 Slot: 21
	public virtual void OnDeserialization(object sender) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x82181EC Offset: 0x82181EC VA: 0x82181EC
	|-LinkedList<HMGPJFPFGNN>.OnDeserialization
	|
	|-RVA: 0x8219EDC Offset: 0x8219EDC VA: 0x8219EDC
	|-LinkedList<object>.OnDeserialization
	|
	|-RVA: 0x821BAE4 Offset: 0x821BAE4 VA: 0x821BAE4
	|-LinkedList<ResourceID>.OnDeserialization
	|
	|-RVA: 0x821D70C Offset: 0x821D70C VA: 0x821D70C
	|-LinkedList<uint>.OnDeserialization
	|
	|-RVA: 0x821F370 Offset: 0x821F370 VA: 0x821F370
	|-LinkedList<Vector2>.OnDeserialization
	|
	|-RVA: 0x82222B4 Offset: 0x82222B4 VA: 0x82222B4
	|-LinkedList<__Il2CppFullySharedGenericType>.OnDeserialization
	|
	|-RVA: 0x8224B3C Offset: 0x8224B3C VA: 0x8224B3C
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.OnDeserialization
	*/

	// RVA: -1 Offset: -1
	private void InternalInsertNodeBefore(LinkedListNode<T> node, LinkedListNode<T> newNode) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x82184A4 Offset: 0x82184A4 VA: 0x82184A4
	|-LinkedList<HMGPJFPFGNN>.InternalInsertNodeBefore
	|
	|-RVA: 0x821A168 Offset: 0x821A168 VA: 0x821A168
	|-LinkedList<object>.InternalInsertNodeBefore
	|
	|-RVA: 0x821BD70 Offset: 0x821BD70 VA: 0x821BD70
	|-LinkedList<ResourceID>.InternalInsertNodeBefore
	|
	|-RVA: 0x821D998 Offset: 0x821D998 VA: 0x821D998
	|-LinkedList<uint>.InternalInsertNodeBefore
	|
	|-RVA: 0x821F610 Offset: 0x821F610 VA: 0x821F610
	|-LinkedList<Vector2>.InternalInsertNodeBefore
	|
	|-RVA: 0x8222640 Offset: 0x8222640 VA: 0x8222640
	|-LinkedList<__Il2CppFullySharedGenericType>.InternalInsertNodeBefore
	|
	|-RVA: 0x8224E54 Offset: 0x8224E54 VA: 0x8224E54
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.InternalInsertNodeBefore
	*/

	// RVA: -1 Offset: -1
	private void InternalInsertNodeToEmptyList(LinkedListNode<T> newNode) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x821852C Offset: 0x821852C VA: 0x821852C
	|-LinkedList<HMGPJFPFGNN>.InternalInsertNodeToEmptyList
	|
	|-RVA: 0x821A1F0 Offset: 0x821A1F0 VA: 0x821A1F0
	|-LinkedList<object>.InternalInsertNodeToEmptyList
	|
	|-RVA: 0x821BDF8 Offset: 0x821BDF8 VA: 0x821BDF8
	|-LinkedList<ResourceID>.InternalInsertNodeToEmptyList
	|
	|-RVA: 0x821DA20 Offset: 0x821DA20 VA: 0x821DA20
	|-LinkedList<uint>.InternalInsertNodeToEmptyList
	|
	|-RVA: 0x821F698 Offset: 0x821F698 VA: 0x821F698
	|-LinkedList<Vector2>.InternalInsertNodeToEmptyList
	|
	|-RVA: 0x8222840 Offset: 0x8222840 VA: 0x8222840
	|-LinkedList<__Il2CppFullySharedGenericType>.InternalInsertNodeToEmptyList
	|
	|-RVA: 0x8224EDC Offset: 0x8224EDC VA: 0x8224EDC
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.InternalInsertNodeToEmptyList
	*/

	// RVA: -1 Offset: -1
	internal void InternalRemoveNode(LinkedListNode<T> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8218590 Offset: 0x8218590 VA: 0x8218590
	|-LinkedList<HMGPJFPFGNN>.InternalRemoveNode
	|
	|-RVA: 0x821A254 Offset: 0x821A254 VA: 0x821A254
	|-LinkedList<object>.InternalRemoveNode
	|
	|-RVA: 0x821BE5C Offset: 0x821BE5C VA: 0x821BE5C
	|-LinkedList<ResourceID>.InternalRemoveNode
	|
	|-RVA: 0x821DA84 Offset: 0x821DA84 VA: 0x821DA84
	|-LinkedList<uint>.InternalRemoveNode
	|
	|-RVA: 0x821F6FC Offset: 0x821F6FC VA: 0x821F6FC
	|-LinkedList<Vector2>.InternalRemoveNode
	|
	|-RVA: 0x8222934 Offset: 0x8222934 VA: 0x8222934
	|-LinkedList<__Il2CppFullySharedGenericType>.InternalRemoveNode
	|
	|-RVA: 0x8224F40 Offset: 0x8224F40 VA: 0x8224F40
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.InternalRemoveNode
	*/

	// RVA: -1 Offset: -1
	internal void ValidateNewNode(LinkedListNode<T> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8218680 Offset: 0x8218680 VA: 0x8218680
	|-LinkedList<HMGPJFPFGNN>.ValidateNewNode
	|
	|-RVA: 0x821A344 Offset: 0x821A344 VA: 0x821A344
	|-LinkedList<object>.ValidateNewNode
	|
	|-RVA: 0x821BF4C Offset: 0x821BF4C VA: 0x821BF4C
	|-LinkedList<ResourceID>.ValidateNewNode
	|
	|-RVA: 0x821DB74 Offset: 0x821DB74 VA: 0x821DB74
	|-LinkedList<uint>.ValidateNewNode
	|
	|-RVA: 0x821F7EC Offset: 0x821F7EC VA: 0x821F7EC
	|-LinkedList<Vector2>.ValidateNewNode
	|
	|-RVA: 0x8222BE8 Offset: 0x8222BE8 VA: 0x8222BE8
	|-LinkedList<__Il2CppFullySharedGenericType>.ValidateNewNode
	|
	|-RVA: 0x8225030 Offset: 0x8225030 VA: 0x8225030
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.ValidateNewNode
	*/

	// RVA: -1 Offset: -1
	internal void ValidateNode(LinkedListNode<T> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8218724 Offset: 0x8218724 VA: 0x8218724
	|-LinkedList<HMGPJFPFGNN>.ValidateNode
	|
	|-RVA: 0x821A3E8 Offset: 0x821A3E8 VA: 0x821A3E8
	|-LinkedList<object>.ValidateNode
	|
	|-RVA: 0x821BFF0 Offset: 0x821BFF0 VA: 0x821BFF0
	|-LinkedList<ResourceID>.ValidateNode
	|
	|-RVA: 0x821DC18 Offset: 0x821DC18 VA: 0x821DC18
	|-LinkedList<uint>.ValidateNode
	|
	|-RVA: 0x821F890 Offset: 0x821F890 VA: 0x821F890
	|-LinkedList<Vector2>.ValidateNode
	|
	|-RVA: 0x8222CC0 Offset: 0x8222CC0 VA: 0x8222CC0
	|-LinkedList<__Il2CppFullySharedGenericType>.ValidateNode
	|
	|-RVA: 0x82250D4 Offset: 0x82250D4 VA: 0x82250D4
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.ValidateNode
	*/

	// RVA: -1 Offset: -1 Slot: 16
	private bool System.Collections.ICollection.get_IsSynchronized() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x82187CC Offset: 0x82187CC VA: 0x82187CC
	|-LinkedList<HMGPJFPFGNN>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x821A490 Offset: 0x821A490 VA: 0x821A490
	|-LinkedList<object>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x821C098 Offset: 0x821C098 VA: 0x821C098
	|-LinkedList<ResourceID>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x821DCC0 Offset: 0x821DCC0 VA: 0x821DCC0
	|-LinkedList<uint>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x821F938 Offset: 0x821F938 VA: 0x821F938
	|-LinkedList<Vector2>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8222DA0 Offset: 0x8222DA0 VA: 0x8222DA0
	|-LinkedList<__Il2CppFullySharedGenericType>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x822517C Offset: 0x822517C VA: 0x822517C
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.System.Collections.ICollection.get_IsSynchronized
	*/

	// RVA: -1 Offset: -1 Slot: 15
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x82187D4 Offset: 0x82187D4 VA: 0x82187D4
	|-LinkedList<HMGPJFPFGNN>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x821A498 Offset: 0x821A498 VA: 0x821A498
	|-LinkedList<object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x821C0A0 Offset: 0x821C0A0 VA: 0x821C0A0
	|-LinkedList<ResourceID>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x821DCC8 Offset: 0x821DCC8 VA: 0x821DCC8
	|-LinkedList<uint>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x821F940 Offset: 0x821F940 VA: 0x821F940
	|-LinkedList<Vector2>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8222DA8 Offset: 0x8222DA8 VA: 0x8222DA8
	|-LinkedList<__Il2CppFullySharedGenericType>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8225184 Offset: 0x8225184 VA: 0x8225184
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.System.Collections.ICollection.get_SyncRoot
	*/

	// RVA: -1 Offset: -1 Slot: 13
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x821885C Offset: 0x821885C VA: 0x821885C
	|-LinkedList<HMGPJFPFGNN>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x821A520 Offset: 0x821A520 VA: 0x821A520
	|-LinkedList<object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x821C128 Offset: 0x821C128 VA: 0x821C128
	|-LinkedList<ResourceID>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x821DD50 Offset: 0x821DD50 VA: 0x821DD50
	|-LinkedList<uint>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x821F9C8 Offset: 0x821F9C8 VA: 0x821F9C8
	|-LinkedList<Vector2>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8222E30 Offset: 0x8222E30 VA: 0x8222E30
	|-LinkedList<__Il2CppFullySharedGenericType>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x822520C Offset: 0x822520C VA: 0x822520C
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 12
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8218C90 Offset: 0x8218C90 VA: 0x8218C90
	|-LinkedList<HMGPJFPFGNN>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x821A91C Offset: 0x821A91C VA: 0x821A91C
	|-LinkedList<object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x821C554 Offset: 0x821C554 VA: 0x821C554
	|-LinkedList<ResourceID>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x821E17C Offset: 0x821E17C VA: 0x821E17C
	|-LinkedList<uint>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x821FDF4 Offset: 0x821FDF4 VA: 0x821FDF4
	|-LinkedList<Vector2>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8223418 Offset: 0x8223418 VA: 0x8223418
	|-LinkedList<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x82256CC Offset: 0x82256CC VA: 0x82256CC
	|-LinkedList<AdminAbuseChatHistoryFeed.LayoutKey>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Dll : System.dll
// Namespace: 
[Serializable]
public struct Enumerator<T> : IEnumerator<T>, IDisposable, IEnumerator, ISerializable, IDeserializationCallback // TypeDefIndex: 43283
{

	// Fields
	private LinkedList<T> _list; // 0x0
	private LinkedListNode<T> _node; // 0x0
	private int _version; // 0x0
	private T _current; // 0x0
	private int _index; // 0x0

	// Properties
	public T Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(LinkedList<T> list) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE57BC Offset: 0x7EE57BC VA: 0x7EE57BC
	|-LinkedList.Enumerator<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x7EED504 Offset: 0x7EED504 VA: 0x7EED504
	|-LinkedList.Enumerator<object>..ctor
	|
	|-RVA: 0x7EF1D80 Offset: 0x7EF1D80 VA: 0x7EF1D80
	|-LinkedList.Enumerator<ResourceID>..ctor
	|
	|-RVA: 0x7EF71E4 Offset: 0x7EF71E4 VA: 0x7EF71E4
	|-LinkedList.Enumerator<uint>..ctor
	|
	|-RVA: 0x7EF9550 Offset: 0x7EF9550 VA: 0x7EF9550
	|-LinkedList.Enumerator<Vector2>..ctor
	|
	|-RVA: 0x7F00FD0 Offset: 0x7F00FD0 VA: 0x7F00FD0
	|-LinkedList.Enumerator<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x7F0852C Offset: 0x7F0852C VA: 0x7F0852C
	|-LinkedList.Enumerator<AdminAbuseChatHistoryFeed.LayoutKey>..ctor
	*/

	// RVA: -1 Offset: -1
	private void .ctor(SerializationInfo info, StreamingContext context) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE5864 Offset: 0x7EE5864 VA: 0x7EE5864
	|-LinkedList.Enumerator<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x7EED5A4 Offset: 0x7EED5A4 VA: 0x7EED5A4
	|-LinkedList.Enumerator<object>..ctor
	|
	|-RVA: 0x7EF1E18 Offset: 0x7EF1E18 VA: 0x7EF1E18
	|-LinkedList.Enumerator<ResourceID>..ctor
	|
	|-RVA: 0x7EF727C Offset: 0x7EF727C VA: 0x7EF727C
	|-LinkedList.Enumerator<uint>..ctor
	|
	|-RVA: 0x7EF95F0 Offset: 0x7EF95F0 VA: 0x7EF95F0
	|-LinkedList.Enumerator<Vector2>..ctor
	|
	|-RVA: 0x7F01244 Offset: 0x7F01244 VA: 0x7F01244
	|-LinkedList.Enumerator<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x7F08608 Offset: 0x7F08608 VA: 0x7F08608
	|-LinkedList.Enumerator<AdminAbuseChatHistoryFeed.LayoutKey>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE58D4 Offset: 0x7EE58D4 VA: 0x7EE58D4
	|-LinkedList.Enumerator<HMGPJFPFGNN>.get_Current
	|
	|-RVA: 0x7EED614 Offset: 0x7EED614 VA: 0x7EED614
	|-LinkedList.Enumerator<object>.get_Current
	|
	|-RVA: 0x7EF1E88 Offset: 0x7EF1E88 VA: 0x7EF1E88
	|-LinkedList.Enumerator<ResourceID>.get_Current
	|
	|-RVA: 0x7EF72EC Offset: 0x7EF72EC VA: 0x7EF72EC
	|-LinkedList.Enumerator<uint>.get_Current
	|
	|-RVA: 0x7EF9660 Offset: 0x7EF9660 VA: 0x7EF9660
	|-LinkedList.Enumerator<Vector2>.get_Current
	|
	|-RVA: 0x7F012B4 Offset: 0x7F012B4 VA: 0x7F012B4
	|-LinkedList.Enumerator<__Il2CppFullySharedGenericType>.get_Current
	|
	|-RVA: 0x7F08678 Offset: 0x7F08678 VA: 0x7F08678
	|-LinkedList.Enumerator<AdminAbuseChatHistoryFeed.LayoutKey>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE58FC Offset: 0x7EE58FC VA: 0x7EE58FC
	|-LinkedList.Enumerator<HMGPJFPFGNN>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EED624 Offset: 0x7EED624 VA: 0x7EED624
	|-LinkedList.Enumerator<object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF1E98 Offset: 0x7EF1E98 VA: 0x7EF1E98
	|-LinkedList.Enumerator<ResourceID>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF72FC Offset: 0x7EF72FC VA: 0x7EF72FC
	|-LinkedList.Enumerator<uint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF9670 Offset: 0x7EF9670 VA: 0x7EF9670
	|-LinkedList.Enumerator<Vector2>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F0146C Offset: 0x7F0146C VA: 0x7F0146C
	|-LinkedList.Enumerator<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F08738 Offset: 0x7F08738 VA: 0x7F08738
	|-LinkedList.Enumerator<AdminAbuseChatHistoryFeed.LayoutKey>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE5A1C Offset: 0x7EE5A1C VA: 0x7EE5A1C
	|-LinkedList.Enumerator<HMGPJFPFGNN>.MoveNext
	|
	|-RVA: 0x7EED6FC Offset: 0x7EED6FC VA: 0x7EED6FC
	|-LinkedList.Enumerator<object>.MoveNext
	|
	|-RVA: 0x7EF1FB4 Offset: 0x7EF1FB4 VA: 0x7EF1FB4
	|-LinkedList.Enumerator<ResourceID>.MoveNext
	|
	|-RVA: 0x7EF7418 Offset: 0x7EF7418 VA: 0x7EF7418
	|-LinkedList.Enumerator<uint>.MoveNext
	|
	|-RVA: 0x7EF978C Offset: 0x7EF978C VA: 0x7EF978C
	|-LinkedList.Enumerator<Vector2>.MoveNext
	|
	|-RVA: 0x7F017B8 Offset: 0x7F017B8 VA: 0x7F017B8
	|-LinkedList.Enumerator<__Il2CppFullySharedGenericType>.MoveNext
	|
	|-RVA: 0x7F088B0 Offset: 0x7F088B0 VA: 0x7F088B0
	|-LinkedList.Enumerator<AdminAbuseChatHistoryFeed.LayoutKey>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE5B70 Offset: 0x7EE5B70 VA: 0x7EE5B70
	|-LinkedList.Enumerator<HMGPJFPFGNN>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EED85C Offset: 0x7EED85C VA: 0x7EED85C
	|-LinkedList.Enumerator<object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF2100 Offset: 0x7EF2100 VA: 0x7EF2100
	|-LinkedList.Enumerator<ResourceID>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF7560 Offset: 0x7EF7560 VA: 0x7EF7560
	|-LinkedList.Enumerator<uint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF98D8 Offset: 0x7EF98D8 VA: 0x7EF98D8
	|-LinkedList.Enumerator<Vector2>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F01E94 Offset: 0x7F01E94 VA: 0x7F01E94
	|-LinkedList.Enumerator<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F08A18 Offset: 0x7F08A18 VA: 0x7F08A18
	|-LinkedList.Enumerator<AdminAbuseChatHistoryFeed.LayoutKey>.System.Collections.IEnumerator.Reset
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE5C0C Offset: 0x7EE5C0C VA: 0x7EE5C0C
	|-LinkedList.Enumerator<HMGPJFPFGNN>.Dispose
	|
	|-RVA: 0x7EED8F4 Offset: 0x7EED8F4 VA: 0x7EED8F4
	|-LinkedList.Enumerator<object>.Dispose
	|
	|-RVA: 0x7EF2198 Offset: 0x7EF2198 VA: 0x7EF2198
	|-LinkedList.Enumerator<ResourceID>.Dispose
	|
	|-RVA: 0x7EF75F8 Offset: 0x7EF75F8 VA: 0x7EF75F8
	|-LinkedList.Enumerator<uint>.Dispose
	|
	|-RVA: 0x7EF9970 Offset: 0x7EF9970 VA: 0x7EF9970
	|-LinkedList.Enumerator<Vector2>.Dispose
	|
	|-RVA: 0x7F02194 Offset: 0x7F02194 VA: 0x7F02194
	|-LinkedList.Enumerator<__Il2CppFullySharedGenericType>.Dispose
	|
	|-RVA: 0x7F08AEC Offset: 0x7F08AEC VA: 0x7F08AEC
	|-LinkedList.Enumerator<AdminAbuseChatHistoryFeed.LayoutKey>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 9
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE5C14 Offset: 0x7EE5C14 VA: 0x7EE5C14
	|-LinkedList.Enumerator<HMGPJFPFGNN>.System.Runtime.Serialization.ISerializable.GetObjectData
	|
	|-RVA: 0x7EED8FC Offset: 0x7EED8FC VA: 0x7EED8FC
	|-LinkedList.Enumerator<object>.System.Runtime.Serialization.ISerializable.GetObjectData
	|
	|-RVA: 0x7EF21A0 Offset: 0x7EF21A0 VA: 0x7EF21A0
	|-LinkedList.Enumerator<ResourceID>.System.Runtime.Serialization.ISerializable.GetObjectData
	|
	|-RVA: 0x7EF7600 Offset: 0x7EF7600 VA: 0x7EF7600
	|-LinkedList.Enumerator<uint>.System.Runtime.Serialization.ISerializable.GetObjectData
	|
	|-RVA: 0x7EF9978 Offset: 0x7EF9978 VA: 0x7EF9978
	|-LinkedList.Enumerator<Vector2>.System.Runtime.Serialization.ISerializable.GetObjectData
	|
	|-RVA: 0x7F0219C Offset: 0x7F0219C VA: 0x7F0219C
	|-LinkedList.Enumerator<__Il2CppFullySharedGenericType>.System.Runtime.Serialization.ISerializable.GetObjectData
	|
	|-RVA: 0x7F08AF4 Offset: 0x7F08AF4 VA: 0x7F08AF4
	|-LinkedList.Enumerator<AdminAbuseChatHistoryFeed.LayoutKey>.System.Runtime.Serialization.ISerializable.GetObjectData
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE5C84 Offset: 0x7EE5C84 VA: 0x7EE5C84
	|-LinkedList.Enumerator<HMGPJFPFGNN>.System.Runtime.Serialization.IDeserializationCallback.OnDeserialization
	|
	|-RVA: 0x7EED96C Offset: 0x7EED96C VA: 0x7EED96C
	|-LinkedList.Enumerator<object>.System.Runtime.Serialization.IDeserializationCallback.OnDeserialization
	|
	|-RVA: 0x7EF2210 Offset: 0x7EF2210 VA: 0x7EF2210
	|-LinkedList.Enumerator<ResourceID>.System.Runtime.Serialization.IDeserializationCallback.OnDeserialization
	|
	|-RVA: 0x7EF7670 Offset: 0x7EF7670 VA: 0x7EF7670
	|-LinkedList.Enumerator<uint>.System.Runtime.Serialization.IDeserializationCallback.OnDeserialization
	|
	|-RVA: 0x7EF99E8 Offset: 0x7EF99E8 VA: 0x7EF99E8
	|-LinkedList.Enumerator<Vector2>.System.Runtime.Serialization.IDeserializationCallback.OnDeserialization
	|
	|-RVA: 0x7F0220C Offset: 0x7F0220C VA: 0x7F0220C
	|-LinkedList.Enumerator<__Il2CppFullySharedGenericType>.System.Runtime.Serialization.IDeserializationCallback.OnDeserialization
	|
	|-RVA: 0x7F08B64 Offset: 0x7F08B64 VA: 0x7F08B64
	|-LinkedList.Enumerator<AdminAbuseChatHistoryFeed.LayoutKey>.System.Runtime.Serialization.IDeserializationCallback.OnDeserialization
	*/
}
