// Dll : System.dll
// Namespace: System.Security.Cryptography
public sealed class OidEnumerator : IEnumerator // TypeDefIndex: 43228
{

	// Fields
	private readonly OidCollection _oids; // 0x10
	private int _current; // 0x18

	// Properties
	public Oid Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: 0x8CB1618 Offset: 0x8CB1618 VA: 0x8CB1618
	internal void .ctor(OidCollection oids) { }

	// RVA: 0x8CB1930 Offset: 0x8CB1930 VA: 0x8CB1930
	public Oid get_Current() { }

	// RVA: 0x8CB1998 Offset: 0x8CB1998 VA: 0x8CB1998 Slot: 5
	private object System.Collections.IEnumerator.get_Current() { }

	// RVA: 0x8CB1A00 Offset: 0x8CB1A00 VA: 0x8CB1A00 Slot: 4
	public bool MoveNext() { }

	// RVA: 0x8CB1A80 Offset: 0x8CB1A80 VA: 0x8CB1A80 Slot: 6
	public void Reset() { }
}
