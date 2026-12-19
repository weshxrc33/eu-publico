// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
internal sealed class MinimalEncoder // TypeDefIndex: 42965
{

	// Fields
	private static string A; // 0x0
	private static string B; // 0x8
	private static int CODE_SHIFT; // 0x10
	private int[][] memoizedCost; // 0x10
	private MinimalEncoder.Latch[][] minPath; // 0x18

	// Methods

	// RVA: 0x8E90910 Offset: 0x8E90910 VA: 0x8E90910
	public bool[] encode(string contents) { }

	// RVA: 0x8E91FFC Offset: 0x8E91FFC VA: 0x8E91FFC
	private static void addPattern(List<int[]> patterns, int patternIndex, int[] checkSum, int[] checkWeight, int position) { }

	// RVA: 0x8E9218C Offset: 0x8E9218C VA: 0x8E9218C
	private static bool isDigit(char c) { }

	// RVA: 0x8E9219C Offset: 0x8E9219C VA: 0x8E9219C
	private bool canEncode(string contents, MinimalEncoder.Charset charset, int position) { }

	// RVA: 0x8E919BC Offset: 0x8E919BC VA: 0x8E919BC
	private int encode(string contents, MinimalEncoder.Charset charset, int position) { }

	// RVA: 0x8E90908 Offset: 0x8E90908 VA: 0x8E90908
	public void .ctor() { }

	// RVA: 0x8E923A0 Offset: 0x8E923A0 VA: 0x8E923A0
	private static void .cctor() { }
}

// Dll : zxing.unity.dll
// Namespace: 
private enum Charset // TypeDefIndex: 42963
{

	// Fields
	public int value__; // 0x0
	public const MinimalEncoder.Charset A = 0;
	public const MinimalEncoder.Charset B = 1;
	public const MinimalEncoder.Charset C = 2;
	public const MinimalEncoder.Charset NONE = 3;
}

// Dll : zxing.unity.dll
// Namespace: 
private enum Latch // TypeDefIndex: 42964
{

	// Fields
	public int value__; // 0x0
	public const MinimalEncoder.Latch A = 0;
	public const MinimalEncoder.Latch B = 1;
	public const MinimalEncoder.Latch C = 2;
	public const MinimalEncoder.Latch SHIFT = 3;
	public const MinimalEncoder.Latch NONE = 4;
}
