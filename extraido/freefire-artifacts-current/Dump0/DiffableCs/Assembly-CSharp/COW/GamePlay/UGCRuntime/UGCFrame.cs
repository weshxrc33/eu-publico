// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public sealed class UGCFrame // TypeDefIndex: 38276
{

	// Fields
	public UGCCompiledFunc CompiledFunc; // 0x10
	public ScriptScope Scope; // 0x18
	public QuickObjectPoolMap ObjectPool; // 0x20
	public UGCSimpleValue[] Slots; // 0x28
	public int[] LoopCounters; // 0x30
	public object[][] ForEachKeys; // 0x38
	public int[] ForEachIndexes; // 0x40
	internal StringBuilder StringConcatBuilder; // 0x48
	public UGCFrame ArgSourceFrame; // 0x50
	public int[] ArgSlots; // 0x58
	public bool HasReturnValue; // 0x60
	internal Dictionary<int, string> LegacyOutNames; // 0x68
	public int ReturnValueSlot; // 0x70
	public bool HasThisEntityCache; // 0x74
	public bool HasGlobalEntityCache; // 0x75
	public UGCLogicEntity ThisEntityCache; // 0x78
	public UGCLogicEntity GlobalEntityCache; // 0x80
	private int activeSlotCount; // 0x88
	private int activeLoopCount; // 0x8C

	// Methods

	// RVA: 0x6F3E624 Offset: 0x6F3E624 VA: 0x6F3E624
	public UGCFrame Create(UGCCompiledFunc compiledFunc, QuickObjectPoolMap objectPool) { }

	// RVA: 0x6F3E984 Offset: 0x6F3E984 VA: 0x6F3E984
	public void Reset() { }

	// RVA: 0x6F3EB90 Offset: 0x6F3EB90 VA: 0x6F3EB90
	public void .ctor() { }
}
