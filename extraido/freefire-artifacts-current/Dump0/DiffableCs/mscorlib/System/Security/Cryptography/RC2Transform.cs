// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
internal class RC2Transform : SymmetricTransform // TypeDefIndex: 40548
{

	// Fields
	private ushort R0; // 0x58
	private ushort R1; // 0x5A
	private ushort R2; // 0x5C
	private ushort R3; // 0x5E
	private ushort[] K; // 0x60
	private int j; // 0x68
	private static readonly byte[] pitable; // 0x0

	// Methods

	// RVA: 0x89F10EC Offset: 0x89F10EC VA: 0x89F10EC
	public void .ctor(RC2 rc2Algo, bool encryption, byte[] key, byte[] iv) { }

	// RVA: 0x89F1670 Offset: 0x89F1670 VA: 0x89F1670 Slot: 17
	protected override void ECB(byte[] input, byte[] output) { }

	// RVA: 0x89F2A00 Offset: 0x89F2A00 VA: 0x89F2A00
	private static void .cctor() { }
}
