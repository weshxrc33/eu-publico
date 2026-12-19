// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILoadingController : MonoBehaviour // TypeDefIndex: 22519
{

	// Fields
	public UILabel m_Tips; // 0x20
	public UIProgressBar m_ProgressBar; // 0x28
	public UILabel m_ProgressText; // 0x30
	public UILabel m_WarningTips; // 0x38
	public UINetworkTexture m_BG; // 0x40
	private float m_Progress; // 0x48
	public UISprite Logo; // 0x50
	public UIGrid m_GridPlayerInfo; // 0x58
	public Transform m_RootPlayerInfoTip; // 0x60
	public Transform m_UGCLoadingMapInfo; // 0x68
	public GameObject m_LoadingEffect1; // 0x70
	public GameObject m_LoadingEffect2; // 0x78
	public UILabel m_MapModeDescTips; // 0x80
	public GameObject m_SpecialCSModeGroup; // 0x88
	public UISprite m_SpecialCSModeIcon; // 0x90
	public UILabel m_SpecialCSModeTitleLabel; // 0x98
	public Transform m_HighlightReplay; // 0xA0
	public UITexture m_Fakeloading; // 0xA8
	public Transform m_UGCTutorialLoadingTips; // 0xB0
	public UIButton m_BGButton; // 0xB8
	private float m_OpenTime; // 0xC0
	private float m_UGCDelayTime; // 0xC4
	private bool m_UGCLoadingFail; // 0xC8
	private bool m_UGCLoadingStartMatch; // 0xC9
	private uint m_UGCFinishPlayer; // 0xCC
	private uint m_UGCTotalPlayer; // 0xD0
	private bool m_AchieveTimeLengthCanClose; // 0xD4
	private int m_CanDestroyFrame; // 0xD8
	private bool m_TriggerNeedUnloadAsset; // 0xDC
	private bool m_UGCloading; // 0xDD
	private WorkshopDownloadData m_WorkshopDownloadData; // 0xE0
	private GameObject m_BRLoadingVfx; // 0xE8
	private List<UILoadingPlayerInfoController> m_UILoadingPlayerInfoControllers; // 0xF0
	private List<ResVersionInfo.FileInfo> m_NeedDownloadFileInfos; // 0xF8
	private float m_TimeTick; // 0x100
	private bool m_MainSceneLoaded; // 0x104
	private float awaketime; // 0x108
	private Vector2 m_FullScreenNguiSize; // 0x10C
	private bool m_FullScreenNguiSizeInitSuccess; // 0x114
	private UIFFLogoController m_UIFFLogoCtrl; // 0x118
	private string m_CurrentUGCLoadingTipKey; // 0x120
	private List<string> m_MapCustomLoadingTips; // 0x128
	private int m_CurrentMapCustomLoadingTipIndex; // 0x130
	private EventLogger.EventTypeUGCEnterLoadingSummary m_UGCEnterLoadingLog; // 0x138
	private float m_DelayDestroyTime; // 0x140

	// Methods

	// RVA: 0x3B36678 Offset: 0x3B36678 VA: 0x3B36678
	private void Awake() { }

	// RVA: 0x3B393F0 Offset: 0x3B393F0 VA: 0x3B393F0
	private void Start() { }

	// RVA: 0x3B39598 Offset: 0x3B39598 VA: 0x3B39598
	private void Update() { }

	// RVA: 0x3B3A1F8 Offset: 0x3B3A1F8 VA: 0x3B3A1F8
	public void SetDelayDestroyTime(float delayTime) { }

	// RVA: 0x3B3A0A8 Offset: 0x3B3A0A8 VA: 0x3B3A0A8
	private void CheckDelayDestroyTime() { }

	// RVA: 0x3B3A4A8 Offset: 0x3B3A4A8 VA: 0x3B3A4A8
	public void RegisterDownloadingEvent() { }

	// RVA: 0x3B39A48 Offset: 0x3B39A48 VA: 0x3B39A48
	private void RefreshLoadingProcessWaitStatus() { }

	// RVA: 0x3B38554 Offset: 0x3B38554 VA: 0x3B38554
	private void LoadFakeLoadingTexture() { }

	// RVA: 0x3B3A9E4 Offset: 0x3B3A9E4 VA: 0x3B3A9E4
	private void RefreshDownloadList(UgcSyncResDownloadListContext ctx) { }

	// RVA: 0x3B3AA68 Offset: 0x3B3AA68 VA: 0x3B3AA68
	private void OnLoadingStartMatch() { }

	// RVA: 0x3B3AB34 Offset: 0x3B3AB34 VA: 0x3B3AB34
	private void OnUGCLoadingFail() { }

	// RVA: 0x3B3AB98 Offset: 0x3B3AB98 VA: 0x3B3AB98
	private void RefreshHaveDownloadedPlayerNum(UgcSyncResDownloadStateContext ctx) { }

	// RVA: 0x3B3AD78 Offset: 0x3B3AD78 VA: 0x3B3AD78
	public void TriggerCanDestroy(int delayFrames) { }

	// RVA: 0x3B3AE58 Offset: 0x3B3AE58 VA: 0x3B3AE58
	public void TriggerNeedUnloadAsset() { }

	// RVA: 0x3B39DE8 Offset: 0x3B39DE8 VA: 0x3B39DE8
	private void CheckCanDestroy() { }

	// RVA: 0x3B3A368 Offset: 0x3B3A368 VA: 0x3B3A368
	private void DestroySelf() { }

	// RVA: 0x3B3AEB4 Offset: 0x3B3AEB4 VA: 0x3B3AEB4
	private void OnDestroy() { }

	// RVA: 0x3B396EC Offset: 0x3B396EC VA: 0x3B396EC
	private void RefreshProgress() { }

	// RVA: 0x3B3B6BC Offset: 0x3B3B6BC VA: 0x3B3B6BC
	private float GenerateFakeProgressValue(float TrueProgress) { }

	// RVA: 0x3B3B8C4 Offset: 0x3B3B8C4 VA: 0x3B3B8C4
	private void RefreshUGCProgress() { }

	// RVA: 0x3B37404 Offset: 0x3B37404 VA: 0x3B37404
	private void RefreshLoadingBgAndTips() { }

	// RVA: 0x3B37C94 Offset: 0x3B37C94 VA: 0x3B37C94
	private void RefreshSpecialCSModeGroup() { }

	// RVA: 0x3B380A8 Offset: 0x3B380A8 VA: 0x3B380A8
	private void RefreshGamePattern() { }

	// RVA: 0x3B3A774 Offset: 0x3B3A774 VA: 0x3B3A774
	private bool CheckAllFileDownloadFinish() { }

	// RVA: 0x3B3C558 Offset: 0x3B3C558 VA: 0x3B3C558
	private string GetCdnUrlByGameMode(out uint endTime, bool gamemodeNoneFilter = false) { }

	// RVA: 0x3B3C3E8 Offset: 0x3B3C3E8 VA: 0x3B3C3E8
	private bool CheckNeedShowPlayerInfo() { }

	// RVA: 0x3B3C7E4 Offset: 0x3B3C7E4 VA: 0x3B3C7E4
	private void OpenHighlightAnim() { }

	// RVA: 0x3B389C8 Offset: 0x3B389C8 VA: 0x3B389C8
	private void RefreshSceneEditMapInfo() { }

	// RVA: 0x3B3C9E4 Offset: 0x3B3C9E4 VA: 0x3B3C9E4
	private bool TrySetMapCustomLoadingTip(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x3B3CC18 Offset: 0x3B3CC18 VA: 0x3B3CC18
	private string GetRandomMapCustomLoadingImageUrl(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x3B3CD6C Offset: 0x3B3CD6C VA: 0x3B3CD6C
	private static List<string> CollectNonEmptyStrings(List<string> source) { }

	// RVA: 0x3B3CF7C Offset: 0x3B3CF7C VA: 0x3B3CF7C
	private void OnBGButtonClick() { }

	// RVA: 0x3B3D174 Offset: 0x3B3D174 VA: 0x3B3D174
	private void MarkUGCLoadingTipSwitched() { }

	// RVA: 0x3B3B504 Offset: 0x3B3B504 VA: 0x3B3B504
	private void SendCLSourceNewbieEnterGameFailActionLog() { }

	// RVA: 0x3B3C840 Offset: 0x3B3C840 VA: 0x3B3C840
	private void BuildUGCTutorialLoadingTips(UGCTutorialLevelConfig levelConfig) { }

	// RVA: 0x3B3D1E8 Offset: 0x3B3D1E8 VA: 0x3B3D1E8
	private void RefreshPlayerInfo() { }

	// RVA: 0x3B3DA44 Offset: 0x3B3DA44 VA: 0x3B3DA44
	public void ShowFriendOBWait() { }

	// RVA: 0x3B3DD04 Offset: 0x3B3DD04 VA: 0x3B3DD04
	private int SortLoadingCard(MatchPregameInfo a, MatchPregameInfo b) { }

	// RVA: 0x3B3BFA4 Offset: 0x3B3BFA4 VA: 0x3B3BFA4
	private bool IsHonorChallengeFromLobbyToMatchLoading() { }

	// RVA: 0x3B3BD14 Offset: 0x3B3BD14 VA: 0x3B3BD14
	private void GetRandomCDNAndTipsByLoadingConfig(out string cdnURL, out string tips) { }

	// RVA: 0x3B3DE48 Offset: 0x3B3DE48 VA: 0x3B3DE48
	private bool IsLobbySocialAreaLoading() { }

	// RVA: 0x3B3727C Offset: 0x3B3727C VA: 0x3B3727C
	private uint GetLoadingMapID() { }

	// RVA: 0x3B37340 Offset: 0x3B37340 VA: 0x3B37340
	private uint GetLoadingGameMode() { }

	// RVA: 0x3B3C198 Offset: 0x3B3C198 VA: 0x3B3C198
	private void GetMapModeDescTips(out string mapStr, out string modeStr) { }

	// RVA: 0x3B383C8 Offset: 0x3B383C8 VA: 0x3B383C8
	private void SwitchMatchGameAudio(bool state) { }

	// RVA: 0x3B3E010 Offset: 0x3B3E010 VA: 0x3B3E010
	public void OnMainSceneLoaded() { }

	// RVA: 0x3B3E098 Offset: 0x3B3E098 VA: 0x3B3E098
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass65_0 // TypeDefIndex: 22513
{

	// Fields
	public Vector2 fitSize; // 0x10
	public UILoadingController <>4__this; // 0x18

	// Methods

	// RVA: 0x3B3E1B8 Offset: 0x3B3E1B8 VA: 0x3B3E1B8
	public void .ctor() { }

	// RVA: 0x3B3E1C0 Offset: 0x3B3E1C0 VA: 0x3B3E1C0
	internal void <RefreshLoadingBgAndTips>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass69_0 // TypeDefIndex: 22514
{

	// Fields
	public bool gamemodeNoneFilter; // 0x10

	// Methods

	// RVA: 0x3B3E350 Offset: 0x3B3E350 VA: 0x3B3E350
	public void .ctor() { }

	// RVA: 0x3B3E358 Offset: 0x3B3E358 VA: 0x3B3E358
	internal bool <GetCdnUrlByGameMode>b__0(AdvertDesc v) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass72_0 // TypeDefIndex: 22515
{

	// Fields
	public UILoadingController <>4__this; // 0x10
	public SceneEditSlotInfo slotInfo; // 0x18

	// Methods

	// RVA: 0x3B3E3D4 Offset: 0x3B3E3D4 VA: 0x3B3E3D4
	public void .ctor() { }

	// RVA: 0x3B3E3DC Offset: 0x3B3E3DC VA: 0x3B3E3DC
	internal bool <RefreshSceneEditMapInfo>b__0(WorkshopCreateNewConfigData data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass72_1 // TypeDefIndex: 22516
{

	// Fields
	public UINetworkTexture texComp; // 0x10
	public UILoadingController.<>c__DisplayClass72_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x3B3E40C Offset: 0x3B3E40C VA: 0x3B3E40C
	public void .ctor() { }

	// RVA: 0x3B3E414 Offset: 0x3B3E414 VA: 0x3B3E414
	internal void <RefreshSceneEditMapInfo>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass72_2 // TypeDefIndex: 22517
{

	// Fields
	public int templateIndex; // 0x10
	public UILoadingController.<>c__DisplayClass72_0 CS$<>8__locals2; // 0x18

	// Methods

	// RVA: 0x3B3E5DC Offset: 0x3B3E5DC VA: 0x3B3E5DC
	public void .ctor() { }

	// RVA: 0x3B3E5E4 Offset: 0x3B3E5E4 VA: 0x3B3E5E4
	internal bool <RefreshSceneEditMapInfo>b__2(WorkshopCreateNewConfigData data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass72_3 // TypeDefIndex: 22518
{

	// Fields
	public UINetworkTexture texComp; // 0x10
	public UILoadingController.<>c__DisplayClass72_0 CS$<>8__locals3; // 0x18

	// Methods

	// RVA: 0x3B3E638 Offset: 0x3B3E638 VA: 0x3B3E638
	public void .ctor() { }

	// RVA: 0x3B3E640 Offset: 0x3B3E640 VA: 0x3B3E640
	internal void <RefreshSceneEditMapInfo>b__3() { }
}
