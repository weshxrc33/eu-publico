// Dll : mscorlib.dll
// Namespace: Mono.Security.Cryptography
internal class RSAManaged : RSA // TypeDefIndex: 39889
{

	// Fields
	private const int defaultKeySize = 1024;
	private bool isCRTpossible; // 0x20
	private bool keyBlinding; // 0x21
	private bool keypairGenerated; // 0x22
	private bool m_disposed; // 0x23
	private BigInteger d; // 0x28
	private BigInteger p; // 0x30
	private BigInteger q; // 0x38
	private BigInteger dp; // 0x40
	private BigInteger dq; // 0x48
	private BigInteger qInv; // 0x50
	private BigInteger n; // 0x58
	private BigInteger e; // 0x60
	[CompilerGenerated]
	private RSAManaged.KeyGeneratedEventHandler KeyGenerated; // 0x68

	// Properties
	public override int KeySize { get; }
	public bool PublicOnly { get; }

	// Methods

	// RVA: 0x89952A4 Offset: 0x89952A4 VA: 0x89952A4
	public void .ctor(int keySize) { }

	// RVA: 0x8995398 Offset: 0x8995398 VA: 0x8995398 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8995444 Offset: 0x8995444 VA: 0x8995444
	private void GenerateKeyPair() { }

	// RVA: 0x89963CC Offset: 0x89963CC VA: 0x89963CC Slot: 6
	public override int get_KeySize() { }

	// RVA: 0x899647C Offset: 0x899647C VA: 0x899647C
	public bool get_PublicOnly() { }

	// RVA: 0x899666C Offset: 0x899666C VA: 0x899666C Slot: 10
	public override byte[] EncryptValue(byte[] rgb) { }

	// RVA: 0x8996C6C Offset: 0x8996C6C VA: 0x8996C6C Slot: 11
	public override RSAParameters ExportParameters(bool includePrivateParameters) { }

	// RVA: 0x89972D8 Offset: 0x89972D8 VA: 0x89972D8 Slot: 12
	public override void ImportParameters(RSAParameters parameters) { }

	// RVA: 0x89978BC Offset: 0x89978BC VA: 0x89978BC Slot: 5
	protected override void Dispose(bool disposing) { }

	[CompilerGenerated]
	// RVA: 0x8997E88 Offset: 0x8997E88 VA: 0x8997E88
	public void add_KeyGenerated(RSAManaged.KeyGeneratedEventHandler value) { }

	[CompilerGenerated]
	// RVA: 0x8997F2C Offset: 0x8997F2C VA: 0x8997F2C
	public void remove_KeyGenerated(RSAManaged.KeyGeneratedEventHandler value) { }

	// RVA: 0x8997FD0 Offset: 0x8997FD0 VA: 0x8997FD0 Slot: 8
	public override string ToXmlString(bool includePrivateParameters) { }

	// RVA: 0x8996B50 Offset: 0x8996B50 VA: 0x8996B50
	private byte[] GetPaddedValue(BigInteger value, int length) { }
}

// Dll : mscorlib.dll
// Namespace: 
public sealed class KeyGeneratedEventHandler : MulticastDelegate // TypeDefIndex: 39888
{

	// Methods

	// RVA: 0x8998930 Offset: 0x8998930 VA: 0x8998930
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8998A44 Offset: 0x8998A44 VA: 0x8998A44 Slot: 13
	public virtual void Invoke(object sender, EventArgs e);
}
