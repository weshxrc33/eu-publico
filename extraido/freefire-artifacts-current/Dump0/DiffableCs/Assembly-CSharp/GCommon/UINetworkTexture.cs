// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[RequireComponent]
public class UINetworkTexture : MonoBehaviour // TypeDefIndex: 39393
{

	// Fields
	public UITexture m_TargetTexture; // 0x20
	public Texture m_DefaultTexture; // 0x28
	public GameObject m_Placeholder; // 0x30
	private bool m_ShowLoadingState; // 0x38
	private bool m_WaitingTimeState; // 0x39
	private float m_WaitingTime; // 0x3C
	private GameObject m_CommonLoadingGO; // 0x40
	private bool m_IsMakePerfect; // 0x48
	private bool m_needCache; // 0x49
	private bool m_isReadable; // 0x4A
	private string m_CurrentDownloadURL; // 0x50
	private string m_PendingURL; // 0x58
	private bool m_IsUseOriginalURL; // 0x60
	private bool m_IsAwaked; // 0x61
	private bool m_IsPendingDownload; // 0x62
	private bool m_LoadImmediately; // 0x63
	private Action m_SuccessCallBack; // 0x68
	[HideInInspector]
	public int DownloadFinishedTextureHeight; // 0x70
	[HideInInspector]
	public int DownloadFinishedTextureWidth; // 0x74
	private uint m_SetDifferentUrlTimes; // 0x78
	private bool m_NeedRefCountClean; // 0x7C
	private bool m_ReleaseUnused; // 0x7D
	private bool m_IsGif; // 0x7E

	// Properties
	public bool IsGif { get; }

	// Methods

	// RVA: 0x72F1470 Offset: 0x72F1470 VA: 0x72F1470
	public bool get_IsGif() { }

	// RVA: 0x72F1478 Offset: 0x72F1478 VA: 0x72F1478
	public static UITexture op_Implicit(UINetworkTexture network_texture) { }

	// RVA: 0x72F1490 Offset: 0x72F1490 VA: 0x72F1490
	private void Awake() { }

	// RVA: 0x72F1AD0 Offset: 0x72F1AD0 VA: 0x72F1AD0
	private void OnDestroy() { }

	// RVA: 0x72F1C20 Offset: 0x72F1C20 VA: 0x72F1C20
	private void ReleaseUnUseTexture() { }

	// RVA: 0x72F1D08 Offset: 0x72F1D08 VA: 0x72F1D08
	public void UnRegisterCallBack() { }

	// RVA: 0x72F1518 Offset: 0x72F1518 VA: 0x72F1518
	public void SetAsyncImageFromUrl(string url, bool isMakePerfect = false, bool needCache = true, Action successCallBack, bool useOriginalUrl = false, bool isReadable = false, bool useDefaultTexture = true, bool showLoading = true, bool enableRefCountClean = false, uint endTime = 520093696, ETextureUsageType textureUsageType = 0, bool loadImmediately = false, bool releaseUnused = false) { }

	// RVA: 0x72F1DD0 Offset: 0x72F1DD0 VA: 0x72F1DD0
	public void StopDownload(bool removeCache = true) { }

	// RVA: 0x72F1F5C Offset: 0x72F1F5C VA: 0x72F1F5C Slot: 4
	public virtual void OnDowloadFinished(ResultTextureInfo textureInfo) { }

	// RVA: 0x72F2290 Offset: 0x72F2290 VA: 0x72F2290
	public void OnDownloadFailed(CDNDownloadFailedInfo info) { }

	// RVA: 0x72F1D14 Offset: 0x72F1D14 VA: 0x72F1D14
	private void ShowCommonLoading(bool show = true) { }

	// RVA: 0x72F232C Offset: 0x72F232C VA: 0x72F232C
	private void CommonLoadingActive(bool isActive) { }

	// RVA: 0x72F2998 Offset: 0x72F2998 VA: 0x72F2998
	private void Update() { }

	// RVA: 0x72F2A60 Offset: 0x72F2A60 VA: 0x72F2A60
	public void .ctor() { }
}
