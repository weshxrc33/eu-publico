// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public sealed class DESCryptoServiceProvider : DES // TypeDefIndex: 40492
{

	// Methods

	// RVA: 0x89D7A20 Offset: 0x89D7A20 VA: 0x89D7A20
	public void .ctor() { }

	// RVA: 0x89D7D74 Offset: 0x89D7D74 VA: 0x89D7D74 Slot: 23
	public override ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgbIV) { }

	// RVA: 0x89D7EC8 Offset: 0x89D7EC8 VA: 0x89D7EC8 Slot: 25
	public override ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgbIV) { }

	// RVA: 0x89D801C Offset: 0x89D801C VA: 0x89D801C Slot: 26
	public override void GenerateKey() { }

	// RVA: 0x89D8134 Offset: 0x89D8134 VA: 0x89D8134 Slot: 27
	public override void GenerateIV() { }
}
