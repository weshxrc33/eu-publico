// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public static class ExportUtil // TypeDefIndex: 33706
{

	// Fields
	public static string ExportError; // 0x0

	// Methods

	// RVA: 0x5A2F200 Offset: 0x5A2F200 VA: 0x5A2F200
	public static bool FillValue(BlockEditContext context, ValueData value, UGCVarValueDataV2 result) { }

	// RVA: 0x5A2FAD8 Offset: 0x5A2FAD8 VA: 0x5A2FAD8
	public static void ExportInt(UGCVarValueDataV2 result, long intValue) { }

	// RVA: 0x5A2FB74 Offset: 0x5A2FB74 VA: 0x5A2FB74
	public static bool ExportAs(BlockEditContext context, BlockData source, UGCVarValueDataV2 result) { }

	// RVA: 0x5A27834 Offset: 0x5A27834 VA: 0x5A27834
	public static UGCVarValueDataV2 ExportGlobalGraphId(BlockEditContext context) { }

	// RVA: 0x5A2733C Offset: 0x5A2733C VA: 0x5A2733C
	public static UGCVarValueDataV2 ExportGlobalEntity(string ownerGraphId) { }

	// RVA: 0x5A2FC78 Offset: 0x5A2FC78 VA: 0x5A2FC78
	public static UGCVarValueDataV2 ExportGetThisEntityReplicationData(string ownerGraphId, int propertyIndex) { }

	// RVA: 0x5A2FEDC Offset: 0x5A2FEDC VA: 0x5A2FEDC
	public static UGCVarValueDataV2 ExportGetReplicationData(string ownerGraphId, UGCVarValueDataV2 entity, int propertyIndex) { }

	// RVA: 0x5A2FD34 Offset: 0x5A2FD34 VA: 0x5A2FD34
	public static UGCVarValueDataV2 ExportThisEntity(string ownerGraphId) { }

	// RVA: 0x5A301C4 Offset: 0x5A301C4 VA: 0x5A301C4
	public static bool NeedExtraCodeBlock(BlockData source) { }

	// RVA: 0x5A26870 Offset: 0x5A26870 VA: 0x5A26870
	public static bool NeedExport(BlockData source) { }

	// RVA: 0x5A302B8 Offset: 0x5A302B8 VA: 0x5A302B8
	public static OverrideExportReport TakeOverExportBlockData(BlockEditContext context, BlockData source, HJOMBGEIKCP result) { }

	// RVA: 0x5A307D0 Offset: 0x5A307D0 VA: 0x5A307D0
	public static OverrideExportReport OverrideExportBlockData(BlockData source, HJOMBGEIKCP result) { }

	// RVA: 0x5A26930 Offset: 0x5A26930 VA: 0x5A26930
	public static string ExportLocalVarName(string varName, string varId) { }

	// RVA: 0x5A30CBC Offset: 0x5A30CBC VA: 0x5A30CBC
	public static UGCVarValueDataV2 GetLocalVar(string ownerGraphId, string varName, string varId) { }

	// RVA: 0x5A30FE4 Offset: 0x5A30FE4 VA: 0x5A30FE4
	private static void .cctor() { }
}
