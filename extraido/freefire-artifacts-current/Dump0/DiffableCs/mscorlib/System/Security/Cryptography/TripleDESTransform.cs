// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
internal class TripleDESTransform : SymmetricTransform // TypeDefIndex: 40554
{

	// Fields
	private DESTransform E1; // 0x58
	private DESTransform D2; // 0x60
	private DESTransform E3; // 0x68
	private DESTransform D1; // 0x70
	private DESTransform E2; // 0x78
	private DESTransform D3; // 0x80

	// Methods

	// RVA: 0x89F5258 Offset: 0x89F5258 VA: 0x89F5258
	public void .ctor(TripleDES algo, bool encryption, byte[] key, byte[] iv) { }

	// RVA: 0x89F5668 Offset: 0x89F5668 VA: 0x89F5668 Slot: 17
	protected override void ECB(byte[] input, byte[] output) { }

	// RVA: 0x89F55B0 Offset: 0x89F55B0 VA: 0x89F55B0
	internal static byte[] GetStrongKey() { }
}
