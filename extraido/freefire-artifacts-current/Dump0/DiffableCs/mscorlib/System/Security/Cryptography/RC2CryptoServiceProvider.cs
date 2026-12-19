// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public sealed class RC2CryptoServiceProvider : RC2 // TypeDefIndex: 40513
{

	// Fields
	private bool m_use40bitSalt; // 0x48
	private static KeySizes[] s_legalKeySizes; // 0x0

	// Properties
	public override int EffectiveKeySize { get; }

	// Methods

	// RVA: 0x89DAA2C Offset: 0x89DAA2C VA: 0x89DAA2C
	public void .ctor() { }

	// RVA: 0x89DAC48 Offset: 0x89DAC48 VA: 0x89DAC48 Slot: 28
	public override int get_EffectiveKeySize() { }

	// RVA: 0x89DAC50 Offset: 0x89DAC50 VA: 0x89DAC50 Slot: 23
	public override ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgbIV) { }

	// RVA: 0x89DAD20 Offset: 0x89DAD20 VA: 0x89DAD20 Slot: 25
	public override ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgbIV) { }

	// RVA: 0x89DADF0 Offset: 0x89DADF0 VA: 0x89DADF0 Slot: 26
	public override void GenerateKey() { }

	// RVA: 0x89DAE9C Offset: 0x89DAE9C VA: 0x89DAE9C Slot: 27
	public override void GenerateIV() { }

	// RVA: 0x89DAF38 Offset: 0x89DAF38 VA: 0x89DAF38
	private static void .cctor() { }
}
