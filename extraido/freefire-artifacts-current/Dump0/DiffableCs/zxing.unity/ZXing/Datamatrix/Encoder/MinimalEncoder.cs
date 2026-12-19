// Dll : zxing.unity.dll
// Namespace: ZXing.Datamatrix.Encoder
internal static class MinimalEncoder // TypeDefIndex: 43047
{

	// Fields
	private static char[] C40_SHIFT2_CHARS; // 0x0

	// Methods

	// RVA: 0x8ECE0DC Offset: 0x8ECE0DC VA: 0x8ECE0DC
	private static bool isExtendedASCII(char ch, int fnc1) { }

	// RVA: 0x8ECE0F4 Offset: 0x8ECE0F4 VA: 0x8ECE0F4
	private static bool isInC40Shift1Set(char ch) { }

	// RVA: 0x8ECE100 Offset: 0x8ECE100 VA: 0x8ECE100
	private static bool isInC40Shift2Set(char ch, int fnc1) { }

	// RVA: 0x8ECE1CC Offset: 0x8ECE1CC VA: 0x8ECE1CC
	private static bool isInTextShift1Set(char ch) { }

	// RVA: 0x8ECE254 Offset: 0x8ECE254 VA: 0x8ECE254
	private static bool isInTextShift2Set(char ch, int fnc1) { }

	// RVA: 0x8EC6A40 Offset: 0x8EC6A40 VA: 0x8EC6A40
	public static string encodeHighLevel(string msg, Encoding priorityCharset, int fnc1, SymbolShapeHint shape) { }

	// RVA: 0x8ECE36C Offset: 0x8ECE36C VA: 0x8ECE36C
	private static byte[] encode(string input, Encoding priorityCharset, int fnc1, SymbolShapeHint shape, int macroId) { }

	// RVA: 0x8ECEA58 Offset: 0x8ECEA58 VA: 0x8ECEA58
	private static void addEdge(MinimalEncoder.Edge[][] edges, MinimalEncoder.Edge edge) { }

	// RVA: 0x8ECEC34 Offset: 0x8ECEC34 VA: 0x8ECEC34
	private static int getNumberOfC40Words(MinimalEncoder.Input input, int from, bool c40, int[] characterLength) { }

	// RVA: 0x8ECEEEC Offset: 0x8ECEEEC VA: 0x8ECEEEC
	private static void addEdges(MinimalEncoder.Input input, MinimalEncoder.Edge[][] edges, int from, MinimalEncoder.Edge previous) { }

	// RVA: 0x8ECE438 Offset: 0x8ECE438 VA: 0x8ECE438
	private static MinimalEncoder.Result encodeMinimally(MinimalEncoder.Input input) { }

	// RVA: 0x8ECF808 Offset: 0x8ECF808 VA: 0x8ECF808
	private static void .cctor() { }
}

// Dll : zxing.unity.dll
// Namespace: 
internal enum Mode // TypeDefIndex: 43043
{

	// Fields
	public int value__; // 0x0
	public const MinimalEncoder.Mode ASCII = 0;
	public const MinimalEncoder.Mode C40 = 1;
	public const MinimalEncoder.Mode TEXT = 2;
	public const MinimalEncoder.Mode X12 = 3;
	public const MinimalEncoder.Mode EDF = 4;
	public const MinimalEncoder.Mode B256 = 5;
}

// Dll : zxing.unity.dll
// Namespace: 
internal class Edge // TypeDefIndex: 43044
{

	// Fields
	private static int[] allCodewordCapacities; // 0x0
	private static int[] squareCodewordCapacities; // 0x8
	private static int[] rectangularCodewordCapacities; // 0x10
	internal MinimalEncoder.Input input; // 0x10
	private MinimalEncoder.Mode mode; // 0x18
	internal int fromPosition; // 0x1C
	internal int characterLength; // 0x20
	internal MinimalEncoder.Edge previous; // 0x28
	internal int cachedTotalSize; // 0x30

	// Properties
	internal MinimalEncoder.Mode Mode { get; }

	// Methods

	// RVA: 0x8ECF568 Offset: 0x8ECF568 VA: 0x8ECF568
	internal void .ctor(MinimalEncoder.Input input, MinimalEncoder.Mode mode, int fromPosition, int characterLength, MinimalEncoder.Edge previous) { }

	// RVA: 0x8ECF8B4 Offset: 0x8ECF8B4 VA: 0x8ECF8B4
	private int getB256Size() { }

	// RVA: 0x8ECF8E4 Offset: 0x8ECF8E4 VA: 0x8ECF8E4
	internal MinimalEncoder.Mode getPreviousStartMode() { }

	// RVA: 0x8ECF8A4 Offset: 0x8ECF8A4 VA: 0x8ECF8A4
	internal MinimalEncoder.Mode getPreviousMode() { }

