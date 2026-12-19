// Dll : zxing.unity.dll
// Namespace: ZXing
public abstract class LuminanceSource // TypeDefIndex: 42874
{

	// Fields
	private int width; // 0x10
	private int height; // 0x14

	// Properties
	public abstract byte[] Matrix { get; }
	public virtual int Width { get; }
	public virtual int Height { get; }
	public virtual bool RotateSupported { get; }

	// Methods

	// RVA: 0x8E4DB74 Offset: 0x8E4DB74 VA: 0x8E4DB74
	protected void .ctor(int width, int height) { }

	//  Slot: 4
	public abstract byte[] getRow(int y, byte[] row);

	//  Slot: 5
	public abstract byte[] get_Matrix();

	// RVA: 0x8E4F138 Offset: 0x8E4F138 VA: 0x8E4F138 Slot: 6
	public virtual int get_Width() { }

	// RVA: 0x8E4F140 Offset: 0x8E4F140 VA: 0x8E4F140 Slot: 7
	public virtual int get_Height() { }

	// RVA: 0x8E4F148 Offset: 0x8E4F148 VA: 0x8E4F148 Slot: 8
	public virtual bool get_RotateSupported() { }

	// RVA: 0x8E4F150 Offset: 0x8E4F150 VA: 0x8E4F150 Slot: 9
	public virtual LuminanceSource rotateCounterClockwise() { }

	// RVA: 0x8E4F1A4 Offset: 0x8E4F1A4 VA: 0x8E4F1A4 Slot: 3
	public override string ToString() { }
}
