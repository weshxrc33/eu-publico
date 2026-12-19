// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudChooseSkillSlotController : UIBaseController // TypeDefIndex: 21223
{

	// Fields
	private UIHudChooseSkillSlotView m_View; // 0xB0
	private uint m_SlotIndex; // 0xB8
	private uint m_SkillId; // 0xBC
	private GBBAGBLMGBH m_ChooseSkillMgr; // 0xC0
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0xC8

	// Methods

	// RVA: 0x346C3D0 Offset: 0x346C3D0 VA: 0x346C3D0
	public static ResourceID GetResourceID() { }

	// RVA: 0x346C47C Offset: 0x346C47C VA: 0x346C47C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x346C908 Offset: 0x346C908 VA: 0x346C908 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x346C96C Offset: 0x346C96C VA: 0x346C96C
	public void SetSlotIndex(uint index) { }

	// RVA: 0x346C724 Offset: 0x346C724 VA: 0x346C724
	private void InitView() { }

	// RVA: 0x346C9D4 Offset: 0x346C9D4 VA: 0x346C9D4
	public void UpdateSelectedStatus() { }

	// RVA: 0x346CAEC Offset: 0x346CAEC VA: 0x346CAEC
	public void SetSkillBySkillID(uint skillId) { }

	// RVA: 0x346CEB4 Offset: 0x346CEB4 VA: 0x346CEB4
	public void SetSelectBtn(bool open) { }

	// RVA: 0x346CF3C Offset: 0x346CF3C VA: 0x346CF3C
	private void OnSelectBtnClick() { }

	// RVA: 0x346CFB4 Offset: 0x346CFB4 VA: 0x346CFB4
	public void .ctor() { }

	// RVA: 0x346D03C Offset: 0x346D03C VA: 0x346D03C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x346D044 Offset: 0x346D044 VA: 0x346D044
	public void <>iFixBaseProxy_OnUIDestory() { }
}
