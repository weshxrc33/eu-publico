// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Zip.Compression
public class Inflater // TypeDefIndex: 1228
{

	// Fields
	private static readonly int[] CPLENS; // 0x0
	private static readonly int[] CPLEXT; // 0x8
	private static readonly int[] CPDIST; // 0x10
	private static readonly int[] CPDEXT; // 0x18
	private const int DECODE_HEADER = 0;
	private const int DECODE_DICT = 1;
	private const int DECODE_BLOCKS = 2;
	private const int DECODE_STORED_LEN1 = 3;
	private const int DECODE_STORED_LEN2 = 4;
	private const int DECODE_STORED = 5;
	private const int DECODE_DYN_HEADER = 6;
	private const int DECODE_HUFFMAN = 7;
	private const int DECODE_HUFFMAN_LENBITS = 8;
	private const int DECODE_HUFFMAN_DIST = 9;
	private const int DECODE_HUFFMAN_DISTBITS = 10;
	private const int DECODE_CHKSUM = 11;
	private const int FINISHED = 12;
	private int mode; // 0x10
	private int readAdler; // 0x14
	private int neededBits; // 0x18
	private int repLength; // 0x1C
	private int repDist; // 0x20
	private int uncomprLen; // 0x24
	private bool isLastBlock; // 0x28
	private long totalOut; // 0x30
	private long totalIn; // 0x38
	private bool noHeader; // 0x40
	private StreamManipulator input; // 0x48
	private OutputWindow outputWindow; // 0x50
	private InflaterDynHeader dynHeader; // 0x58
	private InflaterHuffmanTree litlenTree; // 0x60
	private InflaterHuffmanTree distTree; // 0x68
	private Adler32 adler; // 0x70
	private bool m_EnableReadOptimize; // 0x78

	// Properties
	public bool IsNeedingInput { get; }
	public bool IsNeedingDictionary { get; }
	public bool IsFinished { get; }
	public int Adler { get; }
	public long TotalOut { get; }
	public long TotalIn { get; }
	public int RemainingInput { get; }

	// Methods

	// RVA: 0x1CD79E8 Offset: 0x1CD79E8 VA: 0x1CD79E8
	public void .ctor() { }

	// RVA: 0x1CD7B44 Offset: 0x1CD7B44 VA: 0x1CD7B44
	public void InitOptimize(bool readOptimize) { }

	// RVA: 0x1CD79F0 Offset: 0x1CD79F0 VA: 0x1CD79F0
	public void .ctor(bool noHeader) { }

	// RVA: 0x1CD7BC4 Offset: 0x1CD7BC4 VA: 0x1CD7BC4
	public void Reset() { }

	// RVA: 0x1CD7C68 Offset: 0x1CD7C68 VA: 0x1CD7C68
	private bool DecodeHeader() { }

	// RVA: 0x1CD7EA8 Offset: 0x1CD7EA8 VA: 0x1CD7EA8
	private bool DecodeDict() { }

	// RVA: 0x1CD7F78 Offset: 0x1CD7F78 VA: 0x1CD7F78
	private bool DecodeHuffman() { }

	// RVA: 0x1CD8940 Offset: 0x1CD8940 VA: 0x1CD8940
	private bool DecodeChksum() { }

	// RVA: 0x1CD8B00 Offset: 0x1CD8B00 VA: 0x1CD8B00
	private bool Decode(bool enable_optimize = false) { }

	// RVA: 0x1CD9D10 Offset: 0x1CD9D10 VA: 0x1CD9D10
	public void SetDictionary(byte[] buffer) { }

	// RVA: 0x1CD9D2C Offset: 0x1CD9D2C VA: 0x1CD9D2C
	public void SetDictionary(byte[] buffer, int index, int count) { }

	// RVA: 0x1CDA02C Offset: 0x1CDA02C VA: 0x1CDA02C
	public void SetInput(byte[] buffer) { }

	// RVA: 0x1CDA074 Offset: 0x1CDA074 VA: 0x1CDA074
	public void SetInput(byte[] buffer, int index, int count) { }

	// RVA: 0x1CDA29C Offset: 0x1CDA29C VA: 0x1CDA29C
	public int Inflate(byte[] buffer) { }

	// RVA: 0x1CDA304 Offset: 0x1CDA304 VA: 0x1CDA304
	public int Inflate(byte[] buffer, int offset, int count, bool enable_optimize = false) { }

	// RVA: 0x1CDA67C Offset: 0x1CDA67C VA: 0x1CDA67C
	public bool get_IsNeedingInput() { }

	// RVA: 0x1CD9F24 Offset: 0x1CD9F24 VA: 0x1CD9F24
	public bool get_IsNeedingDictionary() { }

	// RVA: 0x1CDA558 Offset: 0x1CDA558 VA: 0x1CDA558
	public bool get_IsFinished() { }

	// RVA: 0x1CDA6A0 Offset: 0x1CDA6A0 VA: 0x1CDA6A0
	public int get_Adler() { }

	// RVA: 0x1CDA6E4 Offset: 0x1CDA6E4 VA: 0x1CDA6E4
	public long get_TotalOut() { }

	// RVA: 0x1CDA6EC Offset: 0x1CDA6EC VA: 0x1CDA6EC
	public long get_TotalIn() { }

	// RVA: 0x1CDA71C Offset: 0x1CDA71C VA: 0x1CDA71C
	public int get_RemainingInput() { }

	// RVA: 0x1CDA758 Offset: 0x1CDA758 VA: 0x1CDA758
	private static void .cctor() { }
}
