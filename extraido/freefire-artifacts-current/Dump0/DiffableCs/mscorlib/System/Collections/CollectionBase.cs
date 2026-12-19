// Dll : mscorlib.dll
// Namespace: System.Collections
[Serializable]
public abstract class CollectionBase : IList, ICollection, IEnumerable // TypeDefIndex: 41323
{

	// Fields
	private ArrayList _list; // 0x10

	// Properties
	protected ArrayList InnerList { get; }
	public int Count { get; }
	private bool System.Collections.IList.IsReadOnly { get; }
	private bool System.Collections.IList.IsFixedSize { get; }
	private bool System.Collections.ICollection.IsSynchronized { get; }
	private object System.Collections.ICollection.SyncRoot { get; }
	private object System.Collections.IList.Item { get; set; }

	// Methods

	// RVA: 0x8B2D7A4 Offset: 0x8B2D7A4 VA: 0x8B2D7A4
	protected void .ctor() { }

	// RVA: 0x8B2D8CC Offset: 0x8B2D8CC VA: 0x8B2D8CC
	protected ArrayList get_InnerList() { }

	// RVA: 0x8B2D8D4 Offset: 0x8B2D8D4 VA: 0x8B2D8D4 Slot: 16
	public int get_Count() { }

	// RVA: 0x8B2D910 Offset: 0x8B2D910 VA: 0x8B2D910 Slot: 8
	public void Clear() { }

	// RVA: 0x8B2D988 Offset: 0x8B2D988 VA: 0x8B2D988 Slot: 14
	public void RemoveAt(int index) { }

	// RVA: 0x8B2DC30 Offset: 0x8B2DC30 VA: 0x8B2DC30 Slot: 9
	private bool System.Collections.IList.get_IsReadOnly() { }

	// RVA: 0x8B2DC6C Offset: 0x8B2DC6C VA: 0x8B2DC6C Slot: 10
	private bool System.Collections.IList.get_IsFixedSize() { }

	// RVA: 0x8B2DCA8 Offset: 0x8B2DCA8 VA: 0x8B2DCA8 Slot: 18
	private bool System.Collections.ICollection.get_IsSynchronized() { }

	// RVA: 0x8B2DCE4 Offset: 0x8B2DCE4 VA: 0x8B2DCE4 Slot: 17
	private object System.Collections.ICollection.get_SyncRoot() { }

	// RVA: 0x8B2DD20 Offset: 0x8B2DD20 VA: 0x8B2DD20 Slot: 15
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	// RVA: 0x8B2DD74 Offset: 0x8B2DD74 VA: 0x8B2DD74 Slot: 4
	private object System.Collections.IList.get_Item(int index) { }

	// RVA: 0x8B2DE50 Offset: 0x8B2DE50 VA: 0x8B2DE50 Slot: 5
	private void System.Collections.IList.set_Item(int index, object value) { }

	// RVA: 0x8B2E078 Offset: 0x8B2E078 VA: 0x8B2E078 Slot: 7
	private bool System.Collections.IList.Contains(object value) { }

	// RVA: 0x8B2E0BC Offset: 0x8B2E0BC VA: 0x8B2E0BC Slot: 6
	private int System.Collections.IList.Add(object value) { }

	// RVA: 0x8B2E240 Offset: 0x8B2E240 VA: 0x8B2E240 Slot: 13
	private void System.Collections.IList.Remove(object value) { }

	// RVA: 0x8B2E410 Offset: 0x8B2E410 VA: 0x8B2E410 Slot: 11
	private int System.Collections.IList.IndexOf(object value) { }

	// RVA: 0x8B2E454 Offset: 0x8B2E454 VA: 0x8B2E454 Slot: 12
	private void System.Collections.IList.Insert(int index, object value) { }

	// RVA: 0x8B2E63C Offset: 0x8B2E63C VA: 0x8B2E63C Slot: 19
	public IEnumerator GetEnumerator() { }

	// RVA: 0x8B2E678 Offset: 0x8B2E678 VA: 0x8B2E678 Slot: 20
	protected virtual void OnSet(int index, object oldValue, object newValue) { }

	// RVA: 0x8B2E67C Offset: 0x8B2E67C VA: 0x8B2E67C Slot: 21
	protected virtual void OnInsert(int index, object value) { }

	// RVA: 0x8B2E680 Offset: 0x8B2E680 VA: 0x8B2E680 Slot: 22
	protected virtual void OnClear() { }

	// RVA: 0x8B2E684 Offset: 0x8B2E684 VA: 0x8B2E684 Slot: 23
	protected virtual void OnRemove(int index, object value) { }

	// RVA: 0x8B2E688 Offset: 0x8B2E688 VA: 0x8B2E688 Slot: 24
	protected virtual void OnValidate(object value) { }

	// RVA: 0x8B2E6E4 Offset: 0x8B2E6E4 VA: 0x8B2E6E4 Slot: 25
	protected virtual void OnSetComplete(int index, object oldValue, object newValue) { }

	// RVA: 0x8B2E6E8 Offset: 0x8B2E6E8 VA: 0x8B2E6E8 Slot: 26
	protected virtual void OnInsertComplete(int index, object value) { }

	// RVA: 0x8B2E6EC Offset: 0x8B2E6EC VA: 0x8B2E6EC Slot: 27
	protected virtual void OnClearComplete() { }

	// RVA: 0x8B2E6F0 Offset: 0x8B2E6F0 VA: 0x8B2E6F0 Slot: 28
	protected virtual void OnRemoveComplete(int index, object value) { }
}
