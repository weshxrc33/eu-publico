// Dll : System.dll
// Namespace: System.Security.Cryptography.X509Certificates
public sealed class PublicKey // TypeDefIndex: 43239
{

	// Fields
	private AsnEncodedData _keyValue; // 0x10
	private AsnEncodedData _params; // 0x18
	private Oid _oid; // 0x20
	private static byte[] Empty; // 0x0

	// Properties
	public AsnEncodedData EncodedKeyValue { get; }
	public AsnEncodedData EncodedParameters { get; }
	public Oid Oid { get; }

	// Methods

	// RVA: 0x8CB31A0 Offset: 0x8CB31A0 VA: 0x8CB31A0
	public AsnEncodedData get_EncodedKeyValue() { }

	// RVA: 0x8CB31A8 Offset: 0x8CB31A8 VA: 0x8CB31A8
	public AsnEncodedData get_EncodedParameters() { }

	// RVA: 0x8CB31B0 Offset: 0x8CB31B0 VA: 0x8CB31B0
	public Oid get_Oid() { }

	// RVA: 0x8CB31B8 Offset: 0x8CB31B8 VA: 0x8CB31B8
	private static void .cctor() { }
}
