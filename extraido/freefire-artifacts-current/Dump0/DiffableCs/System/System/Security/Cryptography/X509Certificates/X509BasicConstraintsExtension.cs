// Dll : System.dll
// Namespace: System.Security.Cryptography.X509Certificates
public sealed class X509BasicConstraintsExtension : X509Extension // TypeDefIndex: 43240
{

	// Fields
	internal const string oid = "2.5.29.19";
	internal const string friendlyName = "Basic Constraints";
	private bool _certificateAuthority; // 0x21
	private bool _hasPathLengthConstraint; // 0x22
	private int _pathLengthConstraint; // 0x24
	private AsnDecodeStatus _status; // 0x28

	// Properties
	public bool CertificateAuthority { get; }
	public bool HasPathLengthConstraint { get; }
	public int PathLengthConstraint { get; }

	// Methods

	// RVA: 0x8CB3230 Offset: 0x8CB3230 VA: 0x8CB3230
	public void .ctor() { }

	// RVA: 0x8CB2D50 Offset: 0x8CB2D50 VA: 0x8CB2D50
	public void .ctor(AsnEncodedData encodedBasicConstraints, bool critical) { }

	// RVA: 0x8CB3538 Offset: 0x8CB3538 VA: 0x8CB3538
	public void .ctor(bool certificateAuthority, bool hasPathLengthConstraint, int pathLengthConstraint, bool critical) { }

	// RVA: 0x8CB37F8 Offset: 0x8CB37F8 VA: 0x8CB37F8
	public bool get_CertificateAuthority() { }

	// RVA: 0x8CB3864 Offset: 0x8CB3864 VA: 0x8CB3864
	public bool get_HasPathLengthConstraint() { }

	// RVA: 0x8CB38D0 Offset: 0x8CB38D0 VA: 0x8CB38D0
	public int get_PathLengthConstraint() { }

	// RVA: 0x8CB393C Offset: 0x8CB393C VA: 0x8CB393C Slot: 4
	public override void CopyFrom(AsnEncodedData asnEncodedData) { }

	// RVA: 0x8CB3308 Offset: 0x8CB3308 VA: 0x8CB3308
	internal AsnDecodeStatus Decode(byte[] extension) { }

	// RVA: 0x8CB368C Offset: 0x8CB368C VA: 0x8CB368C
	internal byte[] Encode() { }

	// RVA: 0x8CB3B38 Offset: 0x8CB3B38 VA: 0x8CB3B38 Slot: 5
	internal override string ToString(bool multiLine) { }
}
