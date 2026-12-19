// Dll : zxing.unity.dll
// Namespace: ZXing.QrCode.Internal
public sealed class Version // TypeDefIndex: 42907
{

	// Fields
	private static readonly int[] VERSION_DECODE_INFO; // 0x0
	private static readonly Version[] VERSIONS; // 0x8
	private readonly int versionNumber; // 0x10
	private readonly int[] alignmentPatternCenters; // 0x18
	private readonly Version.ECBlocks[] ecBlocks; // 0x20
	private readonly int totalCodewords; // 0x28

	// Properties
	public int VersionNumber { get; }
	public int[] AlignmentPatternCenters { get; }
	public int TotalCodewords { get; }
	public int DimensionForVersion { get; }

	// Methods

	// RVA: 0x8E5B8E4 Offset: 0x8E5B8E4 VA: 0x8E5B8E4
	private void .ctor(int versionNumber, int[] alignmentPatternCenters, Version.ECBlocks[] ecBlocks) { }

	// RVA: 0x8E5B9B8 Offset: 0x8E5B9B8 VA: 0x8E5B9B8
	public int get_VersionNumber() { }

	// RVA: 0x8E5B9C0 Offset: 0x8E5B9C0 VA: 0x8E5B9C0
	public int[] get_AlignmentPatternCenters() { }

	// RVA: 0x8E5B9C8 Offset: 0x8E5B9C8 VA: 0x8E5B9C8
	public int get_TotalCodewords() { }

	// RVA: 0x8E56E40 Offset: 0x8E56E40 VA: 0x8E56E40
	public int get_DimensionForVersion() { }

	// RVA: 0x8E57CD4 Offset: 0x8E57CD4 VA: 0x8E57CD4
	public Version.ECBlocks getECBlocksForLevel(ErrorCorrectionLevel ecLevel) { }

	// RVA: 0x8E5B9D0 Offset: 0x8E5B9D0 VA: 0x8E5B9D0
	public static Version getProvisionalVersionForDimension(int dimension) { }

	// RVA: 0x8E56C18 Offset: 0x8E56C18 VA: 0x8E56C18
	public static Version getVersionForNumber(int versionNumber) { }

	// RVA: 0x8E56CD8 Offset: 0x8E56CD8 VA: 0x8E56CD8
	internal static Version decodeVersionInformation(int versionBits) { }

	// RVA: 0x8E572E0 Offset: 0x8E572E0 VA: 0x8E572E0
	internal BitMatrix buildFunctionPattern() { }

	// RVA: 0x8E5BAC0 Offset: 0x8E5BAC0 VA: 0x8E5BAC0 Slot: 3
	public override string ToString() { }

	// RVA: 0x8E5BB50 Offset: 0x8E5BB50 VA: 0x8E5BB50
	private static Version[] buildVersions() { }

	// RVA: 0x8E63F68 Offset: 0x8E63F68 VA: 0x8E63F68
	private static void .cctor() { }
}

// Dll : zxing.unity.dll
// Namespace: 
public sealed class ECBlocks // TypeDefIndex: 42905
{

	// Fields
	private readonly int ecCodewordsPerBlock; // 0x10
	private readonly Version.ECB[] ecBlocks; // 0x18

	// Properties
	public int ECCodewordsPerBlock { get; }
	public int NumBlocks { get; }
	public int TotalECCodewords { get; }

	// Methods

	// RVA: 0x8E6401C Offset: 0x8E6401C VA: 0x8E6401C
	internal void .ctor(int ecCodewordsPerBlock, Version.ECB[] ecBlocks) { }

	// RVA: 0x8E64060 Offset: 0x8E64060 VA: 0x8E64060
	public int get_ECCodewordsPerBlock() { }

	// RVA: 0x8E64068 Offset: 0x8E64068 VA: 0x8E64068
	public int get_NumBlocks() { }

	// RVA: 0x8E640C0 Offset: 0x8E640C0 VA: 0x8E640C0
	public int get_TotalECCodewords() { }

	// RVA: 0x8E64128 Offset: 0x8E64128 VA: 0x8E64128
	public Version.ECB[] getECBlocks() { }
}

// Dll : zxing.unity.dll
// Namespace: 
public sealed class ECB // TypeDefIndex: 42906
{

	// Fields
	private readonly int count; // 0x10
	private readonly int dataCodewords; // 0x14

	// Properties
	public int Count { get; }
	public int DataCodewords { get; }

	// Methods

	// RVA: 0x8E64130 Offset: 0x8E64130 VA: 0x8E64130
	internal void .ctor(int count, int dataCodewords) { }

	// RVA: 0x8E64168 Offset: 0x8E64168 VA: 0x8E64168
	public int get_Count() { }

	// RVA: 0x8E64170 Offset: 0x8E64170 VA: 0x8E64170
	public int get_DataCodewords() { }
}
