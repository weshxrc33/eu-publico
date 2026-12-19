// Dll : System.dll
// Namespace: System.Security.Cryptography
public class AsnEncodedData // TypeDefIndex: 43231
{

	// Fields
	internal Oid _oid; // 0x10
	internal byte[] _raw; // 0x18

	// Properties
	public Oid Oid { set; }
	public byte[] RawData { get; set; }

	// Methods

	// RVA: 0x8CB1A8C Offset: 0x8CB1A8C VA: 0x8CB1A8C
	protected void .ctor() { }

	// RVA: 0x8CB1A94 Offset: 0x8CB1A94 VA: 0x8CB1A94
	public void set_Oid(Oid value) { }

	// RVA: 0x8CB1B10 Offset: 0x8CB1B10 VA: 0x8CB1B10
	public byte[] get_RawData() { }

	// RVA: 0x8CB1B18 Offset: 0x8CB1B18 VA: 0x8CB1B18
	public void set_RawData(byte[] value) { }

	// RVA: 0x8CB1C20 Offset: 0x8CB1C20 VA: 0x8CB1C20 Slot: 4
	public virtual void CopyFrom(AsnEncodedData asnEncodedData) { }

	// RVA: 0x8CB1D88 Offset: 0x8CB1D88 VA: 0x8CB1D88 Slot: 5
	internal virtual string ToString(bool multiLine) { }

	// RVA: 0x8CB2C0C Offset: 0x8CB2C0C VA: 0x8CB2C0C
	internal string Default(bool multiLine) { }

	// RVA: 0x8CB1F5C Offset: 0x8CB1F5C VA: 0x8CB1F5C
	internal string BasicConstraintsExtension(bool multiLine) { }

	// RVA: 0x8CB2088 Offset: 0x8CB2088 VA: 0x8CB2088
	internal string EnhancedKeyUsageExtension(bool multiLine) { }

	// RVA: 0x8CB21B4 Offset: 0x8CB21B4 VA: 0x8CB21B4
	internal string KeyUsageExtension(bool multiLine) { }

	// RVA: 0x8CB22E0 Offset: 0x8CB22E0 VA: 0x8CB22E0
	internal string SubjectKeyIdentifierExtension(bool multiLine) { }

	// RVA: 0x8CB240C Offset: 0x8CB240C VA: 0x8CB240C
	internal string SubjectAltName(bool multiLine) { }

	// RVA: 0x8CB2814 Offset: 0x8CB2814 VA: 0x8CB2814
	internal string NetscapeCertType(bool multiLine) { }
}
