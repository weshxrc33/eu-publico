// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICupMatchTeamCreateFormController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 16371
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
	private bool m_IsCreatTing; // 0x12C

	// Methods

	// RVA: 0x1D65318 Offset: 0x1D65318 VA: 0x1D65318
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D653BC Offset: 0x1D653BC VA: 0x1D653BC
	public void InitUI(int key) { }

	// RVA: 0x1D65BE8 Offset: 0x1D65BE8 VA: 0x1D65BE8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D65E88 Offset: 0x1D65E88 VA: 0x1D65E88
	private void Confirm() { }

	// RVA: 0x1D661E4 Offset: 0x1D661E4 VA: 0x1D661E4
	private void SelectFlag() { }

	// RVA: 0x1D662F4 Offset: 0x1D662F4 VA: 0x1D662F4
	private void SelectAvatar() { }

	// RVA: 0x1D66404 Offset: 0x1D66404 VA: 0x1D66404
	private void SelectBanner() { }

	// RVA: 0x1D66514 Offset: 0x1D66514 VA: 0x1D66514 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1D66680 Offset: 0x1D66680 VA: 0x1D66680 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1D66704 Offset: 0x1D66704 VA: 0x1D66704
	private void NationalFlagSelectHander(NationFlagData ctx) { }

	// RVA: 0x1D66790 Offset: 0x1D66790 VA: 0x1D66790
	private void ClanAvatarSelectHander(HeadPicBaseInfo ctx) { }

	// RVA: 0x1D6686C Offset: 0x1D6686C VA: 0x1D6686C
	private void ClanBannerSelectHander(BannerBaseInfo ctx) { }

	// RVA: 0x1D66970 Offset: 0x1D66970 VA: 0x1D66970
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1D66978 Offset: 0x1D66978 VA: 0x1D66978
	private void <InitUI>b__10_0() { }

	// RVA: 0x1D669F8 Offset: 0x1D669F8 VA: 0x1D669F8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
