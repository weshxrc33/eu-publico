// Dll : System.dll
// Namespace: System.Security.Cryptography.X509Certificates
public sealed class X509ChainPolicy // TypeDefIndex: 43248
{

	// Fields
	private OidCollection apps; // 0x10
	private OidCollection cert; // 0x18
	private X509Certificate2Collection store2; // 0x20
	private X509RevocationFlag rflag; // 0x28
	private X509RevocationMode mode; // 0x2C
	private TimeSpan timeout; // 0x30
	private X509VerificationFlags vflags; // 0x38
	private DateTime vtime; // 0x40

	// Methods

	// RVA: 0x8CB4B10 Offset: 0x8CB4B10 VA: 0x8CB4B10
	public void .ctor() { }

	// RVA: 0x8CB4BB0 Offset: 0x8CB4BB0 VA: 0x8CB4BB0
	public void Reset() { }
}
