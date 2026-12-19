// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Encryption
internal class PkzipClassicEncryptCryptoTransform : PkzipClassicCryptoBase, ICryptoTransform, IDisposable // TypeDefIndex: 1244
{

	// Properties
	public bool CanReuseTransform { get; }
	public int InputBlockSize { get; }
	public int OutputBlockSize { get; }
	public bool CanTransformMultipleBlocks { get; }

	// Methods

	// RVA: 0x1DC45FC Offset: 0x1DC45FC VA: 0x1DC45FC
	internal void .ctor(byte[] keyBlock) { }

	// RVA: 0x1DC462C Offset: 0x1DC462C VA: 0x1DC462C Slot: 9
	public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount) { }

	// RVA: 0x1DC46BC Offset: 0x1DC46BC VA: 0x1DC46BC Slot: 8
	public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset) { }

	// RVA: 0x1DC47C8 Offset: 0x1DC47C8 VA: 0x1DC47C8 Slot: 7
	public bool get_CanReuseTransform() { }

	// RVA: 0x1DC47D0 Offset: 0x1DC47D0 VA: 0x1DC47D0 Slot: 4
	public int get_InputBlockSize() { }

	// RVA: 0x1DC47D8 Offset: 0x1DC47D8 VA: 0x1DC47D8 Slot: 5
	public int get_OutputBlockSize() { }

	// RVA: 0x1DC47E0 Offset: 0x1DC47E0 VA: 0x1DC47E0 Slot: 6
	public bool get_CanTransformMultipleBlocks() { }

	// RVA: 0x1DC47E8 Offset: 0x1DC47E8 VA: 0x1DC47E8 Slot: 10
	public void Dispose() { }
}
