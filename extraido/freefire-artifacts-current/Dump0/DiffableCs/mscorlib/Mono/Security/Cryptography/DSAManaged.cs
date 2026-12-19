// Dll : mscorlib.dll
// Namespace: Mono.Security.Cryptography
internal class DSAManaged : DSA // TypeDefIndex: 39892
{

	// Fields
	private bool keypairGenerated; // 0x20
	private bool m_disposed; // 0x21
	private BigInteger p; // 0x28
	private BigInteger q; // 0x30
	private BigInteger g; // 0x38
	private BigInteger x; // 0x40
	private BigInteger y; // 0x48
	private BigInteger j; // 0x50
	private BigInteger seed; // 0x58
	private int counter; // 0x60
	private bool j_missing; // 0x64
	private RandomNumberGenerator rng; // 0x68
	[CompilerGenerated]
	private DSAManaged.KeyGeneratedEventHandler KeyGenerated; // 0x70

	// Properties
	private RandomNumberGenerator Random { get; }
	public override int KeySize { get; }
	public bool PublicOnly { get; }

	// Methods

	// RVA: 0x899A644 Offset: 0x899A644 VA: 0x899A644
	public void .ctor(int dwKeySize) { }

	// RVA: 0x899A720 Offset: 0x899A720 VA: 0x899A720 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x899A7CC Offset: 0x899A7CC VA: 0x899A7CC
	private void Generate() { }

	// RVA: 0x899B3AC Offset: 0x899B3AC VA: 0x899B3AC
	private void GenerateKeyPair() { }

	// RVA: 0x899B838 Offset: 0x899B838 VA: 0x899B838
	private void add(byte[] a, byte[] b, int value) { }

	// RVA: 0x899A828 Offset: 0x899A828 VA: 0x899A828
	private void GenerateParams(int keyLength) { }

	// RVA: 0x899B8C8 Offset: 0x899B8C8 VA: 0x899B8C8
	private RandomNumberGenerator get_Random() { }

	// RVA: 0x899BD44 Offset: 0x899BD44 VA: 0x899BD44 Slot: 6
	public override int get_KeySize() { }

	// RVA: 0x899BD70 Offset: 0x899BD70 VA: 0x899BD70
	public bool get_PublicOnly() { }

	// RVA: 0x899BE00 Offset: 0x899BE00 VA: 0x899BE00
	private byte[] NormalizeArray(byte[] array) { }

	// RVA: 0x899BEAC Offset: 0x899BEAC VA: 0x899BEAC Slot: 9
	public override DSAParameters ExportParameters(bool includePrivateParameters) { }

	// RVA: 0x899C578 Offset: 0x899C578 VA: 0x899C578 Slot: 5
	protected override void Dispose(bool disposing) { }

	[CompilerGenerated]
	// RVA: 0x899CA8C Offset: 0x899CA8C VA: 0x899CA8C
	public void add_KeyGenerated(DSAManaged.KeyGeneratedEventHandler value) { }

	[CompilerGenerated]
	// RVA: 0x899CB30 Offset: 0x899CB30 VA: 0x899CB30
	public void remove_KeyGenerated(DSAManaged.KeyGeneratedEventHandler value) { }
}

// Dll : mscorlib.dll
// Namespace: 
public sealed class KeyGeneratedEventHandler : MulticastDelegate // TypeDefIndex: 39891
{

	// Methods

	// RVA: 0x899CE80 Offset: 0x899CE80 VA: 0x899CE80
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x899CF94 Offset: 0x899CF94 VA: 0x899CF94 Slot: 13
	public virtual void Invoke(object sender, EventArgs e);
}
