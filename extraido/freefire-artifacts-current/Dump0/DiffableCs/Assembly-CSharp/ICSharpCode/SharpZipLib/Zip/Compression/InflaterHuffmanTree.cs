// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Zip.Compression
public class InflaterHuffmanTree // TypeDefIndex: 1230
{

	// Fields
	private const int MAX_BITLEN = 15;
	private short[] tree; // 0x10
	public static InflaterHuffmanTree defLitLenTree; // 0x0
	public static InflaterHuffmanTree defDistTree; // 0x8
	private static Dictionary<int, short[]> m_HuffmanTreeCache; // 0x10
	private int[] m_blCount; // 0x18
	private int[] m_nextCode; // 0x20

	// Methods

	// RVA: 0x1CDB2B8 Offset: 0x1CDB2B8 VA: 0x1CDB2B8
	private static void .cctor() { }

	// RVA: 0x1CDA8D0 Offset: 0x1CDA8D0 VA: 0x1CDA8D0
	public void .ctor(byte[] codeLengths, int index = -1) { }

	// RVA: 0x1CDB04C Offset: 0x1CDB04C VA: 0x1CDB04C
	public void .ctor(byte[] codeLengths, int codeStartIndex, int codeEndIndex, int index) { }

	// RVA: 0x1CDA914 Offset: 0x1CDA914 VA: 0x1CDA914
	public void BuildTree(byte[] codeLengths, int codeStartIndex, int codeEndIndex, int index, bool use_same_meme = false) { }

	// RVA: 0x1CDB8A4 Offset: 0x1CDB8A4 VA: 0x1CDB8A4
	public void BuildTree(byte[] codeLengths, int index, bool use_same_mem = false) { }

	// RVA: 0x1CD85AC Offset: 0x1CD85AC VA: 0x1CD85AC
	public int GetSymbol(StreamManipulator input) { }
}
