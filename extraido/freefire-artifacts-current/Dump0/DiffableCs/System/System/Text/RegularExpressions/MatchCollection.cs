// Dll : System.dll
// Namespace: System.Text.RegularExpressions
[DebuggerDisplay("Count = {Count}")]
[DefaultMember("Item")]
[DebuggerTypeProxy]
[Serializable]
public class MatchCollection : IList<Match>, ICollection<Match>, IEnumerable<Match>, IEnumerable, IReadOnlyList<Match>, IReadOnlyCollection<Match>, IList, ICollection // TypeDefIndex: 43199
{

	// Fields
	private readonly Regex _regex; // 0x10
	private readonly List<Match> _matches; // 0x18
	private bool _done; // 0x20
	private readonly string _input; // 0x28
	private readonly int _beginning; // 0x30
	private readonly int _length; // 0x34
	private int _startat; // 0x38
	private int _prevlen; // 0x3C

	// Properties
	public bool IsReadOnly { get; }
	public int Count { get; }
	public virtual Match Item { get; }
	public bool IsSynchronized { get; }
	public object SyncRoot { get; }
	private Match System.Collections.Generic.IList<System.Text.RegularExpressions.Match>.Item { get; set; }
	private bool System.Collections.IList.IsFixedSize { get; }
	private object System.Collections.IList.Item { get; set; }

	// Methods

	// RVA: 0x8C90D70 Offset: 0x8C90D70 VA: 0x8C90D70
	internal void .ctor(Regex regex, string input, int beginning, int length, int startat) { }

	// RVA: 0x8C90EC8 Offset: 0x8C90EC8 VA: 0x8C90EC8 Slot: 25
	public bool get_IsReadOnly() { }

	// RVA: 0x8C90ED0 Offset: 0x8C90ED0 VA: 0x8C90ED0 Slot: 32
	public int get_Count() { }

	// RVA: 0x8C90F54 Offset: 0x8C90F54 VA: 0x8C90F54 Slot: 35
	public virtual Match get_Item(int i) { }

	// RVA: 0x8C91164 Offset: 0x8C91164 VA: 0x8C91164 Slot: 17
	public IEnumerator GetEnumerator() { }

	// RVA: 0x8C91220 Offset: 0x8C91220 VA: 0x8C91220 Slot: 16
	private IEnumerator<Match> System.Collections.Generic.IEnumerable<System.Text.RegularExpressions.Match>.GetEnumerator() { }

	// RVA: 0x8C90FC0 Offset: 0x8C90FC0 VA: 0x8C90FC0
	private Match GetMatch(int i) { }

	// RVA: 0x8C90F40 Offset: 0x8C90F40 VA: 0x8C90F40
	private void EnsureInitialized() { }

	// RVA: 0x8C9129C Offset: 0x8C9129C VA: 0x8C9129C Slot: 34
	public bool get_IsSynchronized() { }

	// RVA: 0x8C912A4 Offset: 0x8C912A4 VA: 0x8C912A4 Slot: 33
	public object get_SyncRoot() { }

	// RVA: 0x8C912A8 Offset: 0x8C912A8 VA: 0x8C912A8 Slot: 31
	public void CopyTo(Array array, int arrayIndex) { }

	// RVA: 0x8C9139C Offset: 0x8C9139C VA: 0x8C9139C Slot: 14
	public void CopyTo(Match[] array, int arrayIndex) { }

	// RVA: 0x8C9142C Offset: 0x8C9142C VA: 0x8C9142C Slot: 6
	private int System.Collections.Generic.IList<System.Text.RegularExpressions.Match>.IndexOf(Match item) { }

	// RVA: 0x8C914B4 Offset: 0x8C914B4 VA: 0x8C914B4 Slot: 7
	private void System.Collections.Generic.IList<System.Text.RegularExpressions.Match>.Insert(int index, Match item) { }

	// RVA: 0x8C91508 Offset: 0x8C91508 VA: 0x8C91508 Slot: 8
	private void System.Collections.Generic.IList<System.Text.RegularExpressions.Match>.RemoveAt(int index) { }

	// RVA: 0x8C9155C Offset: 0x8C9155C VA: 0x8C9155C Slot: 4
	private Match System.Collections.Generic.IList<System.Text.RegularExpressions.Match>.get_Item(int index) { }

