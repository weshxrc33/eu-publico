// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICupMatchTeamInfoEditController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 16372
{

	// Fields
	private NationFlagData m_SelectNationFlag; // 0xF0
	private HeadPicBaseInfo m_ClanAvatarInfo; // 0xF8
	private BannerBaseInfo m_ClanBannerInfo; // 0x100
	private UICupMatchTeamCreateFormView m_View; // 0x108
	private UIModelCupMatch m_ModelCupMatch; // 0x110
	private UIModelCollection m_ModelCollection; // 0x118
	private UIModelCheckNameValid m_ModelCheckNameValid; // 0x120
	private int m_CupMatchKey; // 0x128
	private List<uint> m_WaitModelPropIDs; // 0x130
	private bool m_HasErr; // 0x138

	// Methods

	// RVA: 0x1D66A00 Offset: 0x1D66A00 VA: 0x1D66A00
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D66AA4 Offset: 0x1D66AA4 VA: 0x1D66AA4 Slot: 58
	public override string CustomTitle() { }

	// RVA: 0x1D66B24 Offset: 0x1D66B24 VA: 0x1D66B24 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D66F40 Offset: 0x1D66F40 VA: 0x1D66F40 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D671E0 Offset: 0x1D671E0 VA: 0x1D671E0
	public void SetCupMatchKey(int key) { }

	// RVA: 0x1D67788 Offset: 0x1D67788 VA: 0x1D67788
	private void Confirm() { }

	// RVA: 0x1D67D20 Offset: 0x1D67D20 VA: 0x1D67D20
	private void SelectFlag() { }

	// RVA: 0x1D67E30 Offset: 0x1D67E30 VA: 0x1D67E30
	private void SelectAvatar() { }

	// RVA: 0x1D67F40 Offset: 0x1D67F40 VA: 0x1D67F40
	private void SelectBanner() { }

	// RVA: 0x1D68050 Offset: 0x1D68050 VA: 0x1D68050 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1D68324 Offset: 0x1D68324 VA: 0x1D68324 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1D683A8 Offset: 0x1D683A8 VA: 0x1D683A8
	private void NationalFlagSelectHander(NationFlagData ctx) { }

	// RVA: 0x1D68434 Offset: 0x1D68434 VA: 0x1D68434
	private void ClanAvatarSelectHander(HeadPicBaseInfo ctx) { }

	// RVA: 0x1D68510 Offset: 0x1D68510 VA: 0x1D68510
	private void ClanBannerSelectHander(BannerBaseInfo ctx) { }

	// RVA: 0x1D68614 Offset: 0x1D68614 VA: 0x1D68614
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1D686A0 Offset: 0x1D686A0 VA: 0x1D686A0
	private void <OnUIInit>b__12_0() { }

	// RVA: 0x1D68720 Offset: 0x1D68720 VA: 0x1D68720
	public string <>iFixBaseProxy_CustomTitle() { }

	// RVA: 0x1D6876C Offset: 0x1D6876C VA: 0x1D6876C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D68774 Offset: 0x1D68774 VA: 0x1D68774
	public void <>iFixBaseProxy_OnUIDestory() { }
}
