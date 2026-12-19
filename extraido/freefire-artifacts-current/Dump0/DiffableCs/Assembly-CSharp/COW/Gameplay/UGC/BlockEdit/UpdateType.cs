// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public enum UpdateType // TypeDefIndex: 33695
{

	// Fields
	public int value__; // 0x0
	public const UpdateType None = 0;
	public const UpdateType Type = 1;
	public const UpdateType VarRefType = 2;
	public const UpdateType RefClone = 3;
	public const UpdateType RefCloneForEntityClone = 4;
	public const UpdateType CollectCustomString = 5;
	public const UpdateType RegisterToGraph = 6;
	public const UpdateType UnregisterFromGraph = 7;
	public const UpdateType CheckBlockLegality = 8;
	public const UpdateType GetCount = 9;
	public const UpdateType FuncRefType = 10;
	public const UpdateType FuncRefAddItem = 11;
	public const UpdateType FuncRefRemoveItem = 12;
	public const UpdateType FuncRefGraphRef = 13;
	public const UpdateType HudEventGraphRef = 14;
	public const UpdateType CollectVarRef = 15;
	public const UpdateType CollectLocalVarDefine = 16;
	public const UpdateType CollectFuncCaller = 17;
	public const UpdateType MapDefineId = 18;
	public const UpdateType CollectResRef = 19;
	public const UpdateType CollectSceneEntityRef = 20;
	public const UpdateType CollectBlockWithCondition = 21;
}