	// RVA: 0x8ECEB2C Offset: 0x8ECEB2C VA: 0x8ECEB2C
	internal MinimalEncoder.Mode getEndMode() { }

	// RVA: 0x8ECFCD0 Offset: 0x8ECFCD0 VA: 0x8ECFCD0
	internal MinimalEncoder.Mode get_Mode() { }

	// RVA: 0x8ECF8FC Offset: 0x8ECF8FC VA: 0x8ECF8FC
	private int getLastASCII() { }

	// RVA: 0x8ECFCD8 Offset: 0x8ECFCD8 VA: 0x8ECFCD8
	internal int getMinSymbolSize(int minimum) { }

	// RVA: 0x8ECFCAC Offset: 0x8ECFCAC VA: 0x8ECFCAC
	private int getCodewordsRemaining(int minimum) { }

	// RVA: 0x8ECFE4C Offset: 0x8ECFE4C VA: 0x8ECFE4C
	internal static byte[] getBytes(int c) { }

	// RVA: 0x8ECFEBC Offset: 0x8ECFEBC VA: 0x8ECFEBC
	private static byte[] getBytes(int c1, int c2) { }

	// RVA: 0x8ECFF3C Offset: 0x8ECFF3C VA: 0x8ECFF3C
	private static void setC40Word(byte[] bytes, int offset, int c1, int c2, int c3) { }

	// RVA: 0x8ECFFA4 Offset: 0x8ECFFA4 VA: 0x8ECFFA4
	private static int getX12Value(char c) { }

	// RVA: 0x8ED0010 Offset: 0x8ED0010 VA: 0x8ED0010
	private byte[] getX12Words() { }

	// RVA: 0x8ED0314 Offset: 0x8ED0314 VA: 0x8ED0314
	private static int getShiftValue(char c, bool c40, int fnc1) { }

	// RVA: 0x8ED051C Offset: 0x8ED051C VA: 0x8ED051C
	private static int getC40Value(bool c40, int setIndex, char c, int fnc1) { }

	// RVA: 0x8ED067C Offset: 0x8ED067C VA: 0x8ED067C
	private byte[] getC40Words(bool c40, int fnc1) { }

	// RVA: 0x8ED0E18 Offset: 0x8ED0E18 VA: 0x8ED0E18
	private byte[] getEDFBytes() { }

	// RVA: 0x8ED1134 Offset: 0x8ED1134 VA: 0x8ED1134
	internal byte[] getLatchBytes() { }

	// RVA: 0x8ED1624 Offset: 0x8ED1624 VA: 0x8ED1624
	internal byte[] getDataBytes() { }

	// RVA: 0x8ED1AD4 Offset: 0x8ED1AD4 VA: 0x8ED1AD4
	private static void .cctor() { }
}

// Dll : zxing.unity.dll
// Namespace: 
internal class Result // TypeDefIndex: 43045
{

	// Fields
	private MinimalEncoder.Input input; // 0x10
	private byte[] bytes; // 0x18

	// Properties
	public byte[] Bytes { get; }

	// Methods

	// RVA: 0x8ED1C00 Offset: 0x8ED1C00 VA: 0x8ED1C00
	public void .ctor(MinimalEncoder.Edge solution) { }

	// RVA: 0x8ED2600 Offset: 0x8ED2600 VA: 0x8ED2600
	private static int prepend(byte[] bytes, List<byte> into) { }

	// RVA: 0x8ED2798 Offset: 0x8ED2798 VA: 0x8ED2798
	private static int randomize253State(int codewordPosition) { }

	// RVA: 0x8ED26A8 Offset: 0x8ED26A8 VA: 0x8ED26A8
	private static void applyRandomPattern(List<byte> bytesAL, int startPosition, int length) { }

	// RVA: 0x8ED27DC Offset: 0x8ED27DC VA: 0x8ED27DC
	public byte[] get_Bytes() { }
}

// Dll : zxing.unity.dll
// Namespace: 
internal class Input : MinimalECIInput // TypeDefIndex: 43046
{

	// Fields
	private SymbolShapeHint shape; // 0x1C
	private int macroId; // 0x20

	// Methods

	// RVA: 0x8ED27E4 Offset: 0x8ED27E4 VA: 0x8ED27E4
	public void .ctor(string stringToEncode, Encoding priorityCharset, int fnc1, SymbolShapeHint shape, int macroId) { }

	// RVA: 0x8ED2A0C Offset: 0x8ED2A0C VA: 0x8ED2A0C
	internal int getMacroId() { }

	// RVA: 0x8ED2A14 Offset: 0x8ED2A14 VA: 0x8ED2A14
	internal SymbolShapeHint getShapeHint() { }
}
