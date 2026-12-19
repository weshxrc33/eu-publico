// Dll : mscorlib.dll
// Namespace: System.Collections
[DebuggerTypeProxy]
[DefaultMember("Item")]
[DebuggerDisplay(colliders = , value__ = , animTimes = , CheckHelicopter = , SHA256 = , )]
[Serializable]
public class ArrayList : IList, ICollection, IEnumerable, ICloneable // TypeDefIndex: 41332
{

	// Fields
	private object[] _items; // 0x10
	private int _size; // 0x18
	private int _version; // 0x1C
	private object _syncRoot; // 0x20

	// Properties
	public virtual int Capacity { set; }
	public virtual int Count { get; }
	public virtual bool IsFixedSize { get; }
	public virtual bool IsReadOnly { get; }
	public virtual bool IsSynchronized { get; }
	public virtual object SyncRoot { get; }
	public virtual object Item { get; set; }

	// Methods

	// RVA: 0x8B2D860 Offset: 0x8B2D860 VA: 0x8B2D860
	public void .ctor() { }

	// RVA: 0x8B3034C Offset: 0x8B3034C VA: 0x8B3034C
	public void .ctor(int capacity) { }

	// RVA: 0x8B30464 Offset: 0x8B30464 VA: 0x8B30464
	public void .ctor(ICollection c) { }

	// RVA: 0x8B3061C Offset: 0x8B3061C VA: 0x8B3061C Slot: 21
	public virtual void set_Capacity(int value) { }

	// RVA: 0x8B30758 Offset: 0x8B30758 VA: 0x8B30758 Slot: 22
	public virtual int get_Count() { }

	// RVA: 0x8B30760 Offset: 0x8B30760 VA: 0x8B30760 Slot: 23
	public virtual bool get_IsFixedSize() { }

	// RVA: 0x8B30768 Offset: 0x8B30768 VA: 0x8B30768 Slot: 24
	public virtual bool get_IsReadOnly() { }

	// RVA: 0x8B30770 Offset: 0x8B30770 VA: 0x8B30770 Slot: 25
	public virtual bool get_IsSynchronized() { }

	// RVA: 0x8B30778 Offset: 0x8B30778 VA: 0x8B30778 Slot: 26
	public virtual object get_SyncRoot() { }

	// RVA: 0x8B30800 Offset: 0x8B30800 VA: 0x8B30800 Slot: 27
	public virtual object get_Item(int index) { }

	// RVA: 0x8B308A8 Offset: 0x8B308A8 VA: 0x8B308A8 Slot: 28
	public virtual void set_Item(int index, object value) { }

	// RVA: 0x8B3099C Offset: 0x8B3099C VA: 0x8B3099C Slot: 29
	public virtual int Add(object value) { }

	// RVA: 0x8B30B28 Offset: 0x8B30B28 VA: 0x8B30B28 Slot: 30
	public virtual void AddRange(ICollection c) { }

	// RVA: 0x8B30B74 Offset: 0x8B30B74 VA: 0x8B30B74 Slot: 31
	public virtual void Clear() { }

	// RVA: 0x8B30BBC Offset: 0x8B30BBC VA: 0x8B30BBC Slot: 32
	public virtual object Clone() { }

	// RVA: 0x8B30C50 Offset: 0x8B30C50 VA: 0x8B30C50 Slot: 33
	public virtual bool Contains(object item) { }

	// RVA: 0x8B30D40 Offset: 0x8B30D40 VA: 0x8B30D40 Slot: 34
	public virtual void CopyTo(Array array, int arrayIndex) { }

	// RVA: 0x8B30AA4 Offset: 0x8B30AA4 VA: 0x8B30AA4
	private void EnsureCapacity(int min) { }

	// RVA: 0x8B30DF8 Offset: 0x8B30DF8 VA: 0x8B30DF8 Slot: 35
	public virtual IEnumerator GetEnumerator() { }

	// RVA: 0x8B30F7C Offset: 0x8B30F7C VA: 0x8B30F7C Slot: 36
	public virtual int IndexOf(object value) { }

	// RVA: 0x8B30F94 Offset: 0x8B30F94 VA: 0x8B30F94 Slot: 37
	public virtual void Insert(int index, object value) { }

	// RVA: 0x8B31138 Offset: 0x8B31138 VA: 0x8B31138 Slot: 38
	public virtual void InsertRange(int index, ICollection c) { }

	// RVA: 0x8B3145C Offset: 0x8B3145C VA: 0x8B3145C Slot: 39
	public virtual void Remove(object obj) { }

	// RVA: 0x8B314CC Offset: 0x8B314CC VA: 0x8B314CC Slot: 40
	public virtual void RemoveAt(int index) { }

	// RVA: 0x8B315B8 Offset: 0x8B315B8 VA: 0x8B315B8 Slot: 41
	public virtual object[] ToArray() { }

	// RVA: 0x8B31654 Offset: 0x8B31654 VA: 0x8B31654 Slot: 42
	public virtual Array ToArray(Type type) { }
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
private sealed class ArrayListEnumeratorSimple : IEnumerator, ICloneable // TypeDefIndex: 41330
{

	// Fields
	private ArrayList _list; // 0x10
	private int _index; // 0x18
	private int _version; // 0x1C
	private object _currentElement; // 0x20
	private bool _isArrayList; // 0x28
	private static object s_dummyObject; // 0x0

	// Properties
	public object Current { get; }

	// Methods

	// RVA: 0x8B30E5C Offset: 0x8B30E5C VA: 0x8B30E5C
	internal void .ctor(ArrayList list) { }

	// RVA: 0x8B31764 Offset: 0x8B31764 VA: 0x8B31764 Slot: 7
	public object Clone() { }

	// RVA: 0x8B3176C Offset: 0x8B3176C VA: 0x8B3176C Slot: 4
	public bool MoveNext() { }

	// RVA: 0x8B31994 Offset: 0x8B31994 VA: 0x8B31994 Slot: 5
	public object get_Current() { }

	// RVA: 0x8B31A8C Offset: 0x8B31A8C VA: 0x8B31A8C Slot: 6
	public void Reset() { }

	// RVA: 0x8B31B64 Offset: 0x8B31B64 VA: 0x8B31B64
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal class ArrayListDebugView // TypeDefIndex: 41331
{
}
