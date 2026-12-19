// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHippoCrisisInventoryItemController : UIEasyListItemController // TypeDefIndex: 24053
{

	// Fields
	private UIHippoCrisisInventoryItemView m_View; // 0xC8
	private HippoCrisisOutGameItemUIData m_Data; // 0xD0
	private HippoCrisisStoreItemData m_StoreItemData; // 0xD8
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0xE0
	private bool m_IsMultiSelected; // 0xE8
	private UIHippoCrisisItemBriefBoxController m_boxCtrl; // 0xF0
	private CHJDJHMPOJG m_ItemData; // 0xF8
	private UIHippoCrisisInventoryDragDropItem m_DropItem; // 0x100
	private bool m_IsSelected; // 0x108
	private TweenScale m_Tween; // 0x110
	private uint m_GuideDelayCall; // 0x118

	// Methods

	// RVA: 0x425B364 Offset: 0x425B364 VA: 0x425B364
	public static ResourceID GetResourceID() { }

	// RVA: 0x425B410 Offset: 0x425B410 VA: 0x425B410 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x425B89C Offset: 0x425B89C VA: 0x425B89C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x425B964 Offset: 0x425B964 VA: 0x425B964
	private void OnSellingSelect() { }

	// RVA: 0x425BDC0 Offset: 0x425BDC0 VA: 0x425BDC0
	private void ShowTipsInMarketWindow() { }

	// RVA: 0x425C190 Offset: 0x425C190 VA: 0x425C190
	private void HideTipsInMarketWindow(uint curShowItemId) { }

	// RVA: 0x425C2B4 Offset: 0x425C2B4 VA: 0x425C2B4 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x425C538 Offset: 0x425C538 VA: 0x425C538 Slot: 60
	public override void OnItemBtnUnSelect() { }

	[IDTag(1)]
	// RVA: 0x425C5F4 Offset: 0x425C5F4 VA: 0x425C5F4 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	[IDTag(0)]
	// RVA: 0x425C7E0 Offset: 0x425C7E0 VA: 0x425C7E0
	public void SetViewData(HippoCrisisOutGameItemUIData data) { }

	// RVA: 0x425D278 Offset: 0x425D278 VA: 0x425D278
	public void SetUIDataInSellPop(HippoCrisisOutGameItemUIData data) { }

	// RVA: 0x425D7F0 Offset: 0x425D7F0 VA: 0x425D7F0
	public void SetUIDataByInterface(IHippoCrisisBackPackItemUIData data) { }

	// RVA: 0x425D8E4 Offset: 0x425D8E4 VA: 0x425D8E4
	public void SetMaterialUseUIData(uint itemId, uint inventoryNum, uint needNum, bool isMarketUse = false) { }

	// RVA: 0x425CF54 Offset: 0x425CF54 VA: 0x425CF54
	public void SetUIDataInMarket(HippoCrisisStoreItemData data, bool isMatUse = false) { }

	// RVA: 0x425DD0C Offset: 0x425DD0C VA: 0x425DD0C
	public void SetUIDataInRecommendPreSet(HippoCrisisPreSetData data) { }

	// RVA: 0x425E1A4 Offset: 0x425E1A4 VA: 0x425E1A4
	public void PlayTween() { }

	// RVA: 0x425E27C Offset: 0x425E27C VA: 0x425E27C
	public void DisableClick() { }

	// RVA: 0x425E2E8 Offset: 0x425E2E8 VA: 0x425E2E8
	private void StartGuide(UiHippoCrisisShowinventoryitemguideContext param) { }

	// RVA: 0x425E5CC Offset: 0x425E5CC VA: 0x425E5CC
	private void OnGuideDragSuccess() { }

	// RVA: 0x425E654 Offset: 0x425E654 VA: 0x425E654
	public void .ctor() { }

	// RVA: 0x425E65C Offset: 0x425E65C VA: 0x425E65C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x425E664 Offset: 0x425E664 VA: 0x425E664
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x425E66C Offset: 0x425E66C VA: 0x425E66C
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x425E674 Offset: 0x425E674 VA: 0x425E674
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24051
{

	// Fields
	public static readonly UIHippoCrisisInventoryItemController.<>c <>9; // 0x0
	public static Action <>9__28_1; // 0x8

	// Methods

	// RVA: 0x425E67C Offset: 0x425E67C VA: 0x425E67C
	private static void .cctor() { }

	// RVA: 0x425E6E0 Offset: 0x425E6E0 VA: 0x425E6E0
	public void .ctor() { }

	// RVA: 0x425E6E8 Offset: 0x425E6E8 VA: 0x425E6E8
	internal void <StartGuide>b__28_1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 24052
{

	// Fields
	public UIHippoCrisisInventoryItemController <>4__this; // 0x10
	public NewbieGuideId guideId; // 0x18
	public CommonGuideSetting setting; // 0x20
	public int nextGuideStep; // 0x28
	public ulong uniqueId; // 0x30

	// Methods

	// RVA: 0x425E5C4 Offset: 0x425E5C4 VA: 0x425E5C4
	public void .ctor() { }

	// RVA: 0x425E7B4 Offset: 0x425E7B4 VA: 0x425E7B4
	internal void <StartGuide>b__0() { }
}
