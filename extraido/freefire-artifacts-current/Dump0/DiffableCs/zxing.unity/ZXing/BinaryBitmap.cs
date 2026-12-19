// Dll : zxing.unity.dll
// Namespace: ZXing
public sealed class BinaryBitmap // TypeDefIndex: 42868
{

	// Fields
	private readonly Binarizer binarizer; // 0x10
	private BitMatrix matrix; // 0x18

	// Properties
	public int Width { get; }
	public int Height { get; }
	public BitMatrix BlackMatrix { get; }
	public bool RotateSupported { get; }

	// Methods

	// RVA: 0x8E4D15C Offset: 0x8E4D15C VA: 0x8E4D15C
	public void .ctor(Binarizer binarizer) { }

	// RVA: 0x8E4E0D0 Offset: 0x8E4E0D0 VA: 0x8E4E0D0
	public int get_Width() { }

	// RVA: 0x8E4E110 Offset: 0x8E4E110 VA: 0x8E4E110
	public int get_Height() { }

	// RVA: 0x8E4E150 Offset: 0x8E4E150 VA: 0x8E4E150
	public BitArray getBlackRow(int y, BitArray row) { }

	// RVA: 0x8E4E1A0 Offset: 0x8E4E1A0 VA: 0x8E4E1A0
	public BitMatrix get_BlackMatrix() { }

	// RVA: 0x8E4E210 Offset: 0x8E4E210 VA: 0x8E4E210
	public bool get_RotateSupported() { }

	// RVA: 0x8E4E26C Offset: 0x8E4E26C VA: 0x8E4E26C
	public BinaryBitmap rotateCounterClockwise() { }

	// RVA: 0x8E4E344 Offset: 0x8E4E344 VA: 0x8E4E344 Slot: 3
	public override string ToString() { }
}
