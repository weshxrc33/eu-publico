// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChampionshipTeamInfoEditController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 16168
{

	// Fields
	private NationFlagData m_SelectNationFlag; // 0xF0
	private HeadPicBaseInfo m_ClanAvatarInfo; // 0xF8
	private BannerBaseInfo m_ClanBannerInfo; // 0x100
	private UIChampionshipTeamCreateFormView m_View; // 0x108
	private UIModelChampionship m_ModelChampionship; // 0x110
	private UIModelCollection m_ModelCollection; // 0x118
	private UIModelCheckNameValid m_ModelCheckNameValid; // 0x120
	private int m_SelectChannelID; // 0x128
	private List<uint> m_WaitModelPropIDs; // 0x130
	private bool m_HasErr; // 0x138

	// Methods

	// RVA: 0x1C6BF24 Offset: 0x1C6BF24 VA: 0x1C6BF24
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C6BFC8 Offset: 0x1C6BFC8 VA: 0x1C6BFC8 Slot: 58
	public override string CustomTitle() { }

	// RVA: 0x1C6C048 Offset: 0x1C6C048 VA: 0x1C6C048 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C6CD38 Offset: 0x1C6CD38 VA: 0x1C6CD38 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1C6CA3C Offset: 0x1C6CA3C VA: 0x1C6CA3C
	private void InitContactInfo() { }

	// RVA: 0x1C6D050 Offset: 0x1C6D050 VA: 0x1C6D050
	private void Confirm() { }

	// RVA: 0x1C6D688 Offset: 0x1C6D688 VA: 0x1C6D688
	private string GetFixContactInfo() { }

	// RVA: 0x1C6D780 Offset: 0x1C6D780 VA: 0x1C6D780
	private void SelectFlag() { }

	// RVA: 0x1C6D890 Offset: 0x1C6D890 VA: 0x1C6D890
	private void SelectChannel() { }

	// RVA: 0x1C6D9A0 Offset: 0x1C6D9A0 VA: 0x1C6D9A0
	private void SelectAvatar() { }

	// RVA: 0x1C6DAB0 Offset: 0x1C6DAB0 VA: 0x1C6DAB0
	private void SelectBanner() { }

	// RVA: 0x1C6DBC0 Offset: 0x1C6DBC0 VA: 0x1C6DBC0 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1C6DFB4 Offset: 0x1C6DFB4 VA: 0x1C6DFB4 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1C6E03C Offset: 0x1C6E03C VA: 0x1C6E03C
	private void NationalFlagSelectHander(NationFlagData ctx) { }

	// RVA: 0x1C6E0C8 Offset: 0x1C6E0C8 VA: 0x1C6E0C8
	private void ClanAvatarSelectHander(HeadPicBaseInfo ctx) { }

	// RVA: 0x1C6E1A4 Offset: 0x1C6E1A4 VA: 0x1C6E1A4
	private void ClanBannerSelectHander(BannerBaseInfo ctx) { }

	// RVA: 0x1C6E2A8 Offset: 0x1C6E2A8 VA: 0x1C6E2A8
	private void ChannelSelectHandler(int value) { }

	// RVA: 0x1C6E384 Offset: 0x1C6E384 VA: 0x1C6E384
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1C6E410 Offset: 0x1C6E410 VA: 0x1C6E410
	private void <OnUIInit>b__12_0() { }

	// RVA: 0x1C6E490 Offset: 0x1C6E490 VA: 0x1C6E490
	public string <>iFixBaseProxy_CustomTitle() { }

	// RVA: 0x1C6E4DC Offset: 0x1C6E4DC VA: 0x1C6E4DC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C6E4E4 Offset: 0x1C6E4E4 VA: 0x1C6E4E4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
