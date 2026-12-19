// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaLengendaryExtraListItemController : UIBaseController // TypeDefIndex: 20704
{

	// Fields
	private UIGachaLengendaryExtraListItemView m_View; // 0xB0
	private UIModelGacha m_ModelGacha; // 0xB8
	private ExtraRewardDesc m_ItemDesc; // 0xC0
	private int m_Indx; // 0xC8
	private uint m_GachaID; // 0xCC
	private bool m_ItemOwned; // 0xD0
	private RareRewardState m_RareRewardState; // 0xD4
	private BaseItemInfo m_BaseItemInfo; // 0xD8
	private ExtraAwardItemState m_State; // 0xE0
	private GameObject m_RareRewardVfx; // 0xE8
	private Color m_SecondPrizeColor; // 0xF0
	private Color m_BigPrizeColor; // 0x100
	private GameObject m_VFX; // 0x110

	// Methods

	// RVA: 0x31E5048 Offset: 0x31E5048 VA: 0x31E5048
	public static ResourceID GetResourceID() { }

	// RVA: 0x31E50F4 Offset: 0x31E50F4 VA: 0x31E50F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x31E5420 Offset: 0x31E5420 VA: 0x31E5420
	public void SetViewData(ExtraRewardDesc data, int data_index, uint chestID, bool reminder = false) { }

	// RVA: 0x31E56B0 Offset: 0x31E56B0 VA: 0x31E56B0
	private void UpdateReminderView() { }

	// RVA: 0x31E54F0 Offset: 0x31E54F0 VA: 0x31E54F0
	private void UpdateItemState() { }

	// RVA: 0x31E5804 Offset: 0x31E5804 VA: 0x31E5804
	private void RefreshExtraAwardItemView() { }

	// RVA: 0x31E6758 Offset: 0x31E6758 VA: 0x31E6758
	private void SetLockTokenText() { }

	// RVA: 0x31E65D0 Offset: 0x31E65D0 VA: 0x31E65D0
	private void SetUnlockTokenText() { }

	// RVA: 0x31E6CF4 Offset: 0x31E6CF4 VA: 0x31E6CF4
	private void SetCDNNode() { }

	// RVA: 0x31E6EB8 Offset: 0x31E6EB8 VA: 0x31E6EB8
	private void SetNodeVFX() { }

	// RVA: 0x31E68E0 Offset: 0x31E68E0 VA: 0x31E68E0
	private void SetQualityBG(int Quality, UISprite QualityBG, UISprite prizeBg) { }

	// RVA: 0x31E70A4 Offset: 0x31E70A4 VA: 0x31E70A4
	private void OnItemBtnSelect() { }

	// RVA: 0x31E753C Offset: 0x31E753C VA: 0x31E753C
	private void ReOpenBtnClick() { }

	// RVA: 0x31E75B0 Offset: 0x31E75B0 VA: 0x31E75B0
	public void ShowReareRewardVfx(string data) { }

	// RVA: 0x31E7784 Offset: 0x31E7784 VA: 0x31E7784
	public void HideReareRewardVfx() { }

	// RVA: 0x31E7804 Offset: 0x31E7804 VA: 0x31E7804
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x31E789C Offset: 0x31E789C VA: 0x31E789C
	private void <RefreshExtraAwardItemView>b__18_0() { }

	[CompilerGenerated]
	// RVA: 0x31E78C8 Offset: 0x31E78C8 VA: 0x31E78C8
	private void <SetCDNNode>b__21_0() { }

	// RVA: 0x31E7900 Offset: 0x31E7900 VA: 0x31E7900
	public void <>iFixBaseProxy_OnUIInit() { }
}
