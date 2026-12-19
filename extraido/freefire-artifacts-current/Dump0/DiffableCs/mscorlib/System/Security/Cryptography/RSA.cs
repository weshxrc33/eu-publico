// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public abstract class RSA : AsymmetricAlgorithm // TypeDefIndex: 40521
{

	// Methods

	// RVA: 0x89E0DAC Offset: 0x89E0DAC VA: 0x89E0DAC
	protected void .ctor() { }

	// RVA: 0x89E0DB4 Offset: 0x89E0DB4 VA: 0x89E0DB4
	public static RSA Create() { }

	// RVA: 0x89E0E5C Offset: 0x89E0E5C VA: 0x89E0E5C Slot: 9
	public virtual byte[] Encrypt(byte[] data, RSAEncryptionPadding padding) { }

	// RVA: 0x89E0E88 Offset: 0x89E0E88 VA: 0x89E0E88
	private static Exception DerivedClassMustOverride() { }

	// RVA: 0x89E0F10 Offset: 0x89E0F10 VA: 0x89E0F10 Slot: 10
	public virtual byte[] EncryptValue(byte[] rgb) { }

	// RVA: 0x89E0F6C Offset: 0x89E0F6C VA: 0x89E0F6C Slot: 8
	public override string ToXmlString(bool includePrivateParameters) { }

	//  Slot: 11
	public abstract RSAParameters ExportParameters(bool includePrivateParameters);

	//  Slot: 12
	public abstract void ImportParameters(RSAParameters parameters);
}
