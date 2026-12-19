// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaExtraListItemController : UIBaseController // TypeDefIndex: 20656
{

	// Fields
	private UIGachaExtraListItemView m_View; // 0xB0
	private UIModelGacha m_ModelGacha; // 0xB8
	private UIGachaExtraRewardItemController m_MiniCtrl; // 0xC0
	private UIGachaExtraListItemController.ExtraAwardItemState m_State; // 0xC8
	private ExtraRewardDesc m_ItemDesc; // 0xD0
	private int m_Indx; // 0xD8
	private uint m_GachaID; // 0xDC
	private uint m_ItemDelayCall; // 0xE0

	// Methods

	// RVA: 0x319FE90 Offset: 0x319FE90 VA: 0x319FE90
	public static ResourceID GetResourceID() { }

	// RVA: 0x319FF3C Offset: 0x319FF3C VA: 0x319FF3C Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x319FF98 Offset: 0x319FF98 VA: 0x319FF98 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x31A0218 Offset: 0x31A0218 VA: 0x31A0218 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x31A02D8 Offset: 0x31A02D8 VA: 0x31A02D8
	public void SetData(ExtraRewardDesc data, int data_index, uint chestID) { }

	// RVA: 0x31A0384 Offset: 0x31A0384 VA: 0x31A0384
	public void UpdateItemState() { }

	// RVA: 0x31A0D04 Offset: 0x31A0D04 VA: 0x31A0D04
	private void SetDefaultUI() { }

	// RVA: 0x31A045C Offset: 0x31A045C VA: 0x31A045C
	private void RefreshExtraAwardItem(uint chestID, bool isFirstReward) { }

	// RVA: 0x31A0F08 Offset: 0x31A0F08 VA: 0x31A0F08
	public void OnItemBtnSelect() { }

	// RVA: 0x31A138C Offset: 0x31A138C VA: 0x31A138C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x31A1424 Offset: 0x31A1424 VA: 0x31A1424
	private void <OnItemBtnSelect>b__17_0() { }

	// RVA: 0x31A1464 Offset: 0x31A1464 VA: 0x31A1464
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x31A14E0 Offset: 0x31A14E0 VA: 0x31A14E0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x31A14E8 Offset: 0x31A14E8 VA: 0x31A14E8
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ExtraAwardItemState // TypeDefIndex: 20655
{

	// Fields
	public int value__; // 0x0
	public const UIGachaExtraListItemController.ExtraAwardItemState STATE_NONE = 0;
	public const UIGachaExtraListItemController.ExtraAwardItemState STATE_ALREADY_RECEIVE = 1;
	public const UIGachaExtraListItemController.ExtraAwardItemState STATE_CAN_RECEIVE = 2;
	public const UIGachaExtraListItemController.ExtraAwardItemState STATE_CANNOT_RECEIVE = 3;
}
