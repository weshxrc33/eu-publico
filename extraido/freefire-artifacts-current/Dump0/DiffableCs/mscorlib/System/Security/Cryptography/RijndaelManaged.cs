// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public sealed class RijndaelManaged : Rijndael // TypeDefIndex: 40515
{

	// Methods

	// RVA: 0x89DB204 Offset: 0x89DB204 VA: 0x89DB204
	public void .ctor() { }

	// RVA: 0x89DB378 Offset: 0x89DB378 VA: 0x89DB378 Slot: 23
	public override ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgbIV) { }

	// RVA: 0x89DB58C Offset: 0x89DB58C VA: 0x89DB58C Slot: 25
	public override ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgbIV) { }

	// RVA: 0x89DB694 Offset: 0x89DB694 VA: 0x89DB694 Slot: 26
	public override void GenerateKey() { }

	// RVA: 0x89DB6D8 Offset: 0x89DB6D8 VA: 0x89DB6D8 Slot: 27
	public override void GenerateIV() { }

	// RVA: 0x89DB480 Offset: 0x89DB480 VA: 0x89DB480
	private ICryptoTransform NewEncryptor(byte[] rgbKey, CipherMode mode, byte[] rgbIV, int feedbackSize, RijndaelManagedTransformMode encryptMode) { }
}
