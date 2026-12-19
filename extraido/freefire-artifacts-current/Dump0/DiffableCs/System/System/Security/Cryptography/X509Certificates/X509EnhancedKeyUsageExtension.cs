// Dll : System.dll
// Namespace: System.Security.Cryptography.X509Certificates
public sealed class X509EnhancedKeyUsageExtension : X509Extension // TypeDefIndex: 43250
{

	// Fields
	private OidCollection _enhKeyUsage; // 0x28
	private AsnDecodeStatus _status; // 0x30

	// Methods

	// RVA: 0x8CB4E2C Offset: 0x8CB4E2C VA: 0x8CB4E2C
	public void .ctor() { }

	// RVA: 0x8CB2E64 Offset: 0x8CB2E64 VA: 0x8CB2E64
	public void .ctor(AsnEncodedData encodedEnhancedKeyUsages, bool critical) { }

	// RVA: 0x8CB5238 Offset: 0x8CB5238 VA: 0x8CB5238
	public void .ctor(OidCollection enhancedKeyUsages, bool critical) { }

	// RVA: 0x8CB5780 Offset: 0x8CB5780 VA: 0x8CB5780 Slot: 4
	public override void CopyFrom(AsnEncodedData asnEncodedData) { }

	// RVA: 0x8CB4EFC Offset: 0x8CB4EFC VA: 0x8CB4EFC
	internal AsnDecodeStatus Decode(byte[] extension) { }

	// RVA: 0x8CB5530 Offset: 0x8CB5530 VA: 0x8CB5530
	internal byte[] Encode() { }

	// RVA: 0x8CB597C Offset: 0x8CB597C VA: 0x8CB597C Slot: 5
	internal override string ToString(bool multiLine) { }
}
