// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICupMatchTeamMemberItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 16383
{

	// Fields
	private static Color OnlineColor; // 0x0
	private static Color OfflineColor; // 0x10
	private UICupMatchTeamMemberItemView m_View; // 0xC8
	private UIBaseProfileInfoController m_BaseProfileUI; // 0xD0
	private UIModelCupMatch.AccountInfoBasicWithCupInfo m_TeamMemberData; // 0xD8
	private UIModelCupMatch m_ModelCupMatch; // 0xE0
	private int m_CupMatchKey; // 0xE8
	private bool m_IsSelf; // 0xEC
	[CompilerGenerated]
	private bool <ShowPresence>k__BackingField; // 0xED
	[CompilerGenerated]
	private bool <ShowPopupMenu>k__BackingField; // 0xEE

	// Properties
	public bool ShowPresence { get; set; }
	public bool ShowPopupMenu { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1D6ED20 Offset: 0x1D6ED20 VA: 0x1D6ED20
	public bool get_ShowPresence() { }

	[CompilerGenerated]
	// RVA: 0x1D6ED28 Offset: 0x1D6ED28 VA: 0x1D6ED28
	public void set_ShowPresence(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1D6ED30 Offset: 0x1D6ED30 VA: 0x1D6ED30
	public bool get_ShowPopupMenu() { }

	[CompilerGenerated]
	// RVA: 0x1D6ED38 Offset: 0x1D6ED38 VA: 0x1D6ED38
	public void set_ShowPopupMenu(bool value) { }

	// RVA: 0x1D6ED40 Offset: 0x1D6ED40 VA: 0x1D6ED40
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D6EDE4 Offset: 0x1D6EDE4 VA: 0x1D6EDE4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D6F1C8 Offset: 0x1D6F1C8 VA: 0x1D6F1C8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D6F238 Offset: 0x1D6F238 VA: 0x1D6F238
	private void OnProfileClick() { }

	// RVA: 0x1D6F440 Offset: 0x1D6F440 VA: 0x1D6F440
	private void OnTicketBtnClick() { }

	// RVA: 0x1D6F798 Offset: 0x1D6F798 VA: 0x1D6F798
	private void OnTierBtnClick() { }

	// RVA: 0x1D6F8C8 Offset: 0x1D6F8C8 VA: 0x1D6F8C8 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x1D6FED8 Offset: 0x1D6FED8 VA: 0x1D6FED8
	public void SetCupMatchKey(int key) { }

	// RVA: 0x1D6FE08 Offset: 0x1D6FE08 VA: 0x1D6FE08
	private void RefreshTicketState() { }

	// RVA: 0x1D6FF38 Offset: 0x1D6FF38 VA: 0x1D6FF38
	private void RefreshSelfTicketState() { }

	// RVA: 0x1D70194 Offset: 0x1D70194 VA: 0x1D70194
	private void RefreshTeammateTicketState() { }

	// RVA: 0x1D6FC40 Offset: 0x1D6FC40 VA: 0x1D6FC40
	private void UpdateOnlineStateView() { }

	// RVA: 0x1D70334 Offset: 0x1D70334 VA: 0x1D70334 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1D70488 Offset: 0x1D70488 VA: 0x1D70488 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1D7050C Offset: 0x1D7050C VA: 0x1D7050C
	public void .ctor() { }

	// RVA: 0x1D70514 Offset: 0x1D70514 VA: 0x1D70514
	private static void .cctor() { }

	// RVA: 0x1D70590 Offset: 0x1D70590 VA: 0x1D70590
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D70598 Offset: 0x1D70598 VA: 0x1D70598
	public void <>iFixBaseProxy_OnUIDestory() { }
}
