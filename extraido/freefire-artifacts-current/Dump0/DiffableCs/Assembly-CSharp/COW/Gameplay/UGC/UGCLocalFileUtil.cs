// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public static class UGCLocalFileUtil // TypeDefIndex: 33464
{

	// Fields
	private const string STORE_ROOT = "{0}/Store";
	private const string CREATED_ROOT = "{0}/Created";
	private const string CREATED_OBJECT_TEMPLATE_ROOT = "{0}/Created/ObjectTemplate";
	private const string CREATED_HUD_TEMPLATE_ROOT = "{0}/Created/HudTemplate";
	private const string CREATED_BLOCK_TEMPLATE_ROOT = "{0}/Created/BlockTemplate";
	private static bool s_StoreMigrated; // 0x0
	private static bool s_CreatedMigrated; // 0x1
	private const string TEMPLATE_DATA = "{0}/TemplateData.bytes";
	private const string TEMPLATE_JSON = "{0}/TemplateData.json";
	private const string TEMPLATE_COVER = "{0}/Cover.bytes";
	private const string TEMPLATE_COVER_PNG = "{0}/Cover.png";
	private const string TEMPLATE_REVIEW = "{0}/Review.bytes";
	private const string TEMPLATE_REVIEW_PNG = "{0}/Review_{1}.png";
	private const string PROJECT_CLASSIC_FILENAME = "{0}/ProjectData_classic_slot_{1}.bytes";
	private const string PROJECT_CLASSIC_JSON_FILENAME = "{0}/ProjectData_classic_slot_{1}.json";
	private const string PROJECT_CLASSIC_META_FILENAME = "{0}/ProjectData_classic_slot_{1}.meta";
	private const string PROJECT_CLASSIC_META_JSON_FILENAME = "{0}/ProjectData_classic_slot_{1}.meta.json";
	private const string RUNTIME_CLASSIC_FILENAME = "{0}/UserLevelData_classic_{1}.bytes";
	private const string RUNTIME_CLASSIC_DEBUG_JSON_FILENAME = "{0}/UserLevelData_classic_{1}.json";
	private const string USER_BLOCK_FILENAME = "{0}/UserBlockData.bytes";
	private const string PROJECT_FILENAME = "{0}/ProjectData_slot_{1}.bytes";
	private const string PROJECT_JSON_FILENAME = "{0}/ProjectData_slot_{1}.json";
	private const string PROJECT_META_FILENAME = "{0}/ProjectData_slot_{1}.meta";
	private const string PROJECT_META_JSON_FILENAME = "{0}/ProjectData_slot_{1}.meta.json";
	private const string RUNTIME_FILENAME = "{0}/UserLevelData_{1}.bytes";
	private const string RUNTIME_DEBUG_JSON_FILENAME = "{0}/UserLevelData_{1}.json";
	private const string CLIENT_RUNTIME_FILENAME = "{0}/UserLevelData_C_{1}.bytes";
	private const string CLIENT_RUNTIME_DEBUG_JSON_FILENAME = "{0}/UserLevelData_C_{1}.json";
	private const string PROJECT_EDIT_RECORD_FILENAME = "{0}/ProjectEditRecord_slot_{1}.meta";
	private const string PROJECT_EDIT_RECORD_JSON_FILENAME = "{0}/ProjectEditRecord_slot_{1}.meta.json";
	private const string OLD_WORKSHOP_BIN_FILENAME = "{0}/workshop.bin";
	private const string OLD_WORKSHOP_INFO_FILENAME = "{0}/workshop_info.json";
	private const string OLD_JSON_FILENAME = "{0}/workshop_1.json";
	private const string PROJECT_SCREEN_SHOT_PNG_FILENAME_DEBUG = "{0}/SceneReview_{1}_{2}.png";
	private const string PROJECT_SCREEN_SHOT_PNG_FILENAME = "{0}/SceneReview_{1}.bytes";
	private const string PROJECT_CLASSIC_SCREEN_SHOT_PNG_FILENAME = "{0}/SceneReview_classic_{1}.bytes";
	private const int PROJECT_SCREEN_SHOT_MAX = 5;
	private const uint TEMP_SLOT_ID = 999;
	private static Dictionary<uint, int> m_EditRecordDataVersion; // 0x8
	public const uint ClassicSlotIdentifier = 10000;

	// Methods

	// RVA: 0x596700C Offset: 0x596700C VA: 0x596700C
	public static string GetJsonFileNameAfterMoving() { }

	// RVA: 0x5967330 Offset: 0x5967330 VA: 0x5967330
	public static bool DeleteJsonFileInAccountFolder() { }

	// RVA: 0x5967494 Offset: 0x5967494 VA: 0x5967494
	public static MGOHEECJAHP GetMetaDataBySlot(uint slotID) { }

	// RVA: 0x59677E4 Offset: 0x59677E4 VA: 0x59677E4
	public static HIDGKMMCLCM GetProjectDataBySlot(uint slotID) { }

	// RVA: 0x596790C Offset: 0x596790C VA: 0x596790C
	public static bool GetProjectAndRuntimeDataBytesBySlot(uint slotID, out byte[] project, out byte[] runtime) { }

	// RVA: 0x5967BF8 Offset: 0x5967BF8 VA: 0x5967BF8
	public static bool SaveProjectMetaDataBySlotID(uint slotID, MGOHEECJAHP metaData) { }

	// RVA: 0x5967DF0 Offset: 0x5967DF0 VA: 0x5967DF0
	public static bool TrySaveMetaAndBytesBySlotId(MGOHEECJAHP meta, byte[] projectBytes, byte[] runtimeBytes, uint slotID = 0) { }

	// RVA: 0x5967F64 Offset: 0x5967F64 VA: 0x5967F64
	public static bool SaveBytesBySlotId(byte[] projectBytes, byte[] runtimeBytes, uint slotID) { }

	// RVA: 0x59682EC Offset: 0x59682EC VA: 0x59682EC
	public static bool CopySlotLocalSaveFromSrcToDest(uint srcSlotId, uint destSlotId) { }

	// RVA: 0x5968084 Offset: 0x5968084 VA: 0x5968084
	public static void RemoveSlotLocalSaveBySlotId(uint slotID) { }

	// RVA: 0x5969E78 Offset: 0x5969E78 VA: 0x5969E78
	public static bool SaveTemplate(IGADFDKGMEI data, byte[] cover, List<byte[]> reviews) { }

	// RVA: 0x596A594 Offset: 0x596A594 VA: 0x596A594
	public static bool DeleteLocalDirectory(string path) { }

	// RVA: 0x596A6FC Offset: 0x596A6FC VA: 0x596A6FC
	public static bool DeleteLocalFile(string path) { }

	// RVA: 0x596A844 Offset: 0x596A844 VA: 0x596A844
	public static bool LoadTemplateData(string filePath, out IGADFDKGMEI template) { }

	// RVA: 0x596A9A0 Offset: 0x596A9A0 VA: 0x596A9A0
	public static bool LoadCreatedTemplateCover(string path, out byte[] cover) { }

	// RVA: 0x596AB04 Offset: 0x596AB04 VA: 0x596AB04
	public static bool LoadCreatedTemplateReview(string path, out List<byte[]> reviews) { }

	// RVA: 0x5968F24 Offset: 0x5968F24 VA: 0x5968F24
	public static bool SaveProjectData(uint slotID, byte[] projectDataBytes) { }

	// RVA: 0x596B100 Offset: 0x596B100 VA: 0x596B100
	public static bool SaveProjectDataInJson(uint slotID, string projectDataText, string subData) { }

	// RVA: 0x596B448 Offset: 0x596B448 VA: 0x596B448
	public static bool SaveUserBlockData(byte[] userBlockDataBytes) { }

	[IDTag(0)]
	// RVA: 0x5967A3C Offset: 0x5967A3C VA: 0x5967A3C
	public static bool LoadProjectData(uint slotID, out byte[] projectDataBytes) { }

	[IDTag(1)]
	// RVA: 0x596B660 Offset: 0x596B660 VA: 0x596B660
	public static bool LoadProjectData(ResourceID resID, out byte[] projectDataBytes) { }

	// RVA: 0x596B9A4 Offset: 0x596B9A4 VA: 0x596B9A4
	public static bool TryDecodeProjectMapModeTemplate(byte[] projectDataBytes, out uint mapId, out uint modeId, out uint templateId) { }

	[IDTag(2)]
	// RVA: 0x596BDF0 Offset: 0x596BDF0 VA: 0x596BDF0
	public static bool LoadProjectData(uint gameMode, uint template, uint mapId, uint areaId, out byte[] projectDataBytes) { }

	// RVA: 0x596C1C0 Offset: 0x596C1C0 VA: 0x596C1C0
	public static string GetUGCGamePlatformDataResName(uint gameMode, uint template, uint mapId, uint areaId) { }

	// RVA: 0x596C118 Offset: 0x596C118 VA: 0x596C118
	public static ulong GenerateProjectDataTemplateID(uint mapId, uint template = 0, uint gameMode = 0, uint area = 0) { }

	// RVA: 0x5967B4C Offset: 0x5967B4C VA: 0x5967B4C
	public static bool LoadRuntimeData(uint slotID, out byte[] runtimeDataBytes) { }

	// RVA: 0x596C448 Offset: 0x596C448 VA: 0x596C448
	public static bool LoadClientRuntimeData(uint slotID, out byte[] runtimeDataBytes) { }

	// RVA: 0x596C4FC Offset: 0x596C4FC VA: 0x596C4FC
	public static bool LoadUserBlockData(out byte[] userBlockDataBytes) { }

	// RVA: 0x596B554 Offset: 0x596B554 VA: 0x596B554
	public static string GetUserBlockDataPath() { }

	// RVA: 0x596C6F0 Offset: 0x596C6F0 VA: 0x596C6F0
	public static bool HasUserBlockData() { }

	// RVA: 0x5967CE0 Offset: 0x5967CE0 VA: 0x5967CE0
	public static bool SaveProjectMetaDataInBytes(uint slotID, byte[] projectMetaDataBytes) { }

	// RVA: 0x596C798 Offset: 0x596C798 VA: 0x596C798
	public static bool SaveProjectMetaDataInJson(uint slotID, string projectMetaDataText) { }

	// RVA: 0x5969034 Offset: 0x5969034 VA: 0x5969034
	public static bool SaveRuntimeData(uint slotID, byte[] runtimeDataBytes) { }

	// RVA: 0x596C988 Offset: 0x596C988 VA: 0x596C988
	public static bool SaveClientRuntimeData(uint slotID, byte[] runtimeDataBytes) { }

	// RVA: 0x596CAA0 Offset: 0x596CAA0 VA: 0x596CAA0
	public static bool SaveRuntimeDebugDataInJson(uint slotID, string runtimeDebugDataText, string subData) { }

	// RVA: 0x596CCB0 Offset: 0x596CCB0 VA: 0x596CCB0
	public static bool SaveClientRuntimeDebugDataInJson(uint slotID, string runtimeDebugDataText, string subData) { }

	// RVA: 0x596CF18 Offset: 0x596CF18 VA: 0x596CF18
	public static bool LoadProjectEditRecordDataBytes(uint slotID, out byte[] dataBytes) { }

	// RVA: 0x596D07C Offset: 0x596D07C VA: 0x596D07C
	private static bool SaveProjectEditRecordDataInBytes(uint slotID, byte[] dataBytes) { }

	// RVA: 0x596D1E0 Offset: 0x596D1E0 VA: 0x596D1E0
	private static bool SaveProjectEditRecordDataInJson(uint slotID, string dataJson) { }

	// RVA: 0x596D344 Offset: 0x596D344 VA: 0x596D344
	public static bool SaveProjectEditRecordDataBySlotID(uint slotID, ALGDHFDDLHM data) { }

	// RVA: 0x5969A98 Offset: 0x5969A98 VA: 0x5969A98
	public static bool CopyProjectEditRecordData(uint srcSlotId, uint destSlotId) { }

	// RVA: 0x5969D10 Offset: 0x5969D10 VA: 0x5969D10
	public static void RemoveProjectEditRecordDataBySlotID(uint slotID) { }

	// RVA: 0x596D668 Offset: 0x596D668 VA: 0x596D668
	public static int GetProjectEditRecordDataVersion(uint slotId) { }

	// RVA: 0x596D504 Offset: 0x596D504 VA: 0x596D504
	private static void UpdateProjectEditRecordData(uint slotId) { }

	// RVA: 0x596D73C Offset: 0x596D73C VA: 0x596D73C
	public static bool IsMapFileValid(uint slotId, int situationId = 1) { }

	// RVA: 0x596DA68 Offset: 0x596DA68 VA: 0x596DA68
	public static bool SaveProjectScreenShotDebug(uint slotID, byte[] screen_shot_bytes, int index) { }

	// RVA: 0x596948C Offset: 0x596948C VA: 0x596948C
	public static bool SaveProjectScreenShot(uint slotID, List<byte[]> screen_shot_bytes) { }

	// RVA: 0x596DBF0 Offset: 0x596DBF0 VA: 0x596DBF0
	public static bool GetProjectScreenShot(uint slotID, out List<byte[]> screen_shot_bytes) { }

	// RVA: 0x596E264 Offset: 0x596E264 VA: 0x596E264
	public static bool GetLocalScreenShotSizes(uint slotID, out ulong[] sizes) { }

	// RVA: 0x59670BC Offset: 0x59670BC VA: 0x59670BC
	public static string GetLocalFilePathInAccountFolder() { }

	// RVA: 0x596E880 Offset: 0x596E880 VA: 0x596E880
	public static string GetLocalFilePathInPublicFolder() { }

	// RVA: 0x596EA50 Offset: 0x596EA50 VA: 0x596EA50
	public static string GetStoreRootPath() { }

	// RVA: 0x596EBEC Offset: 0x596EBEC VA: 0x596EBEC
	private static void EnsureStoreMigrated() { }

	// RVA: 0x596F314 Offset: 0x596F314 VA: 0x596F314
	public static string GetCreatedRootPath() { }

	// RVA: 0x596F4E4 Offset: 0x596F4E4 VA: 0x596F4E4
	private static void EnsureCreatedMigrated() { }

	// RVA: 0x596EE0C Offset: 0x596EE0C VA: 0x596EE0C
	private static void MigrateDirectory(string sourceDir, string targetDir) { }

	// RVA: 0x596F08C Offset: 0x596F08C VA: 0x596F08C
	private static void NormalizeClassicStoreFileNames(string storeRoot) { }

	// RVA: 0x596F790 Offset: 0x596F790 VA: 0x596F790
	private static void NormalizeClassicObjectTemplateFiles(string objectTemplateRoot) { }

	// RVA: 0x596FA64 Offset: 0x596FA64 VA: 0x596FA64
	private static void NormalizeClassicBlockTemplateFiles(string blockTemplateRoot) { }

	// RVA: 0x596FD78 Offset: 0x596FD78 VA: 0x596FD78
	public static string GetCreatedResourceRootPath(NABKKNAMJHA templateType) { }

	// RVA: 0x596A350 Offset: 0x596A350 VA: 0x596A350
	public static string GetCreatedResourceItemPath(NABKKNAMJHA templateType, string id) { }

	// RVA: 0x596FFB0 Offset: 0x596FFB0 VA: 0x596FFB0
	private static string GetLocalFilePathBySlotType(string format, string classFormat, uint slotID, string subData) { }

	// RVA: 0x59675B0 Offset: 0x59675B0 VA: 0x59675B0
	private static string GetLocalProjectMetaFilePathBySlotType(uint slotID) { }

	// RVA: 0x596C8B0 Offset: 0x596C8B0 VA: 0x596C8B0
	private static string GetLocalProjectMetaFileJsonPathBySlotType(uint slotID) { }

	// RVA: 0x5969144 Offset: 0x5969144 VA: 0x5969144
	private static string GetLocalProjectFilePathBySlotType(uint slotID) { }

	// RVA: 0x596B230 Offset: 0x596B230 VA: 0x596B230
	private static string GetLocalProjectFileJsonPathBySlotType(uint slotID, string subData) { }

	// RVA: 0x5969214 Offset: 0x5969214 VA: 0x5969214
	public static string GetLocalRuntimeFilePathBySlotType(uint slotID) { }

	// RVA: 0x596CBD0 Offset: 0x596CBD0 VA: 0x596CBD0
	private static string GetLocalRuntimeFileJsonPathBySlotType(uint slotID, string subData) { }

	// RVA: 0x59692E4 Offset: 0x59692E4 VA: 0x59692E4
	private static string GetLocalClientRuntimeFilePathBySlotType(uint slotID) { }

	// RVA: 0x596CDE0 Offset: 0x596CDE0 VA: 0x596CDE0
	private static string GetLocalClientRuntimeFileJsonPathBySlotType(uint slotID, string subData) { }

	// RVA: 0x59693BC Offset: 0x59693BC VA: 0x59693BC
	public static string GetLocalScreenShotFilePathBySlotType(uint slotID) { }

	// RVA: 0x596C608 Offset: 0x596C608 VA: 0x596C608
	private static string GetOldLocalFilePath() { }

	// RVA: 0x5967680 Offset: 0x5967680 VA: 0x5967680
	public static bool ReadBytesFromFile(string fullPath, out byte[] data) { }

	// RVA: 0x596A41C Offset: 0x596A41C VA: 0x596A41C
	public static bool WriteBytesToFile(string fullPath, byte[] data) { }

	// RVA: 0x596B310 Offset: 0x596B310 VA: 0x596B310
	private static bool WriteTextToFile(string fullPath, string text) { }

	// RVA: 0x59701B0 Offset: 0x59701B0 VA: 0x59701B0
	public static string[] GetAllFilesInDirectory(string fullPath, string extension) { }

	// RVA: 0x59702A0 Offset: 0x59702A0 VA: 0x59702A0
	private static void .cctor() { }
}
