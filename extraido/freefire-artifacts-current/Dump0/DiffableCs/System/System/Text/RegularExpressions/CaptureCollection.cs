// Dll : System.dll
// Namespace: System.Text.RegularExpressions
[DebuggerTypeProxy]
[DebuggerDisplay(, , , , , , System.Collections.Generic.IEnumerator<System.Object>.Current = , , "Item")]
public class CaptureCollection : IList<Capture>, ICollection<Capture>, IEnumerable<Capture>, IEnumerable, IReadOnlyList<Capture>, IReadOnlyCollection<Capture>, IList, ICollection // TypeDefIndex: 43191
{

	// Fields
	private readonly Group _group; // 0x10
	private readonly int _capcount; // 0x18
	private Capture[] _captures; // 0x20

	// Properties
	public bool IsReadOnly { get; }
	public int Count { get; }
	public Capture Item { get; }
	public bool IsSynchronized { get; }
	public object SyncRoot { get; }
	private Capture System.Collections.Generic.IList<System.Text.RegularExpressions.Capture>.Item { get; set; }
	private bool System.Collections.IList.IsFixedSize { get; }
	private object System.Collections.IList.Item { get; set; }

	// Methods

	// RVA: 0x8C8D608 Offset: 0x8C8D608 VA: 0x8C8D608
	internal void .ctor(Group group) { }

	// RVA: 0x8C8D660 Offset: 0x8C8D660 VA: 0x8C8D660 Slot: 25
	public bool get_IsReadOnly() { }

	// RVA: 0x8C8D668 Offset: 0x8C8D668 VA: 0x8C8D668 Slot: 32
	public int get_Count() { }

	// RVA: 0x8C8D670 Offset: 0x8C8D670 VA: 0x8C8D670 Slot: 18
	public Capture get_Item(int i) { }

	// RVA: 0x8C8D744 Offset: 0x8C8D744 VA: 0x8C8D744 Slot: 17
	public IEnumerator GetEnumerator() { }

	// RVA: 0x8C8D800 Offset: 0x8C8D800 VA: 0x8C8D800 Slot: 16
	private IEnumerator<Capture> System.Collections.Generic.IEnumerable<System.Text.RegularExpressions.Capture>.GetEnumerator() { }

	// RVA: 0x8C8D674 Offset: 0x8C8D674 VA: 0x8C8D674
	private Capture GetCapture(int i) { }

	// RVA: 0x8C8D87C Offset: 0x8C8D87C VA: 0x8C8D87C
	internal void ForceInitialized() { }

	// RVA: 0x8C8DA08 Offset: 0x8C8DA08 VA: 0x8C8DA08 Slot: 34
	public bool get_IsSynchronized() { }

	// RVA: 0x8C8DA10 Offset: 0x8C8DA10 VA: 0x8C8DA10 Slot: 33
	public object get_SyncRoot() { }

	// RVA: 0x8C8DA18 Offset: 0x8C8DA18 VA: 0x8C8DA18 Slot: 31
	public void CopyTo(Array array, int arrayIndex) { }

	// RVA: 0x8C8DAD4 Offset: 0x8C8DAD4 VA: 0x8C8DAD4 Slot: 14
	public void CopyTo(Capture[] array, int arrayIndex) { }

	// RVA: 0x8C8DC78 Offset: 0x8C8DC78 VA: 0x8C8DC78 Slot: 6
	private int System.Collections.Generic.IList<System.Text.RegularExpressions.Capture>.IndexOf(Capture item) { }

	// RVA: 0x8C8DD40 Offset: 0x8C8DD40 VA: 0x8C8DD40 Slot: 7
	private void System.Collections.Generic.IList<System.Text.RegularExpressions.Capture>.Insert(int index, Capture item) { }

	// RVA: 0x8C8DD94 Offset: 0x8C8DD94 VA: 0x8C8DD94 Slot: 8
	private void System.Collections.Generic.IList<System.Text.RegularExpressions.Capture>.RemoveAt(int index) { }

	// RVA: 0x8C8DDE8 Offset: 0x8C8DDE8 VA: 0x8C8DDE8 Slot: 4
	private Capture System.Collections.Generic.IList<System.Text.RegularExpressions.Capture>.get_Item(int index) { }

