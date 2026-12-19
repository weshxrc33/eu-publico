// Dll : Assembly-CSharp.dll
// Namespace: COW
public class KDQuery // TypeDefIndex: 14263
{

	// Fields
	protected KDQueryNode[] queueArray; // 0x10
	protected MinHeap<KDQueryNode> minHeap; // 0x18
	protected int count; // 0x20
	protected int queryIndex; // 0x24
	private SortedList<int, KSmallestHeap<int>> _heaps; // 0x28

	// Properties
	protected int LeftToProcess { get; }

	// Methods

	// RVA: 0x77DD64C Offset: 0x77DD64C VA: 0x77DD64C
	private KDQueryNode PushGetQueue() { }

	// RVA: 0x77DD7F8 Offset: 0x77DD7F8 VA: 0x77DD7F8
	protected void PushToQueue(KDNode node, Vector3 tempClosestPoint) { }

	// RVA: 0x77DD8AC Offset: 0x77DD8AC VA: 0x77DD8AC
	protected void PushToHeap(KDNode node, Vector3 tempClosestPoint, Vector3 queryPosition) { }

	// RVA: 0x77DD9EC Offset: 0x77DD9EC VA: 0x77DD9EC
	protected int get_LeftToProcess() { }

	// RVA: 0x77DDA48 Offset: 0x77DDA48 VA: 0x77DDA48
	protected KDQueryNode PopFromQueue() { }

	// RVA: 0x77DDAC8 Offset: 0x77DDAC8 VA: 0x77DDAC8
	protected KDQueryNode PopFromHeap() { }

	// RVA: 0x77DDBC4 Offset: 0x77DDBC4 VA: 0x77DDBC4
	protected void Reset() { }

	// RVA: 0x77DDC4C Offset: 0x77DDC4C VA: 0x77DDC4C
	public void .ctor(int queryNodesContainersInitialSize = 2048) { }

	// RVA: 0x77DDD6C Offset: 0x77DDD6C VA: 0x77DDD6C
	public void ClosestPoint(KDTree tree, Vector3 queryPosition, List<int> resultIndices, List<float> resultDistances) { }

	// RVA: 0x77DE540 Offset: 0x77DE540 VA: 0x77DE540
	public void Interval(KDTree tree, Vector3 min, Vector3 max, List<int> resultIndices) { }

	// RVA: 0x77DED28 Offset: 0x77DED28 VA: 0x77DED28
	public void Radius(KDTree tree, Vector3 queryPosition, float queryRadius, List<int> resultIndices) { }
}
