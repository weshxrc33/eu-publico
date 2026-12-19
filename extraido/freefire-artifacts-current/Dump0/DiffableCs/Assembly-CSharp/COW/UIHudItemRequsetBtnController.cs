// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudItemRequsetBtnController : UIBaseController // TypeDefIndex: 21559
{

	// Fields
	public const uint VISIBILITY_STATE_IIV1v1 = 268435456;
	public const uint VISIBILITY_STATE_GB_GPGulag = 268435456;
	public const uint VISIBILITY_STATE_DEADGHOST_MARK = 268435456;
	private UIHudItemMarkBtnView m_View; // 0xB0
	private LevelContainerBase m_CurrentTriggerContainer; // 0xB8
	private DOJDPGHIIII m_CurrentLTriggerContainer; // 0xC0
	private bool m_BtnClickCanUse; // 0xC8
	private float m_currentCD; // 0xCC
	private uint m_DelayCall; // 0xD0
	private Camera m_Camera; // 0xD8
	private LineRenderer m_render; // 0xE0
	private UIWidget m_BtnMarkWidget; // 0xE8
	private bool m_GlobalTouchEnd; // 0xF0
	private bool m_InputSessionCancelled; // 0xF1
	private bool m_IsPressed; // 0xF2
	private bool m_LongPressDragSession; // 0xF3
	private bool m_LegacyDragStarted; // 0xF4
	private Vector3 m_positionDragEnd; // 0xF8
	private float m_pressDealy; // 0x104
	private float m_longPressDealy; // 0x108
	private bool m_isPingEnemy; // 0x10C
	private bool m_waitOneClick; // 0x10D
	private Coroutine m_OneClickCoroutine; // 0x110
	private UIHudPinMarkReceiver m_currPinMarkReceiver; // 0x118
	private bool m_showGuide; // 0x120
	private float m_switchPingEnemyTime; // 0x124
	private Color m_PingNormalColor; // 0x128
	private Color m_PingEnemyColor; // 0x138
	private float m_MarkCD; // 0x148
	private Vector3[] m_posList; // 0x150
	private DJPPHMNBDGN m_lastMarkTipObjType; // 0x158
	private string m_lastMarkTipObjTypeName; // 0x160
	private UIHudItemRequsetBtnController.BtnState m_BtnState; // 0x168
	private bool m_IsAutoEnemyMarkState; // 0x16C
	private Vector3 m_AutoEnemyMarkPos; // 0x170
	private ODCBFLLAEKD m_AutoEnemyMarkState; // 0x17C
	private float m_ExitAutoEnemyMarkStateTimeStamp; // 0x180
	private bool m_PrevPingEnemy; // 0x184
	private bool m_PreviewActive; // 0x185
	private HGLGCJPLLHH m_PreviewQueryMatch; // 0x188
	private uint m_PreviewQuerySession; // 0x190
	private uint m_PreviewQueryVersion; // 0x194
	private bool m_PreviewPendingConfirmation; // 0x198
	private OONPOOBGJNF m_PreviewQueryResult; // 0x1A0
	private OONPOOBGJNF m_PreviewSnapResult; // 0x248
	private bool m_PreviewValid; // 0x2F0
	private Vector3 m_PreviewTouchOrigin; // 0x2F4
	private Vector3 m_PreviewScreenPosition; // 0x300
	private Vector3 m_PreviewWorldPosition; // 0x30C
	private BaseLevelObject m_PreviewBaseObject; // 0x318
	private PBJNFPCLIJA m_PreviewLObject; // 0x320
	private Player m_PreviewEnemy; // 0x328
	private bool m_PreviewIsRed; // 0x330
	private bool m_PreviewHasSurface; // 0x331
	private UIHudItemMarkShowController m_PreviewMarkShowController; // 0x338
	private bool m_PreviewRequestSent; // 0x340
	private bool m_PreviewConfirmed; // 0x341
	private bool m_PreviewCounted; // 0x342
	private bool m_PreviewWasSnapped; // 0x343
	private bool m_PreviewWasImportant; // 0x344
	private DJPPHMNBDGN m_PreviewObjectType; // 0x348
	private uint m_PreviewObjectID; // 0x34C
	private HMGPJFPFGNN m_PreviewPlayerID; // 0x350
	private bool m_PreviewInteractionHandled; // 0x368
	private float m_SuppressClickUntil; // 0x36C
	private bool m_HasAimCancelTarget; // 0x370
	private IFACBAGHDAE m_AimCancelType; // 0x374
	private uint m_AimCancelId; // 0x378
	private uint m_AimCancelObjectId; // 0x37C
	private float m_AimCancelSuppressUntil; // 0x380
	private ParticleSystem[] m_KuosanParticles; // 0x388
	private ParticleSystem.Particle[] m_KuosanBuffer; // 0x390
	private Color m_KuosanColor; // 0x398
	private bool m_HasKuosanColor; // 0x3A8
	private IFACBAGHDAE m_PreviewIconCacheType; // 0x3AC
	private uint m_PreviewIconCacheId; // 0x3B0
	private uint m_PreviewIconCacheObjectId; // 0x3B4
	private ResourceID m_PreviewIconCacheRes; // 0x3B8
	private bool m_PreviewIconCacheValid; // 0x3BC

	// Methods

	// RVA: 0x3642FB4 Offset: 0x3642FB4 VA: 0x3642FB4
	private Camera GetCamera() { }

	// RVA: 0x36430C4 Offset: 0x36430C4 VA: 0x36430C4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3643170 Offset: 0x3643170 VA: 0x3643170 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x36431D0 Offset: 0x36431D0 VA: 0x36431D0
	public static bool DontDestroy() { }

	// RVA: 0x364321C Offset: 0x364321C VA: 0x364321C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3643398 Offset: 0x3643398 VA: 0x3643398
	private void InitIsNewUI() { }

	// RVA: 0x3643528 Offset: 0x3643528 VA: 0x3643528 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x3644A7C Offset: 0x3644A7C VA: 0x3644A7C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3644A08 Offset: 0x3644A08 VA: 0x3644A08
	private void RefreshDeadGhostMarkVisibility() { }

	// RVA: 0x364589C Offset: 0x364589C VA: 0x364589C
	private bool IsDeadGhostMarkDisabled() { }

	// RVA: 0x36459DC Offset: 0x36459DC VA: 0x36459DC
	private void RefreshTeammateEighthIcon(uint PlayerID, uint iconType) { }

	// RVA: 0x3644880 Offset: 0x3644880 VA: 0x3644880
	private void RefreshEightInLandState() { }

	// RVA: 0x3645A58 Offset: 0x3645A58 VA: 0x3645A58
	private void UpdateAxisTouchingThroughArea() { }

	// RVA: 0x3645D0C Offset: 0x3645D0C VA: 0x3645D0C
	private void OnEnterMarkItemCDTime(UiItemmarkEnterCdContext ctx) { }

	// RVA: 0x3645D98 Offset: 0x3645D98 VA: 0x3645D98
	private void OnRefreshMarkItemCD() { }

	// RVA: 0x3645E3C Offset: 0x3645E3C VA: 0x3645E3C
	private void OnAutoEnemyMarkEnterCD() { }

	// RVA: 0x3645F08 Offset: 0x3645F08 VA: 0x3645F08
	private uint GetTraceFlagWithCurrentGame() { }

	// RVA: 0x3646094 Offset: 0x3646094 VA: 0x3646094
	private void Update() { }

	// RVA: 0x36460F4 Offset: 0x36460F4 VA: 0x36460F4
	private void UpdateItemMarkButton() { }

	// RVA: 0x3646C90 Offset: 0x3646C90 VA: 0x3646C90
	private void UpdateAimCancelState() { }

	// RVA: 0x36487DC Offset: 0x36487DC VA: 0x36487DC
	private bool TryExecuteAimCancel() { }

	// RVA: 0x3648A1C Offset: 0x3648A1C VA: 0x3648A1C
	private void OnRouletteGlobalTouchEnd(int value) { }

	// RVA: 0x3648C48 Offset: 0x3648C48 VA: 0x3648C48
	private void OnCancelBtnPressed() { }

	// RVA: 0x3648B38 Offset: 0x3648B38 VA: 0x3648B38
	private void CancelInputSession() { }

	// RVA: 0x3646FAC Offset: 0x3646FAC VA: 0x3646FAC
	private void UpdateRolette() { }

	// RVA: 0x364A908 Offset: 0x364A908 VA: 0x364A908
	private void SetKuosanColor(Color color) { }

	// RVA: 0x36495E0 Offset: 0x36495E0 VA: 0x36495E0
	private void BeginPreview() { }

	// RVA: 0x3649D90 Offset: 0x3649D90 VA: 0x3649D90
	private Vector3 GetPreviewScreenPosition() { }

	// RVA: 0x364A000 Offset: 0x364A000 VA: 0x364A000
	private void UpdatePreviewResult(Player localPlayer, Vector3 sampleScreen) { }

	// RVA: 0x364AEFC Offset: 0x364AEFC VA: 0x364AEFC
	private void ApplyItemMarkQueryResult(OONPOOBGJNF result, Player localPlayer) { }

	// RVA: 0x3648F98 Offset: 0x3648F98 VA: 0x3648F98
	private void ConfirmPreview() { }

	// RVA: 0x3645364 Offset: 0x3645364 VA: 0x3645364
	private void CancelItemMarkPreviewQuery() { }

	// RVA: 0x3646474 Offset: 0x3646474 VA: 0x3646474
	private void UpdatePendingItemMarkConfirmation() { }

	// RVA: 0x364C0E4 Offset: 0x364C0E4 VA: 0x364C0E4
	private void OnApplicationPause(bool paused) { }

	// RVA: 0x364C170 Offset: 0x364C170 VA: 0x364C170 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x36443E8 Offset: 0x36443E8 VA: 0x36443E8
	private void ClearPreviewState() { }

	// RVA: 0x36492D4 Offset: 0x36492D4 VA: 0x36492D4
	private bool isHoverSelf() { }

	// RVA: 0x364458C Offset: 0x364458C VA: 0x364458C
	private void UpdateDragIconState(UIHudItemRequsetBtnController.BtnState state) { }

	// RVA: 0x3648E70 Offset: 0x3648E70 VA: 0x3648E70
	private bool TryConsumePinMarkReceiver() { }

	// RVA: 0x3649470 Offset: 0x3649470 VA: 0x3649470
	private void OnDragEnd(Vector3 ScreenPos) { }

	// RVA: 0x364541C Offset: 0x364541C VA: 0x364541C
	private void StopDrag() { }

	// RVA: 0x364AD40 Offset: 0x364AD40 VA: 0x364AD40
	private void ShowPreviewDisc() { }

	// RVA: 0x36442E4 Offset: 0x36442E4 VA: 0x36442E4
	private void ResetPreviewDisc() { }

	// RVA: 0x364A5A0 Offset: 0x364A5A0 VA: 0x364A5A0
	private void UpdatePreviewDragPosition() { }

	// RVA: 0x364C570 Offset: 0x364C570 VA: 0x364C570 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x364C688 Offset: 0x364C688 VA: 0x364C688
	private bool IsLegacyLongPressInteracting() { }

	// RVA: 0x364C7AC Offset: 0x364C7AC VA: 0x364C7AC
	private void OnDoubleClick(GameObject go) { }

	// RVA: 0x364CC78 Offset: 0x364CC78 VA: 0x364CC78
	private void OnOneClick(GameObject go) { }

	[IteratorStateMachine]
	// RVA: 0x364952C Offset: 0x364952C VA: 0x364952C
	private IEnumerator TryOneClickCoroutine() { }

	// RVA: 0x364CEF8 Offset: 0x364CEF8 VA: 0x364CEF8
	private void CheckForGuideClick() { }

	// RVA: 0x364D08C Offset: 0x364D08C VA: 0x364D08C
	private void CheckForGuidePress() { }

	[IDTag(1)]
	// RVA: 0x364C1E4 Offset: 0x364C1E4 VA: 0x364C1E4
	private void TryRequestMarkItem(Vector3 startPos) { }

	// RVA: 0x364A3F0 Offset: 0x364A3F0 VA: 0x364A3F0
	private UIHudPinMarkReceiver GetPinMarkReceiver(Vector3 startPos) { }

	[IDTag(0)]
	// RVA: 0x364D5D4 Offset: 0x364D5D4 VA: 0x364D5D4
	private void TryRequestMarkItem() { }

	[IDTag(1)]
	// RVA: 0x364D380 Offset: 0x364D380 VA: 0x364D380
	private void DoMark(BaseLevelObject baseLevelObject, Vector3 markPositon) { }

	[IDTag(0)]
	// RVA: 0x364D17C Offset: 0x364D17C VA: 0x364D17C
	private void DoMark(PBJNFPCLIJA lBaseLevelObject, Vector3 markPositon) { }

	// RVA: 0x364E478 Offset: 0x364E478 VA: 0x364E478
	private static UIHudItemRequsetBtnController.ResolvedObjectMark MakeLevelObjectMark(DJPPHMNBDGN type, uint objectId, Vector3 position) { }

	// RVA: 0x364E530 Offset: 0x364E530 VA: 0x364E530
	private static UIHudItemRequsetBtnController.ResolvedObjectMark MakeMeteoriteAirdropMark(bool mapIconVisible, uint objectId, Vector3 position) { }

	// RVA: 0x364E604 Offset: 0x364E604 VA: 0x364E604
	internal static bool IsItemMarkRuntimeStateValid(DJPPHMNBDGN type, uint objectID) { }

	[IDTag(0)]
	// RVA: 0x364E6E8 Offset: 0x364E6E8 VA: 0x364E6E8
	internal static bool CanMarkObject(BaseLevelObject target) { }

	[IDTag(1)]
	// RVA: 0x364E8EC Offset: 0x364E8EC VA: 0x364E8EC
	internal static bool CanMarkObject(PBJNFPCLIJA target) { }

	[IDTag(0)]
	// RVA: 0x364D904 Offset: 0x364D904 VA: 0x364D904
	internal static bool TryResolveObjectMark(BaseLevelObject baseLevelObject, Vector3 markPositon, out UIHudItemRequsetBtnController.ResolvedObjectMark mark) { }

	[IDTag(1)]
	// RVA: 0x364E020 Offset: 0x364E020 VA: 0x364E020
	internal static bool TryResolveObjectMark(PBJNFPCLIJA lBaseLevelObject, Vector3 markPositon, out UIHudItemRequsetBtnController.ResolvedObjectMark mark) { }

	// RVA: 0x364AC34 Offset: 0x364AC34 VA: 0x364AC34
	private ResourceID GetPreviewMarkIconRes(UIHudItemRequsetBtnController.ResolvedObjectMark mark) { }

	// RVA: 0x364B948 Offset: 0x364B948 VA: 0x364B948
	private void RequestResolvedObjectMark(UIHudItemRequsetBtnController.ResolvedObjectMark mark) { }

	// RVA: 0x3648D30 Offset: 0x3648D30 VA: 0x3648D30
	private void SetPingEnemy(bool value, bool manual) { }

	[IDTag(1)]
	// RVA: 0x364BD60 Offset: 0x364BD60 VA: 0x364BD60
	private void TryShowItemGridWindow(LevelContainerBase container) { }

	[IDTag(0)]
	// RVA: 0x364BA6C Offset: 0x364BA6C VA: 0x364BA6C
	private void TryShowItemGridWindow(DOJDPGHIIII lcontainer) { }

	// RVA: 0x364B360 Offset: 0x364B360 VA: 0x364B360
	private void RequestMarkItem(IFACBAGHDAE itemMarkType, uint itemMarkId, uint levelObjectId, Vector3 position, bool isLocalOnlyVisible = false) { }

	// RVA: 0x364EA54 Offset: 0x364EA54 VA: 0x364EA54
	private void OnEnterPickupArea(GEvent param) { }

	// RVA: 0x364EBF0 Offset: 0x364EBF0 VA: 0x364EBF0
	private void OnEnterLPickupArea(GEvent param) { }

	// RVA: 0x364ED8C Offset: 0x364ED8C VA: 0x364ED8C
	private void OnExitPickupArea() { }

	// RVA: 0x364EDF4 Offset: 0x364EDF4 VA: 0x364EDF4
	private void OnExitLPickupArea() { }

	// RVA: 0x364EE5C Offset: 0x364EE5C VA: 0x364EE5C
	private void OnPlayerBeHit(LocalplayerBehitContext ctx) { }

	// RVA: 0x364F054 Offset: 0x364F054 VA: 0x364F054
	private void OnLocalPlayerHitOthers(GEvent data) { }

	// RVA: 0x364F130 Offset: 0x364F130 VA: 0x364F130
	private void OnHitEnemyByServer(HitEnemyByServerNotifyContext ctx) { }

	// RVA: 0x364F3B4 Offset: 0x364F3B4 VA: 0x364F3B4
	private void OnCSShopHide() { }

	// RVA: 0x364F530 Offset: 0x364F530 VA: 0x364F530
	private void OnEnterGameLanding() { }

	// RVA: 0x364F414 Offset: 0x364F414 VA: 0x364F414
	private void StartGuide() { }

	// RVA: 0x3649CDC Offset: 0x3649CDC VA: 0x3649CDC
	private void StopGuide() { }

	// RVA: 0x364F590 Offset: 0x364F590 VA: 0x364F590
	private void OnOpenParachute() { }

	// RVA: 0x364F604 Offset: 0x364F604 VA: 0x364F604
	private void OnLocalPlayerJSGhostKindChanged(int kind) { }

	// RVA: 0x364F6F4 Offset: 0x364F6F4 VA: 0x364F6F4
	private void OnPlayerStatsKnockDownChange(uint playerId, bool isKnockDown) { }

	// RVA: 0x364B108 Offset: 0x364B108 VA: 0x364B108
	private void ShowPopupMessage() { }

	// RVA: 0x364F970 Offset: 0x364F970 VA: 0x364F970
	public void .ctor() { }

	// RVA: 0x364FAB4 Offset: 0x364FAB4 VA: 0x364FAB4
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x364FABC Offset: 0x364FABC VA: 0x364FABC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x364FAC4 Offset: 0x364FAC4 VA: 0x364FAC4
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x364FACC Offset: 0x364FACC VA: 0x364FACC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x364FAD4 Offset: 0x364FAD4 VA: 0x364FAD4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x364FADC Offset: 0x364FADC VA: 0x364FADC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum BtnState // TypeDefIndex: 21556
{

	// Fields
	public int value__; // 0x0
	public const UIHudItemRequsetBtnController.BtnState Normal = 0;
	public const UIHudItemRequsetBtnController.BtnState Cancel = 1;
	public const UIHudItemRequsetBtnController.BtnState CancelActive = 2;
	public const UIHudItemRequsetBtnController.BtnState AimCancel = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal struct ResolvedObjectMark // TypeDefIndex: 21557
{

	// Fields
	public IFACBAGHDAE Type; // 0x0
	public uint Id; // 0x4
	public uint ObjectId; // 0x8
	public Vector3 Position; // 0xC
	public bool LogAsPoint; // 0x18
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <TryOneClickCoroutine>d__123 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21558
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudItemRequsetBtnController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3685CA0 Offset: 0x3685CA0 VA: 0x3685CA0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3685CCC Offset: 0x3685CCC VA: 0x3685CCC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3685CD0 Offset: 0x3685CD0 VA: 0x3685CD0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3685F08 Offset: 0x3685F08 VA: 0x3685F08 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3685F10 Offset: 0x3685F10 VA: 0x3685F10 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3685F50 Offset: 0x3685F50 VA: 0x3685F50 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
