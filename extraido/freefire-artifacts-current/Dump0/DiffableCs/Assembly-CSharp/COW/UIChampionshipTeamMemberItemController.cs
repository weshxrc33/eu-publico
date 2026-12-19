// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChampionshipTeamMemberItemController : UIEasyListItemController // TypeDefIndex: 16177
{

	// Fields
	private static Color OnlineColor; // 0x0
	private static Color OfflineColor; // 0x10
	private UIChampionshipTeamMemberItemView m_View; // 0xC8
	private UIBaseProfileInfoController m_BaseProfileUI; // 0xD0
	private TeamMemberWithAccountInfo m_TeamMemberData; // 0xD8
	private UIModelChampionship m_ModelChampionship; // 0xE0
	[CompilerGenerated]
	private bool <ShowPresence>k__BackingField; // 0xE8
	[CompilerGenerated]
	private bool <ShowPopupMenu>k__BackingField; // 0xE9

	// Properties
	public bool ShowPresence { get; set; }
	public bool ShowPopupMenu { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1C72334 Offset: 0x1C72334 VA: 0x1C72334
	public bool get_ShowPresence() { }

	[CompilerGenerated]
	// RVA: 0x1C7233C Offset: 0x1C7233C VA: 0x1C7233C
	public void set_ShowPresence(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1C72344 Offset: 0x1C72344 VA: 0x1C72344
	public bool get_ShowPopupMenu() { }

	[CompilerGenerated]
	// RVA: 0x1C7234C Offset: 0x1C7234C VA: 0x1C7234C
	public void set_ShowPopupMenu(bool value) { }

	// RVA: 0x1C72354 Offset: 0x1C72354 VA: 0x1C72354
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C723F8 Offset: 0x1C723F8 VA: 0x1C723F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C72728 Offset: 0x1C72728 VA: 0x1C72728 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1C72784 Offset: 0x1C72784 VA: 0x1C72784
	private void OnProfileClick() { }

	// RVA: 0x1C72984 Offset: 0x1C72984 VA: 0x1C72984 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x1C72B80 Offset: 0x1C72B80 VA: 0x1C72B80
	private void UpdateOnlineStateView() { }

	// RVA: 0x1C72D40 Offset: 0x1C72D40 VA: 0x1C72D40
	public void .ctor() { }

	// RVA: 0x1C72D48 Offset: 0x1C72D48 VA: 0x1C72D48
	private static void .cctor() { }

	// RVA: 0x1C72DC4 Offset: 0x1C72DC4 VA: 0x1C72DC4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C72DCC Offset: 0x1C72DCC VA: 0x1C72DCC
	public void <>iFixBaseProxy_OnUIClose() { }
}
