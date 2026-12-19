// Dll : System.dll
// Namespace: System.Security.Cryptography.X509Certificates
public sealed class X509KeyUsageExtension : X509Extension // TypeDefIndex: 43253
{

	// Fields
	internal const string oid = "2.5.29.15";
	internal const string friendlyName = "Key Usage";
	internal const X509KeyUsageFlags all = 33023;
	private X509KeyUsageFlags _keyUsages; // 0x24
	private AsnDecodeStatus _status; // 0x28

	// Properties
	public X509KeyUsageFlags KeyUsages { get; }

	// Methods

	// RVA: 0x8CB5E30 Offset: 0x8CB5E30 VA: 0x8CB5E30
	public void .ctor() { }

	// RVA: 0x8CB2F78 Offset: 0x8CB2F78 VA: 0x8CB2F78
	public void .ctor(AsnEncodedData encodedKeyUsage, bool critical) { }

	// RVA: 0x8CB6128 Offset: 0x8CB6128 VA: 0x8CB6128
	public void .ctor(X509KeyUsageFlags keyUsages, bool critical) { }

	// RVA: 0x8CB63E0 Offset: 0x8CB63E0 VA: 0x8CB63E0
	public X509KeyUsageFlags get_KeyUsages() { }

	// RVA: 0x8CB644C Offset: 0x8CB644C VA: 0x8CB644C Slot: 4
	public override void CopyFrom(AsnEncodedData asnEncodedData) { }

	// RVA: 0x8CB6230 Offset: 0x8CB6230 VA: 0x8CB6230
	internal X509KeyUsageFlags GetValidFlags(X509KeyUsageFlags flags) { }

	// RVA: 0x8CB5F00 Offset: 0x8CB5F00 VA: 0x8CB5F00
	internal AsnDecodeStatus Decode(byte[] extension) { }

	// RVA: 0x8CB6240 Offset: 0x8CB6240 VA: 0x8CB6240
	internal byte[] Encode() { }

	// RVA: 0x8CB6648 Offset: 0x8CB6648 VA: 0x8CB6648 Slot: 5
	internal override string ToString(bool multiLine) { }
}
