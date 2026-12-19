// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSingleFightMatchResultItemController : UIHudMatchResultItemBaseController // TypeDefIndex: 17901
{

	// Fields
	protected UIHudSingleFightMatchResultItemView m_View; // 0x2A0
	private TeammateStats m_Player; // 0x2A8
	private UIPrivilegeIconController m_PrivilegeIconController; // 0x2B0
	private GameObject m_PrimeAvatarFrame; // 0x2B8
	private ResourceID m_AvatarFrameRes; // 0x2C0

	// Methods

	// RVA: 0x24CD3A8 Offset: 0x24CD3A8 VA: 0x24CD3A8
	public static ResourceID GetResourceID() { }

	// RVA: 0x24CD454 Offset: 0x24CD454 VA: 0x24CD454
	public void .ctor() { }

	// RVA: 0x24CD45C Offset: 0x24CD45C VA: 0x24CD45C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x24CD824 Offset: 0x24CD824 VA: 0x24CD824 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x24CDA74 Offset: 0x24CDA74 VA: 0x24CDA74 Slot: 78
	protected override void OnSetPlayerData(TeammateStats data, bool single) { }

	// RVA: 0x24CDBA8 Offset: 0x24CDBA8 VA: 0x24CDBA8 Slot: 96
	protected virtual void UpdatePlayerData(TeammateStats player) { }

	// RVA: 0x24CEAB4 Offset: 0x24CEAB4 VA: 0x24CEAB4
	private void OnPlatformHeadpicGetted() { }

	// RVA: 0x24CE724 Offset: 0x24CE724 VA: 0x24CE724
	protected void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x24CEC34 Offset: 0x24CEC34 VA: 0x24CEC34
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x24CEC3C Offset: 0x24CEC3C VA: 0x24CEC3C
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }

	// RVA: 0x24CEC44 Offset: 0x24CEC44 VA: 0x24CEC44
	public void <>iFixBaseProxy_OnSetPlayerData(TeammateStats P0, bool P1) { }
}
