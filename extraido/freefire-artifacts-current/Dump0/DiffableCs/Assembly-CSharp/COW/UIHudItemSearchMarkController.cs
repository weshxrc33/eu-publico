// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudItemSearchMarkController : UIHudNameBaseController // TypeDefIndex: 21569
{

	// Fields
	public static float auto_find_items_distance_total; // 0x0
	public static int auto_find_items_pickup_total; // 0x4
	private UIHudItemSearchMarkView m_View; // 0x108
	private Transform m_DistTrans; // 0x110
	private Vector3[] m_DistPosArray; // 0x118
	private Transform m_Transform; // 0x120
	private Transform m_ContainerTrans; // 0x128
	public float SqrAlphaThreshold; // 0x130
	private int m_PickupLineLen; // 0x134
	private Vector3 m_BindWorldPosition; // 0x138
	private Vector2 m_SelfBound; // 0x144
	private float m_DistanceValue; // 0x14C
	private uint m_DelayHideID; // 0x150
	private float m_DistanceWhenMarking; // 0x154
	private const float HideThreshold = 100;
	private uint m_ItemDataID; // 0x158
	private uint m_ItemID; // 0x15C
	private uint m_ItemContainerID; // 0x160
	private bool m_ItemPickuped; // 0x164
	private bool m_ItemPickupedBySelf; // 0x165
	private bool m_HideForNoUpdate; // 0x166
	private uint m_DelayAttackShow; // 0x168
	private bool m_MatchEnd; // 0x16C
	private bool m_ShowState; // 0x16D
	private bool m_IsHideByAttackOrBeHit; // 0x16E
	private bool m_IsHideBySighting; // 0x16F

	// Methods

	// RVA: 0x368A29C Offset: 0x368A29C VA: 0x368A29C
	public static ResourceID GetResourceID() { }

	// RVA: 0x368A348 Offset: 0x368A348 VA: 0x368A348 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x368AD98 Offset: 0x368AD98 VA: 0x368AD98
	private void RefreshTeammateEighthIcon(uint PlayerID, uint iconType) { }

	// RVA: 0x368AAD0 Offset: 0x368AAD0 VA: 0x368AAD0
	private void RefreshEightInLandState() { }

	// RVA: 0x368AC2C Offset: 0x368AC2C VA: 0x368AC2C
	private void RefreshIIV1v1BattleSceneLikeHUD(GEvent data) { }

	// RVA: 0x368AE14 Offset: 0x368AE14 VA: 0x368AE14
	private void RefreshIIVFloatingLandHUD(uint PlayerID, uint joinTime) { }

	// RVA: 0x368AF88 Offset: 0x368AF88 VA: 0x368AF88
	public void SetViewData(uint itemDataID, Vector3 targetPosition, uint itemID, uint containerID) { }

	[IteratorStateMachine]
	// RVA: 0x368BAA4 Offset: 0x368BAA4 VA: 0x368BAA4
	private IEnumerator MarkLineCoroutine(UISprite targetLine) { }

	// RVA: 0x368BB9C Offset: 0x368BB9C VA: 0x368BB9C
	public void ItemPickupByOthers(uint itemDataID, uint itemID) { }

	// RVA: 0x368BC30 Offset: 0x368BC30 VA: 0x368BC30
	public void ItemPickupBySelf(uint itemDataID, uint itemID) { }

	// RVA: 0x368BF4C Offset: 0x368BF4C VA: 0x368BF4C
	public void ItemRejectedByTeamMark(uint itemDataID, uint containerID) { }

	// RVA: 0x368BFE8 Offset: 0x368BFE8 VA: 0x368BFE8
	public void StopBySelf() { }

	// RVA: 0x368C040 Offset: 0x368C040 VA: 0x368C040
	public void StopBySystem(uint itemDataID, uint itemID) { }

	// RVA: 0x368C0E0 Offset: 0x368C0E0 VA: 0x368C0E0
	public void HideForAttackOrBeHit() { }

	// RVA: 0x368C268 Offset: 0x368C268 VA: 0x368C268
	private void ShowForAttackOrBeHit() { }

	// RVA: 0x368C2F8 Offset: 0x368C2F8 VA: 0x368C2F8
	private void OnSightingStateChanged(UiSightingStateChangedContext ctx) { }

	// RVA: 0x368C498 Offset: 0x368C498 VA: 0x368C498 Slot: 66
	protected override void LateUpdate() { }

	// RVA: 0x368C680 Offset: 0x368C680 VA: 0x368C680 Slot: 62
	protected override void OnDistanceChanged(float distance) { }

	// RVA: 0x368C840 Offset: 0x368C840 VA: 0x368C840 Slot: 61
	protected override bool NeedOptDistanceUpdate() { }

	// RVA: 0x368C8A0 Offset: 0x368C8A0 VA: 0x368C8A0 Slot: 72
	protected override void OnDistanceLabelChanged() { }

	// RVA: 0x368C548 Offset: 0x368C548 VA: 0x368C548
	private void UpdateMarkAlpha() { }

	// RVA: 0x368C91C Offset: 0x368C91C VA: 0x368C91C Slot: 65
	protected override void OnHudOutScreen(OUTSCREEN_DIRCTION_TYPE OutType) { }

	// RVA: 0x368CAD8 Offset: 0x368CAD8 VA: 0x368CAD8
	private void ForceHide() { }

	// RVA: 0x368BE78 Offset: 0x368BE78 VA: 0x368BE78
	private void ResetUI() { }

	// RVA: 0x368CB40 Offset: 0x368CB40 VA: 0x368CB40 Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x368CB9C Offset: 0x368CB9C VA: 0x368CB9C Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x368CC70 Offset: 0x368CC70 VA: 0x368CC70 Slot: 60
	protected override bool NeedShowDistance() { }

	// RVA: 0x368CCD0 Offset: 0x368CCD0 VA: 0x368CCD0 Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x368CD30 Offset: 0x368CD30 VA: 0x368CD30 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x368CD9C Offset: 0x368CD9C VA: 0x368CD9C Slot: 73
	protected override Vector2 GetWidgetBound() { }

	// RVA: 0x368CE04 Offset: 0x368CE04 VA: 0x368CE04 Slot: 77
	protected override void OnTrainingZoneChanged(int zone_type) { }

	// RVA: 0x368CE6C Offset: 0x368CE6C VA: 0x368CE6C Slot: 69
	protected override float GetScaleFactorDefault() { }

	// RVA: 0x368CF20 Offset: 0x368CF20 VA: 0x368CF20 Slot: 71
	protected override float GetScaleFactorDeltaChangeByMetre() { }

	// RVA: 0x368CFD4 Offset: 0x368CFD4 VA: 0x368CFD4
	private void OnClickMarkIcon() { }

	// RVA: 0x368D10C Offset: 0x368D10C VA: 0x368D10C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x368D18C Offset: 0x368D18C VA: 0x368D18C
	private void <OnUIInit>b__27_0() { }

	// RVA: 0x368D1E8 Offset: 0x368D1E8 VA: 0x368D1E8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x368D1F0 Offset: 0x368D1F0 VA: 0x368D1F0
	public void <>iFixBaseProxy_LateUpdate() { }

	// RVA: 0x368D1F8 Offset: 0x368D1F8 VA: 0x368D1F8
	public void <>iFixBaseProxy_OnDistanceChanged(float P0) { }

	// RVA: 0x368D200 Offset: 0x368D200 VA: 0x368D200
	public bool <>iFixBaseProxy_NeedOptDistanceUpdate() { }

	// RVA: 0x368D208 Offset: 0x368D208 VA: 0x368D208
	public void <>iFixBaseProxy_OnDistanceLabelChanged() { }

	// RVA: 0x368D210 Offset: 0x368D210 VA: 0x368D210
	public void <>iFixBaseProxy_OnHudOutScreen(OUTSCREEN_DIRCTION_TYPE P0) { }

	// RVA: 0x368D218 Offset: 0x368D218 VA: 0x368D218
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }

	// RVA: 0x368D220 Offset: 0x368D220 VA: 0x368D220
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x368D228 Offset: 0x368D228 VA: 0x368D228
	public bool <>iFixBaseProxy_NeedShowDistance() { }

	// RVA: 0x368D230 Offset: 0x368D230 VA: 0x368D230
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }

	// RVA: 0x368D238 Offset: 0x368D238 VA: 0x368D238
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x368D240 Offset: 0x368D240 VA: 0x368D240
	public Vector2 <>iFixBaseProxy_GetWidgetBound() { }

	// RVA: 0x368D248 Offset: 0x368D248 VA: 0x368D248
	public void <>iFixBaseProxy_OnTrainingZoneChanged(int P0) { }

	// RVA: 0x368D250 Offset: 0x368D250 VA: 0x368D250
	public float <>iFixBaseProxy_GetScaleFactorDefault() { }

	// RVA: 0x368D258 Offset: 0x368D258 VA: 0x368D258
	public float <>iFixBaseProxy_GetScaleFactorDeltaChangeByMetre() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <MarkLineCoroutine>d__33 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21568
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UISprite targetLine; // 0x20
	public UIHudItemSearchMarkController <>4__this; // 0x28
	private float <speed>5__2; // 0x30
	private float <percent>5__3; // 0x34
	private int <endLength>5__4; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x368BB70 Offset: 0x368BB70 VA: 0x368BB70
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x368D260 Offset: 0x368D260 VA: 0x368D260 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x368D264 Offset: 0x368D264 VA: 0x368D264 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x368D3D8 Offset: 0x368D3D8 VA: 0x368D3D8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x368D3E0 Offset: 0x368D3E0 VA: 0x368D3E0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x368D420 Offset: 0x368D420 VA: 0x368D420 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
