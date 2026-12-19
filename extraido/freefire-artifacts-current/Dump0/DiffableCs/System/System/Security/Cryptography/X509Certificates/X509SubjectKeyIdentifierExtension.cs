// Dll : System.dll
// Namespace: System.Security.Cryptography.X509Certificates
public sealed class X509SubjectKeyIdentifierExtension : X509Extension // TypeDefIndex: 43254
{

	// Fields
	internal const string oid = "2.5.29.14";
	internal const string friendlyName = "Subject Key Identifier";
	private byte[] _subjectKeyIdentifier; // 0x28
	private string _ski; // 0x30
	private AsnDecodeStatus _status; // 0x38

	// Properties
	public string SubjectKeyIdentifier { get; }

	// Methods

	// RVA: 0x8CB6BF4 Offset: 0x8CB6BF4 VA: 0x8CB6BF4
	public void .ctor() { }

	// RVA: 0x8CB308C Offset: 0x8CB308C VA: 0x8CB308C
	public void .ctor(AsnEncodedData encodedSubjectKeyIdentifier, bool critical) { }

	// RVA: 0x8CB6E84 Offset: 0x8CB6E84 VA: 0x8CB6E84
	public void .ctor(byte[] subjectKeyIdentifier, bool critical) { }

	// RVA: 0x8CB7184 Offset: 0x8CB7184 VA: 0x8CB7184
	public void .ctor(string subjectKeyIdentifier, bool critical) { }

	// RVA: 0x8CB7530 Offset: 0x8CB7530 VA: 0x8CB7530
	public void .ctor(PublicKey key, bool critical) { }

	// RVA: 0x8CB753C Offset: 0x8CB753C VA: 0x8CB753C
	public void .ctor(PublicKey key, X509SubjectKeyIdentifierHashAlgorithm algorithm, bool critical) { }

	// RVA: 0x8CB79AC Offset: 0x8CB79AC VA: 0x8CB79AC
	public string get_SubjectKeyIdentifier() { }

	// RVA: 0x8CB7A44 Offset: 0x8CB7A44 VA: 0x8CB7A44 Slot: 4
	public override void CopyFrom(AsnEncodedData asnEncodedData) { }

	// RVA: 0x8CB7C40 Offset: 0x8CB7C40 VA: 0x8CB7C40
	internal static byte FromHexChar(char c) { }

	// RVA: 0x8CB7C80 Offset: 0x8CB7C80 VA: 0x8CB7C80
	internal static byte FromHexChars(char c1, char c2) { }

	// RVA: 0x8CB7390 Offset: 0x8CB7390 VA: 0x8CB7390
	internal static byte[] FromHex(string hex) { }

	// RVA: 0x8CB6CC4 Offset: 0x8CB6CC4 VA: 0x8CB6CC4
	internal AsnDecodeStatus Decode(byte[] extension) { }

	// RVA: 0x8CB70FC Offset: 0x8CB70FC VA: 0x8CB70FC
	internal byte[] Encode() { }

	// RVA: 0x8CB7D1C Offset: 0x8CB7D1C VA: 0x8CB7D1C Slot: 5
	internal override string ToString(bool multiLine) { }
}
