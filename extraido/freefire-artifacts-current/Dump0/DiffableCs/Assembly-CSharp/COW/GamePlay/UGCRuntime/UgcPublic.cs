// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public static class UgcPublic // TypeDefIndex: 38540
{

	// Methods

	// RVA: 0x7033E10 Offset: 0x7033E10 VA: 0x7033E10
	public static bool GetCodeBlockParamIsOut(int paramIndex, HJOMBGEIKCP funcCallerData) { }

	// RVA: 0x7033F00 Offset: 0x7033F00 VA: 0x7033F00
	public static long GetCodeBlockParamTypeID(int paramIndex, HJOMBGEIKCP funcCallerData) { }

	// RVA: 0x703403C Offset: 0x703403C VA: 0x703403C
	public static Tuple2<OGFHBHBBANE, bool> UGCGetCustomReplicationDataByEntityType(long componentTypeID, List<OGFHBHBBANE> entityReplicationData) { }

	// RVA: 0x7034240 Offset: 0x7034240 VA: 0x7034240
	public static bool CheckContainTypeID(long targetTypeID, List<long> archTypeIDs) { }

	// RVA: 0x70343EC Offset: 0x70343EC VA: 0x70343EC
	public static bool CheckContainArchType(List<long> targetTypeIDs, List<long> archTypeIDs) { }

	// RVA: 0x70345B0 Offset: 0x70345B0 VA: 0x70345B0
	public static bool ValueEqual(object left, object right) { }

	// RVA: 0x7034A08 Offset: 0x7034A08 VA: 0x7034A08
	public static int GetColorR(int color) { }

	// RVA: 0x7034A68 Offset: 0x7034A68 VA: 0x7034A68
	public static int GetColorG(int color) { }

	// RVA: 0x7034AC8 Offset: 0x7034AC8 VA: 0x7034AC8
	public static int GetColorB(int color) { }

	// RVA: 0x7034B28 Offset: 0x7034B28 VA: 0x7034B28
	public static int GetColorA(int color) { }

	// RVA: 0x7034B88 Offset: 0x7034B88 VA: 0x7034B88
	public static void SetColorR(ref int color, int value) { }

	// RVA: 0x7034BF0 Offset: 0x7034BF0 VA: 0x7034BF0
	public static void SetColorG(ref int color, int value) { }

	// RVA: 0x7034C64 Offset: 0x7034C64 VA: 0x7034C64
	public static void SetColorB(ref int color, int value) { }

	// RVA: 0x7034CD8 Offset: 0x7034CD8 VA: 0x7034CD8
	public static void SetColorA(ref int color, int value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EMergeMode // TypeDefIndex: 38539
{

	// Fields
	public int value__; // 0x0
	public const UgcPublic.EMergeMode Merge = 0;
	public const UgcPublic.EMergeMode Overwrite = 1;
}
