// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSceneEditTimelineSubTrackItemController : UIBaseController // TypeDefIndex: 18652
{

	// Fields
	private UIHudSceneEditTimelineSubTrackItemView m_View; // 0xB0
	private UIHudSceneEditTimelineSubTrackMgrPanelController.SubTrackInfo m_subTrackInfo; // 0xB8
	private List<UIHudSceneEditTimelineSubTrackItemController> m_ChildTrackProps; // 0xC0
	private bool m_IsExpand; // 0xC8
	private Vector3 m_defaultPos; // 0xCC
	private int m_defaultFrameWidth; // 0xD8

	// Methods

	// RVA: 0x2852964 Offset: 0x2852964 VA: 0x2852964
	public static ResourceID GetResourceID() { }

	// RVA: 0x2852A10 Offset: 0x2852A10 VA: 0x2852A10 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2852D8C Offset: 0x2852D8C VA: 0x2852D8C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2852DF0 Offset: 0x2852DF0 VA: 0x2852DF0
	public void SetViewData(UIHudSceneEditTimelineSubTrackMgrPanelController.SubTrackInfo subTrackInfo) { }

	// RVA: 0x285376C Offset: 0x285376C VA: 0x285376C
	public void SetShowStyle(bool expand) { }

	// RVA: 0x2853998 Offset: 0x2853998 VA: 0x2853998
	private void OnClickAddSubTrackHandler() { }

	// RVA: 0x2853D38 Offset: 0x2853D38 VA: 0x2853D38
	private void OnClickRemoveSubTrackHandler() { }

	// RVA: 0x28540BC Offset: 0x28540BC VA: 0x28540BC
	private void OnArrowClick() { }

	// RVA: 0x285434C Offset: 0x285434C VA: 0x285434C
	public void .ctor() { }

	// RVA: 0x2854410 Offset: 0x2854410 VA: 0x2854410
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2854418 Offset: 0x2854418 VA: 0x2854418
	public void <>iFixBaseProxy_OnUIDestory() { }
}
