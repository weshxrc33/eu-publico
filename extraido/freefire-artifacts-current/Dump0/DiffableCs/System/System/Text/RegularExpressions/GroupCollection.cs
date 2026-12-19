// Dll : System.dll
// Namespace: System.Text.RegularExpressions
[DebuggerTypeProxy]
[DefaultMember(ContainsGenericParameters = -37, pendingShowTime = , MemberName = , "Count = {Count}")]
[Serializable]
public class GroupCollection : IList<Group>, ICollection<Group>, IEnumerable<Group>, IEnumerable, IReadOnlyList<Group>, IReadOnlyCollection<Group>, IList, ICollection // TypeDefIndex: 43195
{

	// Fields
	private readonly Match _match; // 0x10
	private readonly Hashtable _captureMap; // 0x18
	private Group[] _groups; // 0x20

	// Properties
	public bool IsReadOnly { get; }
	public int Count { get; }
	public Group Item { get; }
	public Group Item { get; }
	public bool IsSynchronized { get; }
	public object SyncRoot { get; }
	private Group System.Collections.Generic.IList<System.Text.RegularExpressions.Group>.Item { get; set; }
	private bool System.Collections.IList.IsFixedSize { get; }
	private object System.Collections.IList.Item { get; set; }

	// Methods

	// RVA: 0x8C8E7BC Offset: 0x8C8E7BC VA: 0x8C8E7BC
	internal void .ctor(Match match, Hashtable caps) { }

	// RVA: 0x8C8E80C Offset: 0x8C8E80C VA: 0x8C8E80C Slot: 25
	public bool get_IsReadOnly() { }

	// RVA: 0x8C8E814 Offset: 0x8C8E814 VA: 0x8C8E814 Slot: 32
	public int get_Count() { }

	// RVA: 0x8C8E83C Offset: 0x8C8E83C VA: 0x8C8E83C Slot: 18
	public Group get_Item(int groupnum) { }

	// RVA: 0x8C8E970 Offset: 0x8C8E970 VA: 0x8C8E970
	public Group get_Item(string groupname) { }

	// RVA: 0x8C8EB94 Offset: 0x8C8EB94 VA: 0x8C8EB94 Slot: 17
	public IEnumerator GetEnumerator() { }

	// RVA: 0x8C8EC50 Offset: 0x8C8EC50 VA: 0x8C8EC50 Slot: 16
	private IEnumerator<Group> System.Collections.Generic.IEnumerable<System.Text.RegularExpressions.Group>.GetEnumerator() { }

	// RVA: 0x8C8E840 Offset: 0x8C8E840 VA: 0x8C8E840
	private Group GetGroup(int groupnum) { }

	// RVA: 0x8C8ECCC Offset: 0x8C8ECCC VA: 0x8C8ECCC
	private Group GetGroupImpl(int groupnum) { }

	// RVA: 0x8C8F034 Offset: 0x8C8F034 VA: 0x8C8F034 Slot: 34
	public bool get_IsSynchronized() { }

	// RVA: 0x8C8F03C Offset: 0x8C8F03C VA: 0x8C8F03C Slot: 33
	public object get_SyncRoot() { }

	// RVA: 0x8C8F044 Offset: 0x8C8F044 VA: 0x8C8F044 Slot: 31
	public void CopyTo(Array array, int arrayIndex) { }

	// RVA: 0x8C8F110 Offset: 0x8C8F110 VA: 0x8C8F110 Slot: 14
	public void CopyTo(Group[] array, int arrayIndex) { }

	// RVA: 0x8C8F2D0 Offset: 0x8C8F2D0 VA: 0x8C8F2D0 Slot: 6
	private int System.Collections.Generic.IList<System.Text.RegularExpressions.Group>.IndexOf(Group item) { }

	// RVA: 0x8C8F3C8 Offset: 0x8C8F3C8 VA: 0x8C8F3C8 Slot: 7
	private void System.Collections.Generic.IList<System.Text.RegularExpressions.Group>.Insert(int index, Group item) { }

	// RVA: 0x8C8F41C Offset: 0x8C8F41C VA: 0x8C8F41C Slot: 8
	private void System.Collections.Generic.IList<System.Text.RegularExpressions.Group>.RemoveAt(int index) { }

	// RVA: 0x8C8F470 Offset: 0x8C8F470 VA: 0x8C8F470 Slot: 4
	private Group System.Collections.Generic.IList<System.Text.RegularExpressions.Group>.get_Item(int index) { }

