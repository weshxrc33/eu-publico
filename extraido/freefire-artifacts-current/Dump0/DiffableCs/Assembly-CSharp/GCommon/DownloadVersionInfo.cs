// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class DownloadVersionInfo // TypeDefIndex: 39154
{

	// Fields
	protected bool m_IsRemote; // 0x10
	public bool m_UsedOld; // 0x11
	public uint Version; // 0x14
	public int FileInfoRow; // 0x18
	public uint EtcVersion; // 0x1C
	public uint AstcVersion; // 0x20
	public bool NeedUpdate; // 0x24
	public bool LocalFileInfoError; // 0x25
	public bool FileInfoWasEncrypted; // 0x26
	public EDownloadPackState PackState; // 0x28
	public HashSet<int> FileTypeList; // 0x30
	protected Dictionary<string, ResVersionInfo.FileInfo> m_FileInfos; // 0x38
	private List<ResVersionInfo.FileInfo> m_TempFileInfoList; // 0x40
	protected List<ResVersionInfo.FileInfo> m_NeedToSaveFileInfos; // 0x48
	protected HashSet<string> m_DepFiles; // 0x50
	protected Dictionary<uint, List<ResVersionInfo.FileInfo>> m_TagFileInfoMap; // 0x58
	protected bool m_CanSaveFilesStateWithoutFiles; // 0x60
	protected ResDownloadType ShowResDownloadType; // 0x64
	private bool m_HaveLoadedLocalFileInfo; // 0x68
	private bool m_EnableLoadLocalFileinfoCacheOnce; // 0x69
	protected bool m_EnableParseFileOptimize; // 0x6A
	protected bool m_EnableSaveFileinfoOptimize; // 0x6B
	protected int m_ParseLinePresetLength; // 0x6C
	public static uint AstcTypeOffset; // 0x0
	public static int ErrorFormatStrDebugLen; // 0x4
	protected bool m_EnableDownloadVersionLocalFileinfoOptimize; // 0x70
	public static bool EnableAppendIntLong; // 0x8
	private MutableString m_sbLine; // 0x78
	private MutableString m_sbDetailInfo; // 0x80
	private StringBuilder m_FormatString; // 0x88
	private char[] m_WriteToFileCharArray; // 0x90
	private byte[] m_TransferCharToBytes; // 0x98
	private readonly char[] m_NumberAppendBuffer; // 0xA0

	// Methods

	// RVA: 0x7200F08 Offset: 0x7200F08 VA: 0x7200F08
	public void .ctor(bool isRemote, ResDownloadType download_type, bool canSaveFilesWithoutFiles = false) { }

	// RVA: 0x72012AC Offset: 0x72012AC VA: 0x72012AC
	public void LoadVersionInfo(ResUpdateDownloadContext update_context, string versionInfoPath, Action<bool> onVersionInfoLoaded) { }

	// RVA: 0x7201D34 Offset: 0x7201D34 VA: 0x7201D34
	public void LoadFromString(ResUpdateDownloadContext downloadContext, string version_string, bool from_remote = false) { }

	// RVA: 0x7202218 Offset: 0x7202218 VA: 0x7202218
	protected bool ParseVersion(string content, ref uint _version) { }

	// RVA: 0x7202308 Offset: 0x7202308 VA: 0x7202308
	public void LoadFileInfo(ResUpdateDownloadContext downloadContext, string fileInfoPath, Action<bool> onFileInfoLoaded) { }

	// RVA: 0x7202558 Offset: 0x7202558 VA: 0x7202558
	protected bool LoadLocalFileInfo_Optimize(ResUpdateDownloadContext downloadContext) { }

	// RVA: 0x7202C20 Offset: 0x7202C20 VA: 0x7202C20
	protected bool LoadLocalFileInfo_Normal(ResUpdateDownloadContext downloadContext) { }

	// RVA: 0x720291C Offset: 0x720291C VA: 0x720291C
	protected bool TryReadEncryptedFileInfo(string cachedFileInfoFile, ResUpdateDownloadContext downloadContext, out string content) { }

	// RVA: 0x7204138 Offset: 0x7204138 VA: 0x7204138
	protected bool ShouldEncryptFileInfo(ResUpdateDownloadContext downloadContext) { }

	// RVA: 0x720435C Offset: 0x720435C VA: 0x720435C
	protected bool TryWriteEncryptedFileInfo(string cachedFileInfoFile, string content, ResUpdateDownloadContext downloadContext) { }

	// RVA: 0x7202544 Offset: 0x7202544 VA: 0x7202544
	public bool LoadLocalFileInfo(ResUpdateDownloadContext downloadContext) { }

	// RVA: 0x7204BC8 Offset: 0x7204BC8 VA: 0x7204BC8
	protected bool ParseFile_Normal(string content, bool from_local = false) { }

	// RVA: 0x7205414 Offset: 0x7205414 VA: 0x7205414 Slot: 4
	protected virtual void ParseFileNormalExtra(ResVersionInfo.FileInfo fileInfo, string[] items) { }

	// RVA: 0x7205518 Offset: 0x7205518 VA: 0x7205518
	protected bool ParseFile_Optimize(string content, bool from_local = false) { }

	// RVA: 0x720576C Offset: 0x720576C VA: 0x720576C
	protected void ProcessDetailLineInFileInfo(string content, bool from_local) { }

	// RVA: 0x7205FB4 Offset: 0x7205FB4 VA: 0x7205FB4
	private bool processFileinfo(ResVersionInfo.FileInfo fileinfo, MutableString infoStr, uint index) { }

	// RVA: 0x72063DC Offset: 0x72063DC VA: 0x72063DC Slot: 5
	protected virtual bool ProcessFileInfoExtra(ResVersionInfo.FileInfo fileInfo, MutableString infoStr, uint index) { }

	// RVA: 0x7206574 Offset: 0x7206574 VA: 0x7206574 Slot: 6
	protected virtual bool ParseFile(string content, bool from_local = false) { }

	// RVA: 0x72066C0 Offset: 0x72066C0 VA: 0x72066C0
	public string GetVersionString() { }

	// RVA: 0x72066CC Offset: 0x72066CC VA: 0x72066CC
	public static bool HaveEnoughStorage() { }

	// RVA: 0x720672C Offset: 0x720672C VA: 0x720672C Slot: 7
	public virtual Dictionary<string, ResVersionInfo.FileInfo> GetFileInfoList() { }

	// RVA: 0x7206734 Offset: 0x7206734 VA: 0x7206734
	public HashSet<string> GetDepFileNames() { }

	// RVA: 0x720673C Offset: 0x720673C VA: 0x720673C
	public List<ResVersionInfo.FileInfo> FrequentlyGetDownloadFileInfoList(bool forceUpdate = false) { }

	// RVA: 0x72069D4 Offset: 0x72069D4 VA: 0x72069D4
	public void ClearVersion() { }

	// RVA: 0x7206A44 Offset: 0x7206A44 VA: 0x7206A44 Slot: 8
	public virtual void ClearFileInfoList() { }

	// RVA: 0x7206CB8 Offset: 0x7206CB8 VA: 0x7206CB8
	public void ClearFileInfos() { }

	// RVA: 0x7206D68 Offset: 0x7206D68 VA: 0x7206D68
	public void ClearFilesState(List<string> fileInfoNames) { }

	// RVA: 0x7207054 Offset: 0x7207054 VA: 0x7207054 Slot: 9
	public virtual bool FindFileInfo(string fullName, out ResVersionInfo.FileInfo result) { }

	// RVA: 0x72070FC Offset: 0x72070FC VA: 0x72070FC
	public void AddFileInfo(ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x7207318 Offset: 0x7207318 VA: 0x7207318
	public void AddTagFilePair(uint tag, List<ResVersionInfo.FileInfo> fileInfo_List) { }

	// RVA: 0x72075CC Offset: 0x72075CC VA: 0x72075CC
	public void AddTagFilePair(uint tag, ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x720787C Offset: 0x720787C VA: 0x720787C
	public void RemoveTagFilePair(uint tag, ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x7207920 Offset: 0x7207920 VA: 0x7207920 Slot: 10
	public virtual ResErrorCode SaveFileInfo(ResUpdateDownloadContext context) { }

	// RVA: 0x72083D0 Offset: 0x72083D0 VA: 0x72083D0
	public ResErrorCode SaveFileInfo_Old(ResUpdateDownloadContext context) { }

	// RVA: 0x7208C20 Offset: 0x7208C20 VA: 0x7208C20 Slot: 11
	protected virtual string FileInfoToString(ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x7207934 Offset: 0x7207934 VA: 0x7207934
	public ResErrorCode SaveFileInfo_Optimize(ResUpdateDownloadContext context) { }

	// RVA: 0x72097A0 Offset: 0x72097A0 VA: 0x72097A0 Slot: 12
	protected virtual void FileInfoToStringBuilder(ResVersionInfo.FileInfo fileInfo, ref StringBuilder sb) { }

	// RVA: 0x7209A8C Offset: 0x7209A8C VA: 0x7209A8C
	protected void FileInfoToStringBuilderCommon(ResVersionInfo.FileInfo fileInfo, ref StringBuilder sb) { }

	// RVA: 0x7209FB0 Offset: 0x7209FB0 VA: 0x7209FB0
	protected void AppendNumber(StringBuilder sb, int value) { }

	// RVA: 0x7209EE8 Offset: 0x7209EE8 VA: 0x7209EE8
	protected void AppendNumber(StringBuilder sb, long value) { }

	// RVA: 0x720A078 Offset: 0x720A078 VA: 0x720A078
	private void AppendNumberNoGc(StringBuilder sb, long value) { }

	// RVA: 0x720A154 Offset: 0x720A154 VA: 0x720A154
	public ResErrorCode SaveVersionInfo(ResUpdateDownloadContext context) { }

	// RVA: 0x720AABC Offset: 0x720AABC VA: 0x720AABC
	public ResErrorCode Save(ResUpdateDownloadContext context) { }

	// RVA: 0x720AC10 Offset: 0x720AC10 VA: 0x720AC10
	public void SetNewFileInfos(Dictionary<string, ResVersionInfo.FileInfo> fileinfoDict) { }

	// RVA: 0x720AFBC Offset: 0x720AFBC VA: 0x720AFBC
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 39152
{

	// Fields
	public ResUpdateDownloadContext update_context; // 0x10
	public Action<bool> onVersionInfoLoaded; // 0x18
	public DownloadVersionInfo <>4__this; // 0x20

	// Methods

	// RVA: 0x7201D2C Offset: 0x7201D2C VA: 0x7201D2C
	public void .ctor() { }

	// RVA: 0x720B014 Offset: 0x720B014 VA: 0x720B014
	internal void <LoadVersionInfo>b__0(WWW www, ResWWWFileLoader loader) { }

	// RVA: 0x720B2B0 Offset: 0x720B2B0 VA: 0x720B2B0
	internal void <LoadVersionInfo>b__1(ResErrorCode error, ResDownloadType type) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass31_0 // TypeDefIndex: 39153
{

	// Fields
	public ResUpdateDownloadContext downloadContext; // 0x10
	public DownloadVersionInfo <>4__this; // 0x18
	public Action<bool> onFileInfoLoaded; // 0x20

	// Methods

	// RVA: 0x720253C Offset: 0x720253C VA: 0x720253C
	public void .ctor() { }

	// RVA: 0x720B2DC Offset: 0x720B2DC VA: 0x720B2DC
	internal void <LoadFileInfo>b__0(WWW www, ResWWWFileLoader loader) { }

	// RVA: 0x720B690 Offset: 0x720B690 VA: 0x720B690
	internal void <LoadFileInfo>b__1(ResErrorCode error, ResDownloadType type) { }
}
