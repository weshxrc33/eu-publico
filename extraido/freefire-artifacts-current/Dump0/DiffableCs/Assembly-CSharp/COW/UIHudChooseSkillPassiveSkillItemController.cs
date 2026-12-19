// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudChooseSkillPassiveSkillItemController : UIBaseController // TypeDefIndex: 21221
{

	// Fields
	private UIHudChooseSkillPassiveSkillItemView m_View; // 0xB0
	private uint m_SkillID; // 0xB8
	private bool m_EnableRemove; // 0xBC
	private GBBAGBLMGBH m_ChooseSkillMgr; // 0xC0
	private float m_OnPressedTime; // 0xC8
	private bool m_IsPopoverOpen; // 0xCC

	// Methods

	// RVA: 0x346AEA4 Offset: 0x346AEA4 VA: 0x346AEA4
	public static ResourceID GetResourceID() { }

	// RVA: 0x346AF50 Offset: 0x346AF50 VA: 0x346AF50 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x346B410 Offset: 0x346B410 VA: 0x346B410 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x346B1B4 Offset: 0x346B1B4 VA: 0x346B1B4
	public void SetData(uint skillID, bool enableRemove = false) { }

	// RVA: 0x346B474 Offset: 0x346B474 VA: 0x346B474
	public void UpdateRemovedStatus(uint skillID) { }

	// RVA: 0x346B504 Offset: 0x346B504 VA: 0x346B504
	public void OnDetailBtnClick(GameObject go, bool value) { }

	// RVA: 0x346B634 Offset: 0x346B634 VA: 0x346B634
	private void Update() { }

	// RVA: 0x346B814 Offset: 0x346B814 VA: 0x346B814
	public void .ctor() { }

	// RVA: 0x346B8AC Offset: 0x346B8AC VA: 0x346B8AC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x346B8B4 Offset: 0x346B8B4 VA: 0x346B8B4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
