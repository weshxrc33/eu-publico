// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class IntervalTreeBuilder // TypeDefIndex: 38881
{

	// Fields
	public static bool EnableMultNodes; // 0x0
	public static int MultNodeMaxChildCnt; // 0x4

	// Methods

	// RVA: -1 Offset: -1
	public static int CompareById<T>(T a, T b) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x795DDF8 Offset: 0x795DDF8 VA: 0x795DDF8
	|-IntervalTreeBuilder.CompareById<object>
	*/

	// RVA: -1 Offset: -1
	public static List<T> OverwriteAndSort<T>(List<T> dst, List<T> overwrites, bool sorted) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x795EE1C Offset: 0x795EE1C VA: 0x795EE1C
	|-IntervalTreeBuilder.OverwriteAndSort<object>
	*/

	// RVA: -1 Offset: -1
	public static IntervalTreeDic<T> CreateItemIdDic<T>(List<T> dataList, bool sorted, bool needSort = true) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x795DF38 Offset: 0x795DF38 VA: 0x795DF38
	|-IntervalTreeBuilder.CreateItemIdDic<object>
	*/

	// RVA: -1 Offset: -1
	public static List<IntervalNode> CreateRanges<T>(List<T> list, uint maxRangeRadix) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x795E444 Offset: 0x795E444 VA: 0x795E444
	|-IntervalTreeBuilder.CreateRanges<object>
	|
	|-RVA: 0x795E830 Offset: 0x795E830 VA: 0x795E830
	|-IntervalTreeBuilder.CreateRanges<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x71863B0 Offset: 0x71863B0 VA: 0x71863B0
	public static IntervalTree BuildTree(List<IntervalNode> ranges, uint radixScale, uint maxRangeRadix, uint minRadix, uint maxRadix) { }

	// RVA: 0x71868E8 Offset: 0x71868E8 VA: 0x71868E8
	private static void BuildSubTree(ref IntervalNode node, List<uint> radixes, int maxRadixIdx, int maxRangeRadixIdx, List<IntervalNode> nodes, List<IntervalNode> leafRanges, List<int> leafSizes, int begin, int end) { }

	// RVA: 0x71872E0 Offset: 0x71872E0 VA: 0x71872E0
	public void .ctor() { }

	// RVA: 0x71872E8 Offset: 0x71872E8 VA: 0x71872E8
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c__4<T> // TypeDefIndex: 38880
{

	// Fields
	public static readonly IntervalTreeBuilder.<>c__4<T> <>9; // 0x0
	public static Comparison<IntervalNode> <>9__4_0; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B32490 Offset: 0x7B32490 VA: 0x7B32490
	|-IntervalTreeBuilder.<>c__4<object>..cctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B32660 Offset: 0x7B32660 VA: 0x7B32660
	|-IntervalTreeBuilder.<>c__4<object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal int <CreateItemIdDic>b__4_0(IntervalNode a, IntervalNode b) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B32668 Offset: 0x7B32668 VA: 0x7B32668
	|-IntervalTreeBuilder.<>c__4<object>.<CreateItemIdDic>b__4_0
	*/
}
