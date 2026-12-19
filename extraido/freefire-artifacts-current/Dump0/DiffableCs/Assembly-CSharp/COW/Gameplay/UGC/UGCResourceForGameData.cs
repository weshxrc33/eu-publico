// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCResourceForGameData : TSingleton<UGCResourceForGameData> // TypeDefIndex: 33347
{

	// Fields
	private List<UGCResourceForGameData.PackageOrABFileInfo> m_gameDataFileList; // 0x10
	private List<UGCResourceForGameData.PackageOrABFileInfo> m_firstNeedFileList; // 0x18
	private List<UGCResourceForGameData.PackageOrABFileInfo> m_secondNeedFileList; // 0x20
	private INCHGIFFGPD m_cacheGameDataPackageInfo; // 0x28
	private KMNIGEHBLMD m_cacheDownloadDesc; // 0x30
	private MonoBehaviour MonoRoot; // 0x38
	private bool m_isLoading; // 0x40
	private bool m_isLoadToResourceManager; // 0x41
	private Action<int> m_allPreparedCallback; // 0x48
	private static string _hd_endfix; // 0x0
	private Dictionary<string, string> ABInfo2Sha1; // 0x50
	private List<UGCResourceForGameData.LoadedPackageInfo> m_loadedPackageInfoList; // 0x58
	public static string FabUUID_StdLibrary; // 0x8
	public static string Fab_StdLibraryFile; // 0x10

	// Properties
	public bool IsLoading { get; set; }

	// Methods

	// RVA: 0x590F848 Offset: 0x590F848 VA: 0x590F848
	public bool get_IsLoading() { }

	// RVA: 0x590F8A8 Offset: 0x590F8A8 VA: 0x590F8A8
	public void set_IsLoading(bool value) { }

	// RVA: 0x590F910 Offset: 0x590F910 VA: 0x590F910
	public void Init(MonoBehaviour coroutinueRoot, bool enableResourceChangeNotify = true) { }

	// RVA: 0x590FB1C Offset: 0x590FB1C VA: 0x590FB1C
	private void CallAllPreparedCallback(int code) { }

	// RVA: 0x590FBAC Offset: 0x590FBAC VA: 0x590FBAC
	public void .ctor(bool isDisableLoadToResourceManager) { }

	// RVA: 0x590FD58 Offset: 0x590FD58 VA: 0x590FD58
	public void .ctor() { }

	// RVA: 0x590FEF8 Offset: 0x590FEF8 VA: 0x590FEF8
	private static bool SkipForHD(PGMEOHHFDNF fileDesc, OIMGDCJDIFJ packageDesc, out string mappingPath) { }

	// RVA: 0x5910208 Offset: 0x5910208 VA: 0x5910208
	public static void ParserDownloadFileList(KMNIGEHBLMD downloadDescList, bool downloadNotNecessaryFileWithMap, List<UGCResourceForGameData.PackageOrABFileInfo> outNeedDownloadFileList, List<List<UGCResourceForGameData.PackageOrABFileInfo>> outNeedDownloadNotNecessaryFileList) { }

	// RVA: 0x59111E0 Offset: 0x59111E0 VA: 0x59111E0
	private void Clear() { }

	// RVA: 0x5911318 Offset: 0x5911318 VA: 0x5911318
	public static void Cleanup() { }

	// RVA: 0x591140C Offset: 0x591140C VA: 0x591140C
	public void LoadFromGameDataWithDeserializedData(KDFKENAAPJP resContentData, KMNIGEHBLMD downloadDesc, Action<int> callback) { }

	// RVA: 0x5911EC8 Offset: 0x5911EC8 VA: 0x5911EC8
	private PGMEOHHFDNF GetDownloadFileDesc(OIMGDCJDIFJ packageDesc, string subfileID) { }

	// RVA: 0x5911658 Offset: 0x5911658 VA: 0x5911658
	public void LoadFromGameData(INCHGIFFGPD gameDataPackageInfo, KMNIGEHBLMD downloadDescList, Action<int> callback) { }

	// RVA: 0x59120D8 Offset: 0x59120D8 VA: 0x59120D8
	private void AddUnityAssetBundleNeed(JMJLPHIHEOL package, OIMGDCJDIFJ packageDesc, List<UGCResourceForGameData.PackageOrABFileInfo> targetList, List<UGCResourceForGameData.PackageOrABFileInfo> abFileInfos) { }

	// RVA: 0x5911FD0 Offset: 0x5911FD0 VA: 0x5911FD0
	private OIMGDCJDIFJ GetDownloadDesc(KMNIGEHBLMD gameDataPackageInfo, string uuid) { }

	// RVA: 0x5912904 Offset: 0x5912904 VA: 0x5912904
	public void OnPackageDownloaded(string packageUUID, string localFile, byte[] fileData, List<UGCResourceForGameData.PackageOrABFileInfo> abFileInfos) { }

	// RVA: 0x5912AD0 Offset: 0x5912AD0 VA: 0x5912AD0
	private void OnFirstDownloaded(int code) { }

	// RVA: 0x5912C7C Offset: 0x5912C7C VA: 0x5912C7C
	private void OnAllFileDownloaded(int code) { }

	// RVA: 0x59130E8 Offset: 0x59130E8 VA: 0x59130E8
	public UGCResourceForGameData.PackageOrABFileInfo GetDownloadedFileInfo(string UUID, string versionOrSha1) { }

	// RVA: 0x59132BC Offset: 0x59132BC VA: 0x59132BC
	public UGCResourceForGameData.PackageOrABFileInfo GetDownloadedFileInfoBySHA1(string UUID, string sha1) { }

	// RVA: 0x5912DB0 Offset: 0x5912DB0 VA: 0x5912DB0
	public void LoadToResourceManager() { }

	[IDTag(0)]
	// RVA: 0x5913D00 Offset: 0x5913D00 VA: 0x5913D00
	public void LoadOnePackageToResourceManager(UGCResourceForGameData.PackageOrABFileInfo packageFileInfo) { }

	[IDTag(1)]
	// RVA: 0x5913EC4 Offset: 0x5913EC4 VA: 0x5913EC4
	public void LoadOnePackageToResourceManager(JMJLPHIHEOL packageData) { }

	// RVA: 0x5913F68 Offset: 0x5913F68 VA: 0x5913F68
	private UGCResourceForGameData.LoadedPackageInfo GetLoadedPackageInfo(string UUID) { }

	// RVA: 0x5914070 Offset: 0x5914070 VA: 0x5914070
	private static bool HackedIsStdLibraryPackage(JMJLPHIHEOL packageData) { }

	// RVA: 0x5910EDC Offset: 0x5910EDC VA: 0x5910EDC
	private static bool isVersionControlPackage(OIMGDCJDIFJ desc, out string retUUID) { }

	// RVA: 0x5913638 Offset: 0x5913638 VA: 0x5913638
	private void LoadPackageImpl(JMJLPHIHEOL packageData, string localFilePath) { }

	// RVA: 0x5914228 Offset: 0x5914228 VA: 0x5914228
	private void UnloadMappingAssetBundle(UGCResourceForGameData.LoadedPackageInfo loadedPackageInfo) { }

	// RVA: 0x5914380 Offset: 0x5914380 VA: 0x5914380
	private void AutoMappingAssetBundleLocalPathInternal(string packageUUID, JMJLPHIHEOL packageData, UGCResourceForGameData.LoadedPackageInfo loadedPackageInfo) { }

	// RVA: 0x5912764 Offset: 0x5912764 VA: 0x5912764
	private void SubmitToDownloadEngine(List<UGCResourceForGameData.PackageOrABFileInfo> fileList, bool isCallbackWhenPackageDownloaded, Action<int> callback) { }

	// RVA: 0x5914B20 Offset: 0x5914B20 VA: 0x5914B20
	private void SimulateDownloadEngine(List<UGCResourceForGameData.PackageOrABFileInfo> fileList, bool isCallbackWhenPackageDownloaded, Action<int> callback) { }

	[IteratorStateMachine]
	// RVA: 0x5914F14 Offset: 0x5914F14 VA: 0x5914F14
	private IEnumerator SimulateDownloadOneFile(string url, Action<string, byte[]> callback) { }

	// RVA: 0x5915014 Offset: 0x5915014 VA: 0x5915014
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EPackageOrABType // TypeDefIndex: 33338
{

	// Fields
	public int value__; // 0x0
	public const UGCResourceForGameData.EPackageOrABType assetbundle = 0;
	public const UGCResourceForGameData.EPackageOrABType package = 1;
	public const UGCResourceForGameData.EPackageOrABType binary = 2;
	public const UGCResourceForGameData.EPackageOrABType gamedata = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EVFSFileType // TypeDefIndex: 33339
{

	// Fields
	public int value__; // 0x0
	public const UGCResourceForGameData.EVFSFileType None = 0;
	public const UGCResourceForGameData.EVFSFileType LocalFile = 1;
	public const UGCResourceForGameData.EVFSFileType Memory = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PackageOrABFileInfo // TypeDefIndex: 33341
{

	// Fields
	public UGCResourceForGameData.EPackageOrABType FileType; // 0x10
	public string DownloadUrl; // 0x18
	public string LocalUrl; // 0x20
	public string VersionOrMD5; // 0x28
	public string UUID; // 0x30
	public bool IsNeedLoadData; // 0x38
	public byte[] DownloadedData; // 0x40
	public UGCResourceForGameData.PackageOrABFileInfo.EDownloadStatus DownloadStatus; // 0x48
	public int GuessFileSize; // 0x4C
	public string SHA1; // 0x50
	public int DownloadPriority; // 0x58
	public UGCResourceForGameData.EVFSFileType IsVFSFile; // 0x5C

	// Methods

	// RVA: 0x5911198 Offset: 0x5911198 VA: 0x5911198
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EDownloadStatus // TypeDefIndex: 33340
{

	// Fields
	public int value__; // 0x0
	public const UGCResourceForGameData.PackageOrABFileInfo.EDownloadStatus prepare = 0;
	public const UGCResourceForGameData.PackageOrABFileInfo.EDownloadStatus downloading = 1;
	public const UGCResourceForGameData.PackageOrABFileInfo.EDownloadStatus downloadFailed = 2;
	public const UGCResourceForGameData.PackageOrABFileInfo.EDownloadStatus downloaded = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class LoadedPackageInfo // TypeDefIndex: 33342
{

	// Fields
	public string UUID; // 0x10
	public string CorrectedUUID; // 0x18
	public int Version; // 0x20
	public List<string> MappingABPathList; // 0x28

	// Methods

	// RVA: 0x5914378 Offset: 0x5914378 VA: 0x5914378
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 33343
{

	// Fields
	public static readonly UGCResourceForGameData.<>c <>9; // 0x0
	public static Comparison<OIMGDCJDIFJ> <>9__21_0; // 0x8

	// Methods

	// RVA: 0x59150D8 Offset: 0x59150D8 VA: 0x59150D8
	private static void .cctor() { }

	// RVA: 0x591513C Offset: 0x591513C VA: 0x591513C
	public void .ctor() { }

	// RVA: 0x5915144 Offset: 0x5915144 VA: 0x5915144
	internal int <ParserDownloadFileList>b__21_0(OIMGDCJDIFJ a, OIMGDCJDIFJ b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass49_0 // TypeDefIndex: 33344
{

	// Fields
	public List<UGCResourceForGameData.PackageOrABFileInfo> fileList; // 0x10
	public Action<int> callback; // 0x18

	// Methods

	// RVA: 0x5914F04 Offset: 0x5914F04 VA: 0x5914F04
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass49_1 // TypeDefIndex: 33345
{

	// Fields
	public UGCResourceForGameData.PackageOrABFileInfo p; // 0x10
	public string realUrl; // 0x18
	public UGCResourceForGameData.<>c__DisplayClass49_0 CS$<>8__locals1; // 0x20

	// Methods

	// RVA: 0x5914F0C Offset: 0x5914F0C VA: 0x5914F0C
	public void .ctor() { }

	// RVA: 0x591516C Offset: 0x591516C VA: 0x591516C
	internal void <SimulateDownloadEngine>b__0(string url, byte[] data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SimulateDownloadOneFile>d__50 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 33346
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string url; // 0x20
	public Action<string, byte[]> callback; // 0x28
	private UnityWebRequest <request>5__2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5914FE8 Offset: 0x5914FE8 VA: 0x5914FE8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x59152A0 Offset: 0x59152A0 VA: 0x59152A0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5915398 Offset: 0x5915398 VA: 0x5915398 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x591582C Offset: 0x591582C VA: 0x591582C
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x5915940 Offset: 0x5915940 VA: 0x5915940 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5915948 Offset: 0x5915948 VA: 0x5915948 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5915988 Offset: 0x5915988 VA: 0x5915988 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
