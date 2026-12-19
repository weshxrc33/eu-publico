// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public class RSAOAEPKeyExchangeFormatter : AsymmetricKeyExchangeFormatter // TypeDefIndex: 40523
{

	// Fields
	private RSA _rsaKey; // 0x10
	private Nullable<bool> _rsaOverridesEncrypt; // 0x18

	// Properties
	private bool OverridesEncrypt { get; }

	// Methods

	// RVA: 0x89E1C64 Offset: 0x89E1C64 VA: 0x89E1C64
	public void .ctor(AsymmetricAlgorithm key) { }

	// RVA: 0x89E27A8 Offset: 0x89E27A8 VA: 0x89E27A8 Slot: 4
	public override byte[] CreateKeyExchange(byte[] rgbData) { }

	// RVA: 0x89E29C0 Offset: 0x89E29C0 VA: 0x89E29C0
	private bool get_OverridesEncrypt() { }
}
