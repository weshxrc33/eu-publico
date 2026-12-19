// Dll : Assembly-CSharp.dll
// Namespace: UMA.Simple
public static class SlotOverlayDataPool // TypeDefIndex: 1184
{

	// Fields
	private const int InitialPoolSize = 16;
	private static List<SlotData> s_SlotPool; // 0x0
	private static List<OverlayData> s_OverlayPool; // 0x8
	private static List<List<SlotData>> s_SlotListPool; // 0x10
	private static int s_ClearCnt; // 0x18
	private static Vector3Int[] DebugCnts; // 0x20

	// Methods

	// RVA: 0x1BCD304 Offset: 0x1BCD304 VA: 0x1BCD304
	public static void Clear() { }

	// RVA: -1 Offset: -1
	private static T GetOrCreateData<T>(List<T> pool) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79AC650 Offset: 0x79AC650 VA: 0x79AC650
	|-SlotOverlayDataPool.GetOrCreateData<object>
	|
	|-RVA: 0x79AC7A0 Offset: 0x79AC7A0 VA: 0x79AC7A0
	|-SlotOverlayDataPool.GetOrCreateData<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x1BCD438 Offset: 0x1BCD438 VA: 0x1BCD438
	public static SlotData CreateData(SlotDataAsset asset) { }

	// RVA: 0x1BCD500 Offset: 0x1BCD500 VA: 0x1BCD500
	public static OverlayData CreateData(OverlayDataAsset asset) { }

	// RVA: 0x1BCD5C8 Offset: 0x1BCD5C8 VA: 0x1BCD5C8
	public static List<SlotData> CreateSlotList() { }

	// RVA: 0x1BCD668 Offset: 0x1BCD668 VA: 0x1BCD668
	public static void RecycleListOnly(List<SlotData> list) { }

	// RVA: 0x1BCD7F4 Offset: 0x1BCD7F4 VA: 0x1BCD7F4
	public static void RecycleSlotAndOverlays(SlotData slot) { }

	// RVA: 0x1BCD8E4 Offset: 0x1BCD8E4 VA: 0x1BCD8E4
	public static void RecycleOverlays(List<OverlayData> overlays) { }

	// RVA: 0x1BCDAD8 Offset: 0x1BCDAD8 VA: 0x1BCDAD8
	private static void Recycle(SlotData slot) { }

	// RVA: 0x1BCDBD0 Offset: 0x1BCDBD0 VA: 0x1BCDBD0
	private static void Recycle(OverlayData overlay) { }

	[Conditional("UMA_SAMPLES")]
	// RVA: 0x1BCDCC8 Offset: 0x1BCDCC8 VA: 0x1BCDCC8
	private static void DebugOnClear() { }

	[Conditional("UMA_SAMPLES")]
	// RVA: 0x1BCDD5C Offset: 0x1BCDD5C VA: 0x1BCDD5C
	private static void LogStats() { }

	[Conditional("UMA_SAMPLES")]
	// RVA: 0x1BCE02C Offset: 0x1BCE02C VA: 0x1BCE02C
	private static void DebugOnGet(SlotOverlayDataPool.PoolType t) { }

	[Conditional("UMA_SAMPLES")]
	// RVA: 0x1BCE0D8 Offset: 0x1BCE0D8 VA: 0x1BCE0D8
	private static void DebugOnRecycle(SlotOverlayDataPool.PoolType t) { }

	// RVA: 0x1BCE1FC Offset: 0x1BCE1FC VA: 0x1BCE1FC
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum PoolType // TypeDefIndex: 1183
{

	// Fields
	public int value__; // 0x0
	public const SlotOverlayDataPool.PoolType Slot = 0;
	public const SlotOverlayDataPool.PoolType Overlay = 1;
	public const SlotOverlayDataPool.PoolType SlotList = 2;
	public const SlotOverlayDataPool.PoolType Cnt = 3;
}
