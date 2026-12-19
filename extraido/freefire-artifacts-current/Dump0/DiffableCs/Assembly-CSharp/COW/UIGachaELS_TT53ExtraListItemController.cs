// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaELS_TT53ExtraListItemController : UIBaseController // TypeDefIndex: 20618
{

	// Fields
	private UIGachaELS_TT53ExtraListItemView m_View; // 0xB0
	private UIModelGacha m_ModelGacha; // 0xB8
	private ExtraRewardDesc m_ItemDesc; // 0xC0
	private int m_Indx; // 0xC8
	private uint m_GachaID; // 0xCC
	private bool m_ItemOwned; // 0xD0
	private RareRewardState m_RareRewardState; // 0xD4
	private Vector3 m_RootPos; // 0xD8
	private BaseItemInfo m_BaseItemInfo; // 0xE8
	private ExtraAwardItemState m_State; // 0xF0
	private GameObject m_RareRewardVfx; // 0xF8
	private GameObject m_RareRewardClaimVFX; // 0x100
	private GameObject m_VFX; // 0x108

	// Methods

	// RVA: 0x318DF5C Offset: 0x318DF5C VA: 0x318DF5C
	public static ResourceID GetResourceID() { }

	// RVA: 0x318E010 Offset: 0x318E010 VA: 0x318E010 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x318E330 Offset: 0x318E330 VA: 0x318E330
	public void SetViewData(ExtraRewardDesc data, int data_index, uint chestID, bool reminder = false) { }

	// RVA: 0x318E590 Offset: 0x318E590 VA: 0x318E590
	private void UpdateReminderView() { }

	// RVA: 0x318E408 Offset: 0x318E408 VA: 0x318E408
	private void UpdateItemState() { }

	// RVA: 0x318E674 Offset: 0x318E674 VA: 0x318E674
	private void RefreshExtraAwardItemView() { }

	// RVA: 0x318F58C Offset: 0x318F58C VA: 0x318F58C
	private void SetNodeVFX() { }

	// RVA: 0x318EFF4 Offset: 0x318EFF4 VA: 0x318EFF4
	private void SetQualityBG(int Quality) { }

	// RVA: 0x318F794 Offset: 0x318F794 VA: 0x318F794
	private void OnItemBtnSelect() { }

	// RVA: 0x318FCB8 Offset: 0x318FCB8 VA: 0x318FCB8
	private void ReOpenBtnClick() { }

	// RVA: 0x318F3D0 Offset: 0x318F3D0 VA: 0x318F3D0
	public void ShowRareRewardVfx() { }

	// RVA: 0x318FD2C Offset: 0x318FD2C VA: 0x318FD2C
	public void HideReareRewardVfx() { }

	// RVA: 0x318EDA0 Offset: 0x318EDA0 VA: 0x318EDA0
	private void SetClaimVFX() { }

	// RVA: 0x318FDAC Offset: 0x318FDAC VA: 0x318FDAC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x318FE44 Offset: 0x318FE44 VA: 0x318FE44
	private void <RefreshExtraAwardItemView>b__18_0() { }

	// RVA: 0x318FE70 Offset: 0x318FE70 VA: 0x318FE70
	public void <>iFixBaseProxy_OnUIInit() { }
}
