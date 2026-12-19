// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIInGameBattleBoardController : UIBaseController // TypeDefIndex: 22375
{

	// Fields
	private UIInGameBattleBoardView m_View; // 0xB0
	private HMGPJFPFGNN m_PlayerID; // 0xB8
	private CEPHHKLOMAI m_LastPhase; // 0xD0
	private InGameBattleBoardManager.BoardShowType m_CurrentBoardType; // 0xD4
	private LKOCDJHFMNL m_CurrentTeamBoardData; // 0xD8
	private const int MAX_SINGLE_PLAYER_DATA_COUNT = 4;
	private const int MAX_COMPARE_PLAYER_DATA_COUNT = 3;
	private const string SHADOW_INTENSITY_SHADER_PROPERTY = "_ShadowIntensiy";
	private const string STRETCH_RATIO_SHADER_PROPERTY = "_StretchRatio";
	private const float BATTLE_BOARD_SHADOW_INTENSITY = 0.5;
	private GameObject[] m_SinglePlayerContainers; // 0xE0
	private UILabel[] m_SinglePlayerLabels; // 0xE8
	private UILabel[] m_SinglePlayerCntLabels; // 0xF0
	private GameObject[] m_ComparePlayerContainers; // 0xF8
	private UILabel[] m_ComparePlayerLabels; // 0x100
	private UILabel[] m_ComparePlayerLeftLabels; // 0x108
	private UILabel[] m_ComparePlayerRightLabels; // 0x110
	private RenderTexture m_BattleBoardRT; // 0x118
	private RenderTexture m_LeftSnapshotRT; // 0x120
	private RenderTexture m_RightSnapshotRT; // 0x128
	private HKLLIOHFBJC m_LeftSnapshotData; // 0x130
	private HKLLIOHFBJC m_RightSnapshotData; // 0x138
	private IEnumerator m_RestoreSnapshotCoroutine; // 0x140
	private Texture2D m_BattleBoardMvp; // 0x148
	private Texture2D m_BattleBoardRightMvp; // 0x150
	private Camera m_AvatarCamera; // 0x158
	private AvatarManager m_AvatarManager; // 0x160
	private AvatarManager m_AvatarRightManager; // 0x168
	private bool m_IsRendering; // 0x170
	private bool m_IsRightRendering; // 0x171
	private bool m_ShowAvatar; // 0x172
	private IEnumerator m_BuildCoroutine; // 0x178
	private IEnumerator m_BuildRightCoroutine; // 0x180
	private IEnumerator m_PendingRightAvatarSnapshot; // 0x188
	private HKLLIOHFBJC m_RightMVPData; // 0x190
	private uint m_HideDelayCall; // 0x198
	private uint m_ExitDelayCall; // 0x19C
	private float m_DisplayEndTime; // 0x1A0
	private UIMaleAvatar m_PreviewAvatar; // 0x1A8
	private IEnumerator m_PreviewSnapshotCoroutine; // 0x1B0
	private bool m_IsFrontEndPreview; // 0x1B8
	private VFXCreateHelper[] m_BattleBoardVFX; // 0x1C0
	private float m_MVPIconLeftRelative; // 0x1C8
	private float m_MVPIconRightRelative; // 0x1CC
	private float m_MVPIconBottomRelative; // 0x1D0
	private float m_MVPIconTopRelative; // 0x1D4
	private int m_MVPIconLeftAbsolute; // 0x1D8
	private int m_MVPIconRightAbsolute; // 0x1DC
	private int m_MVPIconBottomAbsolute; // 0x1E0
	private int m_MVPIconTopAbsolute; // 0x1E4
	private int m_MVPIconDesignedWidth; // 0x1E8
	private int m_MVPIconDesignedHeight; // 0x1EC
	private const string PREVIEW_PLACEHOLDER_VALUE = "--";

	// Properties
	protected bool IsFrontEndPreview { get; }

	// Methods

	// RVA: 0x3A6CA14 Offset: 0x3A6CA14 VA: 0x3A6CA14
	protected bool get_IsFrontEndPreview() { }

	// RVA: 0x3A6CA74 Offset: 0x3A6CA74 VA: 0x3A6CA74
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A6CCB0 Offset: 0x3A6CCB0 VA: 0x3A6CCB0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A6CEF8 Offset: 0x3A6CEF8 VA: 0x3A6CEF8
	private void InitUIContainers() { }

	// RVA: 0x3A6D950 Offset: 0x3A6D950 VA: 0x3A6D950 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3A6E2B4 Offset: 0x3A6E2B4 VA: 0x3A6E2B4
	protected void InitBattleBoardVFX(VFXCreateHelper[] helpers) { }

	// RVA: 0x3A6DF34 Offset: 0x3A6DF34 VA: 0x3A6DF34
	private void RecycleBattleBoardVFX() { }

	// RVA: 0x3A6E3E4 Offset: 0x3A6E3E4 VA: 0x3A6E3E4 Slot: 40
	public override void Hide() { }

	// RVA: 0x3A6E594 Offset: 0x3A6E594 VA: 0x3A6E594
	private void OnDisable() { }

	// RVA: 0x3A6E5F4 Offset: 0x3A6E5F4 VA: 0x3A6E5F4
	private void OnBattleBoardVFXCreated(VFXCreateHelper helper) { }

	// RVA: 0x3A6E7A8 Offset: 0x3A6E7A8 VA: 0x3A6E7A8
	private void ChangePos() { }

	// RVA: 0x3A6EA34 Offset: 0x3A6EA34 VA: 0x3A6EA34
	private void OnNewPhaseStarted(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x3A6DE80 Offset: 0x3A6DE80 VA: 0x3A6DE80
	private void CancelScheduledExit() { }

	// RVA: 0x3A6F0E0 Offset: 0x3A6F0E0 VA: 0x3A6F0E0
	private void ScheduleExitAtDisplayEnd() { }

	// RVA: 0x3A6F61C Offset: 0x3A6F61C VA: 0x3A6F61C
	private void OnDisplayTimeElapsed() { }

	// RVA: 0x3A6F6D4 Offset: 0x3A6F6D4 VA: 0x3A6F6D4
	public void BindPlayerAndBoardData(HMGPJFPFGNN player_id) { }

	// RVA: 0x3A6E064 Offset: 0x3A6E064 VA: 0x3A6E064
	public void ClearData() { }

	// RVA: 0x3A6ED40 Offset: 0x3A6ED40 VA: 0x3A6ED40
	private void ShowBattleBoard() { }

	// RVA: 0x3A6F8AC Offset: 0x3A6F8AC VA: 0x3A6F8AC
	private void UpdateBattleBoardInfo() { }

	// RVA: 0x3A710C8 Offset: 0x3A710C8 VA: 0x3A710C8 Slot: 56
	protected virtual int GetBattleBoardCdnSubType(InGameBattleBoardManager.BoardShowCDNType cdnType) { }

	// RVA: 0x3A71128 Offset: 0x3A71128 VA: 0x3A71128 Slot: 57
	protected virtual void RefreshBoardSkinView(bool isCompareBoard) { }

	// RVA: 0x3A71184 Offset: 0x3A71184 VA: 0x3A71184
	private void RefreshMVPHeadSignIcon(HMGPJFPFGNN mvpPlayerId) { }

	// RVA: 0x3A6D818 Offset: 0x3A6D818 VA: 0x3A6D818
	private void CacheMVPIconDesignedAnchors() { }

	// RVA: 0x3A71744 Offset: 0x3A71744 VA: 0x3A71744
	private void RestoreMVPIconDesignedAnchors() { }

	// RVA: 0x3A71490 Offset: 0x3A71490 VA: 0x3A71490
	private void ApplyMVPHeadSignSprite(ResourceID iconRes) { }

	// RVA: 0x3A71848 Offset: 0x3A71848 VA: 0x3A71848
	protected void SetCDNView(InGameBattleBoardManager.BoardShowCDNType cdnType) { }

	// RVA: 0x3A71C3C Offset: 0x3A71C3C VA: 0x3A71C3C
	private string GetMVPContentValue(HKLLIOHFBJC mvpData, int contentType) { }

	// RVA: 0x3A71E10 Offset: 0x3A71E10 VA: 0x3A71E10
	private string GetMVPContentTypeName(int contentType) { }

	// RVA: 0x3A6FBE4 Offset: 0x3A6FBE4 VA: 0x3A6FBE4
	private void ShowSelfMvpBoard() { }

	// RVA: 0x3A7221C Offset: 0x3A7221C VA: 0x3A7221C
	public void ShowFrontEndPreview(uint infoBoardItemId) { }

	[IteratorStateMachine]
	// RVA: 0x3A729B0 Offset: 0x3A729B0 VA: 0x3A729B0
	private IEnumerator BuildPreviewAvatarSnapshot() { }

	// RVA: 0x3A72A84 Offset: 0x3A72A84 VA: 0x3A72A84
	private void ApplyBattleBoardPreviewPose(UIMaleAvatar avatar) { }

	// RVA: 0x3A72420 Offset: 0x3A72420 VA: 0x3A72420
	private void ShowSelfMvpBoardPreview() { }

	// RVA: 0x3A704C4 Offset: 0x3A704C4 VA: 0x3A704C4
	private void ShowCompareMvpBoard() { }

	// RVA: 0x3A6D648 Offset: 0x3A6D648 VA: 0x3A6D648
	private void InitAvatarDisplay() { }

	// RVA: 0x3A72ED8 Offset: 0x3A72ED8 VA: 0x3A72ED8
	private void InitBattleBoardRenderTexture(int width, int height) { }

	// RVA: 0x3A73204 Offset: 0x3A73204 VA: 0x3A73204
	private void EnsureBattleBoardMvpTexture() { }

	// RVA: 0x3A733B8 Offset: 0x3A733B8 VA: 0x3A733B8
	private void InitBattleBoardRightRenderTexture(int width, int height) { }

	// RVA: 0x3A73528 Offset: 0x3A73528 VA: 0x3A73528
	private void RenderBattleBoardAvatar(GameObject avatar) { }

	// RVA: 0x3A73AFC Offset: 0x3A73AFC VA: 0x3A73AFC
	private void OnBattleBoardRerender() { }

	// RVA: 0x3A73EC4 Offset: 0x3A73EC4 VA: 0x3A73EC4
	private void OnBattleBoardRerenderRight() { }

	[IteratorStateMachine]
	// RVA: 0x3A73E1C Offset: 0x3A73E1C VA: 0x3A73E1C
	private IEnumerator OnRenderFinished() { }

	[IteratorStateMachine]
	// RVA: 0x3A74150 Offset: 0x3A74150 VA: 0x3A74150
	private IEnumerator OnRenderRightFinished() { }

	// RVA: 0x3A72068 Offset: 0x3A72068 VA: 0x3A72068
	private void RefreshAvatar(HKLLIOHFBJC mVPBoardData) { }

	// RVA: 0x3A751E8 Offset: 0x3A751E8 VA: 0x3A751E8
	private void RefreshRightAvatar(HKLLIOHFBJC mVPBoardData) { }

	[IteratorStateMachine]
	// RVA: 0x3A75140 Offset: 0x3A75140 VA: 0x3A75140
	private IEnumerator ShowRightAvatarSnapshotNextFrame() { }

	// RVA: 0x3A6E514 Offset: 0x3A6E514 VA: 0x3A6E514
	private void CancelPendingRightAvatarSnapshot() { }

	// RVA: 0x3A74908 Offset: 0x3A74908 VA: 0x3A74908
	private void RefreshAvatarOriginal(HKLLIOHFBJC mVPBoardData) { }

	// RVA: 0x3A753B4 Offset: 0x3A753B4 VA: 0x3A753B4
	private void RefreshRightAvatarOriginal(HKLLIOHFBJC mVPBoardData) { }

	// RVA: 0x3A74250 Offset: 0x3A74250 VA: 0x3A74250
	private void RestoreOriginalAvatarTextures() { }

	// RVA: 0x3A75944 Offset: 0x3A75944 VA: 0x3A75944
	private RenderTexture GetSnapshotRT(bool isRight) { }

	// RVA: 0x3A6E19C Offset: 0x3A6E19C VA: 0x3A6E19C
	private static void ReleaseSnapshotRT(ref RenderTexture image) { }

	// RVA: 0x3A75B40 Offset: 0x3A75B40 VA: 0x3A75B40
	private void OnApplicationFocus(bool hasFocus) { }

	[IteratorStateMachine]
	// RVA: 0x3A75CAC Offset: 0x3A75CAC VA: 0x3A75CAC
	private IEnumerator RefreshSnapshotsAfterFocus() { }

	// RVA: 0x3A74CF8 Offset: 0x3A74CF8 VA: 0x3A74CF8
	private void ShowInGameAvatarSnapshot(HKLLIOHFBJC data, bool isRight) { }

	// RVA: 0x3A75D88 Offset: 0x3A75D88 VA: 0x3A75D88
	private bool TryCaptureInGameAvatar(HMGPJFPFGNN playerID, bool isFemale, bool isRight, out RenderTexture image) { }

	// RVA: 0x3A76E38 Offset: 0x3A76E38 VA: 0x3A76E38
	private static bool CanReuseBattleBoardModel(UMAData data, IUmaAvatar avatar) { }

	// RVA: 0x3A77098 Offset: 0x3A77098 VA: 0x3A77098
	private static Animator GetBattleBoardSourceAnimator(UMAData data) { }

	// RVA: 0x3A78B04 Offset: 0x3A78B04 VA: 0x3A78B04
	private static Transform CopySnapshotTransform(Transform source, Transform sourceRoot, Dictionary<Transform, Transform> transforms, int layer) { }

	// RVA: 0x3A776AC Offset: 0x3A776AC VA: 0x3A776AC
	private static void CopySnapshotSkeleton(Transform source, Transform sourceRoot, Dictionary<Transform, Transform> transforms, int layer, HashSet<Transform> weaponRoots) { }

	// RVA: 0x3A7814C Offset: 0x3A7814C VA: 0x3A7814C
	private static HashSet<Transform> GetHiddenPlayerClothRoots(AvatarManager avatar) { }

	// RVA: 0x3A78DA8 Offset: 0x3A78DA8 VA: 0x3A78DA8
	private static void AddHiddenPlayerClothRoots(Dictionary<int, IngameAvatarClothEffectComponent.ClothEffectObject> effects, HashSet<Transform> roots) { }

	// RVA: 0x3A782E0 Offset: 0x3A782E0 VA: 0x3A782E0
	private static bool IsSnapshotRendererActive(Transform node, Transform sourceRoot, HashSet<Transform> hiddenPlayerClothRoots) { }

	// RVA: 0x3A784F8 Offset: 0x3A784F8 VA: 0x3A784F8
	private static bool IsSnapshotAttachmentExcluded(Transform node, Transform sourceRoot) { }

	// RVA: 0x3A773C8 Offset: 0x3A773C8 VA: 0x3A773C8
	private static HashSet<Transform> GetSnapshotWeaponRoots(Player player, AvatarManager avatar) { }

	// RVA: 0x3A791BC Offset: 0x3A791BC VA: 0x3A791BC
	private static void AddSnapshotWeaponRoots(LLKBKJNHFAO weapon, AvatarManager avatar, HashSet<Transform> roots) { }

	// RVA: 0x3A7866C Offset: 0x3A7866C VA: 0x3A7866C
	private static bool IsSnapshotWeaponExcluded(Transform node, HashSet<Transform> weaponRoots) { }

	// RVA: 0x3A778CC Offset: 0x3A778CC VA: 0x3A778CC
	private static bool CopySnapshotRenderer(Renderer source, Transform sourceRoot, Dictionary<Transform, Transform> transforms, int layer) { }

	// RVA: 0x3A794C0 Offset: 0x3A794C0 VA: 0x3A794C0
	private void RerenderAfterUMAChanged() { }

	[IteratorStateMachine]
	// RVA: 0x3A79660 Offset: 0x3A79660 VA: 0x3A79660
	private IEnumerator RerenderAvatar() { }

	// RVA: 0x3A79734 Offset: 0x3A79734 VA: 0x3A79734
	private void RerenderAfterRightUMAChanged() { }

	[IteratorStateMachine]
	// RVA: 0x3A798D4 Offset: 0x3A798D4 VA: 0x3A798D4
	private IEnumerator RerenderRightAvatar() { }

	[IteratorStateMachine]
	// RVA: 0x3A757AC Offset: 0x3A757AC VA: 0x3A757AC
	private IEnumerator UpdatePlayerAvatar(HKLLIOHFBJC mVPBoardData) { }

	[IteratorStateMachine]
	// RVA: 0x3A75878 Offset: 0x3A75878 VA: 0x3A75878
	private IEnumerator UpdateRightPlayerAvatar(HKLLIOHFBJC mVPBoardData) { }

	// RVA: 0x3A6F2C8 Offset: 0x3A6F2C8 VA: 0x3A6F2C8
	public void PlayAnim(bool isIn) { }

	// RVA: 0x3A79A00 Offset: 0x3A79A00 VA: 0x3A79A00
	private void OnBattleBoardHideAnimationFinished() { }

	// RVA: 0x3A79AC4 Offset: 0x3A79AC4 VA: 0x3A79AC4
	public void .ctor() { }

	// RVA: 0x3A79B84 Offset: 0x3A79B84 VA: 0x3A79B84
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A79B8C Offset: 0x3A79B8C VA: 0x3A79B8C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3A79B94 Offset: 0x3A79B94 VA: 0x3A79B94
	public void <>iFixBaseProxy_Hide() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass78_0 // TypeDefIndex: 22364
{

	// Fields
	public UISprite icon; // 0x10
	public Transform leftTarget; // 0x18
	public Transform rightTarget; // 0x20
	public Transform bottomTarget; // 0x28
	public Transform topTarget; // 0x30
	public UIInGameBattleBoardController <>4__this; // 0x38

	// Methods

	// RVA: 0x3A71840 Offset: 0x3A71840 VA: 0x3A71840
	public void .ctor() { }

	// RVA: 0x3A79B9C Offset: 0x3A79B9C VA: 0x3A79B9C
	internal void <ApplyMVPHeadSignSprite>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass79_0 // TypeDefIndex: 22365
{

	// Fields
	public int subType; // 0x10

	// Methods

	// RVA: 0x3A71C34 Offset: 0x3A71C34 VA: 0x3A71C34
	public void .ctor() { }

	// RVA: 0x3A79D18 Offset: 0x3A79D18 VA: 0x3A79D18
	internal bool <SetCDNView>b__0(AdvertDesc e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <BuildPreviewAvatarSnapshot>d__84 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22366
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIInGameBattleBoardController <>4__this; // 0x20
	private float <timeout>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3A72A58 Offset: 0x3A72A58 VA: 0x3A72A58
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3A79D3C Offset: 0x3A79D3C VA: 0x3A79D3C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3A79D40 Offset: 0x3A79D40 VA: 0x3A79D40 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3A7A658 Offset: 0x3A7A658 VA: 0x3A7A658 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3A7A660 Offset: 0x3A7A660 VA: 0x3A7A660 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3A7A6A0 Offset: 0x3A7A6A0 VA: 0x3A7A6A0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OnRenderFinished>d__95 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22367
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIInGameBattleBoardController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3A741F8 Offset: 0x3A741F8 VA: 0x3A741F8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3A7A6A8 Offset: 0x3A7A6A8 VA: 0x3A7A6A8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3A7A6AC Offset: 0x3A7A6AC VA: 0x3A7A6AC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3A7A8F8 Offset: 0x3A7A8F8 VA: 0x3A7A8F8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3A7A900 Offset: 0x3A7A900 VA: 0x3A7A900 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3A7A940 Offset: 0x3A7A940 VA: 0x3A7A940 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OnRenderRightFinished>d__96 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22368
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIInGameBattleBoardController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3A74224 Offset: 0x3A74224 VA: 0x3A74224
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3A7A948 Offset: 0x3A7A948 VA: 0x3A7A948 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3A7A94C Offset: 0x3A7A94C VA: 0x3A7A94C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3A7AB08 Offset: 0x3A7AB08 VA: 0x3A7AB08 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3A7AB10 Offset: 0x3A7AB10 VA: 0x3A7AB10 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3A7AB50 Offset: 0x3A7AB50 VA: 0x3A7AB50 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshSnapshotsAfterFocus>d__107 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22369
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIInGameBattleBoardController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3A75D5C Offset: 0x3A75D5C VA: 0x3A75D5C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3A7AB58 Offset: 0x3A7AB58 VA: 0x3A7AB58 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3A7AB5C Offset: 0x3A7AB5C VA: 0x3A7AB5C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3A7AF94 Offset: 0x3A7AF94 VA: 0x3A7AF94 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3A7AF9C Offset: 0x3A7AF9C VA: 0x3A7AF9C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3A7AFDC Offset: 0x3A7AFDC VA: 0x3A7AFDC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RerenderAvatar>d__123 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22370
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIInGameBattleBoardController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3A79708 Offset: 0x3A79708 VA: 0x3A79708
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3A7AFE4 Offset: 0x3A7AFE4 VA: 0x3A7AFE4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3A7AFE8 Offset: 0x3A7AFE8 VA: 0x3A7AFE8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3A7B100 Offset: 0x3A7B100 VA: 0x3A7B100 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3A7B108 Offset: 0x3A7B108 VA: 0x3A7B108 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3A7B148 Offset: 0x3A7B148 VA: 0x3A7B148 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RerenderRightAvatar>d__125 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22371
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIInGameBattleBoardController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3A7997C Offset: 0x3A7997C VA: 0x3A7997C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3A7B150 Offset: 0x3A7B150 VA: 0x3A7B150 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3A7B154 Offset: 0x3A7B154 VA: 0x3A7B154 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3A7B26C Offset: 0x3A7B26C VA: 0x3A7B26C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3A7B274 Offset: 0x3A7B274 VA: 0x3A7B274 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3A7B2B4 Offset: 0x3A7B2B4 VA: 0x3A7B2B4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowRightAvatarSnapshotNextFrame>d__99 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22372
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIInGameBattleBoardController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3A75780 Offset: 0x3A75780 VA: 0x3A75780
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3A7B2BC Offset: 0x3A7B2BC VA: 0x3A7B2BC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3A7B2C0 Offset: 0x3A7B2C0 VA: 0x3A7B2C0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3A7B3B0 Offset: 0x3A7B3B0 VA: 0x3A7B3B0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3A7B3B8 Offset: 0x3A7B3B8 VA: 0x3A7B3B8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3A7B3F8 Offset: 0x3A7B3F8 VA: 0x3A7B3F8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <UpdatePlayerAvatar>d__126 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22373
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIInGameBattleBoardController <>4__this; // 0x20
	public HKLLIOHFBJC mVPBoardData; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3A799A8 Offset: 0x3A799A8 VA: 0x3A799A8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3A7B400 Offset: 0x3A7B400 VA: 0x3A7B400 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3A7B404 Offset: 0x3A7B404 VA: 0x3A7B404 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3A7B80C Offset: 0x3A7B80C VA: 0x3A7B80C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3A7B814 Offset: 0x3A7B814 VA: 0x3A7B814 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3A7B854 Offset: 0x3A7B854 VA: 0x3A7B854 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <UpdateRightPlayerAvatar>d__127 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22374
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIInGameBattleBoardController <>4__this; // 0x20
	public HKLLIOHFBJC mVPBoardData; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3A799D4 Offset: 0x3A799D4 VA: 0x3A799D4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3A7B85C Offset: 0x3A7B85C VA: 0x3A7B85C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3A7B860 Offset: 0x3A7B860 VA: 0x3A7B860 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3A7BC6C Offset: 0x3A7BC6C VA: 0x3A7BC6C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3A7BC74 Offset: 0x3A7BC74 VA: 0x3A7BC74 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3A7BCB4 Offset: 0x3A7BCB4 VA: 0x3A7BCB4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
