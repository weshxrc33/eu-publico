// Dll : Assembly-CSharp.dll
// Namespace: COW
public class KDTree // TypeDefIndex: 14265
{

	// Fields
	[CompilerGenerated]
	private KDNode <RootNode>k__BackingField; // 0x10
	private Vector3[] points; // 0x18
	private int[] permutation; // 0x20
	[CompilerGenerated]
	private int <Count>k__BackingField; // 0x28
	private int maxPointsPerLeafNode; // 0x2C
	private KDNode[] kdNodesStack; // 0x30
	private int kdNodesCount; // 0x38

	// Properties
	public KDNode RootNode { get; set; }
	public Vector3[] Points { get; }
	public int[] Permutation { get; }
	public int Count { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77DF478 Offset: 0x77DF478 VA: 0x77DF478
	public KDNode get_RootNode() { }

	[CompilerGenerated]
	// RVA: 0x77DF480 Offset: 0x77DF480 VA: 0x77DF480
	private void set_RootNode(KDNode value) { }

	// RVA: 0x77DE490 Offset: 0x77DE490 VA: 0x77DE490
	public Vector3[] get_Points() { }

	// RVA: 0x77DE4E8 Offset: 0x77DE4E8 VA: 0x77DE4E8
	public int[] get_Permutation() { }

	[CompilerGenerated]
	// RVA: 0x77DF488 Offset: 0x77DF488 VA: 0x77DF488
	public int get_Count() { }

	[CompilerGenerated]
	// RVA: 0x77DF490 Offset: 0x77DF490 VA: 0x77DF490
	private void set_Count(int value) { }

	// RVA: 0x77DF498 Offset: 0x77DF498 VA: 0x77DF498
	public void .ctor(int maxPointsPerLeafNode = 32) { }

	// RVA: 0x77DF588 Offset: 0x77DF588 VA: 0x77DF588
	public void .ctor(Vector3[] points, int maxPointsPerLeafNode = 32) { }

	[IDTag(0)]
	// RVA: 0x77DF714 Offset: 0x77DF714 VA: 0x77DF714
	public void Build(Vector3[] newPoints, int maxPointsPerLeafNode = -1) { }

	[IDTag(1)]
	// RVA: 0x77DF8E4 Offset: 0x77DF8E4 VA: 0x77DF8E4
	public void Build(List<Vector3> newPoints, int maxPointsPerLeafNode = -1) { }

	// RVA: 0x77DF668 Offset: 0x77DF668 VA: 0x77DF668
	public void Rebuild(int maxPointsPerLeafNode = -1) { }

	// RVA: 0x77DF7FC Offset: 0x77DF7FC VA: 0x77DF7FC
	public void SetCount(int newSize) { }

	// RVA: 0x77DFB08 Offset: 0x77DFB08 VA: 0x77DFB08
	public void Clear() { }

	// RVA: 0x77DFA14 Offset: 0x77DFA14 VA: 0x77DFA14
	private void BuildTree() { }

	// RVA: 0x77DFBD0 Offset: 0x77DFBD0 VA: 0x77DFBD0
	private KDNode GetKDNode() { }

	// RVA: 0x77DFB78 Offset: 0x77DFB78 VA: 0x77DFB78
	private void ResetKDNodeStack() { }

	// RVA: 0x77DFD88 Offset: 0x77DFD88 VA: 0x77DFD88
	private KDBounds MakeBounds() { }

	// RVA: 0x77DFF80 Offset: 0x77DFF80 VA: 0x77DFF80
	private void SplitNode(KDNode parent) { }

	// RVA: 0x77E029C Offset: 0x77E029C VA: 0x77E029C
	private float CalculatePivot(int start, int end, float boundsStart, float boundsEnd, int axis) { }

	// RVA: 0x77E05A4 Offset: 0x77E05A4 VA: 0x77E05A4
	private int Partition(int start, int end, float partitionPivot, int axis) { }

	// RVA: 0x77E0798 Offset: 0x77E0798 VA: 0x77E0798
	private bool ContinueSplit(KDNode node) { }
}