	// RVA: 0x8C91598 Offset: 0x8C91598 VA: 0x8C91598 Slot: 5
	private void System.Collections.Generic.IList<System.Text.RegularExpressions.Match>.set_Item(int index, Match value) { }

	// RVA: 0x8C915EC Offset: 0x8C915EC VA: 0x8C915EC Slot: 11
	private void System.Collections.Generic.ICollection<System.Text.RegularExpressions.Match>.Add(Match item) { }

	// RVA: 0x8C91640 Offset: 0x8C91640 VA: 0x8C91640 Slot: 12
	private void System.Collections.Generic.ICollection<System.Text.RegularExpressions.Match>.Clear() { }

	// RVA: 0x8C91694 Offset: 0x8C91694 VA: 0x8C91694 Slot: 13
	private bool System.Collections.Generic.ICollection<System.Text.RegularExpressions.Match>.Contains(Match item) { }

	// RVA: 0x8C9171C Offset: 0x8C9171C VA: 0x8C9171C Slot: 15
	private bool System.Collections.Generic.ICollection<System.Text.RegularExpressions.Match>.Remove(Match item) { }

	// RVA: 0x8C91770 Offset: 0x8C91770 VA: 0x8C91770 Slot: 22
	private int System.Collections.IList.Add(object value) { }

	// RVA: 0x8C917C4 Offset: 0x8C917C4 VA: 0x8C917C4 Slot: 24
	private void System.Collections.IList.Clear() { }

	// RVA: 0x8C91818 Offset: 0x8C91818 VA: 0x8C91818 Slot: 23
	private bool System.Collections.IList.Contains(object value) { }

	// RVA: 0x8C91928 Offset: 0x8C91928 VA: 0x8C91928 Slot: 27
	private int System.Collections.IList.IndexOf(object value) { }

	// RVA: 0x8C91A38 Offset: 0x8C91A38 VA: 0x8C91A38 Slot: 28
	private void System.Collections.IList.Insert(int index, object value) { }

	// RVA: 0x8C91A8C Offset: 0x8C91A8C VA: 0x8C91A8C Slot: 26
	private bool System.Collections.IList.get_IsFixedSize() { }

	// RVA: 0x8C91A94 Offset: 0x8C91A94 VA: 0x8C91A94 Slot: 29
	private void System.Collections.IList.Remove(object value) { }

	// RVA: 0x8C91AE8 Offset: 0x8C91AE8 VA: 0x8C91AE8 Slot: 30
	private void System.Collections.IList.RemoveAt(int index) { }

	// RVA: 0x8C91B3C Offset: 0x8C91B3C VA: 0x8C91B3C Slot: 20
	private object System.Collections.IList.get_Item(int index) { }

	// RVA: 0x8C91B78 Offset: 0x8C91B78 VA: 0x8C91B78 Slot: 21
	private void System.Collections.IList.set_Item(int index, object value) { }

	// RVA: 0x8C91BCC Offset: 0x8C91BCC VA: 0x8C91BCC
	internal void .ctor() { }
}

// Dll : System.dll
// Namespace: 
[Serializable]
private sealed class Enumerator : IEnumerator<Match>, IDisposable, IEnumerator // TypeDefIndex: 43198
{

	// Fields
	private readonly MatchCollection _collection; // 0x10
	private int _index; // 0x18

	// Properties
	public Match Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: 0x8C911E0 Offset: 0x8C911E0 VA: 0x8C911E0
	internal void .ctor(MatchCollection collection) { }

	// RVA: 0x8C91C08 Offset: 0x8C91C08 VA: 0x8C91C08 Slot: 6
	public bool MoveNext() { }

	// RVA: 0x8C91C74 Offset: 0x8C91C74 VA: 0x8C91C74 Slot: 4
	public Match get_Current() { }

	// RVA: 0x8C91CE8 Offset: 0x8C91CE8 VA: 0x8C91CE8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }

	// RVA: 0x8C91CEC Offset: 0x8C91CEC VA: 0x8C91CEC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	// RVA: 0x8C91CF8 Offset: 0x8C91CF8 VA: 0x8C91CF8 Slot: 5
	private void System.IDisposable.Dispose() { }
}
