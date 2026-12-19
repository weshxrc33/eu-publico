// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSceneEditTimelineTrackController : UIBaseController // TypeDefIndex: 18661
{

	// Fields
	private UIHudSceneEditTimelineTrackView m_View; // 0xB0
	private UGCTimelineEditorTrackBaseWarp m_TrackBaseWarp; // 0xB8
	private float m_TickInterval; // 0xC0
	private UIHudSceneEditTimelineTrackController.KeyBasePool m_KeyPools; // 0xC8
	private Action<UGCTimelineEditorTrackBaseWarp, UGCTimelineEditorKeyBase> m_action; // 0xD0
	private List<UIHudSceneEditTimelineTrackController> m_ChildrenCtrls; // 0xD8
	private bool m_IsExpand; // 0xE0
	private List<UGCTimelineEditorKeyBase> m_linkKeyFrame; // 0xE8

	// Properties
	public UGCTimelineEditorTrackBaseWarp CurrTrack { get; }

	// Methods

	// RVA: 0x28555BC Offset: 0x28555BC VA: 0x28555BC
	public UGCTimelineEditorTrackBaseWarp get_CurrTrack() { }

	// RVA: 0x285561C Offset: 0x285561C VA: 0x285561C
	public static ResourceID GetResourceID() { }

	// RVA: 0x28556C8 Offset: 0x28556C8 VA: 0x28556C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2855B98 Offset: 0x2855B98 VA: 0x2855B98 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2855BFC Offset: 0x2855BFC VA: 0x2855BFC Slot: 40
	public override void Hide() { }

	// RVA: 0x2855C70 Offset: 0x2855C70 VA: 0x2855C70 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2855DF4 Offset: 0x2855DF4 VA: 0x2855DF4
	private void OnClickBackHandler() { }

	// RVA: 0x2855F24 Offset: 0x2855F24 VA: 0x2855F24
	private void OnRefreshKeyFrameValueHandler(UiHudSceneeditTimelineKeyframeValueUpdateContext data) { }

	// RVA: 0x2856474 Offset: 0x2856474 VA: 0x2856474
	public void RefreshClipsWarning() { }

	// RVA: 0x28568AC Offset: 0x28568AC VA: 0x28568AC
	public void RefreshData() { }

	// RVA: 0x28576CC Offset: 0x28576CC VA: 0x28576CC
	public void CheckSelectKeyFrame(float time) { }

	// RVA: 0x2857BAC Offset: 0x2857BAC VA: 0x2857BAC
	private void OnPressSideClip(UGCTimelineDragClipSideBar.SiderBarDire dire, UIHudSceneEditTimelineTrackController.KeyClip keyClip, bool isPress) { }

	// RVA: 0x2858254 Offset: 0x2858254 VA: 0x2858254
	private void OnDraggingSideClip(UGCTimelineDragClipSideBar.SiderBarDire dire, UIHudSceneEditTimelineTrackController.KeyClip keyClip) { }

	// RVA: 0x2858728 Offset: 0x2858728 VA: 0x2858728
	private void OnPressKeyFrame(UIHudSceneEditTimelineTrackController.Keyframe keyframe, bool isPress) { }

	// RVA: 0x2858EAC Offset: 0x2858EAC VA: 0x2858EAC
	private void OnPressClip(UIHudSceneEditTimelineTrackController.KeyClip keyClip, bool isPress) { }

	// RVA: 0x285926C Offset: 0x285926C VA: 0x285926C
	private void OnDraggingKeyFrame(UIHudSceneEditTimelineTrackController.Keyframe keyframe) { }

	// RVA: 0x2859630 Offset: 0x2859630 VA: 0x2859630
	private void OnDraggingClip(UIHudSceneEditTimelineTrackController.KeyClip keyClip) { }

	// RVA: 0x285713C Offset: 0x285713C VA: 0x285713C
	public void RefreshSubTrack() { }

	// RVA: 0x2855CEC Offset: 0x2855CEC VA: 0x2855CEC
	private void OnRecordStateHandler(bool data) { }

	// RVA: 0x2859B68 Offset: 0x2859B68 VA: 0x2859B68
	public void RefreshBestTickInterval(float tickInterval) { }

	// RVA: 0x2859D10 Offset: 0x2859D10 VA: 0x2859D10
	private void OnClickKeyFrame(UGCTimelineEditorKeyBase keyFrameData) { }

	// RVA: 0x2859CA0 Offset: 0x2859CA0 VA: 0x2859CA0
	public void SetUICallback(Action<UGCTimelineEditorTrackBaseWarp, UGCTimelineEditorKeyBase> action) { }

	// RVA: 0x285798C Offset: 0x285798C VA: 0x285798C
	private void SetSelectKeyFrame(UGCTimelineEditorKeyBase keyFrameData) { }

	// RVA: 0x2859AF0 Offset: 0x2859AF0 VA: 0x2859AF0
	public void SetTrackData(UGCTimelineEditorTrackBaseWarp currTrack) { }

	// RVA: 0x28580F4 Offset: 0x28580F4 VA: 0x28580F4
	private float PixelToTime(float pixelX) { }

	// RVA: 0x285630C Offset: 0x285630C VA: 0x285630C
	private Vector3 GetKeyFramePostion(float startTime) { }

	// RVA: 0x2859D9C Offset: 0x2859D9C VA: 0x2859D9C
	public void SetExpandSubTrack(bool expand) { }

	// RVA: 0x28527BC Offset: 0x28527BC VA: 0x28527BC
	public UIHudSceneEditTimelineTrackController GetControllerByTrack(UGCTimelineEditorTrackBaseWarp trackWarp) { }

	// RVA: 0x2859E08 Offset: 0x2859E08 VA: 0x2859E08
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2859EC0 Offset: 0x2859EC0 VA: 0x2859EC0
	private UIHudSceneEditTimelineTrackController.KeyClip <RefreshData>b__21_1() { }

	[CompilerGenerated]
	// RVA: 0x285AC1C Offset: 0x285AC1C VA: 0x285AC1C
	private UIHudSceneEditTimelineTrackController.Keyframe <RefreshData>b__21_0() { }

	// RVA: 0x285B164 Offset: 0x285B164 VA: 0x285B164
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x285B16C Offset: 0x285B16C VA: 0x285B16C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x285B174 Offset: 0x285B174 VA: 0x285B174
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x285B17C Offset: 0x285B17C VA: 0x285B17C
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[DefaultMember("Item")]
private class KeyBasePool // TypeDefIndex: 18655
{

	// Fields
	private List<UIHudSceneEditTimelineTrackController.KeyBase> pool; // 0x10

	// Properties
	public int Count { get; }
	public UIHudSceneEditTimelineTrackController.KeyBase Item { get; }

	// Methods

	// RVA: 0x28563EC Offset: 0x28563EC VA: 0x28563EC
	public int get_Count() { }

	// RVA: 0x28561FC Offset: 0x28561FC VA: 0x28561FC
	public UIHudSceneEditTimelineTrackController.KeyBase get_Item(int index) { }

	// RVA: -1 Offset: -1
	public T GetOrCreate<T>(Func<T> creator) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7A035B0 Offset: 0x7A035B0 VA: 0x7A035B0
	|-UIHudSceneEditTimelineTrackController.KeyBasePool.GetOrCreate<object>
	*/

	// RVA: 0x2856DC4 Offset: 0x2856DC4 VA: 0x2856DC4
	public void DeactivateAll() { }

	// RVA: 0x2855B0C Offset: 0x2855B0C VA: 0x2855B0C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public abstract class KeyBase // TypeDefIndex: 18656
{

	// Fields
	[CompilerGenerated]
	private GameObject <gameObject>k__BackingField; // 0x10
	[CompilerGenerated]
	private UGCTimelineEditorKeyBase <frameData>k__BackingField; // 0x18
	protected UILongPress m_clipBackBtn; // 0x20
	protected UGCTimelineDragClip m_dragObject; // 0x28
	protected UIDragScrollView m_dragScrollView; // 0x30
	public Action<UGCTimelineEditorKeyBase> OnClickKeyAction; // 0x38

	// Properties
	public GameObject gameObject { get; set; }
	public UGCTimelineEditorKeyBase frameData { get; set; }
	public bool Active { get; }
	public abstract Vector3 LocalPos { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x285B1C4 Offset: 0x285B1C4 VA: 0x285B1C4
	public GameObject get_gameObject() { }

	[CompilerGenerated]
	// RVA: 0x285B1CC Offset: 0x285B1CC VA: 0x285B1CC
	private void set_gameObject(GameObject value) { }

	[CompilerGenerated]
	// RVA: 0x285B1D4 Offset: 0x285B1D4 VA: 0x285B1D4
	public UGCTimelineEditorKeyBase get_frameData() { }

	[CompilerGenerated]
	// RVA: 0x285B1DC Offset: 0x285B1DC VA: 0x285B1DC
	private void set_frameData(UGCTimelineEditorKeyBase value) { }

	// RVA: 0x28562A4 Offset: 0x28562A4 VA: 0x28562A4
	public bool get_Active() { }

	//  Slot: 4
	public abstract Vector3 get_LocalPos();

	//  Slot: 5
	public abstract void set_LocalPos(Vector3 value);

	// RVA: 0x285B1E4 Offset: 0x285B1E4 VA: 0x285B1E4
	public void .ctor(GameObject gameObject) { }

	// RVA: 0x285B218 Offset: 0x285B218 VA: 0x285B218 Slot: 6
	public virtual void Bind(UGCTimelineEditorKeyBase data) { }

	// RVA: 0x2857048 Offset: 0x2857048 VA: 0x2857048
	public void SetActive(bool active) { }

	// RVA: 0x285B288 Offset: 0x285B288 VA: 0x285B288 Slot: 7
	public virtual void Release() { }

	// RVA: 0x285B2E4 Offset: 0x285B2E4 VA: 0x285B2E4 Slot: 8
	public virtual void SetSelected(bool value) { }

	// RVA: -1 Offset: -1
	public T GetComponentSafe<T>(GameObject go, string nodeName) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7A033D0 Offset: 0x7A033D0 VA: 0x7A033D0
	|-UIHudSceneEditTimelineTrackController.KeyBase.GetComponentSafe<object>
	*/

	//  Slot: 9
	public abstract void LockPosition(float deltaX);

	//  Slot: 10
	public abstract void Refresh();
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Keyframe : UIHudSceneEditTimelineTrackController.KeyBase // TypeDefIndex: 18657
{

	// Fields
	private Transform m_selectedIcon; // 0x40
	private Transform m_normalIcon; // 0x48
	public Action<UIHudSceneEditTimelineTrackController.Keyframe, bool> OnPressKeyAction; // 0x50
	public Action<UIHudSceneEditTimelineTrackController.Keyframe> OnDraggingAction; // 0x58
	[CompilerGenerated]
	private float <lastPosX>k__BackingField; // 0x60
	private UIButton m_keyBtn; // 0x68

	// Properties
	public float lastPosX { get; set; }
	public float currentPosX { get; }
	public override Vector3 LocalPos { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x285B348 Offset: 0x285B348 VA: 0x285B348
	public float get_lastPosX() { }

	[CompilerGenerated]
	// RVA: 0x285B350 Offset: 0x285B350 VA: 0x285B350
	private void set_lastPosX(float value) { }

	// RVA: 0x2858E3C Offset: 0x2858E3C VA: 0x2858E3C
	public float get_currentPosX() { }

	// RVA: 0x285B358 Offset: 0x285B358 VA: 0x285B358 Slot: 4
	public override Vector3 get_LocalPos() { }

	// RVA: 0x285B3CC Offset: 0x285B3CC VA: 0x285B3CC Slot: 5
	public override void set_LocalPos(Vector3 value) { }

	// RVA: 0x285AE24 Offset: 0x285AE24 VA: 0x285AE24
	public void .ctor(GameObject gameObject) { }

	// RVA: 0x285B47C Offset: 0x285B47C VA: 0x285B47C
	private void OnLongPressHandler(bool isPress) { }

	// RVA: 0x285B6B0 Offset: 0x285B6B0 VA: 0x285B6B0
	private void OnDraggingKeyframe() { }

	// RVA: 0x285B730 Offset: 0x285B730 VA: 0x285B730 Slot: 8
	public override void SetSelected(bool value) { }

	// RVA: 0x285B89C Offset: 0x285B89C VA: 0x285B89C Slot: 9
	public override void LockPosition(float deltaX) { }

	// RVA: 0x285B924 Offset: 0x285B924 VA: 0x285B924
	protected void OnClickKeyFrame() { }

	// RVA: 0x285B9A4 Offset: 0x285B9A4 VA: 0x285B9A4 Slot: 10
	public override void Refresh() { }

	// RVA: 0x285BA00 Offset: 0x285BA00 VA: 0x285BA00
	public void <>iFixBaseProxy_SetSelected(bool P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class KeyClip : UIHudSceneEditTimelineTrackController.KeyBase // TypeDefIndex: 18660
{

	// Fields
	private UIWidget m_clipBack; // 0x40
	private UIWidget m_clipLeftSide; // 0x48
	private UIWidget m_clipRightSide; // 0x50
	private UISprite m_clipColor; // 0x58
	private UILabel m_clipTitle; // 0x60
	private UILabel m_loopTxt; // 0x68
	private UISprite m_loopBG; // 0x70
	private UIColor m_bgColor; // 0x78
	private UIButton m_clipLeftSideBtn; // 0x80
	private UIButton m_clipRightSideBtn; // 0x88
	private UISprite m_clipLeftSideBG; // 0x90
	private UISprite m_clipRightSideBG; // 0x98
	private UGCTimelineDragClipSideBar m_clipLeftSideDrag; // 0xA0
	private UGCTimelineDragClipSideBar m_clipRightSideDrag; // 0xA8
	private UIButton m_clipBtn; // 0xB0
	private UISprite m_WarnIcon; // 0xB8
	private UIButton m_BtnWarn; // 0xC0
	private Color m_color; // 0xC8
	private static Color ClipErrorColor; // 0x0
	private uint m_DelayRefreshId; // 0xD8
	public Action<UIHudSceneEditTimelineTrackController.KeyClip, bool> OnPressClipAction; // 0xE0
	public Action<UIHudSceneEditTimelineTrackController.KeyClip> OnDraggingAction; // 0xE8
	private List<UIWidget> uIWidgets; // 0xF0
	public Action<UGCTimelineDragClipSideBar.SiderBarDire, UIHudSceneEditTimelineTrackController.KeyClip> OnDragSideBarAction; // 0xF8
	public Action<UGCTimelineDragClipSideBar.SiderBarDire, UIHudSceneEditTimelineTrackController.KeyClip, bool> OnPressSideBarAction; // 0x100
	private UIHudSceneEditTimelineTrackController.KeyClip.DragType m_dragType; // 0x108
	[CompilerGenerated]
	private float <lastLeftPos>k__BackingField; // 0x10C
	[CompilerGenerated]
	private float <lastRightPos>k__BackingField; // 0x110
	private bool m_isDepthIncreased; // 0x114
	private List<int> m_originalDepths; // 0x118

	// Properties
	public override Vector3 LocalPos { get; set; }
	public float leftSidePos { get; }
	public float rightSidePos { get; }
	public float lastLeftPos { get; set; }
	public float lastRightPos { get; set; }

	// Methods

	// RVA: 0x285BA64 Offset: 0x285BA64 VA: 0x285BA64 Slot: 4
	public override Vector3 get_LocalPos() { }

	// RVA: 0x285BAD8 Offset: 0x285BAD8 VA: 0x285BAD8 Slot: 5
	public override void set_LocalPos(Vector3 value) { }

	// RVA: 0x2858018 Offset: 0x2858018 VA: 0x2858018
	public float get_leftSidePos() { }

	// RVA: 0x2858178 Offset: 0x2858178 VA: 0x2858178
	public float get_rightSidePos() { }

	[CompilerGenerated]
	// RVA: 0x285BD18 Offset: 0x285BD18 VA: 0x285BD18
	public float get_lastLeftPos() { }

	[CompilerGenerated]
	// RVA: 0x285BD20 Offset: 0x285BD20 VA: 0x285BD20
	private void set_lastLeftPos(float value) { }

	[CompilerGenerated]
	// RVA: 0x285BD28 Offset: 0x285BD28 VA: 0x285BD28
	public float get_lastRightPos() { }

	[CompilerGenerated]
	// RVA: 0x285BD30 Offset: 0x285BD30 VA: 0x285BD30
	private void set_lastRightPos(float value) { }

	// RVA: 0x285BD38 Offset: 0x285BD38 VA: 0x285BD38 Slot: 9
	public override void LockPosition(float deltaX) { }

	// RVA: 0x285BE1C Offset: 0x285BE1C VA: 0x285BE1C Slot: 7
	public override void Release() { }

	// RVA: 0x285A178 Offset: 0x285A178 VA: 0x285A178
	public void .ctor(GameObject gameObject) { }

	// RVA: 0x285BFF0 Offset: 0x285BFF0 VA: 0x285BFF0
	private void OnDraggingClip() { }

	// RVA: 0x285C130 Offset: 0x285C130 VA: 0x285C130
	private void OnPressLeftSideBar(bool isPress) { }

	// RVA: 0x285C270 Offset: 0x285C270 VA: 0x285C270
	private void OnPressRightSideBar(bool isPress) { }

	// RVA: 0x285C3B0 Offset: 0x285C3B0 VA: 0x285C3B0
	private void OnDraggingLeftClipSide() { }

	// RVA: 0x285C434 Offset: 0x285C434 VA: 0x285C434
	private void OnDraggingRightClipSide() { }

	// RVA: 0x285C4B8 Offset: 0x285C4B8 VA: 0x285C4B8
	private void OnClickWarningTipHandler() { }

	// RVA: 0x285C544 Offset: 0x285C544 VA: 0x285C544
	private void OnClickClipHandler() { }

	// RVA: 0x285C638 Offset: 0x285C638 VA: 0x285C638
	private void OnLongPressHandler(bool isPress) { }

	// RVA: 0x285CAC4 Offset: 0x285CAC4 VA: 0x285CAC4 Slot: 8
	public override void SetSelected(bool value) { }

	// RVA: 0x285D2DC Offset: 0x285D2DC VA: 0x285D2DC Slot: 6
	public override void Bind(UGCTimelineEditorKeyBase keyframe) { }

	// RVA: 0x2856F60 Offset: 0x2856F60 VA: 0x2856F60
	public void SetClipColor(GAEAOKPPCHL trackType) { }

	// RVA: 0x285D13C Offset: 0x285D13C VA: 0x285D13C
	private void RefreshClipLoopType(UGCTimelineEditorDefine.ClipLoopType loopType) { }

	// RVA: 0x285667C Offset: 0x285667C VA: 0x285667C
	public void RefreshClipWarningState() { }

	// RVA: 0x285D3AC Offset: 0x285D3AC VA: 0x285D3AC Slot: 10
	public override void Refresh() { }

	// RVA: 0x285CEF0 Offset: 0x285CEF0 VA: 0x285CEF0
	private Vector3 GetLoopBackPos(UGCTimelineEditorKeyClip keyFrame, bool visible) { }

	// RVA: 0x285BBA8 Offset: 0x285BBA8 VA: 0x285BBA8
	private void RefreshSide(Vector3 value) { }

	// RVA: 0x2857E74 Offset: 0x2857E74 VA: 0x2857E74
	public void RevertSide(UGCTimelineDragClipSideBar.SiderBarDire dire) { }

	// RVA: 0x2859164 Offset: 0x2859164 VA: 0x2859164
	public void RevertPos() { }

	// RVA: 0x285C8E8 Offset: 0x285C8E8 VA: 0x285C8E8
	public void SetHigherDepth(bool isPress) { }

	// RVA: 0x285D894 Offset: 0x285D894 VA: 0x285D894
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x285D8E8 Offset: 0x285D8E8 VA: 0x285D8E8
	private void <RefreshClipWarningState>b__58_0() { }

	// RVA: 0x285DB18 Offset: 0x285DB18 VA: 0x285DB18
	public void <>iFixBaseProxy_Release() { }

	// RVA: 0x285DB74 Offset: 0x285DB74 VA: 0x285DB74
	public void <>iFixBaseProxy_SetSelected(bool P0) { }

	// RVA: 0x285DBD8 Offset: 0x285DBD8 VA: 0x285DBD8
	public void <>iFixBaseProxy_Bind(UGCTimelineEditorKeyBase P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum DragType // TypeDefIndex: 18658
{

	// Fields
	public int value__; // 0x0
	public const UIHudSceneEditTimelineTrackController.KeyClip.DragType None = 0;
	public const UIHudSceneEditTimelineTrackController.KeyClip.DragType Clip = 1;
	public const UIHudSceneEditTimelineTrackController.KeyClip.DragType LeftSideBar = 2;
	public const UIHudSceneEditTimelineTrackController.KeyClip.DragType RightSideBar = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18659
{

	// Fields
	public static readonly UIHudSceneEditTimelineTrackController.KeyClip.<>c <>9; // 0x0
	public static Comparison<UIWidget> <>9__45_0; // 0x8

	// Methods

	// RVA: 0x285DC48 Offset: 0x285DC48 VA: 0x285DC48
	private static void .cctor() { }

	// RVA: 0x285DCAC Offset: 0x285DCAC VA: 0x285DCAC
	public void .ctor() { }

	// RVA: 0x285DCB4 Offset: 0x285DCB4 VA: 0x285DCB4
	internal int <.ctor>b__45_0(UIWidget a, UIWidget b) { }
}
