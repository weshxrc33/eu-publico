// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMysteryShopMainController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18091
{

	// Fields
	private const float PROGRESS_ANIM_DURATION = 1;
	private const float PROGRESS_FG_PIVOT_X = 0.585;
	private const string REDRAW_BG_SPRITE = "UI_MysteryShop_bt03";
	private const string REDRAW_BG_SPRITE_DARK = "UI_MysteryShop_bt03_normal";
	private const float DIAGONAL_SCROLL_SLOPE = 0.12;
	private bool m_DiagonalInited; // 0xAA
	private float m_MainTableBaseX; // 0xAC
	private float m_RestClipOffsetY; // 0xB0
	private float m_AwardContainerCleanX; // 0xB4
	private Coroutine m_ProgressAnimCoroutine; // 0xB8
	private Coroutine m_ProgressFlyCoroutine; // 0xC0
	private float m_ProgressFgBasePosX; // 0xC8
	private float m_ProgressFgBaseScaleX; // 0xCC
	private bool m_GrandStateInited; // 0xD0
	private bool m_GrandUnlocked; // 0xD1
	private bool m_PendingGrandUnlockAnim; // 0xD2
	private Coroutine m_UnlockAnimCoroutine; // 0xD8
	private const float AWARD_RISE_DURATION = 0.25;
	private Coroutine m_AwardRiseCoroutine; // 0xE0
	private Coroutine m_EntranceAnimCoroutine; // 0xE8
	private UIMysteryShopMainView m_View; // 0xF0
	private UIModelMysteryShop m_Model; // 0xF8
	private UIModelInventory m_ModelInventory; // 0x100
	private UIMysteryShopController m_Host; // 0x108
	private UIMysteryShopBigAwardItemController m_BigAwardCtrlA; // 0x110
	private UIMysteryShopBigAwardItemController m_BigAwardCtrlB; // 0x118
	private UIMysteryShopAwardGridVirtualizer m_AwardGrid; // 0x120
	private UIWidget m_AwardGridDragBox; // 0x128
	private BoxCollider m_AwardGridDragBoxCollider; // 0x130
	private uint m_SelectedStoreId; // 0x138

	// Methods

	// RVA: 0x2625030 Offset: 0x2625030 VA: 0x2625030
	public static ResourceID GetResourceID() { }

	// RVA: 0x26250E4 Offset: 0x26250E4 VA: 0x26250E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2625BA4 Offset: 0x2625BA4 VA: 0x2625BA4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2626234 Offset: 0x2626234 VA: 0x2626234
	private void LateUpdate() { }

	// RVA: 0x26262AC Offset: 0x26262AC VA: 0x26262AC
	public void SetHost(UIMysteryShopController host) { }

	// RVA: 0x262631C Offset: 0x262631C VA: 0x262631C
	public void RefreshShopContent() { }

	// RVA: 0x26263A0 Offset: 0x26263A0 VA: 0x26263A0
	private void RefreshContent() { }

	// RVA: 0x262742C Offset: 0x262742C VA: 0x262742C
	private void RefreshRedrawBtnLabelColor() { }

	// RVA: 0x26271E0 Offset: 0x26271E0 VA: 0x26271E0
	private void RefreshRedrawBtnBg() { }

	// RVA: 0x2627534 Offset: 0x2627534 VA: 0x2627534
	private void RefreshHeaderCDN() { }

	// RVA: 0x2626F5C Offset: 0x2626F5C VA: 0x2626F5C
	private void RefreshRedrawTip() { }

	// RVA: 0x2627918 Offset: 0x2627918 VA: 0x2627918
	private bool ShouldShowRedrawBubble() { }

	// RVA: 0x2626920 Offset: 0x2626920 VA: 0x2626920
	private void RefreshDiscount() { }

	// RVA: 0x2626440 Offset: 0x2626440 VA: 0x2626440
	private void RefreshProgress(bool animate) { }

	// RVA: 0x2626A14 Offset: 0x2626A14 VA: 0x2626A14
	private void RefreshBigAward() { }

	// RVA: 0x2627DFC Offset: 0x2627DFC VA: 0x2627DFC
	private void RefreshGrandLock() { }

	// RVA: 0x2627EE8 Offset: 0x2627EE8 VA: 0x2627EE8
	private void SetGrandUnlockUIVisible(bool visible) { }

	// RVA: 0x2627CEC Offset: 0x2627CEC VA: 0x2627CEC
	private void RefreshBigAwardItem(UIMysteryShopBigAwardItemController ctrl, GameObject container, MysteryPoolStoreItemNew data, MysteryShopBgSubType iconSubType) { }

	// RVA: 0x2626AF8 Offset: 0x2626AF8 VA: 0x2626AF8
	private void RefreshItemList() { }

	// RVA: 0x2625910 Offset: 0x2625910 VA: 0x2625910
	private void CreateAwardGridDragBox() { }

	// RVA: 0x2627FF0 Offset: 0x2627FF0 VA: 0x2627FF0
	private void RefreshAwardGridDragBox() { }

	// RVA: 0x262843C Offset: 0x262843C VA: 0x262843C
	private UIMysteryShopAwardItemController CreateAwardItem() { }

	// RVA: 0x26261C0 Offset: 0x26261C0 VA: 0x26261C0
	private void ClearAwardItems() { }

	// RVA: 0x2628318 Offset: 0x2628318 VA: 0x2628318
	private void OnAwardClipMove(UIPanel panel) { }

	// RVA: 0x2628244 Offset: 0x2628244 VA: 0x2628244
	private void EnsureDiagonalBaseInited() { }

	// RVA: 0x2628668 Offset: 0x2628668 VA: 0x2628668
	private void PinAwardContainerX() { }

	[IteratorStateMachine]
	// RVA: 0x2627B80 Offset: 0x2627B80 VA: 0x2627B80
	private IEnumerator PlayProgressAnimCoroutine(float fromValue, float toValue, uint targetCost, uint unlock) { }

	// RVA: 0x2625EFC Offset: 0x2625EFC VA: 0x2625EFC
	private void StopProgressAnim() { }

	// RVA: 0x2627C70 Offset: 0x2627C70 VA: 0x2627C70
	private void TryPlayPendingGrandUnlock() { }

	// RVA: 0x262880C Offset: 0x262880C VA: 0x262880C
	private void PlayGrandUnlockAnim() { }

	[IteratorStateMachine]
	// RVA: 0x2628970 Offset: 0x2628970 VA: 0x2628970
	private IEnumerator HideLockAfterUnlockAnim() { }

	[IteratorStateMachine]
	// RVA: 0x2628A4C Offset: 0x2628A4C VA: 0x2628A4C
	private IEnumerator PlayAwardContainerRise(float fromY, float toY) { }

	// RVA: 0x262609C Offset: 0x262609C VA: 0x262609C
	private void StopAwardRiseCoroutine() { }

	// RVA: 0x2628B48 Offset: 0x2628B48 VA: 0x2628B48
	private void SetAwardDragEnabled(bool enabled) { }

	// RVA: 0x2626014 Offset: 0x2626014 VA: 0x2626014
	private void StopUnlockAnimCoroutine() { }

	// RVA: 0x2626880 Offset: 0x2626880 VA: 0x2626880
	private void PlayEntranceAnim() { }

	// RVA: 0x2628DBC Offset: 0x2628DBC VA: 0x2628DBC
	private void PlayRedrawBubbleEntrance() { }

	// RVA: 0x2628BC4 Offset: 0x2628BC4 VA: 0x2628BC4
	private void HideRedrawBubbleForReplay() { }

	[IteratorStateMachine]
	// RVA: 0x2628D0C Offset: 0x2628D0C VA: 0x2628D0C
	private IEnumerator PlayRedrawBubbleAfterMainAnim() { }

	// RVA: 0x2628E24 Offset: 0x2628E24 VA: 0x2628E24
	private void PlayRedrawBubbleAnim() { }

	// RVA: 0x2626134 Offset: 0x2626134 VA: 0x2626134
	private void StopEntranceAnimCoroutine() { }

	// RVA: 0x2628F74 Offset: 0x2628F74 VA: 0x2628F74
	public void PlayDiscountRefreshVFX() { }

	// RVA: 0x262921C Offset: 0x262921C VA: 0x262921C
	private void PlayProgressFlyThenGrow() { }

	// RVA: 0x2629310 Offset: 0x2629310 VA: 0x2629310
	private void ResetScrollViewThenPlayProgressFly() { }

	[IteratorStateMachine]
	// RVA: 0x26296EC Offset: 0x26296EC VA: 0x26296EC
	private IEnumerator PlayProgressFlyAfterScrollReset() { }

	// RVA: 0x2625F88 Offset: 0x2625F88 VA: 0x2625F88
	private void StopProgressFly() { }

	// RVA: 0x26294A0 Offset: 0x26294A0 VA: 0x26294A0
	private void PlayProgressFlyThenGrowInternal() { }

	// RVA: 0x2629AE0 Offset: 0x2629AE0 VA: 0x2629AE0
	private void OnProgressFlyArrived() { }

	// RVA: 0x2629BB8 Offset: 0x2629BB8 VA: 0x2629BB8
	private void PlayProgressBomVFX() { }

	// RVA: 0x26297C8 Offset: 0x26297C8 VA: 0x26297C8
	private bool TryGetProgressFlyEndpoints(out Vector3 fromPos, out Vector3 toPos) { }

	// RVA: 0x262798C Offset: 0x262798C VA: 0x262798C
	private void PlayProgressGrowVFX(float progress) { }

	// RVA: 0x26270E4 Offset: 0x26270E4 VA: 0x26270E4
	private void RefreshRedrawVFX() { }

	// RVA: 0x26277EC Offset: 0x26277EC VA: 0x26277EC
	private void RefreshTopBarBgVFX(bool useCDN) { }

	// RVA: 0x2629CB8 Offset: 0x2629CB8 VA: 0x2629CB8
	private uint GetSelectedStoreId() { }

	// RVA: 0x2629D18 Offset: 0x2629D18 VA: 0x2629D18
	private void OnRedrawBtnClick() { }

	// RVA: 0x2629E58 Offset: 0x2629E58 VA: 0x2629E58
	public void OpenRedrawPopup() { }

	// RVA: 0x262A0D8 Offset: 0x262A0D8 VA: 0x262A0D8
	private void OnRedrawPopupClosed(uint discountBefore) { }

	// RVA: 0x262A200 Offset: 0x262A200 VA: 0x262A200
	private void OnLockBtnClick() { }

	// RVA: 0x262A260 Offset: 0x262A260 VA: 0x262A260
	private void ShowGrandLockedTips() { }

	// RVA: 0x262A570 Offset: 0x262A570 VA: 0x262A570
	private void OnAwardItemBuy(MysteryPoolStoreItemNew item) { }

	// RVA: 0x262A86C Offset: 0x262A86C VA: 0x262A86C
	private void OnBigAwardBuy(MysteryPoolStoreItemNew item) { }

	// RVA: 0x262A680 Offset: 0x262A680 VA: 0x262A680
	private void OpenPurchase(MysteryPoolStoreItemNew item) { }

	// RVA: 0x262A5E8 Offset: 0x262A5E8 VA: 0x262A5E8
	private void OnAwardItemSelect(MysteryPoolStoreItemNew item) { }

	// RVA: 0x2626C40 Offset: 0x2626C40 VA: 0x2626C40
	private void RefreshSelection() { }

	// RVA: 0x2626740 Offset: 0x2626740 VA: 0x2626740
	private void ShowDefaultPreview() { }

	// RVA: 0x262A91C Offset: 0x262A91C VA: 0x262A91C
	private void ShowPreviewItem(MysteryPoolStoreItemNew item) { }

	// RVA: 0x262AC84 Offset: 0x262AC84 VA: 0x262AC84 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x262AD34 Offset: 0x262AD34 VA: 0x262AD34 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x262AE98 Offset: 0x262AE98 VA: 0x262AE98
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x262AF20 Offset: 0x262AF20 VA: 0x262AF20
	private void <RefreshRedrawBtnBg>b__38_0() { }

	[CompilerGenerated]
	// RVA: 0x262AFD0 Offset: 0x262AFD0 VA: 0x262AFD0
	private void <RefreshHeaderCDN>b__39_0() { }

	// RVA: 0x262B080 Offset: 0x262B080 VA: 0x262B080
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x262B088 Offset: 0x262B088 VA: 0x262B088
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass85_0 // TypeDefIndex: 18085
{

	// Fields
	public UIMysteryShopMainController <>4__this; // 0x10
	public uint discountBefore; // 0x18

	// Methods

	// RVA: 0x262A0D0 Offset: 0x262A0D0 VA: 0x262A0D0
	public void .ctor() { }

	// RVA: 0x262B090 Offset: 0x262B090 VA: 0x262B090
	internal void <OpenRedrawPopup>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <HideLockAfterUnlockAnim>d__60 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18086
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIMysteryShopMainController <>4__this; // 0x20
	private Animation <anim>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2628A20 Offset: 0x2628A20 VA: 0x2628A20
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x262B0B0 Offset: 0x262B0B0 VA: 0x262B0B0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x262B0B4 Offset: 0x262B0B4 VA: 0x262B0B4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x262B354 Offset: 0x262B354 VA: 0x262B354 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x262B35C Offset: 0x262B35C VA: 0x262B35C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x262B39C Offset: 0x262B39C VA: 0x262B39C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayAwardContainerRise>d__61 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18087
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIMysteryShopMainController <>4__this; // 0x20
	public float fromY; // 0x28
	public float toY; // 0x2C
	private Transform <container>5__2; // 0x30
	private float <elapsed>5__3; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2628B1C Offset: 0x2628B1C VA: 0x2628B1C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x262B3A4 Offset: 0x262B3A4 VA: 0x262B3A4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x262B3A8 Offset: 0x262B3A8 VA: 0x262B3A8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x262B55C Offset: 0x262B55C VA: 0x262B55C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x262B564 Offset: 0x262B564 VA: 0x262B564 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x262B5A4 Offset: 0x262B5A4 VA: 0x262B5A4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayProgressAnimCoroutine>d__56 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18088
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float fromValue; // 0x20
	public float toValue; // 0x24
	public UIMysteryShopMainController <>4__this; // 0x28
	public uint unlock; // 0x30
	public uint targetCost; // 0x34
	private float <elapsed>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x26287E0 Offset: 0x26287E0 VA: 0x26287E0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x262B5AC Offset: 0x262B5AC VA: 0x262B5AC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x262B5B0 Offset: 0x262B5B0 VA: 0x262B5B0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x262B90C Offset: 0x262B90C VA: 0x262B90C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x262B914 Offset: 0x262B914 VA: 0x262B914 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x262B954 Offset: 0x262B954 VA: 0x262B954 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayProgressFlyAfterScrollReset>d__74 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18089
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIMysteryShopMainController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x262979C Offset: 0x262979C VA: 0x262979C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x262B95C Offset: 0x262B95C VA: 0x262B95C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x262B960 Offset: 0x262B960 VA: 0x262B960 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x262B9F0 Offset: 0x262B9F0 VA: 0x262B9F0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x262B9F8 Offset: 0x262B9F8 VA: 0x262B9F8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x262BA38 Offset: 0x262BA38 VA: 0x262BA38 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayRedrawBubbleAfterMainAnim>d__68 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18090
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIMysteryShopMainController <>4__this; // 0x20
	private Animation <anim>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2628F48 Offset: 0x2628F48 VA: 0x2628F48
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x262BA40 Offset: 0x262BA40 VA: 0x262BA40 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x262BA44 Offset: 0x262BA44 VA: 0x262BA44 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x262BB8C Offset: 0x262BB8C VA: 0x262BB8C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x262BB94 Offset: 0x262BB94 VA: 0x262BB94 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x262BBD4 Offset: 0x262BBD4 VA: 0x262BBD4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
