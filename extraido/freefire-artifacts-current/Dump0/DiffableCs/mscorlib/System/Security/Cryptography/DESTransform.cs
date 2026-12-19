// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
internal class DESTransform : SymmetricTransform // TypeDefIndex: 40545
{

	// Fields
	internal static readonly int KEY_BIT_SIZE; // 0x0
	internal static readonly int KEY_BYTE_SIZE; // 0x4
	internal static readonly int BLOCK_BIT_SIZE; // 0x8
	internal static readonly int BLOCK_BYTE_SIZE; // 0xC
	private byte[] keySchedule; // 0x58
	private byte[] byteBuff; // 0x60
	private uint[] dwordBuff; // 0x68
	private static readonly uint[] spBoxes; // 0x10
	private static readonly byte[] PC1; // 0x18
	private static readonly byte[] leftRotTotal; // 0x20
	private static readonly byte[] PC2; // 0x28
	internal static readonly uint[] ipTab; // 0x30
	internal static readonly uint[] fpTab; // 0x38

	// Methods

	// RVA: 0x89EE0C4 Offset: 0x89EE0C4 VA: 0x89EE0C4
	internal void .ctor(SymmetricAlgorithm symmAlgo, bool encryption, byte[] key, byte[] iv) { }

	// RVA: 0x89EE8DC Offset: 0x89EE8DC VA: 0x89EE8DC
	private uint CipherFunct(uint r, int n) { }

	// RVA: 0x89EEAF4 Offset: 0x89EEAF4 VA: 0x89EEAF4
	internal static void Permutation(byte[] input, byte[] output, uint[] permTab, bool preSwap) { }

	// RVA: 0x89EEE60 Offset: 0x89EEE60 VA: 0x89EEE60
	private static void BSwap(byte[] byteBuff) { }

	// RVA: 0x89EE440 Offset: 0x89EE440 VA: 0x89EE440
	internal void SetKey(byte[] key) { }

	// RVA: 0x89EEEC4 Offset: 0x89EEEC4 VA: 0x89EEEC4
	public void ProcessBlock(byte[] input, byte[] output) { }

	// RVA: 0x89EF278 Offset: 0x89EF278 VA: 0x89EF278 Slot: 17
	protected override void ECB(byte[] input, byte[] output) { }

	// RVA: 0x89EE344 Offset: 0x89EE344 VA: 0x89EE344
	internal static byte[] GetStrongKey() { }

	// RVA: 0x89EF328 Offset: 0x89EF328 VA: 0x89EF328
	private static void .cctor() { }
}
