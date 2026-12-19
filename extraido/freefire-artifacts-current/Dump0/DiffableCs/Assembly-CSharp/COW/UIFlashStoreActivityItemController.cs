// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFlashStoreActivityItemController : UIBaseController // TypeDefIndex: 16694
{

	// Fields
	private const string ON_START_ANIM_NAME = "UIFlashStoreActivityItem_In";
	private uint m_ActivityID; // 0xAC
	private string m_ClickLogIdentifier; // 0xB0
	private EventLogger.ClickType m_ClickType; // 0xB8
	private ClientActivityDesc m_ActivityDesc; // 0xC0
	private UIFlashStoreActivityItemView m_View; // 0xC8

	// Properties
	private bool IsReady { get; }

	// Methods

	// RVA: 0x1EEB880 Offset: 0x1EEB880 VA: 0x1EEB880
	private bool get_IsReady() { }

	// RVA: 0x1EEB900 Offset: 0x1EEB900 VA: 0x1EEB900
	public static ResourceID GetResourceID() { }

	// RVA: 0x1EEB9AC Offset: 0x1EEB9AC VA: 0x1EEB9AC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1EEBCB0 Offset: 0x1EEBCB0 VA: 0x1EEBCB0
	private void AddEventDelegate() { }

	// RVA: 0x1EEBE08 Offset: 0x1EEBE08 VA: 0x1EEBE08
	private void OnClaimBtnClick() { }

	// RVA: 0x1EEC030 Offset: 0x1EEC030 VA: 0x1EEC030
	private void OnGoBtnClick() { }

	// RVA: 0x1EEC24C Offset: 0x1EEC24C VA: 0x1EEC24C
	private void SetStartAnimToFirstFrame() { }

	// RVA: 0x1EEBB44 Offset: 0x1EEBB44 VA: 0x1EEBB44
	private void SetupDefaultState() { }

	// RVA: 0x1EEC3E4 Offset: 0x1EEC3E4 VA: 0x1EEC3E4
	private void LoadStaticContent() { }

	// RVA: 0x1EEC7D0 Offset: 0x1EEC7D0 VA: 0x1EEC7D0
	private void RefreshBtnWithActivityState(EActivity.State state) { }

	// RVA: 0x1EECAB8 Offset: 0x1EECAB8 VA: 0x1EECAB8
	private void RefreshDynamicContent() { }

	// RVA: 0x1EECC58 Offset: 0x1EECC58 VA: 0x1EECC58
	public UIFlashStoreActivityItemController SetViewData(uint activityID, EventLogger.ClickType clickType, string logIdentifier) { }

	// RVA: 0x1EECE18 Offset: 0x1EECE18 VA: 0x1EECE18
	public void PlayStartAnim() { }

	// RVA: 0x1EECF54 Offset: 0x1EECF54 VA: 0x1EECF54
	public void SkipStartAnimToLastFrame() { }

	// RVA: 0x1EED0F4 Offset: 0x1EED0F4 VA: 0x1EED0F4
	public void OnUpdateActivityInfo() { }

	// RVA: 0x1EED154 Offset: 0x1EED154 VA: 0x1EED154
	public uint GetActivityID() { }

	// RVA: 0x1EED1B4 Offset: 0x1EED1B4 VA: 0x1EED1B4
	public UIWidget GetWidgetForGuide() { }

	// RVA: 0x1EED24C Offset: 0x1EED24C VA: 0x1EED24C
	public void .ctor() { }

	// RVA: 0x1EED2F4 Offset: 0x1EED2F4 VA: 0x1EED2F4
	public void <>iFixBaseProxy_OnUIInit() { }
}
