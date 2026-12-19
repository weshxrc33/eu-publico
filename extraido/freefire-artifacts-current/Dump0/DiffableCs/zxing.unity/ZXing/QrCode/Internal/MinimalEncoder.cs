// Dll : zxing.unity.dll
// Namespace: ZXing.QrCode.Internal
internal class MinimalEncoder // TypeDefIndex: 42924
{

	// Fields
	private string stringToEncode; // 0x10
	private bool isGS1; // 0x18
	private ECIEncoderSet encoders; // 0x20
	private ErrorCorrectionLevel ecLevel; // 0x28

	// Methods

	// RVA: 0x8E71734 Offset: 0x8E71734 VA: 0x8E71734
	public void .ctor(string stringToEncode, Encoding priorityCharset, bool isGS1, ErrorCorrectionLevel ecLevel) { }

	// RVA: 0x8E6AF54 Offset: 0x8E6AF54 VA: 0x8E6AF54
	public static MinimalEncoder.ResultList encode(string stringToEncode, Version version, Encoding priorityCharset, bool isGS1, ErrorCorrectionLevel ecLevel) { }

	// RVA: 0x8E717FC Offset: 0x8E717FC VA: 0x8E717FC
	public MinimalEncoder.ResultList encode(Version version) { }

	// RVA: 0x8E726AC Offset: 0x8E726AC VA: 0x8E726AC
	public static MinimalEncoder.VersionSize getVersionSize(Version version) { }

	// RVA: 0x8E72008 Offset: 0x8E72008 VA: 0x8E72008
	public static Version getVersion(MinimalEncoder.VersionSize versionSize) { }

	// RVA: 0x8E726D8 Offset: 0x8E726D8 VA: 0x8E726D8
	private static bool isNumeric(char c) { }

	// RVA: 0x8E726E8 Offset: 0x8E726E8 VA: 0x8E726E8
	private static bool isDoubleByteKanji(char c) { }

	// RVA: 0x8E727A8 Offset: 0x8E727A8 VA: 0x8E727A8
	private static bool isAlphanumeric(char c) { }

	// RVA: 0x8E72814 Offset: 0x8E72814 VA: 0x8E72814
	public bool canEncode(Mode mode, char c) { }

	// RVA: 0x8E72918 Offset: 0x8E72918 VA: 0x8E72918
	private static int getCompactedOrdinal(Mode mode) { }

	// RVA: 0x8E729D0 Offset: 0x8E729D0 VA: 0x8E729D0
	private void addEdge(MinimalEncoder.Edge[][][] edges, int position, MinimalEncoder.Edge edge) { }

	// RVA: 0x8E72A7C Offset: 0x8E72A7C VA: 0x8E72A7C
	private void addEdges(Version version, MinimalEncoder.Edge[][][] edges, int from, MinimalEncoder.Edge previous) { }

	// RVA: 0x8E720A8 Offset: 0x8E720A8 VA: 0x8E720A8
	public MinimalEncoder.ResultList encodeSpecificVersion(Version version) { }
}

// Dll : zxing.unity.dll
// Namespace: 
internal enum VersionSize // TypeDefIndex: 42920
{

	// Fields
	public int value__; // 0x0
	public const MinimalEncoder.VersionSize SMALL = 0;
	public const MinimalEncoder.VersionSize MEDIUM = 1;
	public const MinimalEncoder.VersionSize LARGE = 2;
}

// Dll : zxing.unity.dll
// Namespace: 
internal sealed class Edge // TypeDefIndex: 42921
{

	// Fields
	public Mode mode; // 0x10
	public int fromPosition; // 0x18
	public int charsetEncoderIndex; // 0x1C
	public int characterLength; // 0x20
	public MinimalEncoder.Edge previous; // 0x28
	public int cachedTotalSize; // 0x30

	// Methods

	// RVA: 0x8E72F60 Offset: 0x8E72F60 VA: 0x8E72F60
	public void .ctor(Mode mode, int fromPosition, int charsetEncoderIndex, int characterLength, MinimalEncoder.Edge previous, Version version, MinimalEncoder encoder) { }
}

// Dll : zxing.unity.dll
// Namespace: 
internal class ResultList // TypeDefIndex: 42923
{

	// Fields
	private List<MinimalEncoder.ResultList.ResultNode> list; // 0x10
	private Version version; // 0x18
	private MinimalEncoder encoder; // 0x20

	// Properties
	public int Size { get; }

	// Methods

	// RVA: 0x8E731D0 Offset: 0x8E731D0 VA: 0x8E731D0
	public void .ctor(Version version, MinimalEncoder.Edge solution, MinimalEncoder encoder) { }

	// RVA: 0x8E726A4 Offset: 0x8E726A4 VA: 0x8E726A4
	public int get_Size() { }

	// RVA: 0x8E73A04 Offset: 0x8E73A04 VA: 0x8E73A04
	private int getSize(Version version) { }

	// RVA: 0x8E6AFF0 Offset: 0x8E6AFF0 VA: 0x8E6AFF0
	public void getBits(BitArray bits) { }

	// RVA: 0x8E73E8C Offset: 0x8E73E8C VA: 0x8E73E8C
	public Version getVersion() { }

	// RVA: 0x8E73E94 Offset: 0x8E73E94 VA: 0x8E73E94 Slot: 3
	public override string ToString() { }
}

// Dll : zxing.unity.dll
// Namespace: 
internal class ResultNode // TypeDefIndex: 42922
{

	// Fields
	public Mode mode; // 0x10
	public int fromPosition; // 0x18
	public int charsetEncoderIndex; // 0x1C
	public int characterLength; // 0x20
	public MinimalEncoder.ResultList resultList; // 0x28
	public MinimalEncoder encoder; // 0x30

	// Properties
	public int CharacterCountIndicator { get; }

	// Methods

	// RVA: 0x8E7397C Offset: 0x8E7397C VA: 0x8E7397C
	public void .ctor(Mode mode, int fromPosition, int charsetEncoderIndex, int characterLength, MinimalEncoder encoder, MinimalEncoder.ResultList resultList) { }

	// RVA: 0x8E73B4C Offset: 0x8E73B4C VA: 0x8E73B4C
	public int getSize(Version version) { }

	// RVA: 0x8E7410C Offset: 0x8E7410C VA: 0x8E7410C
	public int get_CharacterCountIndicator() { }

	// RVA: 0x8E73CC8 Offset: 0x8E73CC8 VA: 0x8E73CC8
	public void getBits(BitArray bits) { }

	// RVA: 0x8E741FC Offset: 0x8E741FC VA: 0x8E741FC Slot: 3
	public override string ToString() { }

	// RVA: 0x8E7434C Offset: 0x8E7434C VA: 0x8E7434C
	private string makePrintable(string s) { }
}
