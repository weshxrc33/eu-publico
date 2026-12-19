// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
internal class SHA1Internal // TypeDefIndex: 40552
{

	// Fields
	private const int BLOCK_SIZE_BYTES = 64;
	private uint[] _H; // 0x10
	private ulong count; // 0x18
	private byte[] _ProcessingBuffer; // 0x20
	private int _ProcessingBufferCount; // 0x28
	private uint[] buff; // 0x30

	// Methods

	// RVA: 0x89F315C Offset: 0x89F315C VA: 0x89F315C
	public void .ctor() { }

	// RVA: 0x89F3328 Offset: 0x89F3328 VA: 0x89F3328
	public void HashCore(byte[] rgb, int ibStart, int cbSize) { }

	// RVA: 0x89F42D0 Offset: 0x89F42D0 VA: 0x89F42D0
	public byte[] HashFinal() { }

	// RVA: 0x89F329C Offset: 0x89F329C VA: 0x89F329C
	public void Initialize() { }

	// RVA: 0x89F3434 Offset: 0x89F3434 VA: 0x89F3434
	private void ProcessBlock(byte[] inputBuffer, uint inputOffset) { }

	// RVA: 0x89F4818 Offset: 0x89F4818 VA: 0x89F4818
	private static void InitialiseBuff(uint[] buff, byte[] input, uint inputOffset) { }

	// RVA: 0x89F4DFC Offset: 0x89F4DFC VA: 0x89F4DFC
	private static void FillBuff(uint[] buff) { }

	// RVA: 0x89F4630 Offset: 0x89F4630 VA: 0x89F4630
	private void ProcessFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount) { }

	// RVA: 0x89F4F84 Offset: 0x89F4F84 VA: 0x89F4F84
	internal void AddLength(ulong length, byte[] buffer, int position) { }
}
