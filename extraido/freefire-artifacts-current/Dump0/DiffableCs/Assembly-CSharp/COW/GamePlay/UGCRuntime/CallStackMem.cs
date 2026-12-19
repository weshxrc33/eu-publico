// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class CallStackMem : IUGCObjectPoolItem // TypeDefIndex: 38259
{

	// Fields
	public QuickObjectPoolMap objPoolMgr; // 0x10
	public List<PCaller> callStack; // 0x18

	// Methods

	// RVA: 0x6EF6678 Offset: 0x6EF6678 VA: 0x6EF6678
	public CallStackMem Create(QuickObjectPoolMap quickObjectPoolMap) { }

	// RVA: 0x6EF66E8 Offset: 0x6EF66E8 VA: 0x6EF66E8 Slot: 4
	public void Reset() { }

	// RVA: 0x6EF67A8 Offset: 0x6EF67A8 VA: 0x6EF67A8
	public PCaller TopStack() { }

	// RVA: 0x6EF6858 Offset: 0x6EF6858 VA: 0x6EF6858
	public PCaller PushStack(HJOMBGEIKCP target, bool popLayerWhenPop) { }

	// RVA: 0x6EF6A8C Offset: 0x6EF6A8C VA: 0x6EF6A8C
	public PCaller PopStack(out bool needPopLayer) { }

	// RVA: 0x6EF6BC0 Offset: 0x6EF6BC0 VA: 0x6EF6BC0
	public void ResetLoopCount() { }

	// RVA: 0x6EF6C98 Offset: 0x6EF6C98 VA: 0x6EF6C98
	public void .ctor() { }
}
