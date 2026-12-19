// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HudHeatmapFileManager : SingletonModule<HudHeatmapFileManager> // TypeDefIndex: 24349
{

	// Fields
	private const string HEATMAP_ROOT_DIR = "HeatMap";
	private const string FILE_PREFIX = "hud_click_";
	private const string FILE_EXTENSION = ".bin";
	private const string HASH_SALT = "FF_HudHeatmap_Salt_2026";
	private const int DEFAULT_MAX_MATCH_FILES_PER_PRESET = 5;
	private bool m_HasSavedThisMatch; // 0x12
	private const float READ_CACHE_DURATION = 10;
	private List<HudClickRecordFile> m_CachedReadResult; // 0x18
	private float m_CachedReadTime; // 0x20

	// Methods

	// RVA: 0x4370008 Offset: 0x4370008 VA: 0x4370008 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4370064 Offset: 0x4370064 VA: 0x4370064 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x43700DC Offset: 0x43700DC VA: 0x43700DC Slot: 9
	public override bool NeedResetCleanup() { }

	// RVA: 0x437013C Offset: 0x437013C VA: 0x437013C
	private static string GetHeatmapRootDirectory() { }

	// RVA: 0x4370228 Offset: 0x4370228 VA: 0x4370228
	private static string GetAccountHeatmapDirectory(ulong accountId) { }

	// RVA: 0x43702F8 Offset: 0x43702F8 VA: 0x43702F8
	private static string GetCurrentAccountDirectory() { }

	// RVA: 0x4370398 Offset: 0x4370398 VA: 0x4370398
	public void CheckAndCreateDirectory() { }

	// RVA: 0x43705A0 Offset: 0x43705A0 VA: 0x43705A0
	public void SaveClickRecords() { }

	// RVA: 0x437238C Offset: 0x437238C VA: 0x437238C
	public void ResetSaveFlag() { }

	// RVA: 0x43723E4 Offset: 0x43723E4 VA: 0x43723E4
	public List<HudClickRecordFile> ReadClickRecords() { }

	// RVA: 0x4372A70 Offset: 0x4372A70 VA: 0x4372A70
	private HudClickRecordFile ReadSingleFile(string filePath) { }

	// RVA: 0x4373124 Offset: 0x4373124 VA: 0x4373124
	public int GetMatchCountForPreset(int presetIndex, int minClickCount) { }

	// RVA: 0x437335C Offset: 0x437335C VA: 0x437335C
	public long GetLatestFileTimeForPreset(int presetIndex) { }

	// RVA: 0x4371A30 Offset: 0x4371A30 VA: 0x4371A30
	private void CleanupExcessFiles() { }

	// RVA: 0x4373538 Offset: 0x4373538 VA: 0x4373538
	private uint GetMaxMatchFilesPerPresetFromConfig() { }

	// RVA: 0x437362C Offset: 0x437362C VA: 0x437362C
	private static int ParsePresetIndexFromFileName(string fileName) { }

	// RVA: 0x4371528 Offset: 0x4371528 VA: 0x4371528
	private static string ComputeSignature(int recordCount, int screenWidth, int screenHeight, uint matchMode, uint gameMode, long time, ulong accountId, int hudPresetIndex) { }

	// RVA: 0x4373768 Offset: 0x4373768 VA: 0x4373768
	public void .ctor() { }

	// RVA: 0x43737C8 Offset: 0x43737C8 VA: 0x43737C8
	public bool <>iFixBaseProxy_NeedResetCleanup() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24348
{

	// Fields
	public static readonly HudHeatmapFileManager.<>c <>9; // 0x0
	public static Comparison<FileInfo> <>9__22_0; // 0x8

	// Methods

	// RVA: 0x4373828 Offset: 0x4373828 VA: 0x4373828
	private static void .cctor() { }

	// RVA: 0x437388C Offset: 0x437388C VA: 0x437388C
	public void .ctor() { }

	// RVA: 0x4373894 Offset: 0x4373894 VA: 0x4373894
	internal int <CleanupExcessFiles>b__22_0(FileInfo a, FileInfo b) { }
}
