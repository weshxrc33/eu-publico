// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudBlockEditCustomEventWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 13873
{

	// Fields
	private UIHudBlockEditCustomEventWndView m_View; // 0xF0
	private UIModelUGCCustomEventEdit m_Model; // 0xF8
	private bool m_Inited; // 0x100
	private Color m_ParamListEmptyLabelColor; // 0x104
	private List<UIHudBlockEditCustomEventWndEventItemController> m_EventItemControllers; // 0x118
	private List<UIHudBlockEditCustomEventWndParamItemController> m_ParamItemControllers; // 0x120
	private Dictionary<Transform, Transform> m_PopupRootTransformOriginalParentDic; // 0x128

	// Properties
	public int PopupRootDepth { get; }

	// Methods

	// RVA: 0x6C762CC Offset: 0x6C762CC VA: 0x6C762CC
	public static ResourceID GetResourceID() { }

	// RVA: 0x6C76378 Offset: 0x6C76378 VA: 0x6C76378 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x6C76690 Offset: 0x6C76690 VA: 0x6C76690 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x6C77098 Offset: 0x6C77098 VA: 0x6C77098
	private void OnBtnLeave() { }

	// RVA: 0x6C77474 Offset: 0x6C77474 VA: 0x6C77474 Slot: 79
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x6C774F8 Offset: 0x6C774F8 VA: 0x6C774F8 Slot: 78
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x6C77B84 Offset: 0x6C77B84 VA: 0x6C77B84
	private void OnBtnNewEvent() { }

	// RVA: 0x6C776E0 Offset: 0x6C776E0 VA: 0x6C776E0
	private void OnSelectEventChanged() { }

	// RVA: 0x6C76DDC Offset: 0x6C76DDC VA: 0x6C76DDC
	private void RefreshSelectedEvent() { }

	// RVA: 0x6C76A9C Offset: 0x6C76A9C VA: 0x6C76A9C
	private void RefreshEventList() { }

	// RVA: 0x6C76F58 Offset: 0x6C76F58 VA: 0x6C76F58
	private void RefreshEventInspector() { }

	// RVA: 0x6C767D0 Offset: 0x6C767D0 VA: 0x6C767D0
	private void OnInitEventName() { }

	// RVA: 0x6C77EC8 Offset: 0x6C77EC8 VA: 0x6C77EC8
	private void OnRefreshEventName() { }

	// RVA: 0x6C768CC Offset: 0x6C768CC VA: 0x6C768CC
	private void OnInitParamList() { }

	// RVA: 0x6C77740 Offset: 0x6C77740 VA: 0x6C77740
	private void OnRefreshParamList() { }

	// RVA: 0x6C78330 Offset: 0x6C78330 VA: 0x6C78330
	public int get_PopupRootDepth() { }

	// RVA: 0x6C769C8 Offset: 0x6C769C8 VA: 0x6C769C8
	private void OnInitPopupRoot() { }

	// RVA: 0x6C78398 Offset: 0x6C78398 VA: 0x6C78398
	public void SetToPopupRoot(Transform transform, Action popupRootBtnCallback) { }

	// RVA: 0x6C789A4 Offset: 0x6C789A4 VA: 0x6C789A4
	public void SetPopupItemBack(Transform transform) { }

	// RVA: 0x6C784E0 Offset: 0x6C784E0 VA: 0x6C784E0
	private void RefreshPopupItemParent(Transform transform) { }

	// RVA: 0x6C787E0 Offset: 0x6C787E0 VA: 0x6C787E0
	private void SetPopupRootBtnCallback(Action callback) { }

	// RVA: 0x6C78B08 Offset: 0x6C78B08 VA: 0x6C78B08
	public void ClosePopupRootBtn() { }

	// RVA: 0x6C78BDC Offset: 0x6C78BDC VA: 0x6C78BDC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x6C78D10 Offset: 0x6C78D10 VA: 0x6C78D10
	private void <OnInitEventName>b__16_0() { }

	[CompilerGenerated]
	// RVA: 0x6C790D8 Offset: 0x6C790D8 VA: 0x6C790D8
	private void <OnInitParamList>b__19_0() { }

	// RVA: 0x6C79114 Offset: 0x6C79114 VA: 0x6C79114
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x6C7911C Offset: 0x6C7911C VA: 0x6C7911C
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 13872
{

	// Fields
	public Action callback; // 0x10
	public UIHudBlockEditCustomEventWndController <>4__this; // 0x18

	// Methods

	// RVA: 0x6C78B00 Offset: 0x6C78B00 VA: 0x6C78B00
	public void .ctor() { }

	// RVA: 0x6C79124 Offset: 0x6C79124 VA: 0x6C79124
	internal void <SetPopupRootBtnCallback>b__0() { }
}
