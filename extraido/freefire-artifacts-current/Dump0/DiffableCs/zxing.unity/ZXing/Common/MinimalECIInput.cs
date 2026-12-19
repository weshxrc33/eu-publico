// Dll : zxing.unity.dll
// Namespace: ZXing.Common
public class MinimalECIInput : ECIInput // TypeDefIndex: 43079
{

	// Fields
	private static int COST_PER_ECI; // 0x0
	private int[] bytes; // 0x10
	private int fnc1; // 0x18

	// Properties
	public int Length { get; }

	// Methods

	// RVA: 0x8ED287C Offset: 0x8ED287C VA: 0x8ED287C
	public void .ctor(string stringToEncode, Encoding priorityCharset, int fnc1) { }

	// RVA: 0x8EE7C60 Offset: 0x8EE7C60 VA: 0x8EE7C60
	public int getFNC1Character() { }

	// RVA: 0x8EE7C68 Offset: 0x8EE7C68 VA: 0x8EE7C68 Slot: 4
	public int get_Length() { }

	// RVA: 0x8EE7C84 Offset: 0x8EE7C84 VA: 0x8EE7C84 Slot: 9
	public bool haveNCharacters(int index, int n) { }

	// RVA: 0x8EE7DD0 Offset: 0x8EE7DD0 VA: 0x8EE7DD0 Slot: 5
	public char charAt(int index) { }

	// RVA: 0x8EE7FF4 Offset: 0x8EE7FF4 VA: 0x8EE7FF4 Slot: 6
	public string subSequence(int start, int end) { }

	// RVA: 0x8EE7D20 Offset: 0x8EE7D20 VA: 0x8EE7D20 Slot: 7
	public bool isECI(int index) { }

	// RVA: 0x8EE7F48 Offset: 0x8EE7F48 VA: 0x8EE7F48
	public bool isFNC1(int index) { }

	// RVA: 0x8EE81E4 Offset: 0x8EE81E4 VA: 0x8EE81E4 Slot: 8
	public int getECIValue(int index) { }

	// RVA: 0x8EE8338 Offset: 0x8EE8338 VA: 0x8EE8338 Slot: 3
	public override string ToString() { }

	// RVA: 0x8EE85C8 Offset: 0x8EE85C8 VA: 0x8EE85C8
	private static void addEdge(MinimalECIInput.InputEdge[][] edges, int to, MinimalECIInput.InputEdge edge) { }

	// RVA: 0x8EE8688 Offset: 0x8EE8688 VA: 0x8EE8688
	private static void addEdges(string stringToEncode, ECIEncoderSet encoderSet, MinimalECIInput.InputEdge[][] edges, int from, MinimalECIInput.InputEdge previous, int fnc1) { }

	// RVA: 0x8EE76A8 Offset: 0x8EE76A8 VA: 0x8EE76A8
	private static int[] encodeMinimally(string stringToEncode, ECIEncoderSet encoderSet, int fnc1) { }

	// RVA: 0x8EE8990 Offset: 0x8EE8990 VA: 0x8EE8990
	private static void .cctor() { }
}

// Dll : zxing.unity.dll
// Namespace: 
internal class InputEdge // TypeDefIndex: 43078
{

	// Fields
	internal char c; // 0x10
	private bool cIsFnc1; // 0x12
	internal int encoderIndex; // 0x14
	internal MinimalECIInput.InputEdge previous; // 0x18
	internal int cachedTotalSize; // 0x20

	// Properties
	internal bool isFNC1 { get; }

	// Methods

	// RVA: 0x8EE886C Offset: 0x8EE886C VA: 0x8EE886C
	internal void .ctor(char c, ECIEncoderSet encoderSet, int encoderIndex, MinimalECIInput.InputEdge previous, int fnc1) { }

	// RVA: 0x8EE89E0 Offset: 0x8EE89E0 VA: 0x8EE89E0
	internal bool get_isFNC1() { }
}
