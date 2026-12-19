// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class CollectBlockWithConditionContext // TypeDefIndex: 33703
{

	// Fields
	public List<CollectBlockWithConditionContext.CollectCondition> Conditions; // 0x10
	public List<BlockData> BlockDataList; // 0x18

	// Methods

	// RVA: 0x5A2E080 Offset: 0x5A2E080 VA: 0x5A2E080
	public void AddCondition(string blockType, string typeName, int funcType = 0) { }

	// RVA: 0x5A2E204 Offset: 0x5A2E204 VA: 0x5A2E204
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CollectCondition // TypeDefIndex: 33702
{

	// Fields
	public string BlockType; // 0x10
	public string TypeName; // 0x18
	public int FuncType; // 0x20

	// Methods

	// RVA: 0x5A2E1FC Offset: 0x5A2E1FC VA: 0x5A2E1FC
	public void .ctor() { }
}
