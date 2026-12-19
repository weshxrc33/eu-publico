// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBuildAvatarSkillItemController : UIBaseController // TypeDefIndex: 19923
{

	// Fields
	private UIBuildAvatarSkillItemView m_View; // 0xB0
	private int m_SlotIndex; // 0xB8
	private UIAvatarSkillSlotController m_SkillSlotCtrl; // 0xC0
	private UIModelLoadout m_ModelLoadout; // 0xC8
	private UIModelAvatarProfile m_AvatarProfileModel; // 0xD0
	private AvatarProfile m_Profile; // 0xD8
	private uint m_Avatarid; // 0xE0
	private uint m_SkillId; // 0xE4
	private UILabel m_SkillDesc; // 0xE8
	private UILabel m_SkillName; // 0xF0
	private Transform m_SlotPosition; // 0xF8
	private GameObject m_SelectSprite; // 0x100
	private UILabel m_ActiveLabel; // 0x108
	private GameObject m_SkillEmptyLabel; // 0x110
	private Color32 Blue; // 0x118
	private Color32 Green; // 0x11C

	// Properties
	public UIButton SkillGuideButton { get; }
	public UIWidget ContainerGuideWidget { get; }

	// Methods

	// RVA: 0x2E40314 Offset: 0x2E40314 VA: 0x2E40314 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E407C4 Offset: 0x2E407C4 VA: 0x2E407C4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2E408CC Offset: 0x2E408CC VA: 0x2E408CC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E40978 Offset: 0x2E40978 VA: 0x2E40978
	public void OnClickAvatarBtn() { }

	// RVA: 0x2E40A48 Offset: 0x2E40A48 VA: 0x2E40A48
	public void SetSlotIndex(int index) { }

	// RVA: 0x2E40C60 Offset: 0x2E40C60 VA: 0x2E40C60
	public void RefreshData() { }

	// RVA: 0x2E410DC Offset: 0x2E410DC VA: 0x2E410DC
	private void RefreshCharacterSprite() { }

	// RVA: 0x2E40AB4 Offset: 0x2E40AB4 VA: 0x2E40AB4
	private void RefreshSlot() { }

	// RVA: 0x2E413B4 Offset: 0x2E413B4 VA: 0x2E413B4
	public void SetData(uint skillId = 536805376, uint avatarId = 520093696) { }

	// RVA: 0x2E414A0 Offset: 0x2E414A0 VA: 0x2E414A0
	public void SetSelectHighLight(bool state) { }

	// RVA: 0x2E41514 Offset: 0x2E41514 VA: 0x2E41514
	private object GetAvatarID() { }

	// RVA: 0x2E415C8 Offset: 0x2E415C8 VA: 0x2E415C8
	public UIButton get_SkillGuideButton() { }

	// RVA: 0x2E41630 Offset: 0x2E41630 VA: 0x2E41630
	public UIWidget get_ContainerGuideWidget() { }

	// RVA: 0x2E416EC Offset: 0x2E416EC VA: 0x2E416EC
	private void OnPinHoverIn() { }

	// RVA: 0x2E4179C Offset: 0x2E4179C VA: 0x2E4179C
	private void OnPinHoverOut() { }

	// RVA: 0x2E4184C Offset: 0x2E4184C VA: 0x2E4184C
	public void .ctor() { }

	// RVA: 0x2E418EC Offset: 0x2E418EC VA: 0x2E418EC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E418F4 Offset: 0x2E418F4 VA: 0x2E418F4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
