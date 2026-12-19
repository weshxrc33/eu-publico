// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICupMatchTeamInviteItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 16376
{

	// Fields
	private UICupMatchTeamInviteItemView m_View; // 0xC8
	private FriendAccountInfo m_FriendAccountInfo; // 0xD0
	private UIBaseProfileInfoController m_BaseProfileUI; // 0xD8
	private UIModelCupMatch m_ModelCupMatch; // 0xE0
	private UICupMatchTeamInviteController m_Parent; // 0xE8
	private int m_CupMatchKey; // 0xF0

	// Methods

	// RVA: 0x1D69F40 Offset: 0x1D69F40 VA: 0x1D69F40
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D69FE4 Offset: 0x1D69FE4 VA: 0x1D69FE4 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x1D6A4C0 Offset: 0x1D6A4C0 VA: 0x1D6A4C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D6A82C Offset: 0x1D6A82C VA: 0x1D6A82C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D689BC Offset: 0x1D689BC VA: 0x1D689BC
	public void SetCupMatchKey(int key) { }

	// RVA: 0x1D6A89C Offset: 0x1D6A89C VA: 0x1D6A89C
	private void Invite() { }

	// RVA: 0x1D6A2D0 Offset: 0x1D6A2D0 VA: 0x1D6A2D0
	private void UpdateInviteButtonView() { }

	// RVA: 0x1D6AA10 Offset: 0x1D6AA10 VA: 0x1D6AA10
	private void OnProfileClick() { }

	// RVA: 0x1D6AAE8 Offset: 0x1D6AAE8 VA: 0x1D6AAE8 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1D6AB6C Offset: 0x1D6AB6C VA: 0x1D6AB6C Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1D6ADF4 Offset: 0x1D6ADF4 VA: 0x1D6ADF4
	public void .ctor() { }

	// RVA: 0x1D6ADFC Offset: 0x1D6ADFC VA: 0x1D6ADFC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D6AE04 Offset: 0x1D6AE04 VA: 0x1D6AE04
	public void <>iFixBaseProxy_OnUIDestory() { }
}
