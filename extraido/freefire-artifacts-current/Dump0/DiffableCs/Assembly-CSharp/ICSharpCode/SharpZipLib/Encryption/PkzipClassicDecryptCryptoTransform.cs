// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Encryption
internal class PkzipClassicDecryptCryptoTransform : PkzipClassicCryptoBase, ICryptoTransform, IDisposable // TypeDefIndex: 1245
{

	// Properties
	public bool CanReuseTransform { get; }
	public int InputBlockSize { get; }
	public int OutputBlockSize { get; }
	public bool CanTransformMultipleBlocks { get; }

	// Methods

	// RVA: 0x1DC482C Offset: 0x1DC482C VA: 0x1DC482C
	internal void .ctor(byte[] keyBlock) { }

	// RVA: 0x1DC485C Offset: 0x1DC485C VA: 0x1DC485C Slot: 9
	public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount) { }

	// RVA: 0x1DC48EC Offset: 0x1DC48EC VA: 0x1DC48EC Slot: 8
	public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset) { }

	// RVA: 0x1DC4A00 Offset: 0x1DC4A00 VA: 0x1DC4A00 Slot: 7
	public bool get_CanReuseTransform() { }

	// RVA: 0x1DC4A08 Offset: 0x1DC4A08 VA: 0x1DC4A08 Slot: 4
	public int get_InputBlockSize() { }

	// RVA: 0x1DC4A10 Offset: 0x1DC4A10 VA: 0x1DC4A10 Slot: 5
	public int get_OutputBlockSize() { }

	// RVA: 0x1DC4A18 Offset: 0x1DC4A18 VA: 0x1DC4A18 Slot: 6
	public bool get_CanTransformMultipleBlocks() { }

	// RVA: 0x1DC4A20 Offset: 0x1DC4A20 VA: 0x1DC4A20 Slot: 10
	public void Dispose() { }
}
