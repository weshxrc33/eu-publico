// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Zip.Compression
public class DeflaterHuffman // TypeDefIndex: 1226
{

	// Fields
	private const int BUFSIZE = 16384;
	private const int LITERAL_NUM = 286;
	private const int DIST_NUM = 30;
	private const int BITLEN_NUM = 19;
	private const int REP_3_6 = 16;
	private const int REP_3_10 = 17;
	private const int REP_11_138 = 18;
	private const int EOF_SYMBOL = 256;
	private static readonly int[] BL_ORDER; // 0x0
	private static readonly byte[] bit4Reverse; // 0x8
	private static short[] staticLCodes; // 0x10
	private static byte[] staticLLength; // 0x18
	private static short[] staticDCodes; // 0x20
	private static byte[] staticDLength; // 0x28
	public DeflaterPending pending; // 0x10
	private DeflaterHuffman.Tree literalTree; // 0x18
	private DeflaterHuffman.Tree distTree; // 0x20
	private DeflaterHuffman.Tree blTree; // 0x28
	private short[] d_buf; // 0x30
	private byte[] l_buf; // 0x38
	private int last_lit; // 0x40
	private int extra_bits; // 0x44

	// Methods

	// RVA: 0x1CD582C Offset: 0x1CD582C VA: 0x1CD582C
	private static void .cctor() { }

	// RVA: 0x1CD39B8 Offset: 0x1CD39B8 VA: 0x1CD39B8
	public void .ctor(DeflaterPending pending) { }

	// RVA: 0x1CD43F8 Offset: 0x1CD43F8 VA: 0x1CD43F8
	public void Reset() { }

	// RVA: 0x1CD5F88 Offset: 0x1CD5F88 VA: 0x1CD5F88
	public void SendAllTrees(int blTreeCodes) { }

	// RVA: 0x1CD660C Offset: 0x1CD660C VA: 0x1CD660C
	public void CompressBlock() { }

	// RVA: 0x1CD4508 Offset: 0x1CD4508 VA: 0x1CD4508
	public void FlushStoredBlock(byte[] stored, int storedOffset, int storedLength, bool lastBlock) { }

	// RVA: 0x1CD46CC Offset: 0x1CD46CC VA: 0x1CD46CC
	public void FlushBlock(byte[] stored, int storedOffset, int storedLength, bool lastBlock) { }

	// RVA: 0x1CD581C Offset: 0x1CD581C VA: 0x1CD581C
	public bool IsFull() { }

	// RVA: 0x1CD4FC4 Offset: 0x1CD4FC4 VA: 0x1CD4FC4
	public bool TallyLit(int literal) { }

	// RVA: 0x1CD5630 Offset: 0x1CD5630 VA: 0x1CD5630
	public bool TallyDist(int distance, int length) { }

	// RVA: 0x1CD5D6C Offset: 0x1CD5D6C VA: 0x1CD5D6C
	public static short BitReverse(int toReverse) { }

	// RVA: 0x1CD681C Offset: 0x1CD681C VA: 0x1CD681C
	private static int Lcode(int length) { }

	// RVA: 0x1CD68BC Offset: 0x1CD68BC VA: 0x1CD68BC
	private static int Dcode(int distance) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Tree // TypeDefIndex: 1225
{

	// Fields
	public short[] freqs; // 0x10
	public byte[] length; // 0x18
	public int minNumCodes; // 0x20
	public int numCodes; // 0x24
	private short[] codes; // 0x28
	private int[] bl_counts; // 0x30
	private int maxLength; // 0x38
	private DeflaterHuffman dh; // 0x40

	// Methods

	// RVA: 0x1CD5E54 Offset: 0x1CD5E54 VA: 0x1CD5E54
	public void .ctor(DeflaterHuffman dh, int elems, int minCodes, int maxLength) { }

	// RVA: 0x1CD5F2C Offset: 0x1CD5F2C VA: 0x1CD5F2C
	public void Reset() { }

	// RVA: 0x1CD6858 Offset: 0x1CD6858 VA: 0x1CD6858
	public void WriteSymbol(int code) { }

	// RVA: 0x1CD7434 Offset: 0x1CD7434 VA: 0x1CD7434
	public void CheckEmpty() { }

	// RVA: 0x1CD7400 Offset: 0x1CD7400 VA: 0x1CD7400
	public void SetStaticCodes(short[] staticCodes, byte[] staticLengths) { }

	// RVA: 0x1CD6104 Offset: 0x1CD6104 VA: 0x1CD6104
	public void BuildCodes() { }

	// RVA: 0x1CD69A8 Offset: 0x1CD69A8 VA: 0x1CD69A8
	public void BuildTree() { }

	// RVA: 0x1CD7200 Offset: 0x1CD7200 VA: 0x1CD7200
	public int GetEncodedLength() { }

	// RVA: 0x1CD704C Offset: 0x1CD704C VA: 0x1CD704C
	public void CalcBLFreq(DeflaterHuffman.Tree blTree) { }

	// RVA: 0x1CD632C Offset: 0x1CD632C VA: 0x1CD632C
	public void WriteTree(DeflaterHuffman.Tree blTree) { }

	// RVA: 0x1CD75B8 Offset: 0x1CD75B8 VA: 0x1CD75B8
	private void BuildLength(int[] childs) { }
}
