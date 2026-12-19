// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCCreatorLevelProfileItemController : UIBaseController // TypeDefIndex: 23679
{

	// Fields
	private UIUGCCreatorLevelProfileItemView m_View; // 0xB0
	private uint m_Level; // 0xB8
	private Action<uint> m_OnClick; // 0xC0
	private bool m_IsUserSelf; // 0xC8
	private bool m_IsSelected; // 0xC9
	private UIUGCCreatorLevelIconController m_CreatorLevelIconCtrl; // 0xD0

	// Methods

	// RVA: 0x4088E28 Offset: 0x4088E28 VA: 0x4088E28
	public static ResourceID GetResourceID() { }

	// RVA: 0x4088EDC Offset: 0x4088EDC VA: 0x4088EDC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4089110 Offset: 0x4089110 VA: 0x4089110 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x4086450 Offset: 0x4086450 VA: 0x4086450
	public void SetData(WorkShopCreatorLevel levelInfo, uint selectedLevel, uint currentLevel, bool IsUserSelf, Action<uint> onClick) { }

	// RVA: 0x4086830 Offset: 0x4086830 VA: 0x4086830
	public void RefreshRedPoint() { }

	// RVA: 0x40892F4 Offset: 0x40892F4 VA: 0x40892F4
	private void OnIconBtnClick() { }

	// RVA: 0x4089378 Offset: 0x4089378 VA: 0x4089378 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x40893DC Offset: 0x40893DC VA: 0x40893DC
	public void .ctor() { }

	// RVA: 0x4089464 Offset: 0x4089464 VA: 0x4089464
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x408946C Offset: 0x408946C VA: 0x408946C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x4089474 Offset: 0x4089474 VA: 0x4089474
	public void <>iFixBaseProxy_OnUIDestory() { }
}
