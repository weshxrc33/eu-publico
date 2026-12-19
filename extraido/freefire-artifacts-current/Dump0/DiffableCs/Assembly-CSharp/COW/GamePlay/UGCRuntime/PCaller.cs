// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class PCaller : IUGCObjectPoolItem // TypeDefIndex: 38260
{

	// Fields
	public HJOMBGEIKCP target; // 0x10
	public int runIndex; // 0x18
	public int intCache1; // 0x1C
	public int intCache2; // 0x20
	public int intCache3; // 0x24
	public int loopCntInOneFrame; // 0x28
	public string stringCache1; // 0x30
	public string stringCache2; // 0x38
	public object interfaceCache1; // 0x40
	public object interfaceCache2; // 0x48
	public bool PopLayerWhenPop; // 0x50

	// Methods

	// RVA: 0x6EF69FC Offset: 0x6EF69FC VA: 0x6EF69FC
	public PCaller Create(HJOMBGEIKCP target, bool popLayerWhenPop) { }

	// RVA: 0x6EF6D24 Offset: 0x6EF6D24 VA: 0x6EF6D24 Slot: 4
	public void Reset() { }

	// RVA: 0x6EF6E08 Offset: 0x6EF6E08 VA: 0x6EF6E08
	public bool IsEnd() { }

	// RVA: 0x6EF6EB0 Offset: 0x6EF6EB0 VA: 0x6EF6EB0
	public void Move2End(StackContext stackContext) { }

	// RVA: 0x6EF6F50 Offset: 0x6EF6F50 VA: 0x6EF6F50
	public HJOMBGEIKCP MoveNext(StackContext stackContext) { }

	// RVA: 0x6EF7098 Offset: 0x6EF7098 VA: 0x6EF7098
	private void moveNextForIndex(StackContext stackContext) { }

	// RVA: 0x6EF7604 Offset: 0x6EF7604 VA: 0x6EF7604
	private static bool IsInLoop(int start, int end, int step) { }

	// RVA: 0x6EF7224 Offset: 0x6EF7224 VA: 0x6EF7224
	private void moveNextForRange(StackContext stackContext) { }

	// RVA: 0x6EF74BC Offset: 0x6EF74BC VA: 0x6EF74BC
	private void moveNextWhile(StackContext stackContext) { }

	// RVA: 0x6EF7694 Offset: 0x6EF7694 VA: 0x6EF7694
	public void .ctor() { }
}
