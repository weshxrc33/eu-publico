// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaFeatureAvatarInfoController : UIBaseController // TypeDefIndex: 20891
{

	// Fields
	private UIGachaFeatureAvatarInfoView m_View; // 0xB0
	private uint m_CurrentShowAvatarId; // 0xB8
	private AvatarProfile m_AvatarProfile; // 0xC0
	private UIAvatarSkillSlotController m_SkillSlotCtrl; // 0xC8
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0xD0
	private Color32 Blue; // 0xD8
	private Color32 Green; // 0xDC

	// Methods

	// RVA: 0x32CAF28 Offset: 0x32CAF28 VA: 0x32CAF28
	public static ResourceID GetResourceID() { }

	// RVA: 0x32CAFD4 Offset: 0x32CAFD4 VA: 0x32CAFD4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32CB1CC Offset: 0x32CB1CC VA: 0x32CB1CC
	public void RefreshData(uint CurrentShowAvatarId) { }

	// RVA: 0x32CB27C Offset: 0x32CB27C VA: 0x32CB27C
	private void RefreshNameContainer() { }

	// RVA: 0x32CB35C Offset: 0x32CB35C VA: 0x32CB35C
	private void RefreshSkillContainer() { }

	// RVA: 0x32CB728 Offset: 0x32CB728 VA: 0x32CB728
	private void SetEmptySkillAvatar() { }

	// RVA: 0x32CB85C Offset: 0x32CB85C VA: 0x32CB85C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x32CB8C0 Offset: 0x32CB8C0 VA: 0x32CB8C0
	public void .ctor() { }

	// RVA: 0x32CB960 Offset: 0x32CB960 VA: 0x32CB960
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x32CB968 Offset: 0x32CB968 VA: 0x32CB968
	public void <>iFixBaseProxy_OnUIDestory() { }
}
