// Dll : System.dll
// Namespace: System.Security.Cryptography
[DefaultMember("Item")]
public sealed class OidCollection : ICollection, IEnumerable // TypeDefIndex: 43227
{

	// Fields
	private readonly List<Oid> _list; // 0x10

	// Properties
	public Oid Item { get; }
	public int Count { get; }
	public bool IsSynchronized { get; }
	public object SyncRoot { get; }

	// Methods

	// RVA: 0x8CB1378 Offset: 0x8CB1378 VA: 0x8CB1378
	public void .ctor() { }

	// RVA: 0x8CB1404 Offset: 0x8CB1404 VA: 0x8CB1404
	public int Add(Oid oid) { }

	// RVA: 0x8CB14EC Offset: 0x8CB14EC VA: 0x8CB14EC
	public Oid get_Item(int index) { }

	// RVA: 0x8CB1550 Offset: 0x8CB1550 VA: 0x8CB1550 Slot: 5
	public int get_Count() { }

	// RVA: 0x8CB159C Offset: 0x8CB159C VA: 0x8CB159C
	public OidEnumerator GetEnumerator() { }

	// RVA: 0x8CB1658 Offset: 0x8CB1658 VA: 0x8CB1658 Slot: 8
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x8CB16D4 Offset: 0x8CB16D4 VA: 0x8CB16D4 Slot: 4
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	// RVA: 0x8CB1924 Offset: 0x8CB1924 VA: 0x8CB1924 Slot: 7
	public bool get_IsSynchronized() { }

	// RVA: 0x8CB192C Offset: 0x8CB192C VA: 0x8CB192C Slot: 6
	public object get_SyncRoot() { }
}
