// Dll : System.dll
// Namespace: System.Security.Cryptography
public sealed class Oid // TypeDefIndex: 43226
{

	// Fields
	private string _value; // 0x10
	private string _friendlyName; // 0x18
	private OidGroup _group; // 0x20

	// Properties
	public string Value { get; set; }

	// Methods

	// RVA: 0x8CB11E4 Offset: 0x8CB11E4 VA: 0x8CB11E4
	public void .ctor(string oid) { }

	// RVA: 0x8CB127C Offset: 0x8CB127C VA: 0x8CB127C
	public void .ctor(string value, string friendlyName) { }

	// RVA: 0x8CB12CC Offset: 0x8CB12CC VA: 0x8CB12CC
	public void .ctor(Oid oid) { }

	// RVA: 0x8CB1368 Offset: 0x8CB1368 VA: 0x8CB1368
	public string get_Value() { }

	// RVA: 0x8CB1370 Offset: 0x8CB1370 VA: 0x8CB1370
	public void set_Value(string value) { }
}
