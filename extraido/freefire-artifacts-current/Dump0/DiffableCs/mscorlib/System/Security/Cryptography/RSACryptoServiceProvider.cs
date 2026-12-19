// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public sealed class RSACryptoServiceProvider : RSA // TypeDefIndex: 40522
{

	// Fields
	private static CspProviderFlags s_UseMachineKeyStore; // 0x0
	private const int PROV_RSA_FULL = 1;
	private const int AT_KEYEXCHANGE = 1;
	private const int AT_SIGNATURE = 2;
	private KeyPairPersistence store; // 0x20
	private bool persistKey; // 0x28
	private bool persisted; // 0x29
	private bool privateKeyExportable; // 0x2A
	private bool m_disposed; // 0x2B
	private RSAManaged rsa; // 0x30

	// Properties
	public static bool UseMachineKeyStore { get; }
	public override int KeySize { get; }
	public bool PersistKeyInCsp { set; }

	// Methods

	// RVA: 0x89E138C Offset: 0x89E138C VA: 0x89E138C
	public static bool get_UseMachineKeyStore() { }

	// RVA: 0x89E13E4 Offset: 0x89E13E4 VA: 0x89E13E4 Slot: 9
	public override byte[] Encrypt(byte[] data, RSAEncryptionPadding padding) { }

	// RVA: 0x89E1780 Offset: 0x89E1780 VA: 0x89E1780
	private static Exception PaddingModeNotSupported() { }

	// RVA: 0x89E0E24 Offset: 0x89E0E24 VA: 0x89E0E24
	public void .ctor() { }

	// RVA: 0x89E1808 Offset: 0x89E1808 VA: 0x89E1808
	public void .ctor(int dwKeySize) { }

	// RVA: 0x89E1844 Offset: 0x89E1844 VA: 0x89E1844
	private void Common(int dwKeySize, bool parameters) { }

	// RVA: 0x89E1AC8 Offset: 0x89E1AC8 VA: 0x89E1AC8 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x89E1B74 Offset: 0x89E1B74 VA: 0x89E1B74 Slot: 6
	public override int get_KeySize() { }

	// RVA: 0x89E1BB8 Offset: 0x89E1BB8 VA: 0x89E1BB8
	public void set_PersistKeyInCsp(bool value) { }

	// RVA: 0x89E16C4 Offset: 0x89E16C4 VA: 0x89E16C4
	public byte[] Encrypt(byte[] rgb, bool fOAEP) { }

	// RVA: 0x89E1E7C Offset: 0x89E1E7C VA: 0x89E1E7C Slot: 10
	public override byte[] EncryptValue(byte[] rgb) { }

	// RVA: 0x89E1EBC Offset: 0x89E1EBC VA: 0x89E1EBC Slot: 11
	public override RSAParameters ExportParameters(bool includePrivateParameters) { }

	// RVA: 0x89E201C Offset: 0x89E201C VA: 0x89E201C Slot: 12
	public override void ImportParameters(RSAParameters parameters) { }

	// RVA: 0x89E2088 Offset: 0x89E2088 VA: 0x89E2088
	private HashAlgorithm GetHash(object halg) { }

	// RVA: 0x89E22F4 Offset: 0x89E22F4 VA: 0x89E22F4
	private HashAlgorithm GetHashFromString(string name) { }

	// RVA: 0x89E2418 Offset: 0x89E2418 VA: 0x89E2418
	private string GetHashNameFromOID(string oid) { }

	// RVA: 0x89E2628 Offset: 0x89E2628 VA: 0x89E2628
	public bool VerifyData(byte[] buffer, object halg, byte[] signature) { }

	// RVA: 0x89E2744 Offset: 0x89E2744 VA: 0x89E2744 Slot: 5
	protected override void Dispose(bool disposing) { }

	// RVA: 0x89E1BC8 Offset: 0x89E1BC8 VA: 0x89E1BC8
	private void OnKeyGenerated(object sender, EventArgs e) { }
}
