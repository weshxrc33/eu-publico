// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICommonGuideController : UIBaseController, IEventContext // TypeDefIndex: 20183
{

	// Fields
	private UICommonGuideView m_View; // 0xB0
	private UITutorialIndicatorCharacterController m_UICharacter; // 0xB8
	private UITutorialIndicatorHandTweenController m_UIHand; // 0xC0
	private const float TextIntervalWithCircle = 85;
	private const float TextIntervalWithCharacter = 40;
	private const int DefaultCircleWidth = 100;
	private const int DefaultRectWidth = 300;
	private const int DefaultRectHeight = 100;
	private UIStandardGuideMaskController m_GuideMaskCtrl; // 0xC8
	private Dictionary<int, Quaternion> m_ArrowQuaternionDict; // 0xD0
	private Dictionary<int, Vector2> m_ArrowAnchorPixelOffetDict; // 0xD8
	private CommonGuideSetting m_CommonGuideSetting; // 0xE0
	private Transform m_BindWidgetTrans; // 0xE8
	private UIButton m_BindBtn; // 0xF0
	private UIToggle m_BindToggle; // 0xF8
	private EventDelegate m_TmpClickEvent; // 0x100
	private float m_CachTextWidth; // 0x108
	private float m_CachTextHeight; // 0x10C
	private UIAnchor.Side m_CachAnchorSide; // 0x110
	private TutorialUIType m_CachHintType; // 0x114
	private Action m_CloseAction; // 0x118
	private Action m_FinishAction; // 0x120
	private UIWidget m_BindWidget; // 0x128
	private uint DelayCallId; // 0x130
	private bool m_NeedFollowTarget; // 0x134
	private Vector3 m_IndicatorOffset; // 0x138
	private bool m_HasVirtualTarget; // 0x144
	private Vector3 m_VirtualTargetLocalPosition; // 0x148
	private float m_VirtualTargetRadius; // 0x154

	// Methods

	// RVA: 0x2F83880 Offset: 0x2F83880 VA: 0x2F83880
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F8392C Offset: 0x2F8392C VA: 0x2F8392C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F83F60 Offset: 0x2F83F60 VA: 0x2F83F60 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2F84028 Offset: 0x2F84028 VA: 0x2F84028 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2F840C0 Offset: 0x2F840C0 VA: 0x2F840C0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2F8415C Offset: 0x2F8415C VA: 0x2F8415C
	private void Update() { }

	// RVA: 0x2F83AC0 Offset: 0x2F83AC0 VA: 0x2F83AC0
	public void Reset() { }

	// RVA: 0x2F84790 Offset: 0x2F84790 VA: 0x2F84790
	public void ShowStandaloneArrow(Vector3 localPos, UIAnchor.Side anchorSide) { }

	// RVA: 0x2F84AC8 Offset: 0x2F84AC8 VA: 0x2F84AC8
	public void SetIndicatorOffset(Vector3 localOffset) { }

	// RVA: 0x2F84D40 Offset: 0x2F84D40 VA: 0x2F84D40
	public void SetHintLocalPosition(Vector3 localPosition) { }

	// RVA: 0x2F85388 Offset: 0x2F85388 VA: 0x2F85388
	private Vector3 GetIndicatorWorldOffset() { }

	// RVA: 0x2F8556C Offset: 0x2F8556C VA: 0x2F8556C
	public UIStandardGuideMaskController GetGuideMaskCtrl() { }

	// RVA: 0x2F855C4 Offset: 0x2F855C4 VA: 0x2F855C4
	public void ShowGuideWithMask(UIWidget bindWidget, CommonGuideSetting guideSetting, UIAnchor.Side anchorSide, List<EventDelegate> guideMaskAction, Transform guideMaskContainer, Action onInitAction, Action onCloseAction, bool needClickClose = false, bool useClickRightRegion = false, bool enableSkip = false, Action skipAction) { }

	// RVA: 0x2F86604 Offset: 0x2F86604 VA: 0x2F86604
	public void SetMaskBgAlpha(float alpha) { }

	// RVA: 0x2F8667C Offset: 0x2F8667C VA: 0x2F8667C
	public void DisableMaskClickBtn() { }

	[IDTag(1)]
	// RVA: 0x2F866E4 Offset: 0x2F866E4 VA: 0x2F866E4
	public void ShowGuide(UIWidget bindWidget, CommonGuideSetting guideSetting, UIAnchor.Side anchorSide, bool needFollowTarget = false, Action onInitAction, Action onCloseAction) { }

	[IDTag(2)]
	// RVA: 0x2F8683C Offset: 0x2F8683C VA: 0x2F8683C
	public void ShowGuide(UIToggle bindToogleNotBtn, UIWidget bindWidget, CommonGuideSetting guideSetting, UIAnchor.Side anchorSide, bool needFollowTarget = false, Action onInitAction, Action onCloseAction) { }

	[IDTag(0)]
	// RVA: 0x2F869B0 Offset: 0x2F869B0 VA: 0x2F869B0
	public void ShowGuide(UIButton bindBtn, UIWidget bindWidget, CommonGuideSetting guideSetting, UIAnchor.Side anchorSide, bool needFollowTarget = false, Action onInitAction, Action onCloseAction) { }

	// RVA: 0x2F86B1C Offset: 0x2F86B1C VA: 0x2F86B1C
	public void ShowGuideAtLocalPosition(Vector3 localPosition, float radius, CommonGuideSetting guideSetting, UIAnchor.Side anchorSide, Action onInitAction, Action onCloseAction) { }

	// RVA: 0x2F86C90 Offset: 0x2F86C90 VA: 0x2F86C90
	public void SetOnCloseCallback(Action callback) { }

	// RVA: 0x2F86CF8 Offset: 0x2F86CF8 VA: 0x2F86CF8
	public void SetOnFinishCallback(Action callback) { }

	// RVA: 0x2F858B0 Offset: 0x2F858B0 VA: 0x2F858B0
	private void InitGuideView(UIWidget bindWidget, CommonGuideSetting guideSetting, UIAnchor.Side anchorSide, bool needFollowTarget = false, Action onInitAction, Action OnCloseAction) { }

	// RVA: 0x2F8840C Offset: 0x2F8840C VA: 0x2F8840C
	public UIWidget GetClickWidget() { }

	// RVA: 0x2F8846C Offset: 0x2F8846C VA: 0x2F8846C
	public void UpdateDepth(int newDepth) { }

	// RVA: 0x2F88514 Offset: 0x2F88514 VA: 0x2F88514
	public void UpdateGuideMaskDepth(int newDepth) { }

	// RVA: 0x2F88688 Offset: 0x2F88688 VA: 0x2F88688
	private bool CheckHintCharacterNeedShow(TutorialUIType hintType) { }

	// RVA: 0x2F86FC4 Offset: 0x2F86FC4 VA: 0x2F86FC4
	private void SetHintCharacterActive(bool active, bool isKelly = true) { }

	// RVA: 0x2F872E0 Offset: 0x2F872E0 VA: 0x2F872E0
	private void ArrowRotateByDirection(UIAnchor.Side anchorSide) { }

	// RVA: 0x2F84274 Offset: 0x2F84274 VA: 0x2F84274
	private void UpdatePosition(Transform showTrans) { }

	// RVA: 0x2F87DA8 Offset: 0x2F87DA8 VA: 0x2F87DA8
	private void SetHintTextTransform(float textHeight, float textWidth, UIAnchor.Side anchorSide, TutorialUIType hintType) { }

	// RVA: 0x2F84FF0 Offset: 0x2F84FF0 VA: 0x2F84FF0
	private void KeepHintInScreen(float textWidth) { }

	// RVA: 0x2F877EC Offset: 0x2F877EC VA: 0x2F877EC
	private void BindCircleAndRectWithTrans(UIButton button, UIToggle bindToggleNotBtn, UIWidget sizeWidget) { }

	// RVA: 0x2F87480 Offset: 0x2F87480 VA: 0x2F87480
	private void BindCircleAndRectWithVirtualTarget() { }

	// RVA: 0x2F86E24 Offset: 0x2F86E24 VA: 0x2F86E24
	private void SetGuideElementsLocalPosition(Vector3 localPosition) { }

	// RVA: 0x2F846E8 Offset: 0x2F846E8 VA: 0x2F846E8
	private void ClearVirtualTarget() { }

	// RVA: 0x2F8874C Offset: 0x2F8874C VA: 0x2F8874C
	private void SetButtonClickEventDelegate(UIButton button, UIToggle bindToggleNotBtn) { }

	// RVA: 0x2F8447C Offset: 0x2F8447C VA: 0x2F8447C
	private void RemoveButtonClickEventDelegate(UIButton bindBtn, UIToggle bindToggle) { }

	// RVA: 0x2F88A28 Offset: 0x2F88A28 VA: 0x2F88A28
	private void Finish() { }

	// RVA: 0x2F88AAC Offset: 0x2F88AAC VA: 0x2F88AAC
	public void .ctor() { }

	// RVA: 0x2F88E64 Offset: 0x2F88E64 VA: 0x2F88E64
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F88E6C Offset: 0x2F88E6C VA: 0x2F88E6C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2F88E74 Offset: 0x2F88E74 VA: 0x2F88E74
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2F88E7C Offset: 0x2F88E7C VA: 0x2F88E7C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
