// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
internal class IntervalTree<T> // TypeDefIndex: 43631
{

	// Fields
	private const int kMinNodeSize = 10;
	private const int kInvalidNode = -1;
	private const long kCenterUnknown = 9223372036854775807;
	private readonly List<IntervalTree.Entry<T>> m_Entries; // 0x0
	private readonly List<IntervalTreeNode> m_Nodes; // 0x0
	[CompilerGenerated]
	private bool <dirty>k__BackingField; // 0x0

	// Properties
	public bool dirty { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	public bool get_dirty() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x816D824 Offset: 0x816D824 VA: 0x816D824
	|-IntervalTree<object>.get_dirty
	|
	|-RVA: 0x816EF94 Offset: 0x816EF94 VA: 0x816EF94
	|-IntervalTree<__Il2CppFullySharedGenericType>.get_dirty
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	internal void set_dirty(bool value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x816D82C Offset: 0x816D82C VA: 0x816D82C
	|-IntervalTree<object>.set_dirty
	|
	|-RVA: 0x816EF9C Offset: 0x816EF9C VA: 0x816EF9C
	|-IntervalTree<__Il2CppFullySharedGenericType>.set_dirty
	*/

	// RVA: -1 Offset: -1
	public void Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x816D834 Offset: 0x816D834 VA: 0x816D834
	|-IntervalTree<object>.Add
	|
	|-RVA: 0x816EFA4 Offset: 0x816EFA4 VA: 0x816EFA4
	|-IntervalTree<__Il2CppFullySharedGenericType>.Add
	*/

	// RVA: -1 Offset: -1
	public void IntersectsWith(long value, List<T> results) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x816DA78 Offset: 0x816DA78 VA: 0x816DA78
	|-IntervalTree<object>.IntersectsWith
	|
	|-RVA: 0x816F550 Offset: 0x816F550 VA: 0x816F550
	|-IntervalTree<__Il2CppFullySharedGenericType>.IntersectsWith
	*/

	// RVA: -1 Offset: -1
	public void IntersectsWithRange(long start, long end, List<T> results) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x816DBF4 Offset: 0x816DBF4 VA: 0x816DBF4
	|-IntervalTree<object>.IntersectsWithRange
	|
	|-RVA: 0x816F7C4 Offset: 0x816F7C4 VA: 0x816F7C4
	|-IntervalTree<__Il2CppFullySharedGenericType>.IntersectsWithRange
	*/

	// RVA: -1 Offset: -1
	public void UpdateIntervals() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x816DD80 Offset: 0x816DD80 VA: 0x816DD80
	|-IntervalTree<object>.UpdateIntervals
	|
	|-RVA: 0x816FA50 Offset: 0x816FA50 VA: 0x816FA50
	|-IntervalTree<__Il2CppFullySharedGenericType>.UpdateIntervals
	*/

	// RVA: -1 Offset: -1
	private void Query(IntervalTreeNode intervalTreeNode, long value, List<T> results) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x816E020 Offset: 0x816E020 VA: 0x816E020
	|-IntervalTree<object>.Query
	|
	|-RVA: 0x8170228 Offset: 0x8170228 VA: 0x8170228
	|-IntervalTree<__Il2CppFullySharedGenericType>.Query
	*/

	// RVA: -1 Offset: -1
	private void QueryRange(IntervalTreeNode intervalTreeNode, long start, long end, List<T> results) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x816E2D4 Offset: 0x816E2D4 VA: 0x816E2D4
	|-IntervalTree<object>.QueryRange
	|
	|-RVA: 0x8170748 Offset: 0x8170748 VA: 0x8170748
	|-IntervalTree<__Il2CppFullySharedGenericType>.QueryRange
	*/

	// RVA: -1 Offset: -1
	private void Rebuild() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x816E594 Offset: 0x816E594 VA: 0x816E594
	|-IntervalTree<object>.Rebuild
	|
	|-RVA: 0x8170C7C Offset: 0x8170C7C VA: 0x8170C7C
	|-IntervalTree<__Il2CppFullySharedGenericType>.Rebuild
	*/

	// RVA: -1 Offset: -1
	private int Rebuild(int start, int end) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x816E698 Offset: 0x816E698 VA: 0x816E698
	|-IntervalTree<object>.Rebuild
	|
	|-RVA: 0x8170E28 Offset: 0x8170E28 VA: 0x8170E28
	|-IntervalTree<__Il2CppFullySharedGenericType>.Rebuild
	*/

	// RVA: -1 Offset: -1
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x816EDCC Offset: 0x816EDCC VA: 0x816EDCC
	|-IntervalTree<object>.Clear
	|
	|-RVA: 0x8171B50 Offset: 0x8171B50 VA: 0x8171B50
	|-IntervalTree<__Il2CppFullySharedGenericType>.Clear
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x816EE70 Offset: 0x816EE70 VA: 0x816EE70
	|-IntervalTree<object>..ctor
	|
	|-RVA: 0x8171C08 Offset: 0x8171C08 VA: 0x8171C08
	|-IntervalTree<__Il2CppFullySharedGenericType>..ctor
	*/
}

// Dll : Unity.Timeline.dll
// Namespace: 
internal struct Entry<T> // TypeDefIndex: 43630
{

	// Fields
	public long intervalStart; // 0x0
	public long intervalEnd; // 0x0
	public T item; // 0x0
}