	// RVA: 0x8C8F474 Offset: 0x8C8F474 VA: 0x8C8F474 Slot: 5
	private void System.Collections.Generic.IList<System.Text.RegularExpressions.Group>.set_Item(int index, Group value) { }

	// RVA: 0x8C8F4C8 Offset: 0x8C8F4C8 VA: 0x8C8F4C8 Slot: 11
	private void System.Collections.Generic.ICollection<System.Text.RegularExpressions.Group>.Add(Group item) { }

	// RVA: 0x8C8F51C Offset: 0x8C8F51C VA: 0x8C8F51C Slot: 12
	private void System.Collections.Generic.ICollection<System.Text.RegularExpressions.Group>.Clear() { }

	// RVA: 0x8C8F570 Offset: 0x8C8F570 VA: 0x8C8F570 Slot: 13
	private bool System.Collections.Generic.ICollection<System.Text.RegularExpressions.Group>.Contains(Group item) { }

	// RVA: 0x8C8F634 Offset: 0x8C8F634 VA: 0x8C8F634 Slot: 15
	private bool System.Collections.Generic.ICollection<System.Text.RegularExpressions.Group>.Remove(Group item) { }

	// RVA: 0x8C8F688 Offset: 0x8C8F688 VA: 0x8C8F688 Slot: 22
	private int System.Collections.IList.Add(object value) { }

	// RVA: 0x8C8F6DC Offset: 0x8C8F6DC VA: 0x8C8F6DC Slot: 24
	private void System.Collections.IList.Clear() { }

	// RVA: 0x8C8F730 Offset: 0x8C8F730 VA: 0x8C8F730 Slot: 23
	private bool System.Collections.IList.Contains(object value) { }

	// RVA: 0x8C8F840 Offset: 0x8C8F840 VA: 0x8C8F840 Slot: 27
	private int System.Collections.IList.IndexOf(object value) { }

	// RVA: 0x8C8F950 Offset: 0x8C8F950 VA: 0x8C8F950 Slot: 28
	private void System.Collections.IList.Insert(int index, object value) { }

	// RVA: 0x8C8F9A4 Offset: 0x8C8F9A4 VA: 0x8C8F9A4 Slot: 26
	private bool System.Collections.IList.get_IsFixedSize() { }

	// RVA: 0x8C8F9AC Offset: 0x8C8F9AC VA: 0x8C8F9AC Slot: 29
	private void System.Collections.IList.Remove(object value) { }

	// RVA: 0x8C8FA00 Offset: 0x8C8FA00 VA: 0x8C8FA00 Slot: 30
	private void System.Collections.IList.RemoveAt(int index) { }

	// RVA: 0x8C8FA54 Offset: 0x8C8FA54 VA: 0x8C8FA54 Slot: 20
	private object System.Collections.IList.get_Item(int index) { }

	// RVA: 0x8C8FA58 Offset: 0x8C8FA58 VA: 0x8C8FA58 Slot: 21
	private void System.Collections.IList.set_Item(int index, object value) { }

	// RVA: 0x8C8FAAC Offset: 0x8C8FAAC VA: 0x8C8FAAC
	internal void .ctor() { }
}

// Dll : System.dll
// Namespace: 
private sealed class Enumerator : IEnumerator<Group>, IDisposable, IEnumerator // TypeDefIndex: 43194
{

	// Fields
	private readonly GroupCollection _collection; // 0x10
	private int _index; // 0x18

	// Properties
	public Group Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: 0x8C8EC10 Offset: 0x8C8EC10 VA: 0x8C8EC10
	internal void .ctor(GroupCollection collection) { }

	// RVA: 0x8C8FAE8 Offset: 0x8C8FAE8 VA: 0x8C8FAE8 Slot: 6
	public bool MoveNext() { }

	// RVA: 0x8C8FB40 Offset: 0x8C8FB40 VA: 0x8C8FB40 Slot: 4
	public Group get_Current() { }

	// RVA: 0x8C8FBD0 Offset: 0x8C8FBD0 VA: 0x8C8FBD0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }

	// RVA: 0x8C8FBD4 Offset: 0x8C8FBD4 VA: 0x8C8FBD4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	// RVA: 0x8C8FBE0 Offset: 0x8C8FBE0 VA: 0x8C8FBE0 Slot: 5
	private void System.IDisposable.Dispose() { }
}
