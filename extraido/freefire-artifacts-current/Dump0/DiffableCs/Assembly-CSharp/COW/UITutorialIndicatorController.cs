// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITutorialIndicatorController : UIBaseController // TypeDefIndex: 19346
{

	// Fields
	private UITutorialIndicatorView m_View; // 0xB0
	private UITutorialIndicatorCharacterController m_UICharacter; // 0xB8
	private UITutorialIndicatorHandController m_UIHand; // 0xC0
	private const float TextIntervalWithCircle = 85;
	private const float TextIntervalWithCharacter = 50;
	private const int DefaultCircleWidth = 100;
	private const int DefaultCircleThinnerWidth = 98;
	private const int DefaultCircleThinnerEffectWidth = 88;
	private const int DefaultRectWidth = 300;
	private const int DefaultRectHeight = 100;
	private const int SafeAreaBorder = 40;
	private const int OriginalDepth = 29;
	private Dictionary<int, Quaternion> m_ArrowQuaternionDict; // 0xC8
	private Dictionary<int, Vector2> m_ArrowAnchorPixelOffetDict; // 0xD0
	private TutorialSetting m_TutSetting; // 0xD8
	private Transform m_ButtonTrans; // 0xE0
	private UIWidget m_BindWidget; // 0xE8
	private TutorialWidgetVariable m_BindWidgetVariable; // 0xF0
	private EventDelegate m_TmpClickEvent; // 0xF8
	private float m_CachTextWidth; // 0x100
	private AdjacentEdge m_CachAdjacentEdge; // 0x104
	private TutorialUIType m_CachHintType; // 0x108
	private float m_CacheTopOffset; // 0x10C
	private Vector3 m_CacheHintOffset; // 0x110
	private bool m_IsMaskAll; // 0x11C
	private bool m_StopOnPressWithUIEventTrigger; // 0x11D
	private Vector3 m_IndicatorOffset; // 0x120
	private UIRoot m_UIRoot; // 0x130
	private readonly Vector3 HintWithCharacterHintPos; // 0x138
	private readonly Vector3 HandDragUpHintPos; // 0x144
	private bool m_bIsForceComplete; // 0x150
	private UIButton m_ForceExecute; // 0x158
	private uint m_uMaskAllOverTimerActID; // 0x160
	private WaitForEndOfFrame m_waitFrame; // 0x168
	private Coroutine m_coroutine; // 0x170

	// Methods

	// RVA: 0x2B62A08 Offset: 0x2B62A08 VA: 0x2B62A08
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B62AB4 Offset: 0x2B62AB4 VA: 0x2B62AB4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B62F7C Offset: 0x2B62F7C VA: 0x2B62F7C
	private void OnClickMaskBtn() { }

	// RVA: 0x2B63148 Offset: 0x2B63148 VA: 0x2B63148 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2B634A4 Offset: 0x2B634A4 VA: 0x2B634A4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2B5C3F0 Offset: 0x2B5C3F0 VA: 0x2B5C3F0
	public void Reset() { }

	// RVA: 0x2B63B48 Offset: 0x2B63B48 VA: 0x2B63B48
	public void SetIndicatorOffset(Vector3 localOffset) { }

	// RVA: 0x2B63DC4 Offset: 0x2B63DC4 VA: 0x2B63DC4
	private Vector3 GetIndicatorWorldOffset() { }

	// RVA: 0x2B63510 Offset: 0x2B63510 VA: 0x2B63510
	private void ResetChilds() { }

	// RVA: 0x2B5E14C Offset: 0x2B5E14C VA: 0x2B5E14C
	public void ShowTutorialAtPosition(UIButton bindBtn, UIWidget bindWidget, TutorialSetting tutSetting, TutorialWidgetVariable widgetVariable, AdjacentEdge adjacentEdge, Vector3 hintOffsetPos, bool stopOnPressWithUIEventTrigger, bool hideCharacterWithNoBindWidget, ArrowCustomSettings customArrowSettings) { }

	// RVA: 0x2B65744 Offset: 0x2B65744 VA: 0x2B65744
	private void CustomizedPostionByEventType() { }

	// RVA: 0x2B64604 Offset: 0x2B64604 VA: 0x2B64604
	public void SetArrowCustomSettings(GameObject arrowContainer, ArrowCustomSettings settings) { }

	[IDTag(1)]
	// RVA: 0x2B63FA8 Offset: 0x2B63FA8 VA: 0x2B63FA8
	private void SetDepth(TutorialDepthType depthType, int depthOffset = 1) { }

	[IDTag(0)]
	// RVA: 0x2B639D0 Offset: 0x2B639D0 VA: 0x2B639D0
	private void SetDepth(bool abovePopup, int depthOffset = 1) { }

	// RVA: 0x2B60944 Offset: 0x2B60944 VA: 0x2B60944
	public void SetPanelDepth(int depth) { }

	// RVA: 0x2B65AB8 Offset: 0x2B65AB8 VA: 0x2B65AB8
	private bool CheckHintCharacterNeedShow(TutorialUIType hintType) { }

	// RVA: 0x2B64158 Offset: 0x2B64158 VA: 0x2B64158
	private void SetHintCharacterActive(bool active) { }

	// RVA: 0x2B601C8 Offset: 0x2B601C8 VA: 0x2B601C8
	public void UpdatePosition(Transform showTrans, bool changed = true) { }

	// RVA: 0x2B605F4 Offset: 0x2B605F4 VA: 0x2B605F4
	public void UpdateWholePosition(Transform showTrans) { }

	// RVA: 0x2B65B7C Offset: 0x2B65B7C VA: 0x2B65B7C
	private void Update() { }

	// RVA: 0x2B643C8 Offset: 0x2B643C8 VA: 0x2B643C8
	private AdjacentEdge GetAdjacentEdge(Vector3 position) { }

	// RVA: 0x2B64758 Offset: 0x2B64758 VA: 0x2B64758
	private void ArrowRotateAndSetPosForAdjacentEdge(AdjacentEdge adjacentEdge, GameObject arrowContainer) { }

	// RVA: 0x2B65178 Offset: 0x2B65178 VA: 0x2B65178
	private void SetHintTextTransform(float textWidth, AdjacentEdge adjacentEdge, TutorialUIType hintType, float topOffset, Vector3 hintOffsetPos) { }

	// RVA: 0x2B65F9C Offset: 0x2B65F9C VA: 0x2B65F9C
	private void AdjustPosInSafeArea(float leftDelta, float rightDelta, float topDelta, float bottomDelta) { }

	// RVA: 0x2B64B70 Offset: 0x2B64B70 VA: 0x2B64B70
	private void BindCircleAndRectWithTrans(UIWidget sizeWidget, TutorialWidgetVariable widgetVariable) { }

	// RVA: 0x2B648D8 Offset: 0x2B648D8 VA: 0x2B648D8
	private void SetButtonClickEventDelegate(UIButton button) { }

	// RVA: 0x2B63824 Offset: 0x2B63824 VA: 0x2B63824
	private void RemoveButtonClickEventDelegate(Transform buttonTransform) { }

	// RVA: 0x2B66278 Offset: 0x2B66278 VA: 0x2B66278
	private void FinishCurrentTutoOnClick() { }

	// RVA: 0x2B65CD8 Offset: 0x2B65CD8 VA: 0x2B65CD8
	private bool CheckTargetInScreen() { }

	// RVA: 0x2B66328 Offset: 0x2B66328 VA: 0x2B66328
	public void FinishCurrentTutorial() { }

	// RVA: 0x2B5A5FC Offset: 0x2B5A5FC VA: 0x2B5A5FC
	public bool IsForceComplete() { }

	// RVA: 0x2B5F3D4 Offset: 0x2B5F3D4 VA: 0x2B5F3D4
	public void SetForceComplete() { }

	// RVA: 0x2B5A654 Offset: 0x2B5A654 VA: 0x2B5A654
	public void ForceComplete() { }

	// RVA: 0x2B5F430 Offset: 0x2B5F430 VA: 0x2B5F430
	public void OpenMaskAll(UIButton bindBtn) { }

	// RVA: 0x2B62EA0 Offset: 0x2B62EA0 VA: 0x2B62EA0
	public void CloseMaskAll() { }

	// RVA: 0x2B5C91C Offset: 0x2B5C91C VA: 0x2B5C91C
	public void PlayShrinkTwoLine() { }

	// RVA: 0x2B5FD20 Offset: 0x2B5FD20 VA: 0x2B5FD20
	public void DisableShrinkTwoLine() { }

	// RVA: 0x2B5FEA8 Offset: 0x2B5FEA8 VA: 0x2B5FEA8
	public void PlayShrinkOneLine() { }

	// RVA: 0x2B5FDD0 Offset: 0x2B5FDD0 VA: 0x2B5FDD0
	public void DisableShrinkOneLine() { }

	// RVA: 0x2B5FC94 Offset: 0x2B5FC94 VA: 0x2B5FC94
	public void StartTapOnEmptyClose() { }

	[IteratorStateMachine]
	// RVA: 0x2B663E0 Offset: 0x2B663E0 VA: 0x2B663E0
	private IEnumerator OnNextFrame() { }

	// RVA: 0x2B6331C Offset: 0x2B6331C VA: 0x2B6331C
	public void StopTapOnEmptyClose() { }

	// RVA: 0x2B6648C Offset: 0x2B6648C VA: 0x2B6648C
	private void OnClickEmptySpaceClose() { }

	// RVA: 0x2B60D3C Offset: 0x2B60D3C VA: 0x2B60D3C
	public void SetTutorialHandLocalTrans(Vector3 pos, Vector3 scale) { }

	// RVA: 0x2B66650 Offset: 0x2B66650 VA: 0x2B66650
	public void .ctor() { }

	// RVA: 0x2B66930 Offset: 0x2B66930 VA: 0x2B66930
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2B66938 Offset: 0x2B66938 VA: 0x2B66938
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2B66940 Offset: 0x2B66940 VA: 0x2B66940
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OnNextFrame>d__75 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19345
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UITutorialIndicatorController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2B82730 Offset: 0x2B82730 VA: 0x2B82730
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2B8275C Offset: 0x2B8275C VA: 0x2B8275C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2B82760 Offset: 0x2B82760 VA: 0x2B82760 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2B828C0 Offset: 0x2B828C0 VA: 0x2B828C0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2B828C8 Offset: 0x2B828C8 VA: 0x2B828C8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2B82908 Offset: 0x2B82908 VA: 0x2B82908 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
