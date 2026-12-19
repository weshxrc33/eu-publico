// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaSilverbladeExtraListItemController : UIBaseController // TypeDefIndex: 20757
{

	// Fields
	private UIGachaSilverbladeExtraListItemView m_View; // 0xB0
	private UIModelGacha m_ModelGacha; // 0xB8
	private ExtraRewardDesc m_ItemDesc; // 0xC0
	private int m_Indx; // 0xC8
	private uint m_GachaID; // 0xCC
	private bool m_ItemOwned; // 0xD0
	private RareRewardState m_RareRewardState; // 0xD4
	private Vector3 m_RootPos; // 0xD8
	private BaseItemInfo m_BaseItemInfo; // 0xE8
	private ExtraAwardItemState m_State; // 0xF0
	private GameObject m_VFX; // 0xF8
	private GameObject m_RareRewardVfx; // 0x100
	private GameObject m_RareRewardClaimVFX; // 0x108

	// Methods

	// RVA: 0x3243CAC Offset: 0x3243CAC VA: 0x3243CAC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3243D60 Offset: 0x3243D60 VA: 0x3243D60 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x323F424 Offset: 0x323F424 VA: 0x323F424
	public void SetViewData(ExtraRewardDesc data, int data_index, uint chestID, bool reminder = false) { }

	// RVA: 0x3244248 Offset: 0x3244248 VA: 0x3244248
	private void UpdateReminderView() { }

	// RVA: 0x3244080 Offset: 0x3244080 VA: 0x3244080
	private void UpdateItemState() { }

	// RVA: 0x324442C Offset: 0x324442C VA: 0x324442C
	private void RefreshExtraAwardItemView() { }

	// RVA: 0x3245448 Offset: 0x3245448 VA: 0x3245448
	private void SetNodeVFX() { }

	// RVA: 0x3244DB4 Offset: 0x3244DB4 VA: 0x3244DB4
	private void SetQualityBG(int Quality) { }

	// RVA: 0x3245048 Offset: 0x3245048 VA: 0x3245048
	private void RefreshQuantityLabelForRareReward() { }

	// RVA: 0x3245654 Offset: 0x3245654 VA: 0x3245654
	private void OnItemBtnSelect() { }

	// RVA: 0x3245B88 Offset: 0x3245B88 VA: 0x3245B88
	private void ReOpenBtnClick() { }

	// RVA: 0x324529C Offset: 0x324529C VA: 0x324529C
	public void ShowRareRewardVfx() { }

	// RVA: 0x323DCD0 Offset: 0x323DCD0 VA: 0x323DCD0
	public void HideReareRewardVfx() { }

	// RVA: 0x3244B84 Offset: 0x3244B84 VA: 0x3244B84
	private void SetClaimVFX() { }

	// RVA: 0x3244334 Offset: 0x3244334 VA: 0x3244334
	private void HideClaimVFX() { }

	// RVA: 0x3245BFC Offset: 0x3245BFC VA: 0x3245BFC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3245C94 Offset: 0x3245C94 VA: 0x3245C94
	private void <RefreshExtraAwardItemView>b__18_0() { }

	// RVA: 0x3245CC0 Offset: 0x3245CC0 VA: 0x3245CC0
	public void <>iFixBaseProxy_OnUIInit() { }
}
