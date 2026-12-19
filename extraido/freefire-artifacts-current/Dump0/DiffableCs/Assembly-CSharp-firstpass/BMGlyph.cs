// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class BMGlyph // TypeDefIndex: 41610
{

	// Fields
	public int index; // 0x10
	public int x; // 0x14
	public int y; // 0x18
	public int width; // 0x1C
	public int height; // 0x20
	public int offsetX; // 0x24
	public int offsetY; // 0x28
	public int advance; // 0x2C
	public int channel; // 0x30
	public List<int> kerning; // 0x38

	// Methods

	// RVA: 0x14B1F00 Offset: 0x14B1F00 VA: 0x14B1F00
	public int GetKerning(int previousChar) { }

	// RVA: 0x14B1FD4 Offset: 0x14B1FD4 VA: 0x14B1FD4
	public void SetKerning(int previousChar, int amount) { }

	// RVA: 0x14B1D74 Offset: 0x14B1D74 VA: 0x14B1D74
	public void Trim(int xMin, int yMin, int xMax, int yMax) { }

	// RVA: 0x14B1B28 Offset: 0x14B1B28 VA: 0x14B1B28
	public void .ctor() { }
}
