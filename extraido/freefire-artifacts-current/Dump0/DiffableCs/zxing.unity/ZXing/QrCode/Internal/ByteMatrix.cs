// Dll : zxing.unity.dll
// Namespace: ZXing.QrCode.Internal
[DefaultMember("Item")]
public sealed class ByteMatrix // TypeDefIndex: 42916
{

	// Fields
	private readonly byte[][] bytes; // 0x10
	private readonly int width; // 0x18
	private readonly int height; // 0x1C

	// Properties
	public int Height { get; }
	public int Width { get; }
	public int Item { get; set; }
	public byte[][] Array { get; }

	// Methods

	// RVA: 0x8E69380 Offset: 0x8E69380 VA: 0x8E69380
	public void .ctor(int width, int height) { }

	// RVA: 0x8E6948C Offset: 0x8E6948C VA: 0x8E6948C
	public int get_Height() { }

	// RVA: 0x8E69494 Offset: 0x8E69494 VA: 0x8E69494
	public int get_Width() { }

	// RVA: 0x8E6949C Offset: 0x8E6949C VA: 0x8E6949C
	public int get_Item(int x, int y) { }

	// RVA: 0x8E694E8 Offset: 0x8E694E8 VA: 0x8E694E8
	public void set_Item(int x, int y, int value) { }

	// RVA: 0x8E69534 Offset: 0x8E69534 VA: 0x8E69534
	public byte[][] get_Array() { }

	// RVA: 0x8E6953C Offset: 0x8E6953C VA: 0x8E6953C
	public void set(int x, int y, bool value) { }

	// RVA: 0x8E69588 Offset: 0x8E69588 VA: 0x8E69588
	public void clear(byte value) { }

	// RVA: 0x8E6961C Offset: 0x8E6961C VA: 0x8E6961C Slot: 3
	public override string ToString() { }
}
