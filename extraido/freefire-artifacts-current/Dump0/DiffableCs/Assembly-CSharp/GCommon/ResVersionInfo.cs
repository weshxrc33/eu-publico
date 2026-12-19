// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ResVersionInfo // TypeDefIndex: 39220
{

	// Fields
	public uint MajorVersion; // 0x10
	public uint MinorVersion; // 0x14
	public uint EmbedMajorVersion; // 0x18
	public uint EmbedMinorVersion; // 0x1C
	public uint OptionalVersion; // 0x20
	private bool m_IsRemote; // 0x24
	private bool m_IsUsingEmbed; // 0x25
	private bool m_EnableABHotUpdatesOptimize; // 0x26
	private bool m_EnableSaveFileOptimize; // 0x27
	private ResFileType m_MaxSkipType; // 0x28
	private Dictionary<string, ResVersionInfo.FileInfo> m_FileInfos; // 0x30
	private Dictionary<int, Dictionary<string, ResVersionInfo.FileInfo>> m_FileInfoListMapWithType; // 0x38
	private Dictionary<int, long> m_StoredFileSizeMapWithType; // 0x40
	private StringBuilder m_StringFormatBuilder; // 0x48
	private char[] m_WriteToFileArray; // 0x50
	private byte[] m_TransferCharToByte; // 0x58

	// Methods

	// RVA: 0x72881A8 Offset: 0x72881A8 VA: 0x72881A8
	public void .ctor(bool isRemote, bool saveFileOptimize) { }

	// RVA: 0x728833C Offset: 0x728833C VA: 0x728833C
	public void SetEnabelHotUpdateOptimize(bool enableOptimize) { }

	// RVA: 0x7288344 Offset: 0x7288344 VA: 0x7288344
	public void LoadFromString(DownloadContext downloadContext, ResHotUpdater updaterInst, string removeVersion, string releaseVersion) { }

	// RVA: 0x7288CB8 Offset: 0x7288CB8 VA: 0x7288CB8
	public void Load(ResHotUpdater updaterInst, string versionInfoPath, Action<bool> onVersionInfoLoaded, string releaseVersion) { }

	// RVA: 0x7288FD4 Offset: 0x7288FD4 VA: 0x7288FD4
	public void LoadFileInfo(ResHotUpdater updaterInst, string fileInfoPath, Action<bool> onFileInfoLoaded, Action<bool> forceUpdateErrorCallBack) { }

	// RVA: 0x728923C Offset: 0x728923C VA: 0x728923C
	public bool LoadLocalFileInfo(ResHotUpdater updaterInst, int[] targetFileType) { }

	// RVA: 0x7289D24 Offset: 0x7289D24 VA: 0x7289D24
	public string GetVersionString() { }

	// RVA: 0x7289DF0 Offset: 0x7289DF0 VA: 0x7289DF0
	public string GetOptionVersionString() { }

	// RVA: 0x7289DFC Offset: 0x7289DFC VA: 0x7289DFC
	public Dictionary<string, ResVersionInfo.FileInfo> GetFileInfoListWithType(ResFileType fileType) { }

	// RVA: 0x7289F4C Offset: 0x7289F4C VA: 0x7289F4C
	public void AddFileInfo(ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x7289FD8 Offset: 0x7289FD8 VA: 0x7289FD8
	public bool FindFileInfo(string fullName, out ResVersionInfo.FileInfo result) { }

	// RVA: 0x728A210 Offset: 0x728A210 VA: 0x728A210
	private bool HaveEnoughStorage() { }

	// RVA: 0x728A270 Offset: 0x728A270 VA: 0x728A270
	public ResErrorCode SaveFileInfo(ResHotUpdaterContext context) { }

	// RVA: 0x728AD90 Offset: 0x728AD90 VA: 0x728AD90
	public ResErrorCode SaveFilleInfo_Old(ResHotUpdaterContext context) { }

	// RVA: 0x728A284 Offset: 0x728A284 VA: 0x728A284
	public ResErrorCode SaveFileinfo_Optimize(ResHotUpdaterContext context) { }

	// RVA: 0x728B7AC Offset: 0x728B7AC VA: 0x728B7AC
	public ResErrorCode SaveVersionInfo(ResHotUpdaterContext context, ResDownloadType type = 1) { }

	// RVA: 0x728BB9C Offset: 0x728BB9C VA: 0x728BB9C
	public ResErrorCode Save(ResHotUpdater updaterInst, ResDownloadType type = 1) { }

	// RVA: 0x7288AB8 Offset: 0x7288AB8 VA: 0x7288AB8
	private bool ParseVersion(string content, ref uint majorVersion, ref uint minorVersion, ref uint optionalVersion) { }

	// RVA: 0x72896D4 Offset: 0x72896D4 VA: 0x72896D4
	private bool ParseFile(string content, int[] targetFileTypes, bool from_local = false, bool from_localAssetBundle = false) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FileInfo // TypeDefIndex: 39216
{

	// Fields
	public string FullName; // 0x10
	public string m_Hash; // 0x18
	private string m_ZipHash; // 0x20
	public long Size; // 0x28
	public long ZipSize; // 0x30
	public ResVersionInfo.FileInfo.OpState State; // 0x38
	public bool IsCompressed; // 0x3C
	public ResFileType FileType; // 0x40
	public bool IsInSingleList; // 0x44
	public bool IsRecommendFile; // 0x45
	public List<uint> BelongTagList; // 0x48
	public long HaveDownloadedSize; // 0x50
	public bool IsOldResourceFile; // 0x58
	public bool IsASTC; // 0x59
	public string AstcHash; // 0x60
	public string AstcZipHash; // 0x68
	public long AstcSize; // 0x70
	public long AstcZipSize; // 0x78
	public string DateInfo; // 0x80
	public bool isFormLocalAssetBundle; // 0x88
	private string m_CDNExt; // 0x90
	private string m_UnzipExt; // 0x98

	// Properties
	public string Hash { get; set; }
	public string ZipHash { get; set; }

	// Methods

	// RVA: 0x728BD80 Offset: 0x728BD80 VA: 0x728BD80
	public string get_Hash() { }

	// RVA: 0x728BD20 Offset: 0x728BD20 VA: 0x728BD20
	public void set_Hash(string value) { }

	// RVA: 0x728BD88 Offset: 0x728BD88 VA: 0x728BD88
	public string get_ZipHash() { }

	// RVA: 0x728BD50 Offset: 0x728BD50 VA: 0x728BD50
	public void set_ZipHash(string value) { }

	// RVA: 0x728BD90 Offset: 0x728BD90 VA: 0x728BD90
	public string Print() { }

	// RVA: 0x728C100 Offset: 0x728C100 VA: 0x728C100
	public ResVersionInfo.FileInfo Clone() { }

	// RVA: 0x728C26C Offset: 0x728C26C VA: 0x728C26C
	public string GetFullNameWithCDNExt(bool need_cache = true) { }

	// RVA: 0x728C3AC Offset: 0x728C3AC VA: 0x728C3AC
	public string GetFullNameWithUnzipExt(bool need_cache = true) { }

	// RVA: 0x728C4E8 Offset: 0x728C4E8 VA: 0x728C4E8
	public void AddFileBelongTag(uint tag) { }

	// RVA: 0x728C630 Offset: 0x728C630 VA: 0x728C630
	public void RemoveFileBelongTag(uint tag) { }

	// RVA: 0x728C6A0 Offset: 0x728C6A0 VA: 0x728C6A0
	public void ClearTagTable(uint tag) { }

	// RVA: 0x728BC94 Offset: 0x728BC94 VA: 0x728BC94
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum OpState // TypeDefIndex: 39215
{

	// Fields
	public int value__; // 0x0
	public const ResVersionInfo.FileInfo.OpState Local = 0;
	public const ResVersionInfo.FileInfo.OpState Download = 1;
	public const ResVersionInfo.FileInfo.OpState Cache = 2;
	public const ResVersionInfo.FileInfo.OpState CacheUnzipped = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 39217
{

	// Fields
	public ResHotUpdater updaterInst; // 0x10
	public DownloadContext download_context; // 0x18
	public ResVersionInfo <>4__this; // 0x20
	public string releaseVersion; // 0x28
	public Action<bool> onVersionInfoLoaded; // 0x30

	// Methods

	// RVA: 0x7288FCC Offset: 0x7288FCC VA: 0x7288FCC
	public void .ctor() { }

	// RVA: 0x728C758 Offset: 0x728C758 VA: 0x728C758
	internal void <Load>b__0(WWW www, ResWWWFileLoader loader) { }

	// RVA: 0x728C978 Offset: 0x728C978 VA: 0x728C978
	internal void <Load>b__1(ResErrorCode error, ResDownloadType type) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 39218
{

	// Fields
	public ResVersionInfo <>4__this; // 0x10
	public ResHotUpdater updaterInst; // 0x18
	public DownloadContext download_context; // 0x20
	public Action<bool> forceUpdateErrorCallBack; // 0x28
	public Action<bool> onFileInfoLoaded; // 0x30

	// Methods

	// RVA: 0x7289234 Offset: 0x7289234 VA: 0x7289234
	public void .ctor() { }

	// RVA: 0x728C9A4 Offset: 0x728C9A4 VA: 0x728C9A4
	internal void <LoadFileInfo>b__0(WWW www, ResWWWFileLoader loader) { }

	// RVA: 0x728CD6C Offset: 0x728CD6C VA: 0x728CD6C
	internal void <LoadFileInfo>b__1(ResErrorCode error, ResDownloadType type) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass35_0 // TypeDefIndex: 39219
{

	// Fields
	public ResFileType fileType; // 0x10

	// Methods

	// RVA: 0x728BC8C Offset: 0x728BC8C VA: 0x728BC8C
	public void .ctor() { }

	// RVA: 0x728CE9C Offset: 0x728CE9C VA: 0x728CE9C
	internal bool <ParseFile>b__0(int element) { }
}
