// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public static class ManagedVisualInstanceHolderPool // TypeDefIndex: 39448
{

	// Fields
	private const int m_PoolCapacity = 64;
	private static readonly ObjectPool<ManagedVisualInstanceHolder> m_Pool; // 0x0

	// Methods

	// RVA: 0x730D99C Offset: 0x730D99C VA: 0x730D99C
	public static ManagedVisualInstanceHolder Allocate() { }

	// RVA: 0x730E138 Offset: 0x730E138 VA: 0x730E138
	public static void Collect(ManagedVisualInstanceHolder obj) { }

	// RVA: 0x73110FC Offset: 0x73110FC VA: 0x73110FC
	private static void .cctor() { }
}
