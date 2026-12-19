// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public static class UGCClientOnlyRuntimeDataBuilder // TypeDefIndex: 33461
{

	// Methods

	[IDTag(1)]
	// RVA: 0x5962B50 Offset: 0x5962B50 VA: 0x5962B50
	public static bool TryBuild(KLKGABNDALD sourceGameData, KMNIGEHBLMD sourceDownloadDesc, out byte[] clientRuntimeDataBytes, out KLKGABNDALD clientGameData, out KMNIGEHBLMD clientDownloadDesc, out UGCClientOnlyRuntimeDataBuildReport report, out EExportFailReason failReason) { }

	[IDTag(0)]
	// RVA: 0x5962C1C Offset: 0x5962C1C VA: 0x5962C1C
	public static bool TryBuild(KLKGABNDALD sourceGameData, KMNIGEHBLMD sourceDownloadDesc, IOHPNPIDMEK versionControlTemplate, out byte[] clientRuntimeDataBytes, out KLKGABNDALD clientGameData, out KMNIGEHBLMD clientDownloadDesc, out UGCClientOnlyRuntimeDataBuildReport report, out EExportFailReason failReason) { }

	// RVA: 0x5963D40 Offset: 0x5963D40 VA: 0x5963D40
	public static bool TryBuildFromVersionControlDataBytes(byte[] sourceRuntimeDataBytes, out byte[] clientRuntimeDataBytes, out KLKGABNDALD clientGameData, out KMNIGEHBLMD clientDownloadDesc, out UGCClientOnlyRuntimeDataBuildReport report, out EExportFailReason failReason) { }

	// RVA: -1 Offset: -1
	private static bool DeepCopy<T>(T source, out T result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C24BC Offset: 0x79C24BC VA: 0x79C24BC
	|-UGCClientOnlyRuntimeDataBuilder.DeepCopy<object>
	*/

	// RVA: 0x5963288 Offset: 0x5963288 VA: 0x5963288
	private static bool StripGraphData(KLKGABNDALD gameData, UGCClientOnlyRuntimeDataBuildReport report, out EExportFailReason failReason) { }

	// RVA: 0x5964354 Offset: 0x5964354 VA: 0x5964354
	private static UGCClientOnlyStrippedGraphReport BuildStrippedGraphReport(BKLCNOOFKHN graphData) { }

	// RVA: -1 Offset: -1
	private static string BuildProtoHash<T>(T data) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C228C Offset: 0x79C228C VA: 0x79C228C
	|-UGCClientOnlyRuntimeDataBuilder.BuildProtoHash<object>
	*/

	// RVA: 0x59642E0 Offset: 0x59642E0 VA: 0x59642E0
	private static bool IsServerOnlyGraph(int declare) { }

	// RVA: 0x59644C0 Offset: 0x59644C0 VA: 0x59644C0
	private static void StripGraphRefsInEntityList(List<HDDHALKMFOB> entityList, HashSet<string> strippedGraphIDs, Dictionary<string, UGCClientOnlyStrippedGraphReport> strippedGraphReports, UGCClientOnlyRuntimeDataBuildReport report) { }

	// RVA: 0x5964AE0 Offset: 0x5964AE0 VA: 0x5964AE0
	private static void RecordOwnerEntity(Dictionary<string, UGCClientOnlyStrippedGraphReport> strippedGraphReports, string graphID, string entityID) { }

	// RVA: 0x596477C Offset: 0x596477C VA: 0x596477C
	private static bool StripGraphRefsInChunks(List<PPMALMOFENG> chunks, HashSet<string> strippedGraphIDs, Dictionary<string, UGCClientOnlyStrippedGraphReport> strippedGraphReports, UGCClientOnlyRuntimeDataBuildReport report, out EExportFailReason failReason) { }

	// RVA: 0x596373C Offset: 0x596373C VA: 0x596373C
	private static void CollectResourceDependencyStats(KLKGABNDALD gameData, KMNIGEHBLMD downloadDesc, UGCClientOnlyRuntimeDataBuildReport report) { }

	// RVA: 0x5964C54 Offset: 0x5964C54 VA: 0x5964C54
	private static int CountDownloadFiles(KMNIGEHBLMD downloadDesc) { }

	// RVA: 0x59639B8 Offset: 0x59639B8 VA: 0x59639B8
	private static bool ValidateClientOnlyData(KLKGABNDALD gameData, UGCClientOnlyRuntimeDataBuildReport report, out EExportFailReason failReason) { }

	// RVA: 0x5964D70 Offset: 0x5964D70 VA: 0x5964D70
	private static bool ValidateGraphData(KLKGABNDALD gameData, UGCClientOnlyRuntimeDataBuildReport report, out EExportFailReason failReason) { }

	// RVA: 0x5965010 Offset: 0x5965010 VA: 0x5965010
	private static HashSet<string> BuildStrippedGraphIDSet(UGCClientOnlyRuntimeDataBuildReport report) { }

	// RVA: 0x59651E8 Offset: 0x59651E8 VA: 0x59651E8
	private static bool ValidateGraphRefsInEntityList(List<HDDHALKMFOB> entityList, HashSet<string> strippedGraphIDs, out EExportFailReason failReason) { }

	// RVA: 0x59654A0 Offset: 0x59654A0 VA: 0x59654A0
	private static bool ValidateGraphRefsInChunks(List<PPMALMOFENG> chunks, HashSet<string> strippedGraphIDs, out EExportFailReason failReason) { }

	// RVA: 0x5963A40 Offset: 0x5963A40 VA: 0x5963A40
	private static bool ValidateSerializedClientRuntimeData(byte[] clientRuntimeDataBytes, UGCClientOnlyRuntimeDataBuildReport report, out EExportFailReason failReason) { }
}
