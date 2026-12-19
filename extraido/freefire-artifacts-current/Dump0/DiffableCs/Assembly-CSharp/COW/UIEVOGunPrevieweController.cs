// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIEVOGunPrevieweController : UIPrivilegePreviewController, IUIModelDataChangeObserver // TypeDefIndex: 16658
{

	// Fields
	protected UIEVOGunPreviewView m_View; // 0x218
	private WeaponSkinFeature m_CurrentFeature; // 0x220
	private WeaponSkinFeature m_LastFeature; // 0x224
	private GameObject m_UpgradeEfx; // 0x228
	private UIWeaponKillNotificationItemController m_AnnouncementObj; // 0x230
	private SkinOwnAndOpenInfo m_SkinOwnAndOpenInfo; // 0x238
	private UIEvoGunMainController m_MainController; // 0x240
	private Coroutine m_RotateWeaponByChangePageCoroutine; // 0x248
	private UIEVOGunPrevieweController.WeaponRotateType m_WeaponRotateType; // 0x250
	private bool m_IsSpecialToggle; // 0x254
	private Nullable<bool> m_IsDuringFullAni; // 0x255
	private bool m_OpenFullScreenPreview; // 0x257
	private bool m_CustomizeHidden; // 0x258
	private float PREVIEW_ITEM_POSX; // 0x25C
	private const float PREVIROTATE_RATE = 0.5;
	private Vector3 DEFAULT_WEAPON_POSITION; // 0x260
	private float ITEM_CAMERA_DEPTH; // 0x26C

	// Properties
	protected override bool UseEvoGunSightReskinPreviewScale { get; }
	private UIEvoGunMainController MainPageController { get; }

	// Methods

	// RVA: 0x1E96CDC Offset: 0x1E96CDC VA: 0x1E96CDC
	public void SetCustomizeHidden(bool hidden) { }

	// RVA: 0x1E96F04 Offset: 0x1E96F04 VA: 0x1E96F04 Slot: 134
	protected override bool get_UseEvoGunSightReskinPreviewScale() { }

	// RVA: 0x1E96F64 Offset: 0x1E96F64 VA: 0x1E96F64
	private UIEvoGunMainController get_MainPageController() { }

	// RVA: 0x1E970F4 Offset: 0x1E970F4 VA: 0x1E970F4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E971A0 Offset: 0x1E971A0 VA: 0x1E971A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E975A4 Offset: 0x1E975A4 VA: 0x1E975A4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1E97618 Offset: 0x1E97618 VA: 0x1E97618 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1E976EC Offset: 0x1E976EC VA: 0x1E976EC
	public void RefreshPreview(int wpSKinFeature, bool isSpecialToggle = true) { }

	// RVA: 0x1E97998 Offset: 0x1E97998 VA: 0x1E97998
	public void PreviewPrivilege(SkinOwnAndOpenInfo info, WeaponSkinFeature feature, bool isSpecialToggle = true) { }

	// RVA: 0x1E97ABC Offset: 0x1E97ABC VA: 0x1E97ABC
	public void ShowViewByNavi() { }

	// RVA: 0x1E97B4C Offset: 0x1E97B4C VA: 0x1E97B4C
	public void SetSkinAndOwnOpenInfo(SkinOwnAndOpenInfo info) { }

	// RVA: 0x1E97BBC Offset: 0x1E97BBC VA: 0x1E97BBC
	public void SetItemCameraState(bool isShow) { }

	// RVA: 0x1E96DB8 Offset: 0x1E96DB8 VA: 0x1E96DB8
	public void HidePreview() { }

	// RVA: 0x1E97C54 Offset: 0x1E97C54 VA: 0x1E97C54
	public void ShowFullScreenPreview() { }

	// RVA: 0x1E97F98 Offset: 0x1E97F98 VA: 0x1E97F98
	public void SetWeaponRotateType(UIEvoGunPageState fromPage, UIEvoGunPageState toPage) { }

	// RVA: 0x1E98040 Offset: 0x1E98040 VA: 0x1E98040 Slot: 137
	protected override void SetAvatarPos() { }

	// RVA: 0x1E9828C Offset: 0x1E9828C VA: 0x1E9828C
	private bool IsFistAvatarRotateFeature(WeaponSkinFeature feature) { }

	// RVA: 0x1E97850 Offset: 0x1E97850 VA: 0x1E97850
	private void ResetWeaponTransFromPageState() { }

	// RVA: 0x1E9838C Offset: 0x1E9838C VA: 0x1E9838C
	private Vector3 GetNavigationRotation(WeaponSetData weaponSet) { }

	// RVA: 0x1E98444 Offset: 0x1E98444 VA: 0x1E98444
	private void OnBtnPlayEmoteClick() { }

	// RVA: 0x1E974FC Offset: 0x1E974FC VA: 0x1E974FC
	private void SetDefaultUIState() { }

	// RVA: 0x1E984C0 Offset: 0x1E984C0 VA: 0x1E984C0
	private void ProcessDefaultWeaponObjectByPageChange(ref Vector3 lastWeaponPos, ref Quaternion lastWeaponRotation, ref Vector3 lastWeaponScale) { }

	// RVA: 0x1E9863C Offset: 0x1E9863C VA: 0x1E9863C
	private bool IsSameSkinIDByPageChange() { }

	// RVA: 0x1E98728 Offset: 0x1E98728 VA: 0x1E98728 Slot: 144
	protected override void SetKillNotifyContainer() { }

	// RVA: 0x1E98798 Offset: 0x1E98798 VA: 0x1E98798 Slot: 140
	protected override void OnRefreshFeatureView(uint weaponSkinID, WeaponSkinFeature weaponSkinFeature) { }

	// RVA: 0x1E993A8 Offset: 0x1E993A8 VA: 0x1E993A8
	private void SetIsDuringFullAnim(bool show) { }

	// RVA: 0x1E994A8 Offset: 0x1E994A8 VA: 0x1E994A8
	private void OnRefreshEventTrigger(bool flag, bool flag1) { }

	// RVA: 0x1E9971C Offset: 0x1E9971C VA: 0x1E9971C
	private void SetPreviewObjVisible() { }

	// RVA: 0x1E999F8 Offset: 0x1E999F8 VA: 0x1E999F8 Slot: 136
	protected override void PlayFireSound() { }

	// RVA: 0x1E99C78 Offset: 0x1E99C78 VA: 0x1E99C78
	public void ShowPreviewItem(bool showPreviewItem, bool showUpgradeEfx, bool forceSkipAnim = false) { }

	[IteratorStateMachine]
	// RVA: 0x1E99174 Offset: 0x1E99174 VA: 0x1E99174
	private IEnumerator RotateWeaponByChangePage(Action<bool> callBack) { }

	// RVA: 0x1E99324 Offset: 0x1E99324 VA: 0x1E99324
	private bool HasWeaponWithFullAnim(SkinOwnAndOpenInfo skinOwndAndOpenInfo) { }

	// RVA: 0x1E99248 Offset: 0x1E99248 VA: 0x1E99248
	private bool IsWeaponMode(WeaponSkinFeature skinFeature) { }

	// RVA: 0x1E99034 Offset: 0x1E99034 VA: 0x1E99034
	private bool NeedRotateWeaponByPageChange() { }

	// RVA: 0x1E9A004 Offset: 0x1E9A004 VA: 0x1E9A004 Slot: 148
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1E9A530 Offset: 0x1E9A530 VA: 0x1E9A530 Slot: 147
	public override bool IsLoopKillNotify() { }

	// RVA: 0x1E9A58C Offset: 0x1E9A58C VA: 0x1E9A58C Slot: 149
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1E9A630 Offset: 0x1E9A630 VA: 0x1E9A630 Slot: 71
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x1E9A698 Offset: 0x1E9A698 VA: 0x1E9A698 Slot: 72
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x1E9A6F8 Offset: 0x1E9A6F8 VA: 0x1E9A6F8
	public void .ctor() { }

	// RVA: 0x1E9A720 Offset: 0x1E9A720 VA: 0x1E9A720
	public bool <>iFixBaseProxy_get_UseEvoGunSightReskinPreviewScale() { }

	// RVA: 0x1E9A728 Offset: 0x1E9A728 VA: 0x1E9A728
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E9A730 Offset: 0x1E9A730 VA: 0x1E9A730
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1E9A738 Offset: 0x1E9A738 VA: 0x1E9A738
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1E9A740 Offset: 0x1E9A740 VA: 0x1E9A740
	public void <>iFixBaseProxy_SetAvatarPos() { }

	// RVA: 0x1E9A748 Offset: 0x1E9A748 VA: 0x1E9A748
	public void <>iFixBaseProxy_SetKillNotifyContainer() { }

	// RVA: 0x1E9A750 Offset: 0x1E9A750 VA: 0x1E9A750
	public void <>iFixBaseProxy_OnRefreshFeatureView(uint P0, WeaponSkinFeature P1) { }

	// RVA: 0x1E9A758 Offset: 0x1E9A758 VA: 0x1E9A758
	public void <>iFixBaseProxy_PlayFireSound() { }

	// RVA: 0x1E9A760 Offset: 0x1E9A760 VA: 0x1E9A760
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x1E9A768 Offset: 0x1E9A768 VA: 0x1E9A768
	public bool <>iFixBaseProxy_IsLoopKillNotify() { }

	// RVA: 0x1E9A770 Offset: 0x1E9A770 VA: 0x1E9A770
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }

	// RVA: 0x1E9A778 Offset: 0x1E9A778 VA: 0x1E9A778
	public UIWidget <>iFixBaseProxy_GetFrontEndPreviewBorder() { }

	// RVA: 0x1E9A780 Offset: 0x1E9A780 VA: 0x1E9A780
	public FrontendPreviewType <>iFixBaseProxy_GetPreviewUIType() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum WeaponRotateType // TypeDefIndex: 16655
{

	// Fields
	public int value__; // 0x0
	public const UIEVOGunPrevieweController.WeaponRotateType None = 0;
	public const UIEVOGunPrevieweController.WeaponRotateType NaviToDetail = 1;
	public const UIEVOGunPrevieweController.WeaponRotateType DetailToNavi = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass54_0 // TypeDefIndex: 16656
{

	// Fields
	public object[] param; // 0x10
	public UIEVOGunPrevieweController <>4__this; // 0x18
	public SkinOwnAndOpenInfo curSkinOwnAndOpenInfo; // 0x20
	public UIEvoGunMainController p; // 0x28

	// Methods

	// RVA: 0x1E9A528 Offset: 0x1E9A528 VA: 0x1E9A528
	public void .ctor() { }

	// RVA: 0x1E9A788 Offset: 0x1E9A788 VA: 0x1E9A788
	internal void <OnDataChanged>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RotateWeaponByChangePage>d__50 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16657
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIEVOGunPrevieweController <>4__this; // 0x20
	public Action<bool> callBack; // 0x28
	private Quaternion <startAngle>5__2; // 0x30
	private Quaternion <endAngle>5__3; // 0x40
	private Vector3 <startScale>5__4; // 0x50
	private Vector3 <endScale>5__5; // 0x5C
	private Vector3 <startLocalPosition>5__6; // 0x68
	private Vector3 <endLocalPosition>5__7; // 0x74
	private float <time>5__8; // 0x80

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1E99FD8 Offset: 0x1E99FD8 VA: 0x1E99FD8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1E9AE04 Offset: 0x1E9AE04 VA: 0x1E9AE04 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1E9AE08 Offset: 0x1E9AE08 VA: 0x1E9AE08 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1E9B444 Offset: 0x1E9B444 VA: 0x1E9B444 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1E9B44C Offset: 0x1E9B44C VA: 0x1E9B44C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1E9B48C Offset: 0x1E9B48C VA: 0x1E9B48C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
