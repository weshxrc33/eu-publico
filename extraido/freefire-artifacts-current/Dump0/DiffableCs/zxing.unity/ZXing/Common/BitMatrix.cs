// Dll : zxing.unity.dll
// Namespace: ZXing.Common
[DefaultMember("Item")]
public sealed class BitMatrix // TypeDefIndex: 43062
{

	// Fields
	private int width; // 0x10
	private int height; // 0x14
	private int rowSize; // 0x18
	private int[] bits; // 0x20

	// Properties
	public int Width { get; }
	public int Height { get; }
	public bool Item { get; set; }

	// Methods

	// RVA: 0x8EDE900 Offset: 0x8EDE900 VA: 0x8EDE900
	public int get_Width() { }

	// RVA: 0x8EDE908 Offset: 0x8EDE908 VA: 0x8EDE908
	public int get_Height() { }

	// RVA: 0x8EDE910 Offset: 0x8EDE910 VA: 0x8EDE910
	public void .ctor(int dimension) { }

	// RVA: 0x8ED4B8C Offset: 0x8ED4B8C VA: 0x8ED4B8C
	public void .ctor(int width, int height) { }

	// RVA: 0x8EDE918 Offset: 0x8EDE918 VA: 0x8EDE918
	internal void .ctor(int width, int height, int rowSize, int[] bits) { }

	// RVA: 0x8ED5620 Offset: 0x8ED5620 VA: 0x8ED5620
	public bool get_Item(int x, int y) { }

	// RVA: 0x8ED5890 Offset: 0x8ED5890 VA: 0x8ED5890
	public void set_Item(int x, int y, bool value) { }

	// RVA: 0x8EDE970 Offset: 0x8EDE970 VA: 0x8EDE970
	public void flip(int x, int y) { }

	// RVA: 0x8EDE9C0 Offset: 0x8EDE9C0 VA: 0x8EDE9C0
	public void flip() { }

	// RVA: 0x8EDEA4C Offset: 0x8EDEA4C VA: 0x8EDEA4C
	public void flipWhen(Func<int, int, bool> shouldBeFlipped) { }

	// RVA: 0x8EDEB2C Offset: 0x8EDEB2C VA: 0x8EDEB2C
	public void setRegion(int left, int top, int width, int height) { }

	// RVA: 0x8EDEC74 Offset: 0x8EDEC74 VA: 0x8EDEC74
	public BitArray getRow(int y, BitArray row) { }

	// RVA: 0x8EDEDAC Offset: 0x8EDEDAC VA: 0x8EDEDAC
	public void setRow(int y, BitArray row) { }

	// RVA: 0x8EDEDDC Offset: 0x8EDEDDC VA: 0x8EDEDDC
	public void rotate180() { }

	// RVA: 0x8EDEF1C Offset: 0x8EDEF1C VA: 0x8EDEF1C
	public void rotate90() { }

	// RVA: 0x8EDF0A0 Offset: 0x8EDF0A0 VA: 0x8EDF0A0
	public int[] getEnclosingRectangle() { }

	// RVA: 0x8EDF278 Offset: 0x8EDF278 VA: 0x8EDF278
	public int[] getTopLeftOnBit() { }

	// RVA: 0x8EDF380 Offset: 0x8EDF380 VA: 0x8EDF380
	public int[] getBottomRightOnBit() { }

	// RVA: 0x8EDF46C Offset: 0x8EDF46C VA: 0x8EDF46C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8EDF584 Offset: 0x8EDF584 VA: 0x8EDF584 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8EDF614 Offset: 0x8EDF614 VA: 0x8EDF614 Slot: 3
	public override string ToString() { }

	// RVA: 0x8EDF68C Offset: 0x8EDF68C VA: 0x8EDF68C
	public string ToString(string setString, string unsetString, string lineSeparator) { }

	// RVA: 0x8EDF690 Offset: 0x8EDF690 VA: 0x8EDF690
	private string buildToString(string setString, string unsetString, string lineSeparator) { }

	// RVA: 0x8EDF7EC Offset: 0x8EDF7EC VA: 0x8EDF7EC
	public object Clone() { }
}
