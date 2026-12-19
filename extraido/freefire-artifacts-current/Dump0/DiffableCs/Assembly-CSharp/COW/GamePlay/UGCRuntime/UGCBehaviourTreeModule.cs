// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCBehaviourTreeModule : IUGCBehaviourTreeModule, IUGCModule // TypeDefIndex: 38429
{

	// Fields
	private UGCRuntime m_UGCRuntime; // 0x10
	private Dictionary<string, IUGCBTree> m_TreeMap; // 0x18

	// Methods

	// RVA: 0x6FDC2FC Offset: 0x6FDC2FC VA: 0x6FDC2FC
	public IUGCModule Create(UGCRuntime ugcRuntime) { }

	// RVA: 0x6FDC400 Offset: 0x6FDC400 VA: 0x6FDC400 Slot: 5
	public void Init(object[] args) { }

	// RVA: 0x6FDC464 Offset: 0x6FDC464 VA: 0x6FDC464 Slot: 6
	public void LoadParameters(Dictionary<object, object> parameters) { }

	// RVA: 0x6FDC4C8 Offset: 0x6FDC4C8 VA: 0x6FDC4C8 Slot: 7
	public void Destroy() { }

	// RVA: 0x6FDC59C Offset: 0x6FDC59C VA: 0x6FDC59C
	public void AddBTree(string entityID, IUGCBTree tree) { }

	// RVA: 0x6FDC650 Offset: 0x6FDC650 VA: 0x6FDC650
	public void DestroyBTreeFromAttachable(UGCLogicEntity entity) { }

	// RVA: 0x6FDC7F4 Offset: 0x6FDC7F4 VA: 0x6FDC7F4
	public void DestroyBTree(string treeEntityID) { }

	// RVA: 0x6FDCAAC Offset: 0x6FDCAAC VA: 0x6FDCAAC Slot: 4
	public IUGCBTree CreateBTreeByID(string treeID, string targetEntityID) { }

	// RVA: 0x6FDD3B4 Offset: 0x6FDD3B4 VA: 0x6FDD3B4
	private void OnTickEventHandle() { }

	// RVA: 0x6FDCFCC Offset: 0x6FDCFCC VA: 0x6FDCFCC
	private EOJEHOOLACI GetUGCTreeData(string treeID) { }

	// RVA: 0x6FDD964 Offset: 0x6FDD964 VA: 0x6FDD964
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 38428
{

	// Fields
	public string treeID; // 0x10

	// Methods

	// RVA: 0x6FDD95C Offset: 0x6FDD95C VA: 0x6FDD95C
	public void .ctor() { }

	// RVA: 0x6FDD9F0 Offset: 0x6FDD9F0 VA: 0x6FDD9F0
	internal bool <GetUGCTreeData>b__0(EOJEHOOLACI x) { }
}
