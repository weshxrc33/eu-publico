// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMatchResultPosterController : UIPreviewPopUpWindowController // TypeDefIndex: 21667
{

	// Fields
	private const float DefaultExtraCameraDepth = -1;
	private const float DefaultMixCameraDepth = 0;
	private const float NewMatchEndExtraCameraDepth = -3;
	private const float NewMatchEndMixCameraDepth = -2;
	private UIHudMatchResultPosterView m_View; // 0x118
	private Color m_BRtop3RankColor; // 0x120
	private uint m_CurScreenShotType; // 0x130
	private Action m_OnPosterSave; // 0x138
	private EShareLadderIconType m_CurIconType; // 0x140
	private bool m_IsBGLoadSuccess; // 0x144
	private bool m_IsPreviewAvatarSuccess; // 0x145
	private Vector3 m_WeaponAvatarPos; // 0x148
	private uint m_ScreenShotDelayCall; // 0x154
	private bool m_IsShowInFrontEndScene; // 0x158
	private UIWaitingForRequestCircleController m_WaitingCircleController; // 0x160
	private MatchStats m_CurMatchStats; // 0x168
	private bool m_SetCloseSaveImageWnd; // 0x170

	// Methods

	// RVA: 0x36F69E8 Offset: 0x36F69E8 VA: 0x36F69E8
	public static ResourceID GetResourceID() { }

	// RVA: 0x36F6A9C Offset: 0x36F6A9C VA: 0x36F6A9C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36F6C84 Offset: 0x36F6C84 VA: 0x36F6C84 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x36F6DF8 Offset: 0x36F6DF8 VA: 0x36F6DF8 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x36F6E58 Offset: 0x36F6E58 VA: 0x36F6E58 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x36F6EB8 Offset: 0x36F6EB8 VA: 0x36F6EB8 Slot: 94
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x36F6F20 Offset: 0x36F6F20 VA: 0x36F6F20 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x36F12BC Offset: 0x36F12BC VA: 0x36F12BC
	public void SetScreenshotCameraDepth(bool useNewMatchEndDepth) { }

	// RVA: 0x36F1254 Offset: 0x36F1254 VA: 0x36F1254
	public void SetCloseSaveImageWnd(bool isClose) { }

	// RVA: 0x36F13F0 Offset: 0x36F13F0 VA: 0x36F13F0
	public void SharePoster(uint screenShotType, MatchStats matchStats, MatchIncome matchIncome, Action OnPosterSave, EShareLadderIconType iconType = 0, bool isWin = true, bool isShowInFrontEndScene = false) { }

	// RVA: 0x36F7C78 Offset: 0x36F7C78 VA: 0x36F7C78 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x36F7CDC Offset: 0x36F7CDC VA: 0x36F7CDC Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x36F7E60 Offset: 0x36F7E60 VA: 0x36F7E60
	private void SetViewActive(bool active) { }

	// RVA: 0x36F7FDC Offset: 0x36F7FDC VA: 0x36F7FDC
	public void ResetDefaultUIState() { }

	// RVA: 0x36F6F90 Offset: 0x36F6F90 VA: 0x36F6F90
	public void SetBRView(MatchStats matchStats, bool isWin) { }

	// RVA: 0x36F71D0 Offset: 0x36F71D0 VA: 0x36F71D0
	public void SetCSView(MatchStats matchStats, bool isWin) { }

	// RVA: 0x36F8114 Offset: 0x36F8114 VA: 0x36F8114
	private void SetGameAnalysisView(MatchResultCommentsData commentData, bool isWinMVP, bool isLossMVP) { }

	// RVA: 0x36F8530 Offset: 0x36F8530 VA: 0x36F8530
	public void SetBadgeView(MatchStats matchStats) { }

	// RVA: 0x36F8E08 Offset: 0x36F8E08 VA: 0x36F8E08
	public void SetGameInfoView(MatchStats matchStats) { }

	// RVA: 0x36F8318 Offset: 0x36F8318 VA: 0x36F8318
	private void SetBGByType(MatchResultCommentsData data) { }

	// RVA: 0x36F7714 Offset: 0x36F7714 VA: 0x36F7714
	private void SetGameName(MatchStats matchStats) { }

	// RVA: 0x36F9584 Offset: 0x36F9584 VA: 0x36F9584
	private void TryScreenShot() { }

	// RVA: 0x36F7990 Offset: 0x36F7990 VA: 0x36F7990
	private void showWeaponAvatar(uint weaponID, uint weaponSkinID) { }

	// RVA: 0x36F96D4 Offset: 0x36F96D4 VA: 0x36F96D4
	private void OnAvatarReady(UIStatedAvatar s) { }

	// RVA: 0x36F9394 Offset: 0x36F9394 VA: 0x36F9394
	private BriefClanInfo GetMyTeamBriefClanInfo(MatchStats stats) { }

	// RVA: 0x36F993C Offset: 0x36F993C VA: 0x36F993C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x36F99C8 Offset: 0x36F99C8 VA: 0x36F99C8
	private void <SetBGByType>b__36_0() { }

	[CompilerGenerated]
	// RVA: 0x36F99D4 Offset: 0x36F99D4 VA: 0x36F99D4
	private void <TryScreenShot>b__38_0() { }

	// RVA: 0x36F9B74 Offset: 0x36F9B74 VA: 0x36F9B74
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36F9B7C Offset: 0x36F9B7C VA: 0x36F9B7C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x36F9B84 Offset: 0x36F9B84 VA: 0x36F9B84
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x36F9B8C Offset: 0x36F9B8C VA: 0x36F9B8C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x36F9B94 Offset: 0x36F9B94 VA: 0x36F9B94
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x36F9B9C Offset: 0x36F9B9C VA: 0x36F9B9C
	public void <>iFixBaseProxy_BeforeScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21666
{

	// Fields
	public static readonly UIHudMatchResultPosterController.<>c <>9; // 0x0
	public static Comparison<IngameFeedbackData> <>9__34_0; // 0x8

	// Methods

	// RVA: 0x36F9BA4 Offset: 0x36F9BA4 VA: 0x36F9BA4
	private static void .cctor() { }

	// RVA: 0x36F9C08 Offset: 0x36F9C08 VA: 0x36F9C08
	public void .ctor() { }

	// RVA: 0x36F9C10 Offset: 0x36F9C10 VA: 0x36F9C10
	internal int <SetBadgeView>b__34_0(IngameFeedbackData a, IngameFeedbackData b) { }
}
