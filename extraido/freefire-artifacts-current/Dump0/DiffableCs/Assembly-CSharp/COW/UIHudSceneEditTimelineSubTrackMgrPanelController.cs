// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSceneEditTimelineSubTrackMgrPanelController : UIPopupWindowController // TypeDefIndex: 18654
{

	// Fields
	private UIHudSceneEditTimelineSubTrackMgrPanelView m_View; // 0xF0
	private List<UIHudSceneEditTimelineSubTrackItemController> m_SubTrackProps; // 0xF8
	private List<UIHudSceneEditTimelineSubTrackMgrPanelController.SubTrackInfo> m_subTrackInfos; // 0x100

	// Methods

	// RVA: 0x2854420 Offset: 0x2854420 VA: 0x2854420
	public static ResourceID GetResourceID() { }

	// RVA: 0x28544CC Offset: 0x28544CC VA: 0x28544CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2854700 Offset: 0x2854700 VA: 0x2854700 Slot: 39
	public override void Show() { }

	// RVA: 0x2854788 Offset: 0x2854788 VA: 0x2854788 Slot: 40
	public override void Hide() { }

	// RVA: 0x2854810 Offset: 0x2854810 VA: 0x2854810 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x2854870 Offset: 0x2854870 VA: 0x2854870 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x28548D4 Offset: 0x28548D4 VA: 0x28548D4
	public void SetDepth(int depth) { }

	// RVA: 0x285496C Offset: 0x285496C VA: 0x285496C
	public void SetViewData(GAEAOKPPCHL trackType, SceneEditObjectBase editObject) { }

	// RVA: 0x2855494 Offset: 0x2855494 VA: 0x2855494
	private void OnClickCloseHandler() { }

	// RVA: 0x2854F00 Offset: 0x2854F00 VA: 0x2854F00
	public void RefreshSubTrack() { }

	// RVA: 0x2855508 Offset: 0x2855508 VA: 0x2855508
	public void .ctor() { }

	// RVA: 0x2855594 Offset: 0x2855594 VA: 0x2855594
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x285559C Offset: 0x285559C VA: 0x285559C
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x28555A4 Offset: 0x28555A4 VA: 0x28555A4
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x28555AC Offset: 0x28555AC VA: 0x28555AC
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x28555B4 Offset: 0x28555B4 VA: 0x28555B4
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SubTrackInfo // TypeDefIndex: 18653
{

	// Fields
	public GAEAOKPPCHL trackType; // 0x10
	public string trackName; // 0x18
	public long PropID; // 0x20
	public string trackValue; // 0x28
	public List<UIHudSceneEditTimelineSubTrackMgrPanelController.SubTrackInfo> childTracks; // 0x30

	// Methods

	// RVA: 0x2854E40 Offset: 0x2854E40 VA: 0x2854E40
	public void .ctor() { }
}
