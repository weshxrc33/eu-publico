// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudTechDeviceBtnController : UIHudButtonBaseController // TypeDefIndex: 22126
{

	// Fields
	public const uint VISIBILITY_STATE_EighthLand = 268435456;
	public const uint VISIBILITY_STATE_IIVFloatingLand = 268435456;
	public const uint VISIBILITY_STATE_GB_GPGulag = 268435456;
	private const string ACTION_FIRE = "Action1";
	private const float PowerUpVfxLifetimeSecs = 2;
	private static float MaxDragDis; // 0x0
	private static float BGRangeRadius; // 0x4
	private static float MaxDragDisSquare; // 0x8
	private static TechDeviceUseItemOpenHudEvent m_TechDeviceUseItemOpenHudEvent; // 0x10
	private UIHudTechDeviceBtnView m_View; // 0xB8
	private UIHudActiveSkillController m_ActiveSkillBtn; // 0xC0
	private UIHudTechDeviceEnergyController m_TechDeviceEnergyCtrl; // 0xC8
	private bool m_MaxBgDefaultCaptured; // 0xD0
	private UIAtlas m_MaxBgDefaultAtlas; // 0xD8
	private string m_MaxBgDefaultSprite; // 0xE0
	private BJKHNEKDLHM m_techDevice; // 0xE8
	private TechDeviceTable m_techDeviceData; // 0xF0
	private ACGBMIGKJKA m_techDeviceType; // 0xF8
	private TechDeviceUseType m_useType; // 0xFC
	private string m_strButtonAction; // 0x100
	private Vector3 m_DragIconOriginalPos; // 0x108
	private Vector3 m_DragStartPos; // 0x114
	private Vector3 m_DragPressPos; // 0x120
	private Camera m_Camera; // 0x130
	private bool m_IsButtonDrag; // 0x138
	private float m_PressTime; // 0x13C
	private bool m_IsPressed; // 0x140
	private bool m_GlobalTouchEnd; // 0x141
	private UIHudIngameHighLightTipController m_passiveTip; // 0x148
	private float m_lastHideTime; // 0x150
	private float m_lastCdFillAmount; // 0x154
	private UIClickMask m_ClickMask; // 0x158
	private bool m_IsNBGP2BigItemShow; // 0x160
	private uint m_ReduceCDEffectId; // 0x164
	private VisualInstanceHolder m_PowerUpVfxHolder; // 0x168
	private VisualInstanceHolder m_NearbyAnomalyLoopVfxHolder; // 0x170
	private bool m_ShowNearbyAnomalyLoopVfx; // 0x178
	private bool m_HiddenByShootingGame; // 0x179
	private bool m_InShootingGame; // 0x17A
	private bool m_SkipBtnUpOnShootingGameRestore; // 0x17B
	private bool m_IsCountHiddenByRetrigger; // 0x17C
	private GameObject m_CustomCDEffect; // 0x180
	private uint m_ModelHolderID; // 0x188
	private ResourceID m_LastEffectResId; // 0x18C

	// Methods

	// RVA: 0x394A710 Offset: 0x394A710 VA: 0x394A710
	public static ResourceID GetResourceID() { }

	// RVA: 0x394A7BC Offset: 0x394A7BC VA: 0x394A7BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x394B388 Offset: 0x394B388 VA: 0x394B388 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x394B028 Offset: 0x394B028 VA: 0x394B028
	private void BindActiveSkillBtn() { }

	// RVA: 0x394B408 Offset: 0x394B408 VA: 0x394B408
	private void OnDevCountChange(GEvent data) { }

	// RVA: 0x394C464 Offset: 0x394C464 VA: 0x394C464
	private void OnUpdateTechDeviceInfo() { }

	// RVA: 0x394D02C Offset: 0x394D02C VA: 0x394D02C
	private void RefreshMaxBg() { }

	// RVA: 0x394D2D0 Offset: 0x394D2D0 VA: 0x394D2D0
	private void RefreshCountView() { }

	// RVA: 0x394BFEC Offset: 0x394BFEC VA: 0x394BFEC
	private void TryPlayPowerUpEffect(BJKHNEKDLHM oldTechDevice) { }

	// RVA: 0x394D59C Offset: 0x394D59C VA: 0x394D59C
	private bool IsPassiveHud() { }

	// RVA: 0x394D608 Offset: 0x394D608 VA: 0x394D608 Slot: 58
	protected override void OnBtnClick() { }

	// RVA: 0x394B9CC Offset: 0x394B9CC VA: 0x394B9CC
	private void HidePassiveHighlight() { }

	// RVA: 0x394DF18 Offset: 0x394DF18 VA: 0x394DF18
	private void SendUseProto() { }

	// RVA: 0x394E110 Offset: 0x394E110 VA: 0x394E110
	private void OnBtnPowerUpClick() { }

	// RVA: 0x394DBD8 Offset: 0x394DBD8 VA: 0x394DBD8
	private void ChangeDeviceItemToHand() { }

	// RVA: 0x394CC34 Offset: 0x394CC34 VA: 0x394CC34
	private void RefreshTutorialLabel() { }

	// RVA: 0x394E280 Offset: 0x394E280 VA: 0x394E280
	protected void Update() { }

	// RVA: 0x394E528 Offset: 0x394E528 VA: 0x394E528
	private void UpdateSkillInfo() { }

	// RVA: 0x394E774 Offset: 0x394E774 VA: 0x394E774
	private void OnMiniGameStart(int value) { }

	// RVA: 0x394E8EC Offset: 0x394E8EC VA: 0x394E8EC
	private void OnMiniGameClose() { }

	// RVA: 0x394C3B4 Offset: 0x394C3B4 VA: 0x394C3B4
	private void RefreshShootingGameVisibility() { }

	// RVA: 0x394E600 Offset: 0x394E600 VA: 0x394E600
	private void UpdatePinSkillBtn() { }

	// RVA: 0x394C5C8 Offset: 0x394C5C8 VA: 0x394C5C8
	private void UpdateCDInfo() { }

	// RVA: 0x394E9C8 Offset: 0x394E9C8 VA: 0x394E9C8
	private void UpdateShowCdLeftTimeTxt() { }

	// RVA: 0x394E310 Offset: 0x394E310 VA: 0x394E310
	private void UpdateEffectingInfo() { }

	// RVA: 0x394C74C Offset: 0x394C74C VA: 0x394C74C
	protected void OnNewItemOnHand(UiNewitemOnHandContext ctx) { }

	// RVA: 0x394EBAC Offset: 0x394EBAC VA: 0x394EBAC Slot: 57
	protected override void OnBtnUp() { }

	// RVA: 0x394EC48 Offset: 0x394EC48 VA: 0x394EC48 Slot: 56
	protected override void OnBtnDown() { }

	// RVA: 0x394ECE4 Offset: 0x394ECE4 VA: 0x394ECE4 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x394ED44 Offset: 0x394ED44 VA: 0x394ED44
	private bool DeviceItemIsOnHand() { }

	// RVA: 0x394EEB0 Offset: 0x394EEB0 VA: 0x394EEB0
	private void UpdateDrag() { }

	// RVA: 0x394F39C Offset: 0x394F39C VA: 0x394F39C
	private bool CheckPressDrag() { }

	// RVA: 0x394F5F0 Offset: 0x394F5F0 VA: 0x394F5F0
	private bool CheckMoveDrag() { }

	// RVA: 0x394F488 Offset: 0x394F488 VA: 0x394F488
	private bool IsDragEnd() { }

	[IteratorStateMachine]
	// RVA: 0x394F8B8 Offset: 0x394F8B8 VA: 0x394F8B8
	private IEnumerator PlayReplaceEffect() { }

	// RVA: 0x394F994 Offset: 0x394F994 VA: 0x394F994 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x394FE7C Offset: 0x394FE7C VA: 0x394FE7C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3950238 Offset: 0x3950238 VA: 0x3950238
	public void OnPinMark() { }

	// RVA: 0x3950480 Offset: 0x3950480 VA: 0x3950480
	public void OnPinSkillBtnPinMark() { }

	// RVA: 0x39506BC Offset: 0x39506BC VA: 0x39506BC
	private void OnPlayerBigItemHint() { }

	[IteratorStateMachine]
	// RVA: 0x3950764 Offset: 0x3950764 VA: 0x3950764
	private IEnumerator PlayBigItemHintEffect() { }

	// RVA: 0x3950840 Offset: 0x3950840 VA: 0x3950840
	private void OnPlayerBigItemRemove() { }

	// RVA: 0x394FD6C Offset: 0x394FD6C VA: 0x394FD6C
	private void ResetAnimationModify() { }

	[IteratorStateMachine]
	// RVA: 0x39508E4 Offset: 0x39508E4 VA: 0x39508E4
	private IEnumerator PlayBigItemDissipateEffect() { }

	// RVA: 0x39509C0 Offset: 0x39509C0 VA: 0x39509C0
	private void UpdateNBGPViewShow() { }

	// RVA: 0x394C940 Offset: 0x394C940 VA: 0x394C940
	private void ShowCustomTechdeviceInfo() { }

	// RVA: 0x394BAE0 Offset: 0x394BAE0 VA: 0x394BAE0
	private void ShowCustomCDOverEffect(bool value) { }

	// RVA: 0x3950B2C Offset: 0x3950B2C VA: 0x3950B2C
	private void OnModelLoaded(uint uniqueID, ResourceID vfxResID, GameObject instance) { }

	// RVA: 0x3950C08 Offset: 0x3950C08 VA: 0x3950C08
	private void OnShowIIVActiveSkillUIEffect() { }

	// RVA: 0x3950D38 Offset: 0x3950D38 VA: 0x3950D38
	private void ShowReduceCDEffect() { }

	// RVA: 0x3950E9C Offset: 0x3950E9C VA: 0x3950E9C
	private void OnNearbyAnomalyHintChanged(bool show) { }

	// RVA: 0x394B2B4 Offset: 0x394B2B4 VA: 0x394B2B4
	private void SyncNearbyAnomalyHintFromModule() { }

	// RVA: 0x394FB9C Offset: 0x394FB9C VA: 0x394FB9C
	private void RefreshNearbyAnomalyLoopVfx() { }

	// RVA: 0x39501B0 Offset: 0x39501B0 VA: 0x39501B0
	private void ReleaseNearbyAnomalyLoopVfx() { }

	// RVA: 0x3950F08 Offset: 0x3950F08 VA: 0x3950F08
	public void .ctor() { }

	// RVA: 0x3950FE0 Offset: 0x3950FE0 VA: 0x3950FE0
	private static void .cctor() { }

	// RVA: 0x3951088 Offset: 0x3951088 VA: 0x3951088
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3951090 Offset: 0x3951090 VA: 0x3951090
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x3951098 Offset: 0x3951098 VA: 0x3951098
	public void <>iFixBaseProxy_OnBtnClick() { }

	// RVA: 0x39510A0 Offset: 0x39510A0 VA: 0x39510A0
	public void <>iFixBaseProxy_OnBtnUp() { }

	// RVA: 0x39510A8 Offset: 0x39510A8 VA: 0x39510A8
	public void <>iFixBaseProxy_OnBtnDown() { }

	// RVA: 0x39510B0 Offset: 0x39510B0 VA: 0x39510B0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x39510B8 Offset: 0x39510B8 VA: 0x39510B8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass55_0 // TypeDefIndex: 22122
{

	// Fields
	public Player localPlayer; // 0x10
	public LGDPEFPFOBK item; // 0x18
	public PBJFPNMNEIK slot; // 0x20

	// Methods

	// RVA: 0x394E278 Offset: 0x394E278 VA: 0x394E278
	public void .ctor() { }

	// RVA: 0x39510C0 Offset: 0x39510C0 VA: 0x39510C0
	internal void <ChangeDeviceItemToHand>b__0(LGDPEFPFOBK equipedItem) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayBigItemDissipateEffect>d__84 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22123
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudTechDeviceBtnController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3950994 Offset: 0x3950994 VA: 0x3950994
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3951130 Offset: 0x3951130 VA: 0x3951130 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3951134 Offset: 0x3951134 VA: 0x3951134 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3951354 Offset: 0x3951354 VA: 0x3951354 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x395135C Offset: 0x395135C VA: 0x395135C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x395139C Offset: 0x395139C VA: 0x395139C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayBigItemHintEffect>d__81 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22124
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudTechDeviceBtnController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3950814 Offset: 0x3950814 VA: 0x3950814
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x39513A4 Offset: 0x39513A4 VA: 0x39513A4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x39513A8 Offset: 0x39513A8 VA: 0x39513A8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x39514C8 Offset: 0x39514C8 VA: 0x39514C8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x39514D0 Offset: 0x39514D0 VA: 0x39514D0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3951510 Offset: 0x3951510 VA: 0x3951510 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayReplaceEffect>d__75 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22125
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudTechDeviceBtnController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x394F968 Offset: 0x394F968 VA: 0x394F968
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3951518 Offset: 0x3951518 VA: 0x3951518 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x395151C Offset: 0x395151C VA: 0x395151C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3951620 Offset: 0x3951620 VA: 0x3951620 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3951628 Offset: 0x3951628 VA: 0x3951628 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3951668 Offset: 0x3951668 VA: 0x3951668 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
