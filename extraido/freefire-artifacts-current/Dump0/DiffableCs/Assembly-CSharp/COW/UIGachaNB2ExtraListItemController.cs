// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaNB2ExtraListItemController : UIBaseController // TypeDefIndex: 14679
{

	// Fields
	private UIGachaNB2ExtraListItemView m_View; // 0xB0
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
	private GameObject m_VFX; // 0x100

	// Methods

	// RVA: 0x16A757C Offset: 0x16A757C VA: 0x16A757C
	public static ResourceID GetResourceID() { }

	// RVA: 0x16A7628 Offset: 0x16A7628 VA: 0x16A7628 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x16A7940 Offset: 0x16A7940 VA: 0x16A7940
	public void SetViewData(ExtraRewardDesc data, int data_index, uint chestID, bool reminder = false) { }

	// RVA: 0x16A7BD0 Offset: 0x16A7BD0 VA: 0x16A7BD0
	private void UpdateReminderView() { }

	// RVA: 0x16A7A10 Offset: 0x16A7A10 VA: 0x16A7A10
	private void UpdateItemState() { }

	// RVA: 0x16A7CFC Offset: 0x16A7CFC VA: 0x16A7CFC
	private void RefreshExtraAwardItemView() { }

	// RVA: 0x16A8940 Offset: 0x16A8940 VA: 0x16A8940
	private void SetLockTokenText() { }

	// RVA: 0x16A88EC Offset: 0x16A88EC VA: 0x16A88EC
	private void SetUnlockTokenText() { }

	// RVA: 0x16A8E10 Offset: 0x16A8E10 VA: 0x16A8E10
	private void SetCDNNode() { }

	// RVA: 0x16A8B24 Offset: 0x16A8B24 VA: 0x16A8B24
	private void SetNodeVFX() { }

	// RVA: 0x16A8994 Offset: 0x16A8994 VA: 0x16A8994
	private void SetQualityBG(int Quality, UISprite QualityBG) { }

	// RVA: 0x16A8FD4 Offset: 0x16A8FD4 VA: 0x16A8FD4
	private void OnItemBtnSelect() { }

	// RVA: 0x16A9500 Offset: 0x16A9500 VA: 0x16A9500
	private void ReOpenBtnClick() { }

	// RVA: 0x16A8D34 Offset: 0x16A8D34 VA: 0x16A8D34
	public void ShowRareRewardVfx() { }

	// RVA: 0x16A956C Offset: 0x16A956C VA: 0x16A956C
	public void HideReareRewardVfx() { }

	// RVA: 0x16A95E4 Offset: 0x16A95E4 VA: 0x16A95E4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x16A967C Offset: 0x16A967C VA: 0x16A967C
	private void <RefreshExtraAwardItemView>b__17_0() { }

	[CompilerGenerated]
	// RVA: 0x16A96A8 Offset: 0x16A96A8 VA: 0x16A96A8
	private void <SetCDNNode>b__20_0() { }

	// RVA: 0x16A96E0 Offset: 0x16A96E0 VA: 0x16A96E0
	public void <>iFixBaseProxy_OnUIInit() { }
}
