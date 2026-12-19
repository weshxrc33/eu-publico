// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMVPSkillItemController : UIBaseController // TypeDefIndex: 21705
{

	// Fields
	private UIHudMVPSkillItemView m_View; // 0xB0
	private StringBuilder m_SkillText; // 0xB8
	private int m_ParentDepth; // 0xC0
	private UIDetailTipsController m_SkillTipsController; // 0xC8
	private List<ResourceID> m_AwakeningIcon; // 0xD0

	// Methods

	// RVA: 0x3725438 Offset: 0x3725438 VA: 0x3725438
	public static ResourceID GetResourceID() { }

	// RVA: 0x37254E4 Offset: 0x37254E4 VA: 0x37254E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x37258C8 Offset: 0x37258C8 VA: 0x37258C8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x372592C Offset: 0x372592C VA: 0x372592C
	public void SetData(AvatarSkillData skillData, int parentDepth) { }

	// RVA: 0x3725D10 Offset: 0x3725D10 VA: 0x3725D10
	private void OnClickSkillBtn() { }

	// RVA: 0x3725FB8 Offset: 0x3725FB8 VA: 0x3725FB8
	public void .ctor() { }

	// RVA: 0x3726040 Offset: 0x3726040 VA: 0x3726040
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3726048 Offset: 0x3726048 VA: 0x3726048
	public void <>iFixBaseProxy_OnUIDestory() { }
}
