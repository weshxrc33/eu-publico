// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class IndexRecyclePool // TypeDefIndex: 38358
{

	// Fields
	public const uint IndexRecyclePool_InvalidIndex = 0;
	public const uint IndexRecyclePool_StartIndex = 1;
	public const uint IndexRecyclePool_MaxPrioritySeed = 1024;
	private uint seed; // 0x10
	private List<uint> pool; // 0x18

	// Methods

	// RVA: 0x6F8AC94 Offset: 0x6F8AC94 VA: 0x6F8AC94
	public IndexRecyclePool Create() { }

	// RVA: 0x6F8AD68 Offset: 0x6F8AD68 VA: 0x6F8AD68
	public void Push(uint value) { }

	// RVA: 0x6F8AE6C Offset: 0x6F8AE6C VA: 0x6F8AE6C
	public uint Pop() { }

	// RVA: 0x6F8AEFC Offset: 0x6F8AEFC VA: 0x6F8AEFC
	private uint _Pop() { }

	// RVA: 0x6F8AFE8 Offset: 0x6F8AFE8 VA: 0x6F8AFE8
	public void .ctor() { }
}
