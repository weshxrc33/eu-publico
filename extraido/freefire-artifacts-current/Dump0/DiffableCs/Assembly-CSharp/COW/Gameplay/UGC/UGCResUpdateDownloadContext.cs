// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCResUpdateDownloadContext : ResUpdateDownloadContext // TypeDefIndex: 33048
{

	// Fields
	public const uint UGC_CUSTOM_RES_RE_DEF_ID = 999;
	public const uint UGC_CUSTOM_RES_RE_DEF_ID_SHORTTIME = 998;
	public const uint UGC_CUSTOM_RES_RE_DEF_ID_LONGTIME = 997;
	public const uint UGC_CUSTOM_RES_TAB_ID = 9;
	private UGCDownloadVersionInfo m_UGCLocalVersionInfo; // 0x190

	// Methods

	// RVA: 0x5824FDC Offset: 0x5824FDC VA: 0x5824FDC
	public static bool IsUGCCustomResOptionalID(uint id) { }

	// RVA: 0x582503C Offset: 0x582503C VA: 0x582503C
	public void .ctor(ResUpdateDownloadEngine owned_engine, ResDownloadType type, int maxLoaderCountSimultaneously, bool savefilesWithouFiles = false) { }

	// RVA: 0x58253A0 Offset: 0x58253A0 VA: 0x58253A0 Slot: 15
	public override void StartGetLocalVersion(Action<ResDownloadType> on_version_check_finished) { }

	// RVA: 0x5825680 Offset: 0x5825680 VA: 0x5825680
	protected void OnFileInfoLoaded(bool result) { }

	// RVA: 0x582600C Offset: 0x582600C VA: 0x582600C Slot: 14
	public override void InitLocalFileInfoState() { }

	// RVA: 0x58260F4 Offset: 0x58260F4 VA: 0x58260F4 Slot: 9
	public override void BigFileDownload(ResVersionInfo.FileInfo file_info, string path, Action<UnityWebRequest, ResWithTempFileLoader> onLoaded, bool addLoaderFirst = false) { }

	// RVA: 0x58266CC Offset: 0x58266CC VA: 0x58266CC
	public void RegisterFileInfo(List<ResVersionInfo.FileInfo> fileInfos) { }

	// RVA: 0x5826A00 Offset: 0x5826A00 VA: 0x5826A00
	public void UpdateAddFileInfo() { }

	// RVA: 0x5826DD0 Offset: 0x5826DD0 VA: 0x5826DD0
	private void RemoveLocalFileInfo(ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x5826F38 Offset: 0x5826F38 VA: 0x5826F38
	public void RemoveTagFilesPair(uint tag, ResVersionInfo.FileInfo fileInfo, bool updateToDeleted) { }

	// RVA: 0x5827200 Offset: 0x5827200 VA: 0x5827200 Slot: 26
	protected override string GetFileRelativePath(ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x582726C Offset: 0x582726C VA: 0x582726C Slot: 10
	public override string GetLocalPathByPlatfromByFileInfo(ResVersionInfo.FileInfo fileInfo, ResVersionInfo.FileInfo.OpState targetState, bool need_cache = true) { }

	// RVA: 0x5827390 Offset: 0x5827390 VA: 0x5827390 Slot: 11
	protected override void DeleteFilesCache(List<ResVersionInfo.FileInfo> needDeleteFiles) { }

	// RVA: 0x5827834 Offset: 0x5827834 VA: 0x5827834
	private void UpdateFileInfoForDelete(ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x5827968 Offset: 0x5827968 VA: 0x5827968 Slot: 12
	protected override void SaveLocalVersionInfo() { }

	// RVA: 0x58279C4 Offset: 0x58279C4 VA: 0x58279C4
	public void <>iFixBaseProxy_StartGetLocalVersion(Action<ResDownloadType> P0) { }

	// RVA: 0x58279CC Offset: 0x58279CC VA: 0x58279CC
	public void <>iFixBaseProxy_InitLocalFileInfoState() { }

	// RVA: 0x58279D4 Offset: 0x58279D4 VA: 0x58279D4
	public void <>iFixBaseProxy_BigFileDownload(ResVersionInfo.FileInfo P0, string P1, Action<UnityWebRequest, ResWithTempFileLoader> P2, bool P3) { }

	// RVA: 0x58279DC Offset: 0x58279DC VA: 0x58279DC
	public string <>iFixBaseProxy_GetFileRelativePath(ResVersionInfo.FileInfo P0) { }

	// RVA: 0x58279E4 Offset: 0x58279E4 VA: 0x58279E4
	public string <>iFixBaseProxy_GetLocalPathByPlatfromByFileInfo(ResVersionInfo.FileInfo P0, ResVersionInfo.FileInfo.OpState P1, bool P2) { }

	// RVA: 0x58279EC Offset: 0x58279EC VA: 0x58279EC
	public void <>iFixBaseProxy_DeleteFilesCache(List<ResVersionInfo.FileInfo> P0) { }

	// RVA: 0x58279F4 Offset: 0x58279F4 VA: 0x58279F4
	public void <>iFixBaseProxy_SaveLocalVersionInfo() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 33047
{

	// Fields
	public string fileName; // 0x10

	// Methods

	// RVA: 0x582782C Offset: 0x582782C VA: 0x582782C
	public void .ctor() { }

	// RVA: 0x58279FC Offset: 0x58279FC VA: 0x58279FC
	internal bool <DeleteFilesCache>b__0(ResVersionInfo.FileInfo a) { }
}
