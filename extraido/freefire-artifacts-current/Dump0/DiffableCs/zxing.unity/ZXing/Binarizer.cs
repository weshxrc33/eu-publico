// Dll : zxing.unity.dll
// Namespace: ZXing
public abstract class Binarizer // TypeDefIndex: 42867
{

	// Fields
	private readonly LuminanceSource source; // 0x10

	// Properties
	public virtual LuminanceSource LuminanceSource { get; }
	public abstract BitMatrix BlackMatrix { get; }
	public int Width { get; }
	public int Height { get; }

	// Methods

	// RVA: 0x8E4DFD8 Offset: 0x8E4DFD8 VA: 0x8E4DFD8
	protected internal void .ctor(LuminanceSource source) { }

	// RVA: 0x8E4E058 Offset: 0x8E4E058 VA: 0x8E4E058 Slot: 4
	public virtual LuminanceSource get_LuminanceSource() { }

	//  Slot: 5
	public abstract BitArray getBlackRow(int y, BitArray row);

	//  Slot: 6
	public abstract BitMatrix get_BlackMatrix();

	//  Slot: 7
	public abstract Binarizer createBinarizer(LuminanceSource source);

	// RVA: 0x8E4E060 Offset: 0x8E4E060 VA: 0x8E4E060
	public int get_Width() { }

	// RVA: 0x8E4E098 Offset: 0x8E4E098 VA: 0x8E4E098
	public int get_Height() { }
}
