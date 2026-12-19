// Dll : Assembly-CSharp.dll
// Namespace: TsiU
public class TBTTreeNode // TypeDefIndex: 2572
{

	// Fields
	private const int defaultChildCount = -1;
	private List<TBTTreeNode> _children; // 0x10
	private int _maxChildCount; // 0x18

	// Methods

	// RVA: 0x2418FE0 Offset: 0x2418FE0 VA: 0x2418FE0
	public void .ctor(int maxChildCount = -1) { }

	// RVA: 0x241B160 Offset: 0x241B160 VA: 0x241B160
	public void .ctor() { }

	// RVA: 0x241B168 Offset: 0x241B168 VA: 0x241B168 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x241AB54 Offset: 0x241AB54 VA: 0x241AB54
	public TBTTreeNode AddChild(TBTTreeNode node) { }

	// RVA: 0x2416B80 Offset: 0x2416B80 VA: 0x2416B80
	public int GetChildCount() { }

	// RVA: 0x2419680 Offset: 0x2419680 VA: 0x2419680
	public bool IsIndexValid(int index) { }

	// RVA: -1 Offset: -1
	public T GetChild<T>(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79B5DF8 Offset: 0x79B5DF8 VA: 0x79B5DF8
	|-TBTTreeNode.GetChild<object>
	*/
}
