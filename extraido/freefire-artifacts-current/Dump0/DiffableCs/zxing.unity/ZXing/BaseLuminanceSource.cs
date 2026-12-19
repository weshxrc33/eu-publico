// Dll : zxing.unity.dll
// Namespace: ZXing
public abstract class BaseLuminanceSource : LuminanceSource // TypeDefIndex: 42866
{

	// Fields
	protected byte[] luminances; // 0x18

	// Properties
	public override byte[] Matrix { get; }
	public override bool RotateSupported { get; }

	// Methods

	// RVA: 0x8E4DAF0 Offset: 0x8E4DAF0 VA: 0x8E4DAF0
	protected void .ctor(int width, int height) { }

	// RVA: 0x8E4DBAC Offset: 0x8E4DBAC VA: 0x8E4DBAC Slot: 4
	public override byte[] getRow(int y, byte[] row) { }

	// RVA: 0x8E4DCC0 Offset: 0x8E4DCC0 VA: 0x8E4DCC0 Slot: 5
	public override byte[] get_Matrix() { }

	// RVA: 0x8E4DCC8 Offset: 0x8E4DCC8 VA: 0x8E4DCC8 Slot: 9
	public override LuminanceSource rotateCounterClockwise() { }

	// RVA: 0x8E4DFD0 Offset: 0x8E4DFD0 VA: 0x8E4DFD0 Slot: 8
	public override bool get_RotateSupported() { }

	//  Slot: 10
	protected abstract LuminanceSource CreateLuminanceSource(byte[] newLuminances, int width, int height);
}
