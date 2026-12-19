// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public sealed class MD5CryptoServiceProvider : MD5 // TypeDefIndex: 40547
{

	// Fields
	private uint[] _H; // 0x28
	private uint[] buff; // 0x30
	private ulong count; // 0x38
	private byte[] _ProcessingBuffer; // 0x40
	private int _ProcessingBufferCount; // 0x48
	private static readonly uint[] K; // 0x0

	// Methods

	// RVA: 0x89EFAB8 Offset: 0x89EFAB8 VA: 0x89EFAB8
	public void .ctor() { }

	// RVA: 0x89EFB90 Offset: 0x89EFB90 VA: 0x89EFB90 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x89EFC40 Offset: 0x89EFC40 VA: 0x89EFC40 Slot: 13
	protected override void Dispose(bool disposing) { }

	// RVA: 0x89EFCB4 Offset: 0x89EFCB4 VA: 0x89EFCB4 Slot: 18
	protected override void HashCore(byte[] rgb, int ibStart, int cbSize) { }

	// RVA: 0x89F0A54 Offset: 0x89F0A54 VA: 0x89F0A54 Slot: 19
	protected override byte[] HashFinal() { }

	// RVA: 0x89F0F00 Offset: 0x89F0F00 VA: 0x89F0F00 Slot: 20
	public override void Initialize() { }

	// RVA: 0x89EFDC0 Offset: 0x89EFDC0 VA: 0x89EFDC0
	private void ProcessBlock(byte[] inputBuffer, int inputOffset) { }

	// RVA: 0x89F0D20 Offset: 0x89F0D20 VA: 0x89F0D20
	private void ProcessFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount) { }

	// RVA: 0x89F0F78 Offset: 0x89F0F78 VA: 0x89F0F78
	internal void AddLength(ulong length, byte[] buffer, int position) { }

	// RVA: 0x89F1050 Offset: 0x89F1050 VA: 0x89F1050
	private static void .cctor() { }
}
