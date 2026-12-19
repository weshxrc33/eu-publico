// Dll : zxing.unity.dll
// Namespace: ZXing.Datamatrix.Encoder
public class DefaultPlacement // TypeDefIndex: 43037
{

	// Fields
	private readonly string codewords; // 0x10
	private readonly int numrows; // 0x18
	private readonly int numcols; // 0x1C
	private readonly byte[] bits; // 0x20

	// Methods

	// RVA: 0x8EC7790 Offset: 0x8EC7790 VA: 0x8EC7790
	public void .ctor(string codewords, int numcols, int numrows) { }

	// RVA: 0x8EC7E04 Offset: 0x8EC7E04 VA: 0x8EC7E04
	public bool getBit(int col, int row) { }

	// RVA: 0x8EC9BF0 Offset: 0x8EC9BF0 VA: 0x8EC9BF0
	private void setBit(int col, int row, bool bit) { }

	// RVA: 0x8EC9C2C Offset: 0x8EC9C2C VA: 0x8EC9C2C
	private bool noBit(int col, int row) { }

	// RVA: 0x8EC7854 Offset: 0x8EC7854 VA: 0x8EC7854
	public void place() { }

	// RVA: 0x8ECB250 Offset: 0x8ECB250 VA: 0x8ECB250
	private void module(int row, int col, int pos, int bit) { }

	// RVA: 0x8ECACE8 Offset: 0x8ECACE8 VA: 0x8ECACE8
	private void utah(int row, int col, int pos) { }

	// RVA: 0x8EC9C70 Offset: 0x8EC9C70 VA: 0x8EC9C70
	private void corner1(int pos) { }

	// RVA: 0x8ECA060 Offset: 0x8ECA060 VA: 0x8ECA060
	private void corner2(int pos) { }

	// RVA: 0x8ECA498 Offset: 0x8ECA498 VA: 0x8ECA498
	private void corner3(int pos) { }

	// RVA: 0x8ECA8D0 Offset: 0x8ECA8D0 VA: 0x8ECA8D0
	private void corner4(int pos) { }
}
