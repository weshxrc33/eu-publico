// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class CDNForceRefreshManager : SingletonModule<CDNForceRefreshManager> // TypeDefIndex: 39280
{

	// Fields
	private Dictionary<string, CDNSourceUpdateDesc> m_ForceRefreshUrlDict; // 0x18
	private const string AudioCachePref = "AudioCache {0} {1}";
	private const string PngCachePref = "PngCache {0} {1}";
	private NetworkDownloadEngine m_NetworkEngine; // 0x20

	// Methods

	// RVA: 0x72A5EFC Offset: 0x72A5EFC VA: 0x72A5EFC Slot: 7
	protected override void OnInit() { }

	// RVA: 0x72A6170 Offset: 0x72A6170 VA: 0x72A6170 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x72A61C4 Offset: 0x72A61C4 VA: 0x72A61C4
	public void ProcessCDNForceRefresh(CSGetCDNSourceUpdateRes cdnSourceUpdateRes) { }

	// RVA: 0x72A657C Offset: 0x72A657C VA: 0x72A657C
	public bool CheckAndClearPNGCacheIfNeeded(string url, uint endTime, string originalUrl) { }

	// RVA: 0x72A68D0 Offset: 0x72A68D0 VA: 0x72A68D0
	private bool CheckAndUpdateRefresheStatus(string targetType, CDNSourceUpdateDesc desc) { }

	// RVA: 0x72A69CC Offset: 0x72A69CC VA: 0x72A69CC
	private void ClearTextureMemoryCache(string url) { }

	// RVA: 0x72A6A88 Offset: 0x72A6A88 VA: 0x72A6A88
	private bool ClearTextureDiskCache(string url, uint endTime) { }

	// RVA: 0x72A70D8 Offset: 0x72A70D8 VA: 0x72A70D8
	public void CheckAndClearAgentVoiceCacheIfNeeded(string pathUrl, string originUrl) { }

	// RVA: 0x72A71CC Offset: 0x72A71CC VA: 0x72A71CC
	private void ClearAudioDiskCache(string url) { }

	// RVA: 0x72A7464 Offset: 0x72A7464 VA: 0x72A7464
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum RefreshCNDType // TypeDefIndex: 39279
{

	// Fields
	public int value__; // 0x0
	public const CDNForceRefreshManager.RefreshCNDType None = 0;
	public const CDNForceRefreshManager.RefreshCNDType PngCDN = 1;
	public const CDNForceRefreshManager.RefreshCNDType AgentVoice = 2;
}
