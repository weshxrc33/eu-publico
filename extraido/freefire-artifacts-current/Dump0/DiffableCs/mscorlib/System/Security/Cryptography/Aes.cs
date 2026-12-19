// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[TypeForwardedFrom("System.Core, Version=2.0.5.0, Culture=Neutral, PublicKeyToken=7cec85d7bea7798e")]
public abstract class Aes : SymmetricAlgorithm // TypeDefIndex: 40478
{

	// Fields
	private static KeySizes[] s_legalBlockSizes; // 0x0
	private static KeySizes[] s_legalKeySizes; // 0x8

	// Methods

	// RVA: 0x89D66BC Offset: 0x89D66BC VA: 0x89D66BC
	protected void .ctor() { }

	// RVA: 0x89D676C Offset: 0x89D676C VA: 0x89D676C
	public static Aes Create() { }

	// RVA: 0x89D67F8 Offset: 0x89D67F8 VA: 0x89D67F8
	public static Aes Create(string algorithmName) { }

	// RVA: 0x89D68F8 Offset: 0x89D68F8 VA: 0x89D68F8
	private static void .cctor() { }
}
