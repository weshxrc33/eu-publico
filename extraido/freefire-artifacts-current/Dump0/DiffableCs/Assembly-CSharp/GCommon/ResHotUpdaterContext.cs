// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ResHotUpdaterContext // TypeDefIndex: 39182
{

	// Fields
	public uint[] DownloadTypes; // 0x10
	public string RemoteAddr; // 0x18
	public string RemoteHotupdateAddr; // 0x20
	public string VersionInfoPath; // 0x28
	public string FileInfoPath; // 0x30
	public bool NeedForceLoadRemoteFileInfo; // 0x38
	public bool RestartDownloadABHotupdaterForHashCheckError; // 0x39
	public bool ForceUpdateSucees; // 0x3A
	public string AssetBundlePrefix; // 0x40
	public int MaxLoaderCountSimultaneously; // 0x48
	public int MaxOptionalDownloadThreadCount; // 0x4C
	public bool EnableOverrideWithFullData; // 0x50
	public int MaxRetryCount; // 0x54
	public int MaxForceUpdateRetryCount; // 0x58
	public MonoBehaviour CoroutineHolder; // 0x60
	public Action<ResHotUpdateResult> OnGetRemoteFileInfoFinished; // 0x68
	public Action<ResHotUpdateResult> OnGetLocalVerionFinished; // 0x70
	public Action<ResHotUpdateResult> OnStarted; // 0x78
	public Action<ResErrorCode> OnHotUpdateFinished; // 0x80
	public List<uint> PendingDownloadTypes; // 0x88
	public Dictionary<uint, string> OptionalVersionMap; // 0x90
	public string LocalAddr; // 0x98
	public string CacheAddr; // 0xA0
	public string StreamFileAddr; // 0xA8
	public string StreamOptionalAddr; // 0xB0
	public string OptionalCacheAddr; // 0xB8
	public string TempCacheAddr; // 0xC0
	public bool NoResourceDownload; // 0xC8
	public bool UseBigFileDownload; // 0xC9
	public string ReleaseVersion; // 0xD0

	// Methods

	// RVA: 0x721C700 Offset: 0x721C700 VA: 0x721C700
	public void ClearContextActionReference() { }

	// RVA: 0x721C754 Offset: 0x721C754 VA: 0x721C754
	public void .ctor() { }
}
