// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChampionshipTeamCreateFormController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 16167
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
	private EChampionship.TeamScaleType m_TeamScaleType; // 0x12C
	public Action CancelAction; // 0x130
	private bool m_IsCreatTing; // 0x138

	// Methods

	// RVA: 0x1C6A0A0 Offset: 0x1C6A0A0 VA: 0x1C6A0A0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C6A144 Offset: 0x1C6A144 VA: 0x1C6A144
	public void InitUI(EChampionship.TeamScaleType teamScaleType) { }

	// RVA: 0x1C6AD40 Offset: 0x1C6AD40 VA: 0x1C6AD40 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1C6B058 Offset: 0x1C6B058 VA: 0x1C6B058
	private void Confirm() { }

	// RVA: 0x1C6B4B4 Offset: 0x1C6B4B4 VA: 0x1C6B4B4
	private void CancelCallBack() { }

	// RVA: 0x1C6B3C8 Offset: 0x1C6B3C8 VA: 0x1C6B3C8
	private string GetFixContactInfo() { }

	// RVA: 0x1C6B534 Offset: 0x1C6B534 VA: 0x1C6B534
	private void SelectFlag() { }

	// RVA: 0x1C6B644 Offset: 0x1C6B644 VA: 0x1C6B644
	private void SelectAvatar() { }

	// RVA: 0x1C6B754 Offset: 0x1C6B754 VA: 0x1C6B754
	private void SelectBanner() { }

	// RVA: 0x1C6B864 Offset: 0x1C6B864 VA: 0x1C6B864
	private void SelectChannel() { }

	// RVA: 0x1C6B974 Offset: 0x1C6B974 VA: 0x1C6B974 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1C6BAC8 Offset: 0x1C6BAC8 VA: 0x1C6BAC8 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1C6BB4C Offset: 0x1C6BB4C VA: 0x1C6BB4C
	private void NationalFlagSelectHander(NationFlagData ctx) { }

	// RVA: 0x1C6BBD8 Offset: 0x1C6BBD8 VA: 0x1C6BBD8
	private void ClanAvatarSelectHander(HeadPicBaseInfo ctx) { }

	// RVA: 0x1C6BCB4 Offset: 0x1C6BCB4 VA: 0x1C6BCB4
	private void ClanBannerSelectHander(BannerBaseInfo ctx) { }

	// RVA: 0x1C6BDB8 Offset: 0x1C6BDB8 VA: 0x1C6BDB8
	private void ChannelSelectHandler(int value) { }

	// RVA: 0x1C6BE94 Offset: 0x1C6BE94 VA: 0x1C6BE94
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1C6BE9C Offset: 0x1C6BE9C VA: 0x1C6BE9C
	private void <InitUI>b__12_0() { }

	// RVA: 0x1C6BF1C Offset: 0x1C6BF1C VA: 0x1C6BF1C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
