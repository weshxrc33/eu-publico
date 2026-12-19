// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanWarChampionshipMiniLeaderboardItemController : UIEasyListItemController // TypeDefIndex: 20113
{

	// Fields
	private UIClanWarChampionshipMiniLeaderboardItemView m_View; // 0xC8
	private LeaderBoardInfo m_info; // 0xD0
	private bool m_IsSelf; // 0xD8
	private UIModelClanWarChampionship m_ModelClanWarChampionship; // 0xE0
	private UIModelClan m_ModelClan; // 0xE8
	private UIModelClanWarV2 m_ModelClanWarV2; // 0xF0
	private UIModelLeaderBoard m_ModelLeaderBoard; // 0xF8
	private UIModelLeaderBoardTitle m_ModelLeaderBoardTitle; // 0x100
	private UILeaderBoardTitleIconController m_TitleIconCtrl; // 0x108

	// Methods

	// RVA: 0x2F43194 Offset: 0x2F43194 VA: 0x2F43194
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F43248 Offset: 0x2F43248 VA: 0x2F43248 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F435B0 Offset: 0x2F435B0 VA: 0x2F435B0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2F43614 Offset: 0x2F43614 VA: 0x2F43614 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2F43E00 Offset: 0x2F43E00 VA: 0x2F43E00
	private void RefreshBg() { }

	// RVA: 0x2F40094 Offset: 0x2F40094 VA: 0x2F40094
	public void SetIsSelf(bool isSelf) { }

	// RVA: 0x2F400FC Offset: 0x2F400FC VA: 0x2F400FC
	public void CheckBelowStartScore() { }

	// RVA: 0x2F43C7C Offset: 0x2F43C7C VA: 0x2F43C7C
	private void SetGuildLogo(UISprite logoSprite, UINetworkTexture logoCDN) { }

	[IDTag(0)]
	// RVA: 0x2F44034 Offset: 0x2F44034 VA: 0x2F44034
	private void SetGuildLogoByInfo(UISprite logoSprite, UINetworkTexture logoCDN, ClanInfo info) { }

	[IDTag(1)]
	// RVA: 0x2F44308 Offset: 0x2F44308 VA: 0x2F44308
	private void SetGuildLogoByInfo(UISprite logoSprite, UINetworkTexture logoCDN, LeaderBoardInfo info) { }

	// RVA: 0x2F445DC Offset: 0x2F445DC VA: 0x2F445DC
	private void OnItemBtnClick() { }

	// RVA: 0x2F44750 Offset: 0x2F44750 VA: 0x2F44750
	public void .ctor() { }

	// RVA: 0x2F44758 Offset: 0x2F44758 VA: 0x2F44758
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F44760 Offset: 0x2F44760 VA: 0x2F44760
	public void <>iFixBaseProxy_OnUIDestory() { }
}
