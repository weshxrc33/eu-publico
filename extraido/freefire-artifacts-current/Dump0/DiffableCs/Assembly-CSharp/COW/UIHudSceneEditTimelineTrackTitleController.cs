// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSceneEditTimelineTrackTitleController : UIBaseController // TypeDefIndex: 18662
{

	// Fields
	private UIHudSceneEditTimelineTrackTitleView m_View; // 0xB0
	private bool m_IsExpand; // 0xB8
	private List<UIHudSceneEditTimelineTrackTitleController> m_ChildrenCtrls; // 0xC0
	private UGCTimelineEditorTrackBaseWarp m_CurrTrack; // 0xC8

	// Methods

	// RVA: 0x285DCF0 Offset: 0x285DCF0 VA: 0x285DCF0
	public static ResourceID GetResourceID() { }

	// RVA: 0x285DD9C Offset: 0x285DD9C VA: 0x285DD9C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x285E338 Offset: 0x285E338 VA: 0x285E338 Slot: 28
	protected override void OnUIOpen() { }

	[IDTag(3)]
	// RVA: 0x285E4D8 Offset: 0x285E4D8 VA: 0x285E4D8
	private void OnRefreshWarningIconHandler(UiHudSceneeditTimelineAddKeyFrameContext ctx) { }

	[IDTag(4)]
	// RVA: 0x285E5C4 Offset: 0x285E5C4 VA: 0x285E5C4
	private void OnRefreshWarningIconHandler(UGCTimelineEditorTrackBaseWarp ctx) { }

	[IDTag(2)]
	// RVA: 0x285E6B0 Offset: 0x285E6B0 VA: 0x285E6B0
	private void OnRefreshWarningIconHandler(UiHudSceneeditTimelineDragClipTrackContext ctx) { }

	[IDTag(0)]
	// RVA: 0x285E79C Offset: 0x285E79C VA: 0x285E79C
	private void OnRefreshWarningIconHandler(UiHudSceneeditTimelineKeyframeValueUpdateContext ctx) { }

	[IDTag(1)]
	// RVA: 0x285E888 Offset: 0x285E888 VA: 0x285E888
	private void OnRefreshWarningIconHandler(UiHudSceneeditTimelineOnpressClipTrackContext ctx) { }

	// RVA: 0x285E974 Offset: 0x285E974 VA: 0x285E974 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x285E9D8 Offset: 0x285E9D8 VA: 0x285E9D8 Slot: 40
	public override void Hide() { }

	// RVA: 0x285EA4C Offset: 0x285EA4C VA: 0x285EA4C
	public void SetTrackData(UGCTimelineEditorTrackBaseWarp currTrack) { }

	// RVA: 0x285F314 Offset: 0x285F314 VA: 0x285F314
	private void OnClickChangeNameHandler() { }

	// RVA: 0x285F5B0 Offset: 0x285F5B0 VA: 0x285F5B0
	private void OnClickWarningTipHandler() { }

	// RVA: 0x285F62C Offset: 0x285F62C VA: 0x285F62C
	private void OnClickArrowHandler() { }

	// RVA: 0x285ECBC Offset: 0x285ECBC VA: 0x285ECBC
	private Quaternion GetArrowRotation() { }

	// RVA: 0x285F804 Offset: 0x285F804 VA: 0x285F804
	public void SetSelectTrack(UGCTimelineEditorTrackBaseWarp trackWarp) { }

	// RVA: 0x285ED48 Offset: 0x285ED48 VA: 0x285ED48
	public void RefreshSubTrack() { }

	// RVA: 0x285F9A4 Offset: 0x285F9A4 VA: 0x285F9A4
	public void SetExpandSubTrack(bool expand) { }

	// RVA: 0x285FAB4 Offset: 0x285FAB4 VA: 0x285FAB4
	public void .ctor() { }

	// RVA: 0x285FB3C Offset: 0x285FB3C VA: 0x285FB3C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x285FB44 Offset: 0x285FB44 VA: 0x285FB44
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x285FB4C Offset: 0x285FB4C VA: 0x285FB4C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x285FB54 Offset: 0x285FB54 VA: 0x285FB54
	public void <>iFixBaseProxy_Hide() { }
}
