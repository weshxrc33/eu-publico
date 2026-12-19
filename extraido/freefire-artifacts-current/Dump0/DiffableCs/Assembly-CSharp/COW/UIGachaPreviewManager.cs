// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaPreviewManager // TypeDefIndex: 20740
{

	// Fields
	private Vector3 TURNTABLEGACHADOUBLEANIMCAMERAROTATION; // 0x10
	private const uint PREVIEWTYPELIMIT = 2;
	private uint m_CurrentGachaID; // 0x1C
	private UIModelGacha m_ModelGacha; // 0x20
	private UIModelAvatar m_ModelAvatar; // 0x28
	private UINetworkTexture m_CDNTextureComponent; // 0x30
	private bool m_ShowingAnimationFlag; // 0x38
	private bool m_CurrentGachaIsFullScreenAnim; // 0x39
	private UIGachaSceneShowType m_CurrenGachaModelShow; // 0x3C
	private List<uint> m_ShowTypeList; // 0x40
	private FrontEndPreviewComponent_Gacha m_FrontEndPreviewComponent; // 0x48
	public bool IsCGVideoActivePlay; // 0x50

	// Methods

	// RVA: 0x320871C Offset: 0x320871C VA: 0x320871C
	public void Init(UINetworkTexture texture, FrontEndPreviewComponent_Gacha frontEndPreviewComponent) { }

	// RVA: 0x3208848 Offset: 0x3208848 VA: 0x3208848
	public void SetFrontendPreviewComponent(FrontEndPreviewComponent_Gacha frontEndPreviewComponent) { }

	// RVA: 0x32088B8 Offset: 0x32088B8 VA: 0x32088B8
	public void SetPreviewSceneBorder(UIWidget uIWidget) { }

	// RVA: 0x320892C Offset: 0x320892C VA: 0x320892C
	public void RefreshPreviewSceneCtx(uint gachaID) { }

	// RVA: 0x3208D3C Offset: 0x3208D3C VA: 0x3208D3C
	public void RefreshPreviewScene(bool needSkipAnimation, bool needSkipKillNotify = false, bool allowKeepPerformance = false) { }

	// RVA: 0x320923C Offset: 0x320923C VA: 0x320923C
	public void SetAnimaionOver() { }

	// RVA: 0x320929C Offset: 0x320929C VA: 0x320929C
	public bool IsPlayingFullScreenAnim() { }

	// RVA: 0x32090BC Offset: 0x32090BC VA: 0x32090BC
	private void SkipModelAnim(bool needSkipKillNotify = false, bool keepPerformance = false) { }

	// RVA: 0x32092FC Offset: 0x32092FC VA: 0x32092FC
	public void SetCurrentSceneShowType(UIGachaSceneShowType showType) { }

	// RVA: 0x3209434 Offset: 0x3209434 VA: 0x3209434
	public UIGachaSceneShowType GetCurrentSceneShowType() { }

	// RVA: 0x3209494 Offset: 0x3209494 VA: 0x3209494
	public List<uint> GetCurrentOtherShowType() { }

	// RVA: 0x320971C Offset: 0x320971C VA: 0x320971C
	public void ClosePreviewScene() { }

	// RVA: 0x320984C Offset: 0x320984C VA: 0x320984C
	public void ResetPreviewModelCache() { }

	// RVA: 0x3208EE0 Offset: 0x3208EE0 VA: 0x3208EE0
	public void RefreshPreviewScenePlayAnimation(bool needSkipAnimation = false, bool needSkipKillNotify = false) { }

	// RVA: 0x32098EC Offset: 0x32098EC VA: 0x32098EC
	private void ShowCDNSceneBg() { }

	// RVA: 0x3209A54 Offset: 0x3209A54 VA: 0x3209A54
	private void ShowAnimationScene(bool needSkipAnimation = false, bool needSkipKillNotify = false) { }

	// RVA: 0x320A1C8 Offset: 0x320A1C8 VA: 0x320A1C8
	private bool TryPlayCGVideo(FullscreenCgDesc data, bool isActivePlay) { }

	// RVA: 0x320917C Offset: 0x320917C VA: 0x320917C
	public void SkipAllAnim(bool needSkipKillNotify = false, bool keepPerformance = false) { }

	// RVA: 0x320A42C Offset: 0x320A42C VA: 0x320A42C
	public void SkipPreviewFullScreenAnim() { }

	// RVA: 0x320A4BC Offset: 0x320A4BC VA: 0x320A4BC
	public void NotifyContentUIShow() { }

	// RVA: 0x320A604 Offset: 0x320A604 VA: 0x320A604
	public void NotifyContentUIHide() { }

	// RVA: 0x320A74C Offset: 0x320A74C VA: 0x320A74C
	public bool HasPreviewAnimation() { }

	// RVA: 0x320A7AC Offset: 0x320A7AC VA: 0x320A7AC
	public void PlayPreviewAnimation() { }

	// RVA: 0x320ACB4 Offset: 0x320ACB4 VA: 0x320ACB4
	public void ClearAvatarOnly() { }

	[IDTag(0)]
	// RVA: 0x320AD20 Offset: 0x320AD20 VA: 0x320AD20
	public void ShowPreviewRewardPoolItem(BaseItemInfo itemInfo, bool needSkipAnim = false, bool needSkipKillNotify = false, bool notShowAvatar = false) { }

	[IDTag(1)]
	// RVA: 0x320B018 Offset: 0x320B018 VA: 0x320B018
	public void ShowPreviewRewardPoolItem(uint itemId, bool needSkipAnim = false, bool notShowAvatar = false) { }

	// RVA: 0x320AF30 Offset: 0x320AF30 VA: 0x320AF30
	private bool IsSamePerformanceStillPlaying(uint itemId, BaseItemInfo itemInfo, EInventory.AwardType awardType, bool needSkipAnim, bool needSkipKillNotify, bool notShowAvatar) { }

	// RVA: 0x320B1CC Offset: 0x320B1CC VA: 0x320B1CC
	public void ShowTokenTowerPrivilege(LegendClothPrivilege privilege) { }

	// RVA: 0x3209DA0 Offset: 0x3209DA0 VA: 0x3209DA0
	private FullScreenAnimParams CreateFullScreenAnimParmas() { }

	// RVA: 0x320B9D4 Offset: 0x320B9D4 VA: 0x320B9D4
	private void SetAvatarTransformInfo(AvatarTransformInfo avatarInfoA, AvatarTransformInfo avatarInfoB) { }

	// RVA: 0x3209F5C Offset: 0x3209F5C VA: 0x3209F5C
	private void RefreshPreivewAvatar(bool needSkipAnimation = false, bool needSkipKillNotify = false) { }

	// RVA: 0x320BBC8 Offset: 0x320BBC8 VA: 0x320BBC8
	private void ShowComPositePreviewModel(GachaDesc desc) { }

	// RVA: 0x320C71C Offset: 0x320C71C VA: 0x320C71C
	private PlayDoubleAvatarAnimParams CreatePlayDoubleAvatarAnimParams(List<uint> idlistA, List<uint> idlistB, int doubleanimA = 1, int doubleanimB = 1, string doublespecialA = "", string doubleidleA = "", string doublespecialB = "", string doubleidleB = "") { }

	// RVA: 0x320C95C Offset: 0x320C95C VA: 0x320C95C
	private PlayDoubleAvatarAnimParams.AvatarAnimParams CreateAvatarAnimParams(List<uint> idlist, int doubleanim = 1, string doublespecial = "", string doubleidle = "") { }

	// RVA: 0x320C4F0 Offset: 0x320C4F0 VA: 0x320C4F0
	private List<uint> Get1PModelList(GachaDesc desc) { }

	// RVA: 0x320C0AC Offset: 0x320C0AC VA: 0x320C0AC
	private void ShowSimplePreviewModel(GachaDesc desc, bool needSkipAnimation = false, bool needSkipKillNotify = false) { }

	// RVA: 0x320A038 Offset: 0x320A038 VA: 0x320A038
	private void TryPlayFullScreenAnim(FullscreenCgDesc data) { }

	// RVA: 0x320AAE8 Offset: 0x320AAE8 VA: 0x320AAE8
	private bool IsAllClothesOwned(uint animID) { }

	// RVA: 0x320CA68 Offset: 0x320CA68 VA: 0x320CA68
	private List<uint> GetClotheIDListByAnim(int animID) { }

	// RVA: 0x320CC74 Offset: 0x320CC74 VA: 0x320CC74
	private List<uint> ProcessAnimData(FullscreenCgDesc animData) { }

	// RVA: 0x320CD74 Offset: 0x320CD74 VA: 0x320CD74
	private List<uint> DoProcessAnimData(CSSharedItemData data, List<uint> clothesID) { }

	// RVA: 0x320BAFC Offset: 0x320BAFC VA: 0x320BAFC
	private void PreviewManagerReset() { }

	// RVA: 0x320CF2C Offset: 0x320CF2C VA: 0x320CF2C
	public void TryHidePreviewPanelOnShowAnimation() { }

	// RVA: 0x320D054 Offset: 0x320D054 VA: 0x320D054
	public void TryShowPreviewOnAnimationOver(bool needSkip = false, bool skipAnim = false, bool needSkipKillNotify = false, bool allowKeepPerformance = false) { }

	// RVA: 0x320B7B0 Offset: 0x320B7B0 VA: 0x320B7B0
	public void ShowPreview(bool skipAnim = false) { }

	// RVA: 0x320B730 Offset: 0x320B730 VA: 0x320B730
	private static bool IsChestModelCoveredByIdleScene(ClientChestType data) { }

	// RVA: 0x3208E10 Offset: 0x3208E10 VA: 0x3208E10
	private bool IsGachaModelPerformanceStillPlaying() { }

	// RVA: 0x320D19C Offset: 0x320D19C VA: 0x320D19C
	public void LogEventTypeFullScreenAnimation(float playTime = 0, float animTime = 0, uint isPlayActively = 0) { }

	// RVA: 0x3208C84 Offset: 0x3208C84 VA: 0x3208C84
	private void SetPreviewShowAvatar() { }

	// RVA: 0x320D2F4 Offset: 0x320D2F4 VA: 0x320D2F4
	public void ClearKillNotify() { }

	// RVA: 0x320D3DC Offset: 0x320D3DC VA: 0x320D3DC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass50_0 // TypeDefIndex: 20739
{

	// Fields
	public int animID; // 0x10

	// Methods

	// RVA: 0x320CC6C Offset: 0x320CC6C VA: 0x320CC6C
	public void .ctor() { }

	// RVA: 0x320D478 Offset: 0x320D478 VA: 0x320D478
	internal bool <GetClotheIDListByAnim>b__0(FullscreenCgDesc item) { }
}
