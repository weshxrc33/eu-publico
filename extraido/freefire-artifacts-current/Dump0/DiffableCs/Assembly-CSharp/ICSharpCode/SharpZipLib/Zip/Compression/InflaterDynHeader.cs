// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Zip.Compression
internal class InflaterDynHeader // TypeDefIndex: 1229
{

	// Fields
	private const int LNUM = 0;
	private const int DNUM = 1;
	private const int BLNUM = 2;
	private const int BLLENS = 3;
	private const int LENS = 4;
	private const int REPS = 5;
	private static readonly int[] repMin; // 0x0
	private static readonly int[] repBits; // 0x8
	private static readonly int[] BL_ORDER; // 0x10
	private bool m_EnableOptimize; // 0x10
	public InflaterHuffmanTree LitLenTree; // 0x18
	public InflaterHuffmanTree DistTree; // 0x20
	private byte[] blLens; // 0x28
	private byte[] litdistLens; // 0x30
	private InflaterHuffmanTree blTree; // 0x38
	private int mode; // 0x40
	private int lnum; // 0x44
	private int dnum; // 0x48
	private int blnum; // 0x4C
	private int num; // 0x50
	private int repSymbol; // 0x54
	private byte lastLen; // 0x58
	private int ptr; // 0x5C

	// Methods

	// RVA: 0x1CD9138 Offset: 0x1CD9138 VA: 0x1CD9138
	public void .ctor(bool optimize) { }

	// RVA: 0x1CD92B8 Offset: 0x1CD92B8 VA: 0x1CD92B8
	public bool Decode(StreamManipulator input, bool enable_optimize = false) { }

	// RVA: 0x1CD9164 Offset: 0x1CD9164 VA: 0x1CD9164
	public void Clear() { }

	// RVA: 0x1CD9A4C Offset: 0x1CD9A4C VA: 0x1CD9A4C
	public InflaterHuffmanTree BuildLitLenTree(bool enable_optimize = false) { }

	// RVA: 0x1CD9BA8 Offset: 0x1CD9BA8 VA: 0x1CD9BA8
	public InflaterHuffmanTree BuildDistTree(bool enable_optimize = false) { }

	// RVA: 0x1CDB098 Offset: 0x1CDB098 VA: 0x1CDB098
	public byte[] GetLenTreeLens() { }

	// RVA: 0x1CDB114 Offset: 0x1CDB114 VA: 0x1CDB114
	public byte[] GetDistTreeLens() { }

	// RVA: 0x1CDB18C Offset: 0x1CDB18C VA: 0x1CDB18C
	private static void .cctor() { }
}