	// RVA: 0x8C8DDEC Offset: 0x8C8DDEC VA: 0x8C8DDEC Slot: 5
	private void System.Collections.Generic.IList<System.Text.RegularExpressions.Capture>.set_Item(int index, Capture value) { }

	// RVA: 0x8C8DE40 Offset: 0x8C8DE40 VA: 0x8C8DE40 Slot: 11
	private void System.Collections.Generic.ICollection<System.Text.RegularExpressions.Capture>.Add(Capture item) { }

	// RVA: 0x8C8DE94 Offset: 0x8C8DE94 VA: 0x8C8DE94 Slot: 12
	private void System.Collections.Generic.ICollection<System.Text.RegularExpressions.Capture>.Clear() { }

	// RVA: 0x8C8DEE8 Offset: 0x8C8DEE8 VA: 0x8C8DEE8 Slot: 13
	private bool System.Collections.Generic.ICollection<System.Text.RegularExpressions.Capture>.Contains(Capture item) { }

	// RVA: 0x8C8DFAC Offset: 0x8C8DFAC VA: 0x8C8DFAC Slot: 15
	private bool System.Collections.Generic.ICollection<System.Text.RegularExpressions.Capture>.Remove(Capture item) { }

	// RVA: 0x8C8E000 Offset: 0x8C8E000 VA: 0x8C8E000 Slot: 22
	private int System.Collections.IList.Add(object value) { }

	// RVA: 0x8C8E054 Offset: 0x8C8E054 VA: 0x8C8E054 Slot: 24
	private void System.Collections.IList.Clear() { }

	// RVA: 0x8C8E0A8 Offset: 0x8C8E0A8 VA: 0x8C8E0A8 Slot: 23
	private bool System.Collections.IList.Contains(object value) { }

	// RVA: 0x8C8E1B8 Offset: 0x8C8E1B8 VA: 0x8C8E1B8 Slot: 27
	private int System.Collections.IList.IndexOf(object value) { }

	// RVA: 0x8C8E2C8 Offset: 0x8C8E2C8 VA: 0x8C8E2C8 Slot: 28
	private void System.Collections.IList.Insert(int index, object value) { }

	// RVA: 0x8C8E31C Offset: 0x8C8E31C VA: 0x8C8E31C Slot: 26
	private bool System.Collections.IList.get_IsFixedSize() { }

	// RVA: 0x8C8E324 Offset: 0x8C8E324 VA: 0x8C8E324 Slot: 29
	private void System.Collections.IList.Remove(object value) { }

	// RVA: 0x8C8E378 Offset: 0x8C8E378 VA: 0x8C8E378 Slot: 30
	private void System.Collections.IList.RemoveAt(int index) { }

	// RVA: 0x8C8E3CC Offset: 0x8C8E3CC VA: 0x8C8E3CC Slot: 20
	private object System.Collections.IList.get_Item(int index) { }

	// RVA: 0x8C8E3D0 Offset: 0x8C8E3D0 VA: 0x8C8E3D0 Slot: 21
	private void System.Collections.IList.set_Item(int index, object value) { }
}

// Dll : System.dll
// Namespace: 
[Serializable]
private sealed class Enumerator : IEnumerator<Capture>, IDisposable, IEnumerator // TypeDefIndex: 43190
{

	// Fields
	private readonly CaptureCollection _collection; // 0x10
	private int _index; // 0x18

	// Properties
	public Capture Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: 0x8C8D7C0 Offset: 0x8C8D7C0 VA: 0x8C8D7C0
	internal void .ctor(CaptureCollection collection) { }

	// RVA: 0x8C8E424 Offset: 0x8C8E424 VA: 0x8C8E424 Slot: 6
	public bool MoveNext() { }

	// RVA: 0x8C8E464 Offset: 0x8C8E464 VA: 0x8C8E464 Slot: 4
	public Capture get_Current() { }

	// RVA: 0x8C8E4E4 Offset: 0x8C8E4E4 VA: 0x8C8E4E4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }

	// RVA: 0x8C8E4E8 Offset: 0x8C8E4E8 VA: 0x8C8E4E8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	// RVA: 0x8C8E4F4 Offset: 0x8C8E4F4 VA: 0x8C8E4F4 Slot: 5
	private void System.IDisposable.Dispose() { }
}
