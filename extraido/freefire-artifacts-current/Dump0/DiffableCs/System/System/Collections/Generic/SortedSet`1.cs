// Dll : System.dll
// Namespace: System.Collections.Generic
[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy]
[Serializable]
public class SortedSet<T> : ISet<T>, ICollection<T>, IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T>, ISerializable, IDeserializationCallback // TypeDefIndex: 43310
{

	// Fields
	private SortedSet.Node<T> root; // 0x0
	private IComparer<T> comparer; // 0x0
	private int count; // 0x0
	private int version; // 0x0
	private object _syncRoot; // 0x0
	private SerializationInfo siInfo; // 0x0
	private const string ComparerName = "Comparer";
	private const string CountName = "Count";
	private const string ItemsName = "Items";
	private const string VersionName = "Version";
	private const string TreeName = "Tree";
	private const string NodeValueName = "Item";
	private const string EnumStartName = "EnumStarted";
	private const string ReverseName = "Reverse";
	private const string EnumVersionName = "EnumVersion";
	private const string MinName = "Min";
	private const string MaxName = "Max";
	private const string LowerBoundActiveName = "lBoundActive";
	private const string UpperBoundActiveName = "uBoundActive";
	internal const int StackAllocThreshold = 100;

	// Properties
	public int Count { get; }
	private bool System.Collections.Generic.ICollection<T>.IsReadOnly { get; }
	private bool System.Collections.ICollection.IsSynchronized { get; }
	private object System.Collections.ICollection.SyncRoot { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E6844 Offset: 0x85E6844 VA: 0x85E6844
	|-SortedSet<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x85E9444 Offset: 0x85E9444 VA: 0x85E9444
	|-SortedSet<KeyValuePair<uint, bool>>..ctor
	|
	|-RVA: 0x85EBFE0 Offset: 0x85EBFE0 VA: 0x85EBFE0
	|-SortedSet<KeyValuePair<uint, object>>..ctor
	|
	|-RVA: 0x85EEBE0 Offset: 0x85EEBE0 VA: 0x85EEBE0
	|-SortedSet<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(IComparer<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E6898 Offset: 0x85E6898 VA: 0x85E6898
	|-SortedSet<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x85E9498 Offset: 0x85E9498 VA: 0x85E9498
	|-SortedSet<KeyValuePair<uint, bool>>..ctor
	|
	|-RVA: 0x85EC034 Offset: 0x85EC034 VA: 0x85EC034
	|-SortedSet<KeyValuePair<uint, object>>..ctor
	|
	|-RVA: 0x85EEC64 Offset: 0x85EEC64 VA: 0x85EEC64
	|-SortedSet<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	protected void .ctor(SerializationInfo info, StreamingContext context) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E6908 Offset: 0x85E6908 VA: 0x85E6908
	|-SortedSet<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x85E9508 Offset: 0x85E9508 VA: 0x85E9508
	|-SortedSet<KeyValuePair<uint, bool>>..ctor
	|
	|-RVA: 0x85EC0A4 Offset: 0x85EC0A4 VA: 0x85EC0A4
	|-SortedSet<KeyValuePair<uint, object>>..ctor
	|
	|-RVA: 0x85EED04 Offset: 0x85EED04 VA: 0x85EED04
	|-SortedSet<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 20
	internal virtual bool InOrderTreeWalk(TreeWalkPredicate<T> action) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E693C Offset: 0x85E693C VA: 0x85E693C
	|-SortedSet<KeyValuePair<object, object>>.InOrderTreeWalk
	|
	|-RVA: 0x85E953C Offset: 0x85E953C VA: 0x85E953C
	|-SortedSet<KeyValuePair<uint, bool>>.InOrderTreeWalk
	|
	|-RVA: 0x85EC0D8 Offset: 0x85EC0D8 VA: 0x85EC0D8
	|-SortedSet<KeyValuePair<uint, object>>.InOrderTreeWalk
	|
	|-RVA: 0x85EED38 Offset: 0x85EED38 VA: 0x85EED38
	|-SortedSet<__Il2CppFullySharedGenericType>.InOrderTreeWalk
	*/

	// RVA: -1 Offset: -1 Slot: 17
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E6C60 Offset: 0x85E6C60 VA: 0x85E6C60
	|-SortedSet<KeyValuePair<object, object>>.get_Count
	|
	|-RVA: 0x85E9860 Offset: 0x85E9860 VA: 0x85E9860
	|-SortedSet<KeyValuePair<uint, bool>>.get_Count
	|
	|-RVA: 0x85EC3FC Offset: 0x85EC3FC VA: 0x85EC3FC
	|-SortedSet<KeyValuePair<uint, object>>.get_Count
	|
	|-RVA: 0x85EF224 Offset: 0x85EF224 VA: 0x85EF224
	|-SortedSet<__Il2CppFullySharedGenericType>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E6C9C Offset: 0x85E6C9C VA: 0x85E6C9C
	|-SortedSet<KeyValuePair<object, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x85E989C Offset: 0x85E989C VA: 0x85E989C
	|-SortedSet<KeyValuePair<uint, bool>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x85EC438 Offset: 0x85EC438 VA: 0x85EC438
	|-SortedSet<KeyValuePair<uint, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x85EF260 Offset: 0x85EF260 VA: 0x85EF260
	|-SortedSet<__Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 16
	private bool System.Collections.ICollection.get_IsSynchronized() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E6CA4 Offset: 0x85E6CA4 VA: 0x85E6CA4
	|-SortedSet<KeyValuePair<object, object>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85E98A4 Offset: 0x85E98A4 VA: 0x85E98A4
	|-SortedSet<KeyValuePair<uint, bool>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85EC440 Offset: 0x85EC440 VA: 0x85EC440
	|-SortedSet<KeyValuePair<uint, object>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85EF268 Offset: 0x85EF268 VA: 0x85EF268
	|-SortedSet<__Il2CppFullySharedGenericType>.System.Collections.ICollection.get_IsSynchronized
	*/

	// RVA: -1 Offset: -1 Slot: 15
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E6CAC Offset: 0x85E6CAC VA: 0x85E6CAC
	|-SortedSet<KeyValuePair<object, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x85E98AC Offset: 0x85E98AC VA: 0x85E98AC
	|-SortedSet<KeyValuePair<uint, bool>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x85EC448 Offset: 0x85EC448 VA: 0x85EC448
	|-SortedSet<KeyValuePair<uint, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x85EF270 Offset: 0x85EF270 VA: 0x85EF270
	|-SortedSet<__Il2CppFullySharedGenericType>.System.Collections.ICollection.get_SyncRoot
	*/

	// RVA: -1 Offset: -1 Slot: 21
	internal virtual void VersionCheck() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E6D38 Offset: 0x85E6D38 VA: 0x85E6D38
	|-SortedSet<KeyValuePair<object, object>>.VersionCheck
	|
	|-RVA: 0x85E9938 Offset: 0x85E9938 VA: 0x85E9938
	|-SortedSet<KeyValuePair<uint, bool>>.VersionCheck
	|
	|-RVA: 0x85EC4D4 Offset: 0x85EC4D4 VA: 0x85EC4D4
	|-SortedSet<KeyValuePair<uint, object>>.VersionCheck
	|
	|-RVA: 0x85EF2FC Offset: 0x85EF2FC VA: 0x85EF2FC
	|-SortedSet<__Il2CppFullySharedGenericType>.VersionCheck
	*/

	// RVA: -1 Offset: -1 Slot: 22
	internal virtual bool IsWithinRange(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E6D3C Offset: 0x85E6D3C VA: 0x85E6D3C
	|-SortedSet<KeyValuePair<object, object>>.IsWithinRange
	|
	|-RVA: 0x85E993C Offset: 0x85E993C VA: 0x85E993C
	|-SortedSet<KeyValuePair<uint, bool>>.IsWithinRange
	|
	|-RVA: 0x85EC4D8 Offset: 0x85EC4D8 VA: 0x85EC4D8
	|-SortedSet<KeyValuePair<uint, object>>.IsWithinRange
	|
	|-RVA: 0x85EF300 Offset: 0x85EF300 VA: 0x85EF300
	|-SortedSet<__Il2CppFullySharedGenericType>.IsWithinRange
	*/

	// RVA: -1 Offset: -1 Slot: 23
	public bool Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E6D44 Offset: 0x85E6D44 VA: 0x85E6D44
	|-SortedSet<KeyValuePair<object, object>>.Add
	|
	|-RVA: 0x85E9944 Offset: 0x85E9944 VA: 0x85E9944
	|-SortedSet<KeyValuePair<uint, bool>>.Add
	|
	|-RVA: 0x85EC4E0 Offset: 0x85EC4E0 VA: 0x85EC4E0
	|-SortedSet<KeyValuePair<uint, object>>.Add
	|
	|-RVA: 0x85EF308 Offset: 0x85EF308 VA: 0x85EF308
	|-SortedSet<__Il2CppFullySharedGenericType>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private void System.Collections.Generic.ICollection<T>.Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E6D90 Offset: 0x85E6D90 VA: 0x85E6D90
	|-SortedSet<KeyValuePair<object, object>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x85E9980 Offset: 0x85E9980 VA: 0x85E9980
	|-SortedSet<KeyValuePair<uint, bool>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x85EC52C Offset: 0x85EC52C VA: 0x85EC52C
	|-SortedSet<KeyValuePair<uint, object>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x85EF460 Offset: 0x85EF460 VA: 0x85EF460
	|-SortedSet<__Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<T>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 24
	internal virtual bool AddIfNotPresent(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E6DF4 Offset: 0x85E6DF4 VA: 0x85E6DF4
	|-SortedSet<KeyValuePair<object, object>>.AddIfNotPresent
	|
	|-RVA: 0x85E99D4 Offset: 0x85E99D4 VA: 0x85E99D4
	|-SortedSet<KeyValuePair<uint, bool>>.AddIfNotPresent
	|
	|-RVA: 0x85EC590 Offset: 0x85EC590 VA: 0x85EC590
	|-SortedSet<KeyValuePair<uint, object>>.AddIfNotPresent
	|
	|-RVA: 0x85EF600 Offset: 0x85EF600 VA: 0x85EF600
	|-SortedSet<__Il2CppFullySharedGenericType>.AddIfNotPresent
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public bool Remove(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E7314 Offset: 0x85E7314 VA: 0x85E7314
	|-SortedSet<KeyValuePair<object, object>>.Remove
	|
	|-RVA: 0x85E9EF8 Offset: 0x85E9EF8 VA: 0x85E9EF8
	|-SortedSet<KeyValuePair<uint, bool>>.Remove
	|
	|-RVA: 0x85ECAB0 Offset: 0x85ECAB0 VA: 0x85ECAB0
	|-SortedSet<KeyValuePair<uint, object>>.Remove
	|
	|-RVA: 0x85EFFE4 Offset: 0x85EFFE4 VA: 0x85EFFE4
	|-SortedSet<__Il2CppFullySharedGenericType>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 25
	internal virtual bool DoRemove(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E7360 Offset: 0x85E7360 VA: 0x85E7360
	|-SortedSet<KeyValuePair<object, object>>.DoRemove
	|
	|-RVA: 0x85E9F34 Offset: 0x85E9F34 VA: 0x85E9F34
	|-SortedSet<KeyValuePair<uint, bool>>.DoRemove
	|
	|-RVA: 0x85ECAFC Offset: 0x85ECAFC VA: 0x85ECAFC
	|-SortedSet<KeyValuePair<uint, object>>.DoRemove
	|
	|-RVA: 0x85F013C Offset: 0x85F013C VA: 0x85F013C
	|-SortedSet<__Il2CppFullySharedGenericType>.DoRemove
	*/

	// RVA: -1 Offset: -1 Slot: 26
	public virtual void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E7A0C Offset: 0x85E7A0C VA: 0x85E7A0C
	|-SortedSet<KeyValuePair<object, object>>.Clear
	|
	|-RVA: 0x85EA5C8 Offset: 0x85EA5C8 VA: 0x85EA5C8
	|-SortedSet<KeyValuePair<uint, bool>>.Clear
	|
	|-RVA: 0x85ED1A8 Offset: 0x85ED1A8 VA: 0x85ED1A8
	|-SortedSet<KeyValuePair<uint, object>>.Clear
	|
	|-RVA: 0x85F0CCC Offset: 0x85F0CCC VA: 0x85F0CCC
	|-SortedSet<__Il2CppFullySharedGenericType>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 27
	public virtual bool Contains(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E7A44 Offset: 0x85E7A44 VA: 0x85E7A44
	|-SortedSet<KeyValuePair<object, object>>.Contains
	|
	|-RVA: 0x85EA600 Offset: 0x85EA600 VA: 0x85EA600
	|-SortedSet<KeyValuePair<uint, bool>>.Contains
	|
	|-RVA: 0x85ED1E0 Offset: 0x85ED1E0 VA: 0x85ED1E0
	|-SortedSet<KeyValuePair<uint, object>>.Contains
	|
	|-RVA: 0x85F0D04 Offset: 0x85F0D04 VA: 0x85F0D04
	|-SortedSet<__Il2CppFullySharedGenericType>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public void CopyTo(T[] array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E7A9C Offset: 0x85E7A9C VA: 0x85E7A9C
	|-SortedSet<KeyValuePair<object, object>>.CopyTo
	|
	|-RVA: 0x85EA648 Offset: 0x85EA648 VA: 0x85EA648
	|-SortedSet<KeyValuePair<uint, bool>>.CopyTo
	|
	|-RVA: 0x85ED238 Offset: 0x85ED238 VA: 0x85ED238
	|-SortedSet<KeyValuePair<uint, object>>.CopyTo
	|
	|-RVA: 0x85F0E64 Offset: 0x85F0E64 VA: 0x85F0E64
	|-SortedSet<__Il2CppFullySharedGenericType>.CopyTo
	*/

	// RVA: -1 Offset: -1
	public void CopyTo(T[] array, int index, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E7B38 Offset: 0x85E7B38 VA: 0x85E7B38
	|-SortedSet<KeyValuePair<object, object>>.CopyTo
	|
	|-RVA: 0x85EA6E4 Offset: 0x85EA6E4 VA: 0x85EA6E4
	|-SortedSet<KeyValuePair<uint, bool>>.CopyTo
	|
	|-RVA: 0x85ED2D4 Offset: 0x85ED2D4 VA: 0x85ED2D4
	|-SortedSet<KeyValuePair<uint, object>>.CopyTo
	|
	|-RVA: 0x85F0F58 Offset: 0x85F0F58 VA: 0x85F0F58
	|-SortedSet<__Il2CppFullySharedGenericType>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 13
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E7E70 Offset: 0x85E7E70 VA: 0x85E7E70
	|-SortedSet<KeyValuePair<object, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85EAA1C Offset: 0x85EAA1C VA: 0x85EAA1C
	|-SortedSet<KeyValuePair<uint, bool>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85ED60C Offset: 0x85ED60C VA: 0x85ED60C
	|-SortedSet<KeyValuePair<uint, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85F12DC Offset: 0x85F12DC VA: 0x85F12DC
	|-SortedSet<__Il2CppFullySharedGenericType>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1
	public SortedSet.Enumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E83D4 Offset: 0x85E83D4 VA: 0x85E83D4
	|-SortedSet<KeyValuePair<object, object>>.GetEnumerator
	|
	|-RVA: 0x85EAF80 Offset: 0x85EAF80 VA: 0x85EAF80
	|-SortedSet<KeyValuePair<uint, bool>>.GetEnumerator
	|
	|-RVA: 0x85EDB70 Offset: 0x85EDB70 VA: 0x85EDB70
	|-SortedSet<KeyValuePair<uint, object>>.GetEnumerator
	|
	|-RVA: 0x85F1880 Offset: 0x85F1880 VA: 0x85F1880
	|-SortedSet<__Il2CppFullySharedGenericType>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 11
	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E8424 Offset: 0x85E8424 VA: 0x85E8424
	|-SortedSet<KeyValuePair<object, object>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x85EAFD0 Offset: 0x85EAFD0 VA: 0x85EAFD0
	|-SortedSet<KeyValuePair<uint, bool>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x85EDBC0 Offset: 0x85EDBC0 VA: 0x85EDBC0
	|-SortedSet<KeyValuePair<uint, object>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x85F18D0 Offset: 0x85F18D0 VA: 0x85F18D0
	|-SortedSet<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 12
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E84D4 Offset: 0x85E84D4 VA: 0x85E84D4
	|-SortedSet<KeyValuePair<object, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85EB080 Offset: 0x85EB080 VA: 0x85EB080
	|-SortedSet<KeyValuePair<uint, bool>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85EDC70 Offset: 0x85EDC70 VA: 0x85EDC70
	|-SortedSet<KeyValuePair<uint, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85F1990 Offset: 0x85F1990 VA: 0x85F1990
	|-SortedSet<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1
	private void InsertionBalance(SortedSet.Node<T> current, ref SortedSet.Node<T> parent, SortedSet.Node<T> grandParent, SortedSet.Node<T> greatGrandParent) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E8584 Offset: 0x85E8584 VA: 0x85E8584
	|-SortedSet<KeyValuePair<object, object>>.InsertionBalance
	|
	|-RVA: 0x85EB130 Offset: 0x85EB130 VA: 0x85EB130
	|-SortedSet<KeyValuePair<uint, bool>>.InsertionBalance
	|
	|-RVA: 0x85EDD20 Offset: 0x85EDD20 VA: 0x85EDD20
	|-SortedSet<KeyValuePair<uint, object>>.InsertionBalance
	|
	|-RVA: 0x85F1A50 Offset: 0x85F1A50 VA: 0x85F1A50
	|-SortedSet<__Il2CppFullySharedGenericType>.InsertionBalance
	*/

	// RVA: -1 Offset: -1
	private void ReplaceChildOrRoot(SortedSet.Node<T> parent, SortedSet.Node<T> child, SortedSet.Node<T> newChild) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E87B0 Offset: 0x85E87B0 VA: 0x85E87B0
	|-SortedSet<KeyValuePair<object, object>>.ReplaceChildOrRoot
	|
	|-RVA: 0x85EB35C Offset: 0x85EB35C VA: 0x85EB35C
	|-SortedSet<KeyValuePair<uint, bool>>.ReplaceChildOrRoot
	|
	|-RVA: 0x85EDF4C Offset: 0x85EDF4C VA: 0x85EDF4C
	|-SortedSet<KeyValuePair<uint, object>>.ReplaceChildOrRoot
	|
	|-RVA: 0x85F1DC4 Offset: 0x85F1DC4 VA: 0x85F1DC4
	|-SortedSet<__Il2CppFullySharedGenericType>.ReplaceChildOrRoot
	*/

	// RVA: -1 Offset: -1
	private void ReplaceNode(SortedSet.Node<T> match, SortedSet.Node<T> parentOfMatch, SortedSet.Node<T> successor, SortedSet.Node<T> parentOfSuccessor) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E8824 Offset: 0x85E8824 VA: 0x85E8824
	|-SortedSet<KeyValuePair<object, object>>.ReplaceNode
	|
	|-RVA: 0x85EB3D0 Offset: 0x85EB3D0 VA: 0x85EB3D0
	|-SortedSet<KeyValuePair<uint, bool>>.ReplaceNode
	|
	|-RVA: 0x85EDFC0 Offset: 0x85EDFC0 VA: 0x85EDFC0
	|-SortedSet<KeyValuePair<uint, object>>.ReplaceNode
	|
	|-RVA: 0x85F1E78 Offset: 0x85F1E78 VA: 0x85F1E78
	|-SortedSet<__Il2CppFullySharedGenericType>.ReplaceNode
	*/

	// RVA: -1 Offset: -1 Slot: 28
	internal virtual SortedSet.Node<T> FindNode(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E8A84 Offset: 0x85E8A84 VA: 0x85E8A84
	|-SortedSet<KeyValuePair<object, object>>.FindNode
	|
	|-RVA: 0x85EB630 Offset: 0x85EB630 VA: 0x85EB630
	|-SortedSet<KeyValuePair<uint, bool>>.FindNode
	|
	|-RVA: 0x85EE220 Offset: 0x85EE220 VA: 0x85EE220
	|-SortedSet<KeyValuePair<uint, object>>.FindNode
	|
	|-RVA: 0x85F2304 Offset: 0x85F2304 VA: 0x85F2304
	|-SortedSet<__Il2CppFullySharedGenericType>.FindNode
	*/

	// RVA: -1 Offset: -1
	internal void UpdateVersion() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E8C24 Offset: 0x85E8C24 VA: 0x85E8C24
	|-SortedSet<KeyValuePair<object, object>>.UpdateVersion
	|
	|-RVA: 0x85EB7D4 Offset: 0x85EB7D4 VA: 0x85EB7D4
	|-SortedSet<KeyValuePair<uint, bool>>.UpdateVersion
	|
	|-RVA: 0x85EE3C0 Offset: 0x85EE3C0 VA: 0x85EE3C0
	|-SortedSet<KeyValuePair<uint, object>>.UpdateVersion
	|
	|-RVA: 0x85F265C Offset: 0x85F265C VA: 0x85F265C
	|-SortedSet<__Il2CppFullySharedGenericType>.UpdateVersion
	*/

	// RVA: -1 Offset: -1 Slot: 18
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E8C34 Offset: 0x85E8C34 VA: 0x85E8C34
	|-SortedSet<KeyValuePair<object, object>>.System.Runtime.Serialization.ISerializable.GetObjectData
	|
	|-RVA: 0x85EB7E4 Offset: 0x85EB7E4 VA: 0x85EB7E4
	|-SortedSet<KeyValuePair<uint, bool>>.System.Runtime.Serialization.ISerializable.GetObjectData
	|
	|-RVA: 0x85EE3D0 Offset: 0x85EE3D0 VA: 0x85EE3D0
	|-SortedSet<KeyValuePair<uint, object>>.System.Runtime.Serialization.ISerializable.GetObjectData
	|
	|-RVA: 0x85F266C Offset: 0x85F266C VA: 0x85F266C
	|-SortedSet<__Il2CppFullySharedGenericType>.System.Runtime.Serialization.ISerializable.GetObjectData
	*/

	// RVA: -1 Offset: -1 Slot: 29
	protected virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E8C88 Offset: 0x85E8C88 VA: 0x85E8C88
	|-SortedSet<KeyValuePair<object, object>>.GetObjectData
	|
	|-RVA: 0x85EB838 Offset: 0x85EB838 VA: 0x85EB838
	|-SortedSet<KeyValuePair<uint, bool>>.GetObjectData
	|
	|-RVA: 0x85EE424 Offset: 0x85EE424 VA: 0x85EE424
	|-SortedSet<KeyValuePair<uint, object>>.GetObjectData
	|
	|-RVA: 0x85F26C0 Offset: 0x85F26C0 VA: 0x85F26C0
	|-SortedSet<__Il2CppFullySharedGenericType>.GetObjectData
	*/

	// RVA: -1 Offset: -1 Slot: 19
	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E8F6C Offset: 0x85E8F6C VA: 0x85E8F6C
	|-SortedSet<KeyValuePair<object, object>>.System.Runtime.Serialization.IDeserializationCallback.OnDeserialization
	|
	|-RVA: 0x85EBB1C Offset: 0x85EBB1C VA: 0x85EBB1C
	|-SortedSet<KeyValuePair<uint, bool>>.System.Runtime.Serialization.IDeserializationCallback.OnDeserialization
	|
	|-RVA: 0x85EE708 Offset: 0x85EE708 VA: 0x85EE708
	|-SortedSet<KeyValuePair<uint, object>>.System.Runtime.Serialization.IDeserializationCallback.OnDeserialization
	|
	|-RVA: 0x85F2994 Offset: 0x85F2994 VA: 0x85F2994
	|-SortedSet<__Il2CppFullySharedGenericType>.System.Runtime.Serialization.IDeserializationCallback.OnDeserialization
	*/

	// RVA: -1 Offset: -1 Slot: 30
	protected virtual void OnDeserialization(object sender) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E8FA8 Offset: 0x85E8FA8 VA: 0x85E8FA8
	|-SortedSet<KeyValuePair<object, object>>.OnDeserialization
	|
	|-RVA: 0x85EBB58 Offset: 0x85EBB58 VA: 0x85EBB58
	|-SortedSet<KeyValuePair<uint, bool>>.OnDeserialization
	|
	|-RVA: 0x85EE744 Offset: 0x85EE744 VA: 0x85EE744
	|-SortedSet<KeyValuePair<uint, object>>.OnDeserialization
	|
	|-RVA: 0x85F29D0 Offset: 0x85F29D0 VA: 0x85F29D0
	|-SortedSet<__Il2CppFullySharedGenericType>.OnDeserialization
	*/

	// RVA: -1 Offset: -1
	private static int Log2(int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85E9414 Offset: 0x85E9414 VA: 0x85E9414
	|-SortedSet<KeyValuePair<object, object>>.Log2
	|
	|-RVA: 0x85EBFB0 Offset: 0x85EBFB0 VA: 0x85EBFB0
	|-SortedSet<KeyValuePair<uint, bool>>.Log2
	|
	|-RVA: 0x85EEBB0 Offset: 0x85EEBB0 VA: 0x85EEBB0
	|-SortedSet<KeyValuePair<uint, object>>.Log2
	|
	|-RVA: 0x85F2F20 Offset: 0x85F2F20 VA: 0x85F2F20
	|-SortedSet<__Il2CppFullySharedGenericType>.Log2
	*/
}

// Dll : System.dll
// Namespace: 
[Serializable]
internal sealed class Node<T> // TypeDefIndex: 43306
{

	// Fields
	[CompilerGenerated]
	private T <Item>k__BackingField; // 0x0
	[CompilerGenerated]
	private SortedSet.Node<T> <Left>k__BackingField; // 0x0
	[CompilerGenerated]
	private SortedSet.Node<T> <Right>k__BackingField; // 0x0
	[CompilerGenerated]
	private NodeColor <Color>k__BackingField; // 0x0

	// Properties
	public T Item { get; set; }
	public SortedSet.Node<T> Left { get; set; }
	public SortedSet.Node<T> Right { get; set; }
	public NodeColor Color { get; set; }
	public bool IsBlack { get; }
	public bool IsRed { get; }
	public bool Is2Node { get; }
	public bool Is4Node { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(T item, NodeColor color) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844CD94 Offset: 0x844CD94 VA: 0x844CD94
	|-SortedSet.Node<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x844E15C Offset: 0x844E15C VA: 0x844E15C
	|-SortedSet.Node<KeyValuePair<uint, bool>>..ctor
	|
	|-RVA: 0x844F52C Offset: 0x844F52C VA: 0x844F52C
	|-SortedSet.Node<KeyValuePair<uint, object>>..ctor
	|
	|-RVA: 0x84508FC Offset: 0x84508FC VA: 0x84508FC
	|-SortedSet.Node<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public static bool IsNonNullRed(SortedSet.Node<T> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844CE1C Offset: 0x844CE1C VA: 0x844CE1C
	|-SortedSet.Node<KeyValuePair<object, object>>.IsNonNullRed
	|
	|-RVA: 0x844E1F4 Offset: 0x844E1F4 VA: 0x844E1F4
	|-SortedSet.Node<KeyValuePair<uint, bool>>.IsNonNullRed
	|
	|-RVA: 0x844F5B8 Offset: 0x844F5B8 VA: 0x844F5B8
	|-SortedSet.Node<KeyValuePair<uint, object>>.IsNonNullRed
	|
	|-RVA: 0x8450AEC Offset: 0x8450AEC VA: 0x8450AEC
	|-SortedSet.Node<__Il2CppFullySharedGenericType>.IsNonNullRed
	*/

	// RVA: -1 Offset: -1
	public static bool IsNullOrBlack(SortedSet.Node<T> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844CEAC Offset: 0x844CEAC VA: 0x844CEAC
	|-SortedSet.Node<KeyValuePair<object, object>>.IsNullOrBlack
	|
	|-RVA: 0x844E284 Offset: 0x844E284 VA: 0x844E284
	|-SortedSet.Node<KeyValuePair<uint, bool>>.IsNullOrBlack
	|
	|-RVA: 0x844F648 Offset: 0x844F648 VA: 0x844F648
	|-SortedSet.Node<KeyValuePair<uint, object>>.IsNullOrBlack
	|
	|-RVA: 0x8450BCC Offset: 0x8450BCC VA: 0x8450BCC
	|-SortedSet.Node<__Il2CppFullySharedGenericType>.IsNullOrBlack
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	public T get_Item() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844CF58 Offset: 0x844CF58 VA: 0x844CF58
	|-SortedSet.Node<KeyValuePair<object, object>>.get_Item
	|
	|-RVA: 0x844E330 Offset: 0x844E330 VA: 0x844E330
	|-SortedSet.Node<KeyValuePair<uint, bool>>.get_Item
	|
	|-RVA: 0x844F6F4 Offset: 0x844F6F4 VA: 0x844F6F4
	|-SortedSet.Node<KeyValuePair<uint, object>>.get_Item
	|
	|-RVA: 0x8450CB0 Offset: 0x8450CB0 VA: 0x8450CB0
	|-SortedSet.Node<__Il2CppFullySharedGenericType>.get_Item
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	public void set_Item(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844CF64 Offset: 0x844CF64 VA: 0x844CF64
	|-SortedSet.Node<KeyValuePair<object, object>>.set_Item
	|
	|-RVA: 0x844E338 Offset: 0x844E338 VA: 0x844E338
	|-SortedSet.Node<KeyValuePair<uint, bool>>.set_Item
	|
	|-RVA: 0x844F700 Offset: 0x844F700 VA: 0x844F700
	|-SortedSet.Node<KeyValuePair<uint, object>>.set_Item
	|
	|-RVA: 0x8450D38 Offset: 0x8450D38 VA: 0x8450D38
	|-SortedSet.Node<__Il2CppFullySharedGenericType>.set_Item
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	public SortedSet.Node<T> get_Left() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844CF70 Offset: 0x844CF70 VA: 0x844CF70
	|-SortedSet.Node<KeyValuePair<object, object>>.get_Left
	|
	|-RVA: 0x844E340 Offset: 0x844E340 VA: 0x844E340
	|-SortedSet.Node<KeyValuePair<uint, bool>>.get_Left
	|
	|-RVA: 0x844F710 Offset: 0x844F710 VA: 0x844F710
	|-SortedSet.Node<KeyValuePair<uint, object>>.get_Left
	|
	|-RVA: 0x8450E70 Offset: 0x8450E70 VA: 0x8450E70
	|-SortedSet.Node<__Il2CppFullySharedGenericType>.get_Left
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	public void set_Left(SortedSet.Node<T> value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844CF78 Offset: 0x844CF78 VA: 0x844CF78
	|-SortedSet.Node<KeyValuePair<object, object>>.set_Left
	|
	|-RVA: 0x844E348 Offset: 0x844E348 VA: 0x844E348
	|-SortedSet.Node<KeyValuePair<uint, bool>>.set_Left
	|
	|-RVA: 0x844F718 Offset: 0x844F718 VA: 0x844F718
	|-SortedSet.Node<KeyValuePair<uint, object>>.set_Left
	|
	|-RVA: 0x8450EC0 Offset: 0x8450EC0 VA: 0x8450EC0
	|-SortedSet.Node<__Il2CppFullySharedGenericType>.set_Left
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	public SortedSet.Node<T> get_Right() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844CF80 Offset: 0x844CF80 VA: 0x844CF80
	|-SortedSet.Node<KeyValuePair<object, object>>.get_Right
	|
	|-RVA: 0x844E350 Offset: 0x844E350 VA: 0x844E350
	|-SortedSet.Node<KeyValuePair<uint, bool>>.get_Right
	|
	|-RVA: 0x844F720 Offset: 0x844F720 VA: 0x844F720
	|-SortedSet.Node<KeyValuePair<uint, object>>.get_Right
	|
	|-RVA: 0x8450F34 Offset: 0x8450F34 VA: 0x8450F34
	|-SortedSet.Node<__Il2CppFullySharedGenericType>.get_Right
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	public void set_Right(SortedSet.Node<T> value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844CF88 Offset: 0x844CF88 VA: 0x844CF88
	|-SortedSet.Node<KeyValuePair<object, object>>.set_Right
	|
	|-RVA: 0x844E358 Offset: 0x844E358 VA: 0x844E358
	|-SortedSet.Node<KeyValuePair<uint, bool>>.set_Right
	|
	|-RVA: 0x844F728 Offset: 0x844F728 VA: 0x844F728
	|-SortedSet.Node<KeyValuePair<uint, object>>.set_Right
	|
	|-RVA: 0x8450F84 Offset: 0x8450F84 VA: 0x8450F84
	|-SortedSet.Node<__Il2CppFullySharedGenericType>.set_Right
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	public NodeColor get_Color() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844CF90 Offset: 0x844CF90 VA: 0x844CF90
	|-SortedSet.Node<KeyValuePair<object, object>>.get_Color
	|
	|-RVA: 0x844E360 Offset: 0x844E360 VA: 0x844E360
	|-SortedSet.Node<KeyValuePair<uint, bool>>.get_Color
	|
	|-RVA: 0x844F730 Offset: 0x844F730 VA: 0x844F730
	|-SortedSet.Node<KeyValuePair<uint, object>>.get_Color
	|
	|-RVA: 0x8450FF8 Offset: 0x8450FF8 VA: 0x8450FF8
	|-SortedSet.Node<__Il2CppFullySharedGenericType>.get_Color
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	public void set_Color(NodeColor value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844CF98 Offset: 0x844CF98 VA: 0x844CF98
	|-SortedSet.Node<KeyValuePair<object, object>>.set_Color
	|
	|-RVA: 0x844E368 Offset: 0x844E368 VA: 0x844E368
	|-SortedSet.Node<KeyValuePair<uint, bool>>.set_Color
	|
	|-RVA: 0x844F738 Offset: 0x844F738 VA: 0x844F738
	|-SortedSet.Node<KeyValuePair<uint, object>>.set_Color
	|
	|-RVA: 0x8451048 Offset: 0x8451048 VA: 0x8451048
	|-SortedSet.Node<__Il2CppFullySharedGenericType>.set_Color
	*/

	// RVA: -1 Offset: -1
	public bool get_IsBlack() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844CFA0 Offset: 0x844CFA0 VA: 0x844CFA0
	|-SortedSet.Node<KeyValuePair<object, object>>.get_IsBlack
	|
	|-RVA: 0x844E370 Offset: 0x844E370 VA: 0x844E370
	|-SortedSet.Node<KeyValuePair<uint, bool>>.get_IsBlack
	|
	|-RVA: 0x844F740 Offset: 0x844F740 VA: 0x844F740
	|-SortedSet.Node<KeyValuePair<uint, object>>.get_IsBlack
	|
	|-RVA: 0x84510BC Offset: 0x84510BC VA: 0x84510BC
	|-SortedSet.Node<__Il2CppFullySharedGenericType>.get_IsBlack
	*/

	// RVA: -1 Offset: -1
	public bool get_IsRed() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844CFE0 Offset: 0x844CFE0 VA: 0x844CFE0
	|-SortedSet.Node<KeyValuePair<object, object>>.get_IsRed
	|
	|-RVA: 0x844E3B0 Offset: 0x844E3B0 VA: 0x844E3B0
	|-SortedSet.Node<KeyValuePair<uint, bool>>.get_IsRed
	|
	|-RVA: 0x844F780 Offset: 0x844F780 VA: 0x844F780
	|-SortedSet.Node<KeyValuePair<uint, object>>.get_IsRed
	|
	|-RVA: 0x8451134 Offset: 0x8451134 VA: 0x8451134
	|-SortedSet.Node<__Il2CppFullySharedGenericType>.get_IsRed
	*/

	// RVA: -1 Offset: -1
	public bool get_Is2Node() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844D020 Offset: 0x844D020 VA: 0x844D020
	|-SortedSet.Node<KeyValuePair<object, object>>.get_Is2Node
	|
	|-RVA: 0x844E3F0 Offset: 0x844E3F0 VA: 0x844E3F0
	|-SortedSet.Node<KeyValuePair<uint, bool>>.get_Is2Node
	|
	|-RVA: 0x844F7C0 Offset: 0x844F7C0 VA: 0x844F7C0
	|-SortedSet.Node<KeyValuePair<uint, object>>.get_Is2Node
	|
	|-RVA: 0x84511AC Offset: 0x84511AC VA: 0x84511AC
	|-SortedSet.Node<__Il2CppFullySharedGenericType>.get_Is2Node
	*/

	// RVA: -1 Offset: -1
	public bool get_Is4Node() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844D254 Offset: 0x844D254 VA: 0x844D254
	|-SortedSet.Node<KeyValuePair<object, object>>.get_Is4Node
	|
	|-RVA: 0x844E624 Offset: 0x844E624 VA: 0x844E624
	|-SortedSet.Node<KeyValuePair<uint, bool>>.get_Is4Node
	|
	|-RVA: 0x844F9F4 Offset: 0x844F9F4 VA: 0x844F9F4
	|-SortedSet.Node<KeyValuePair<uint, object>>.get_Is4Node
	|
	|-RVA: 0x8451398 Offset: 0x8451398 VA: 0x8451398
	|-SortedSet.Node<__Il2CppFullySharedGenericType>.get_Is4Node
	*/

	// RVA: -1 Offset: -1
	public void ColorBlack() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844D438 Offset: 0x844D438 VA: 0x844D438
	|-SortedSet.Node<KeyValuePair<object, object>>.ColorBlack
	|
	|-RVA: 0x844E808 Offset: 0x844E808 VA: 0x844E808
	|-SortedSet.Node<KeyValuePair<uint, bool>>.ColorBlack
	|
	|-RVA: 0x844FBD8 Offset: 0x844FBD8 VA: 0x844FBD8
	|-SortedSet.Node<KeyValuePair<uint, object>>.ColorBlack
	|
	|-RVA: 0x845152C Offset: 0x845152C VA: 0x845152C
	|-SortedSet.Node<__Il2CppFullySharedGenericType>.ColorBlack
	*/

	// RVA: -1 Offset: -1
	public void ColorRed() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844D470 Offset: 0x844D470 VA: 0x844D470
	|-SortedSet.Node<KeyValuePair<object, object>>.ColorRed
	|
	|-RVA: 0x844E840 Offset: 0x844E840 VA: 0x844E840
	|-SortedSet.Node<KeyValuePair<uint, bool>>.ColorRed
	|
	|-RVA: 0x844FC10 Offset: 0x844FC10 VA: 0x844FC10
	|-SortedSet.Node<KeyValuePair<uint, object>>.ColorRed
	|
	|-RVA: 0x84515AC Offset: 0x84515AC VA: 0x84515AC
	|-SortedSet.Node<__Il2CppFullySharedGenericType>.ColorRed
	*/

	// RVA: -1 Offset: -1
	public TreeRotation GetRotation(SortedSet.Node<T> current, SortedSet.Node<T> sibling) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844D4AC Offset: 0x844D4AC VA: 0x844D4AC
	|-SortedSet.Node<KeyValuePair<object, object>>.GetRotation
	|
	|-RVA: 0x844E87C Offset: 0x844E87C VA: 0x844E87C
	|-SortedSet.Node<KeyValuePair<uint, bool>>.GetRotation
	|
	|-RVA: 0x844FC4C Offset: 0x844FC4C VA: 0x844FC4C
	|-SortedSet.Node<KeyValuePair<uint, object>>.GetRotation
	|
	|-RVA: 0x845162C Offset: 0x845162C VA: 0x845162C
	|-SortedSet.Node<__Il2CppFullySharedGenericType>.GetRotation
	*/

	// RVA: -1 Offset: -1
	public SortedSet.Node<T> GetSibling(SortedSet.Node<T> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844D5F4 Offset: 0x844D5F4 VA: 0x844D5F4
	|-SortedSet.Node<KeyValuePair<object, object>>.GetSibling
	|
	|-RVA: 0x844E9C4 Offset: 0x844E9C4 VA: 0x844E9C4
	|-SortedSet.Node<KeyValuePair<uint, bool>>.GetSibling
	|
	|-RVA: 0x844FD94 Offset: 0x844FD94 VA: 0x844FD94
	|-SortedSet.Node<KeyValuePair<uint, object>>.GetSibling
	|
	|-RVA: 0x845177C Offset: 0x845177C VA: 0x845177C
	|-SortedSet.Node<__Il2CppFullySharedGenericType>.GetSibling
	*/

	// RVA: -1 Offset: -1
	public void Split4Node() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844D68C Offset: 0x844D68C VA: 0x844D68C
	|-SortedSet.Node<KeyValuePair<object, object>>.Split4Node
	|
	|-RVA: 0x844EA5C Offset: 0x844EA5C VA: 0x844EA5C
	|-SortedSet.Node<KeyValuePair<uint, bool>>.Split4Node
	|
	|-RVA: 0x844FE2C Offset: 0x844FE2C VA: 0x844FE2C
	|-SortedSet.Node<KeyValuePair<uint, object>>.Split4Node
	|
	|-RVA: 0x84518B0 Offset: 0x84518B0 VA: 0x84518B0
	|-SortedSet.Node<__Il2CppFullySharedGenericType>.Split4Node
	*/

	// RVA: -1 Offset: -1
	public SortedSet.Node<T> Rotate(TreeRotation rotation) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844D828 Offset: 0x844D828 VA: 0x844D828
	|-SortedSet.Node<KeyValuePair<object, object>>.Rotate
	|
	|-RVA: 0x844EBF8 Offset: 0x844EBF8 VA: 0x844EBF8
	|-SortedSet.Node<KeyValuePair<uint, bool>>.Rotate
	|
	|-RVA: 0x844FFC8 Offset: 0x844FFC8 VA: 0x844FFC8
	|-SortedSet.Node<KeyValuePair<uint, object>>.Rotate
	|
	|-RVA: 0x8451A88 Offset: 0x8451A88 VA: 0x8451A88
	|-SortedSet.Node<__Il2CppFullySharedGenericType>.Rotate
	*/

	// RVA: -1 Offset: -1
	public SortedSet.Node<T> RotateLeft() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844DA9C Offset: 0x844DA9C VA: 0x844DA9C
	|-SortedSet.Node<KeyValuePair<object, object>>.RotateLeft
	|
	|-RVA: 0x844EE6C Offset: 0x844EE6C VA: 0x844EE6C
	|-SortedSet.Node<KeyValuePair<uint, bool>>.RotateLeft
	|
	|-RVA: 0x845023C Offset: 0x845023C VA: 0x845023C
	|-SortedSet.Node<KeyValuePair<uint, object>>.RotateLeft
	|
	|-RVA: 0x8451E2C Offset: 0x8451E2C VA: 0x8451E2C
	|-SortedSet.Node<__Il2CppFullySharedGenericType>.RotateLeft
	*/

	// RVA: -1 Offset: -1
	public SortedSet.Node<T> RotateLeftRight() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844DB68 Offset: 0x844DB68 VA: 0x844DB68
	|-SortedSet.Node<KeyValuePair<object, object>>.RotateLeftRight
	|
	|-RVA: 0x844EF38 Offset: 0x844EF38 VA: 0x844EF38
	|-SortedSet.Node<KeyValuePair<uint, bool>>.RotateLeftRight
	|
	|-RVA: 0x8450308 Offset: 0x8450308 VA: 0x8450308
	|-SortedSet.Node<KeyValuePair<uint, object>>.RotateLeftRight
	|
	|-RVA: 0x8451FB8 Offset: 0x8451FB8 VA: 0x8451FB8
	|-SortedSet.Node<__Il2CppFullySharedGenericType>.RotateLeftRight
	*/

	// RVA: -1 Offset: -1
	public SortedSet.Node<T> RotateRight() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844DCD0 Offset: 0x844DCD0 VA: 0x844DCD0
	|-SortedSet.Node<KeyValuePair<object, object>>.RotateRight
	|
	|-RVA: 0x844F0A0 Offset: 0x844F0A0 VA: 0x844F0A0
	|-SortedSet.Node<KeyValuePair<uint, bool>>.RotateRight
	|
	|-RVA: 0x8450470 Offset: 0x8450470 VA: 0x8450470
	|-SortedSet.Node<KeyValuePair<uint, object>>.RotateRight
	|
	|-RVA: 0x8452298 Offset: 0x8452298 VA: 0x8452298
	|-SortedSet.Node<__Il2CppFullySharedGenericType>.RotateRight
	*/

	// RVA: -1 Offset: -1
	public SortedSet.Node<T> RotateRightLeft() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844DD9C Offset: 0x844DD9C VA: 0x844DD9C
	|-SortedSet.Node<KeyValuePair<object, object>>.RotateRightLeft
	|
	|-RVA: 0x844F16C Offset: 0x844F16C VA: 0x844F16C
	|-SortedSet.Node<KeyValuePair<uint, bool>>.RotateRightLeft
	|
	|-RVA: 0x845053C Offset: 0x845053C VA: 0x845053C
	|-SortedSet.Node<KeyValuePair<uint, object>>.RotateRightLeft
	|
	|-RVA: 0x8452424 Offset: 0x8452424 VA: 0x8452424
	|-SortedSet.Node<__Il2CppFullySharedGenericType>.RotateRightLeft
	*/

	// RVA: -1 Offset: -1
	public void Merge2Nodes() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844DF04 Offset: 0x844DF04 VA: 0x844DF04
	|-SortedSet.Node<KeyValuePair<object, object>>.Merge2Nodes
	|
	|-RVA: 0x844F2D4 Offset: 0x844F2D4 VA: 0x844F2D4
	|-SortedSet.Node<KeyValuePair<uint, bool>>.Merge2Nodes
	|
	|-RVA: 0x84506A4 Offset: 0x84506A4 VA: 0x84506A4
	|-SortedSet.Node<KeyValuePair<uint, object>>.Merge2Nodes
	|
	|-RVA: 0x8452704 Offset: 0x8452704 VA: 0x8452704
	|-SortedSet.Node<__Il2CppFullySharedGenericType>.Merge2Nodes
	*/

	// RVA: -1 Offset: -1
	public void ReplaceChild(SortedSet.Node<T> child, SortedSet.Node<T> newChild) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844E0A8 Offset: 0x844E0A8 VA: 0x844E0A8
	|-SortedSet.Node<KeyValuePair<object, object>>.ReplaceChild
	|
	|-RVA: 0x844F478 Offset: 0x844F478 VA: 0x844F478
	|-SortedSet.Node<KeyValuePair<uint, bool>>.ReplaceChild
	|
	|-RVA: 0x8450848 Offset: 0x8450848 VA: 0x8450848
	|-SortedSet.Node<KeyValuePair<uint, object>>.ReplaceChild
	|
	|-RVA: 0x84528DC Offset: 0x84528DC VA: 0x84528DC
	|-SortedSet.Node<__Il2CppFullySharedGenericType>.ReplaceChild
	*/
}

// Dll : System.dll
// Namespace: 
[Serializable]
public struct Enumerator<T> : IEnumerator<T>, IDisposable, IEnumerator, ISerializable, IDeserializationCallback // TypeDefIndex: 43307
{

	// Fields
	private static readonly SortedSet.Node<T> s_dummyNode; // 0x0
	private SortedSet<T> _tree; // 0x0
	private int _version; // 0x0
	private Stack<SortedSet.Node<T>> _stack; // 0x0
	private SortedSet.Node<T> _current; // 0x0
	private bool _reverse; // 0x0

	// Properties
	public T Current { get; }
	private object System.Collections.IEnumerator.Current { get; }
	internal bool NotStartedOrEnded { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(SortedSet<T> set) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED6F24 Offset: 0x7ED6F24 VA: 0x7ED6F24
	|-SortedSet.Enumerator<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x7ED9204 Offset: 0x7ED9204 VA: 0x7ED9204
	|-SortedSet.Enumerator<KeyValuePair<uint, bool>>..ctor
	|
	|-RVA: 0x7EDAB9C Offset: 0x7EDAB9C VA: 0x7EDAB9C
	|-SortedSet.Enumerator<KeyValuePair<uint, object>>..ctor
	|
	|-RVA: 0x7F05140 Offset: 0x7F05140 VA: 0x7F05140
	|-SortedSet.Enumerator<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(SortedSet<T> set, bool reverse) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED701C Offset: 0x7ED701C VA: 0x7ED701C
	|-SortedSet.Enumerator<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x7ED92FC Offset: 0x7ED92FC VA: 0x7ED92FC
	|-SortedSet.Enumerator<KeyValuePair<uint, bool>>..ctor
	|
	|-RVA: 0x7EDAC94 Offset: 0x7EDAC94 VA: 0x7EDAC94
	|-SortedSet.Enumerator<KeyValuePair<uint, object>>..ctor
	|
	|-RVA: 0x7F0529C Offset: 0x7F0529C VA: 0x7F0529C
	|-SortedSet.Enumerator<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 9
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED7298 Offset: 0x7ED7298 VA: 0x7ED7298
	|-SortedSet.Enumerator<KeyValuePair<object, object>>.System.Runtime.Serialization.ISerializable.GetObjectData
	|
	|-RVA: 0x7ED9578 Offset: 0x7ED9578 VA: 0x7ED9578
	|-SortedSet.Enumerator<KeyValuePair<uint, bool>>.System.Runtime.Serialization.ISerializable.GetObjectData
	|
	|-RVA: 0x7EDAF10 Offset: 0x7EDAF10 VA: 0x7EDAF10
	|-SortedSet.Enumerator<KeyValuePair<uint, object>>.System.Runtime.Serialization.ISerializable.GetObjectData
	|
	|-RVA: 0x7F056A0 Offset: 0x7F056A0 VA: 0x7F056A0
	|-SortedSet.Enumerator<__Il2CppFullySharedGenericType>.System.Runtime.Serialization.ISerializable.GetObjectData
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED7308 Offset: 0x7ED7308 VA: 0x7ED7308
	|-SortedSet.Enumerator<KeyValuePair<object, object>>.System.Runtime.Serialization.IDeserializationCallback.OnDeserialization
	|
	|-RVA: 0x7ED95E8 Offset: 0x7ED95E8 VA: 0x7ED95E8
	|-SortedSet.Enumerator<KeyValuePair<uint, bool>>.System.Runtime.Serialization.IDeserializationCallback.OnDeserialization
	|
	|-RVA: 0x7EDAF80 Offset: 0x7EDAF80 VA: 0x7EDAF80
	|-SortedSet.Enumerator<KeyValuePair<uint, object>>.System.Runtime.Serialization.IDeserializationCallback.OnDeserialization
	|
	|-RVA: 0x7F05710 Offset: 0x7F05710 VA: 0x7F05710
	|-SortedSet.Enumerator<__Il2CppFullySharedGenericType>.System.Runtime.Serialization.IDeserializationCallback.OnDeserialization
	*/

	// RVA: -1 Offset: -1
	private void Initialize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED7378 Offset: 0x7ED7378 VA: 0x7ED7378
	|-SortedSet.Enumerator<KeyValuePair<object, object>>.Initialize
	|
	|-RVA: 0x7ED9658 Offset: 0x7ED9658 VA: 0x7ED9658
	|-SortedSet.Enumerator<KeyValuePair<uint, bool>>.Initialize
	|
	|-RVA: 0x7EDAFF0 Offset: 0x7EDAFF0 VA: 0x7EDAFF0
	|-SortedSet.Enumerator<KeyValuePair<uint, object>>.Initialize
	|
	|-RVA: 0x7F05780 Offset: 0x7F05780 VA: 0x7F05780
	|-SortedSet.Enumerator<__Il2CppFullySharedGenericType>.Initialize
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED75E8 Offset: 0x7ED75E8 VA: 0x7ED75E8
	|-SortedSet.Enumerator<KeyValuePair<object, object>>.MoveNext
	|
	|-RVA: 0x7ED98C0 Offset: 0x7ED98C0 VA: 0x7ED98C0
	|-SortedSet.Enumerator<KeyValuePair<uint, bool>>.MoveNext
	|
	|-RVA: 0x7EDB260 Offset: 0x7EDB260 VA: 0x7EDB260
	|-SortedSet.Enumerator<KeyValuePair<uint, object>>.MoveNext
	|
	|-RVA: 0x7F05DDC Offset: 0x7F05DDC VA: 0x7F05DDC
	|-SortedSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED7A14 Offset: 0x7ED7A14 VA: 0x7ED7A14
	|-SortedSet.Enumerator<KeyValuePair<object, object>>.Dispose
	|
	|-RVA: 0x7ED9CDC Offset: 0x7ED9CDC VA: 0x7ED9CDC
	|-SortedSet.Enumerator<KeyValuePair<uint, bool>>.Dispose
	|
	|-RVA: 0x7EDB68C Offset: 0x7EDB68C VA: 0x7EDB68C
	|-SortedSet.Enumerator<KeyValuePair<uint, object>>.Dispose
	|
	|-RVA: 0x7F06770 Offset: 0x7F06770 VA: 0x7F06770
	|-SortedSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED7A1C Offset: 0x7ED7A1C VA: 0x7ED7A1C
	|-SortedSet.Enumerator<KeyValuePair<object, object>>.get_Current
	|
	|-RVA: 0x7ED9CE4 Offset: 0x7ED9CE4 VA: 0x7ED9CE4
	|-SortedSet.Enumerator<KeyValuePair<uint, bool>>.get_Current
	|
	|-RVA: 0x7EDB694 Offset: 0x7EDB694 VA: 0x7EDB694
	|-SortedSet.Enumerator<KeyValuePair<uint, object>>.get_Current
	|
	|-RVA: 0x7F06778 Offset: 0x7F06778 VA: 0x7F06778
	|-SortedSet.Enumerator<__Il2CppFullySharedGenericType>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED7ADC Offset: 0x7ED7ADC VA: 0x7ED7ADC
	|-SortedSet.Enumerator<KeyValuePair<object, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7ED9D9C Offset: 0x7ED9D9C VA: 0x7ED9D9C
	|-SortedSet.Enumerator<KeyValuePair<uint, bool>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EDB754 Offset: 0x7EDB754 VA: 0x7EDB754
	|-SortedSet.Enumerator<KeyValuePair<uint, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F06928 Offset: 0x7F06928 VA: 0x7F06928
	|-SortedSet.Enumerator<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1
	internal bool get_NotStartedOrEnded() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED7BF4 Offset: 0x7ED7BF4 VA: 0x7ED7BF4
	|-SortedSet.Enumerator<KeyValuePair<object, object>>.get_NotStartedOrEnded
	|
	|-RVA: 0x7ED9EBC Offset: 0x7ED9EBC VA: 0x7ED9EBC
	|-SortedSet.Enumerator<KeyValuePair<uint, bool>>.get_NotStartedOrEnded
	|
	|-RVA: 0x7EDB86C Offset: 0x7EDB86C VA: 0x7EDB86C
	|-SortedSet.Enumerator<KeyValuePair<uint, object>>.get_NotStartedOrEnded
	|
	|-RVA: 0x7F06AF8 Offset: 0x7F06AF8 VA: 0x7F06AF8
	|-SortedSet.Enumerator<__Il2CppFullySharedGenericType>.get_NotStartedOrEnded
	*/

	// RVA: -1 Offset: -1
	internal void Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED7C14 Offset: 0x7ED7C14 VA: 0x7ED7C14
	|-SortedSet.Enumerator<KeyValuePair<object, object>>.Reset
	|
	|-RVA: 0x7ED9EDC Offset: 0x7ED9EDC VA: 0x7ED9EDC
	|-SortedSet.Enumerator<KeyValuePair<uint, bool>>.Reset
	|
	|-RVA: 0x7EDB88C Offset: 0x7EDB88C VA: 0x7EDB88C
	|-SortedSet.Enumerator<KeyValuePair<uint, object>>.Reset
	|
	|-RVA: 0x7F06B18 Offset: 0x7F06B18 VA: 0x7F06B18
	|-SortedSet.Enumerator<__Il2CppFullySharedGenericType>.Reset
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED7DC8 Offset: 0x7ED7DC8 VA: 0x7ED7DC8
	|-SortedSet.Enumerator<KeyValuePair<object, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EDA090 Offset: 0x7EDA090 VA: 0x7EDA090
	|-SortedSet.Enumerator<KeyValuePair<uint, bool>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EDBA40 Offset: 0x7EDBA40 VA: 0x7EDBA40
	|-SortedSet.Enumerator<KeyValuePair<uint, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F06D70 Offset: 0x7F06D70 VA: 0x7F06D70
	|-SortedSet.Enumerator<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED7EC4 Offset: 0x7ED7EC4 VA: 0x7ED7EC4
	|-SortedSet.Enumerator<KeyValuePair<object, object>>..cctor
	|
	|-RVA: 0x7EDA18C Offset: 0x7EDA18C VA: 0x7EDA18C
	|-SortedSet.Enumerator<KeyValuePair<uint, bool>>..cctor
	|
	|-RVA: 0x7EDBB3C Offset: 0x7EDBB3C VA: 0x7EDBB3C
	|-SortedSet.Enumerator<KeyValuePair<uint, object>>..cctor
	|
	|-RVA: 0x7F06EC0 Offset: 0x7F06EC0 VA: 0x7F06EC0
	|-SortedSet.Enumerator<__Il2CppFullySharedGenericType>..cctor
	*/
}

// Dll : System.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass52_0<T> // TypeDefIndex: 43308
{

	// Fields
	public int index; // 0x0
	public int count; // 0x0
	public T[] array; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3671C Offset: 0x7B3671C VA: 0x7B3671C
	|-SortedSet.<>c__DisplayClass52_0<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x7B367B8 Offset: 0x7B367B8 VA: 0x7B367B8
	|-SortedSet.<>c__DisplayClass52_0<KeyValuePair<uint, bool>>..ctor
	|
	|-RVA: 0x7B3684C Offset: 0x7B3684C VA: 0x7B3684C
	|-SortedSet.<>c__DisplayClass52_0<KeyValuePair<uint, object>>..ctor
	|
	|-RVA: 0x7B368EC Offset: 0x7B368EC VA: 0x7B368EC
	|-SortedSet.<>c__DisplayClass52_0<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal bool <CopyTo>b__0(SortedSet.Node<T> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B36724 Offset: 0x7B36724 VA: 0x7B36724
	|-SortedSet.<>c__DisplayClass52_0<KeyValuePair<object, object>>.<CopyTo>b__0
	|
	|-RVA: 0x7B367C0 Offset: 0x7B367C0 VA: 0x7B367C0
	|-SortedSet.<>c__DisplayClass52_0<KeyValuePair<uint, bool>>.<CopyTo>b__0
	|
	|-RVA: 0x7B36854 Offset: 0x7B36854 VA: 0x7B36854
	|-SortedSet.<>c__DisplayClass52_0<KeyValuePair<uint, object>>.<CopyTo>b__0
	|
	|-RVA: 0x7B368F4 Offset: 0x7B368F4 VA: 0x7B368F4
	|-SortedSet.<>c__DisplayClass52_0<__Il2CppFullySharedGenericType>.<CopyTo>b__0
	*/
}

// Dll : System.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_0<T> // TypeDefIndex: 43309
{

	// Fields
	public int index; // 0x0
	public object[] objects; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B36D84 Offset: 0x7B36D84 VA: 0x7B36D84
	|-SortedSet.<>c__DisplayClass53_0<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x7B36E94 Offset: 0x7B36E94 VA: 0x7B36E94
	|-SortedSet.<>c__DisplayClass53_0<KeyValuePair<uint, bool>>..ctor
	|
	|-RVA: 0x7B36FA4 Offset: 0x7B36FA4 VA: 0x7B36FA4
	|-SortedSet.<>c__DisplayClass53_0<KeyValuePair<uint, object>>..ctor
	|
	|-RVA: 0x7B370B4 Offset: 0x7B370B4 VA: 0x7B370B4
	|-SortedSet.<>c__DisplayClass53_0<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal bool <System.Collections.ICollection.CopyTo>b__0(SortedSet.Node<T> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B36D8C Offset: 0x7B36D8C VA: 0x7B36D8C
	|-SortedSet.<>c__DisplayClass53_0<KeyValuePair<object, object>>.<System.Collections.ICollection.CopyTo>b__0
	|
	|-RVA: 0x7B36E9C Offset: 0x7B36E9C VA: 0x7B36E9C
	|-SortedSet.<>c__DisplayClass53_0<KeyValuePair<uint, bool>>.<System.Collections.ICollection.CopyTo>b__0
	|
	|-RVA: 0x7B36FAC Offset: 0x7B36FAC VA: 0x7B36FAC
	|-SortedSet.<>c__DisplayClass53_0<KeyValuePair<uint, object>>.<System.Collections.ICollection.CopyTo>b__0
	|
	|-RVA: 0x7B370BC Offset: 0x7B370BC VA: 0x7B370BC
	|-SortedSet.<>c__DisplayClass53_0<__Il2CppFullySharedGenericType>.<System.Collections.ICollection.CopyTo>b__0
	*/
}
