// Dll : zxing.unity.dll
// Namespace: ZXing.PDF417.Internal
public class DetectionResultColumn // TypeDefIndex: 42938
{

	// Fields
	[CompilerGenerated]
	private BoundingBox <Box>k__BackingField; // 0x10
	[CompilerGenerated]
	private Codeword[] <Codewords>k__BackingField; // 0x18

	// Properties
	public BoundingBox Box { get; set; }
	public Codeword[] Codewords { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x8E7B64C Offset: 0x8E7B64C VA: 0x8E7B64C
	public BoundingBox get_Box() { }

	[CompilerGenerated]
	// RVA: 0x8E7B654 Offset: 0x8E7B654 VA: 0x8E7B654
	private void set_Box(BoundingBox value) { }

	[CompilerGenerated]
	// RVA: 0x8E7B65C Offset: 0x8E7B65C VA: 0x8E7B65C
	public Codeword[] get_Codewords() { }

	[CompilerGenerated]
	// RVA: 0x8E7B664 Offset: 0x8E7B664 VA: 0x8E7B664
	public void set_Codewords(Codeword[] value) { }

	// RVA: 0x8E7B66C Offset: 0x8E7B66C VA: 0x8E7B66C
	public void .ctor(BoundingBox box) { }

	// RVA: 0x8E7B744 Offset: 0x8E7B744 VA: 0x8E7B744
	public int IndexForRow(int imageRow) { }

	// RVA: 0x8E7B764 Offset: 0x8E7B764 VA: 0x8E7B764
	public Codeword getCodeword(int imageRow) { }

	// RVA: 0x8E7B7C8 Offset: 0x8E7B7C8 VA: 0x8E7B7C8
	public Codeword getCodewordNearby(int imageRow) { }

	// RVA: 0x8E7B7A8 Offset: 0x8E7B7A8 VA: 0x8E7B7A8
	internal int imageRowToCodewordIndex(int imageRow) { }

	// RVA: 0x8E7B8DC Offset: 0x8E7B8DC VA: 0x8E7B8DC
	public void setCodeword(int imageRow, Codeword codeword) { }

	// RVA: 0x8E7B924 Offset: 0x8E7B924 VA: 0x8E7B924 Slot: 3
	public override string ToString() { }
}
