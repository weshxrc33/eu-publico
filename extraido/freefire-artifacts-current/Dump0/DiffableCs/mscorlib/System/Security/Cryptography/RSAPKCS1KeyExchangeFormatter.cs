// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public class RSAPKCS1KeyExchangeFormatter : AsymmetricKeyExchangeFormatter // TypeDefIndex: 40524
{

	// Fields
	private RandomNumberGenerator RngValue; // 0x10
	private RSA _rsaKey; // 0x18
	private Nullable<bool> _rsaOverridesEncrypt; // 0x20

	// Properties
	public RandomNumberGenerator Rng { get; }
	private bool OverridesEncrypt { get; }

	// Methods

	// RVA: 0x89E1D70 Offset: 0x89E1D70 VA: 0x89E1D70
	public void .ctor(AsymmetricAlgorithm key) { }

	// RVA: 0x89E2D70 Offset: 0x89E2D70 VA: 0x89E2D70
	public RandomNumberGenerator get_Rng() { }

	// RVA: 0x89E2D78 Offset: 0x89E2D78 VA: 0x89E2D78 Slot: 4
	public override byte[] CreateKeyExchange(byte[] rgbData) { }

	// RVA: 0x89E3108 Offset: 0x89E3108 VA: 0x89E3108
	private bool get_OverridesEncrypt() { }
}
