// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChampionshipTeamInviteItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 16172
{

	// Fields
	private UIChampionshipTeamInviteItemView m_View; // 0xC8
	private FriendAccountInfo m_FriendAccountInfo; // 0xD0
	private UIBaseProfileInfoController m_BaseProfileUI; // 0xD8
	private UIModelChampionship m_ModelChampionship; // 0xE0
	private UIChampionshipTeamInviteController m_Parent; // 0xE8

	// Methods

	// RVA: 0x1C6F58C Offset: 0x1C6F58C VA: 0x1C6F58C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C6F630 Offset: 0x1C6F630 VA: 0x1C6F630 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x1C6FA58 Offset: 0x1C6FA58 VA: 0x1C6FA58 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C6FD78 Offset: 0x1C6FD78 VA: 0x1C6FD78 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1C6FDE8 Offset: 0x1C6FDE8 VA: 0x1C6FDE8
	private void Invite() { }

	// RVA: 0x1C6F86C Offset: 0x1C6F86C VA: 0x1C6F86C
	private void UpdateInviteButtonView() { }

	// RVA: 0x1C6FEA0 Offset: 0x1C6FEA0 VA: 0x1C6FEA0 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1C6FF24 Offset: 0x1C6FF24 VA: 0x1C6FF24 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1C701AC Offset: 0x1C701AC VA: 0x1C701AC
	public void .ctor() { }

	// RVA: 0x1C701B4 Offset: 0x1C701B4 VA: 0x1C701B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C701BC Offset: 0x1C701BC VA: 0x1C701BC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
