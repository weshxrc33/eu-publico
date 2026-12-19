// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIWeaponSkillItemController : UIBaseController // TypeDefIndex: 23831
{

	// Fields
	private UIWeaponSkillItemView m_View; // 0xB0
	private uint m_Currentwpid; // 0xB8
	private uint m_CurrentSkinId; // 0xBC

	// Methods

	// RVA: 0x4130548 Offset: 0x4130548 VA: 0x4130548
	public static ResourceID GetResourceID() { }

	// RVA: 0x41305F4 Offset: 0x41305F4 VA: 0x41305F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x41308B0 Offset: 0x41308B0 VA: 0x41308B0
	private void OnClear() { }

	// RVA: 0x4130918 Offset: 0x4130918 VA: 0x4130918 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4130A38 Offset: 0x4130A38 VA: 0x4130A38
	public void SetData(uint wpid, uint skinid) { }

	// RVA: 0x4130AB4 Offset: 0x4130AB4 VA: 0x4130AB4
	private void SetUIData(uint wpid, uint skinId = 0) { }

	// RVA: 0x4130C14 Offset: 0x4130C14 VA: 0x4130C14
	private void OnWeaponSkinChanged(uint wpid, uint skinId) { }

	// RVA: 0x4130C98 Offset: 0x4130C98 VA: 0x4130C98
	public void .ctor() { }

	// RVA: 0x4130D20 Offset: 0x4130D20 VA: 0x4130D20
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4130D28 Offset: 0x4130D28 VA: 0x4130D28
	public void <>iFixBaseProxy_OnUIDestory() { }
}
