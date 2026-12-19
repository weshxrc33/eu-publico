// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopLimitedRewardItemController : UIBaseController // TypeDefIndex: 16535
{

	// Fields
	protected UIDrawShopLimitedRewardItemView m_View; // 0xB0
	protected DrawShopPoolItemData m_ItemData; // 0xB8
	protected int m_Index; // 0xC0
	protected uint m_DrawShopId; // 0xC4
	protected Action<int> m_OnClickFunc; // 0xC8
	protected UIModelDrawShop m_ModelDrawShop; // 0xD0
	protected DrawShopLimitedPoolChangeSkinDesc m_SkinDesc; // 0xD8
	protected uint m_DropAnimDelayCall; // 0xE0
	protected uint m_SetGrayDelayCall; // 0xE4

	// Properties
	public int Index { get; }
	public DrawShopPoolItemData ItemData { get; }

	// Methods

	// RVA: 0x1E0B858 Offset: 0x1E0B858 VA: 0x1E0B858
	public int get_Index() { }

	// RVA: 0x1E0B8B0 Offset: 0x1E0B8B0 VA: 0x1E0B8B0
	public DrawShopPoolItemData get_ItemData() { }

	// RVA: 0x1E0B908 Offset: 0x1E0B908 VA: 0x1E0B908
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E0B9B4 Offset: 0x1E0B9B4 VA: 0x1E0B9B4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E0BC50 Offset: 0x1E0BC50 VA: 0x1E0BC50 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1E0BFB0 Offset: 0x1E0BFB0 VA: 0x1E0BFB0
	public UIWidget GetClickableWidget() { }

	// RVA: 0x1E0C0A8 Offset: 0x1E0C0A8 VA: 0x1E0C0A8
	public void InitOnClickFunc(Action<int> onClickFunc) { }

	// RVA: 0x1E0C110 Offset: 0x1E0C110 VA: 0x1E0C110
	public void PlayDropAndRebackAnim(bool isDrop, bool inRewardPool) { }

	// RVA: 0x1E0C9A0 Offset: 0x1E0C9A0 VA: 0x1E0C9A0 Slot: 56
	protected virtual void OnBtnTipClick() { }

	// RVA: 0x1E0CA18 Offset: 0x1E0CA18 VA: 0x1E0CA18
	public void SetViewInfo(uint drawShopId, int index, DrawShopPoolItemData itemData) { }

	// RVA: 0x1E0CB04 Offset: 0x1E0CB04 VA: 0x1E0CB04
	public void RefreshItemDisplay() { }

	// RVA: 0x1E0D034 Offset: 0x1E0D034 VA: 0x1E0D034 Slot: 57
	protected virtual void SetBaseItemView() { }

	// RVA: 0x1E0D130 Offset: 0x1E0D130 VA: 0x1E0D130 Slot: 58
	protected virtual void SetSpecialIcon() { }

	// RVA: 0x1E0D310 Offset: 0x1E0D310 VA: 0x1E0D310 Slot: 59
	public virtual void UpdateItemState() { }

	// RVA: 0x1E0C6FC Offset: 0x1E0C6FC VA: 0x1E0C6FC
	public void SetDropState(bool drop) { }

	// RVA: 0x1E0BD7C Offset: 0x1E0BD7C VA: 0x1E0BD7C
	private void CancelAllDelayCalls() { }

	// RVA: 0x1E0D600 Offset: 0x1E0D600 VA: 0x1E0D600 Slot: 60
	protected virtual bool IsItemInPendingBuyList(DrawShopPoolItemData itemData) { }

	// RVA: 0x1E0D6DC Offset: 0x1E0D6DC VA: 0x1E0D6DC Slot: 61
	protected virtual bool IsRewardRemoved(DrawShopPoolItemData itemData) { }

	// RVA: 0x1E0D7D4 Offset: 0x1E0D7D4 VA: 0x1E0D7D4 Slot: 62
	protected virtual int GetItemQuality(uint itemId) { }

	// RVA: 0x1E0D834 Offset: 0x1E0D834 VA: 0x1E0D834 Slot: 63
	protected virtual void SetQualityDisplay() { }

	// RVA: 0x1E0D964 Offset: 0x1E0D964 VA: 0x1E0D964
	private string GetQualityBgCdnUrl(uint quality, bool isRareItem) { }

	// RVA: 0x1E0DB54 Offset: 0x1E0DB54 VA: 0x1E0DB54
	private void SetQualityBgFromCdn(string cdnUrl) { }

	// RVA: 0x1E0DC54 Offset: 0x1E0DC54 VA: 0x1E0DC54
	private void SetQualityBgFromSprite(uint quality, bool isRareItem) { }

	// RVA: 0x1E0CBD4 Offset: 0x1E0CBD4 VA: 0x1E0CBD4
	public void ShowByViewState(EDrawShopItemViewStage stage, bool isGray = false) { }

	// RVA: 0x1E0D488 Offset: 0x1E0D488 VA: 0x1E0D488
	private void ShowNormalVfx(bool show) { }

	// RVA: 0x1E0BE70 Offset: 0x1E0BE70 VA: 0x1E0BE70
	private void StopAllVFX() { }

	// RVA: 0x1E0C508 Offset: 0x1E0C508 VA: 0x1E0C508
	private void ShowReturnItemIfOwned() { }

	// RVA: 0x1E0DF38 Offset: 0x1E0DF38 VA: 0x1E0DF38
	private void SetOwnedChangeItemDisplay(uint ownedChangeItemType, uint ownedChangeItemId, uint ownedChangeItemNum) { }

	// RVA: 0x1E0E228 Offset: 0x1E0E228 VA: 0x1E0E228
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1E0E2B0 Offset: 0x1E0E2B0 VA: 0x1E0E2B0
	private void <PlayDropAndRebackAnim>b__18_0() { }

	[CompilerGenerated]
	// RVA: 0x1E0E2C0 Offset: 0x1E0E2C0 VA: 0x1E0E2C0
	private void <SetDropState>b__25_0() { }

	// RVA: 0x1E0E310 Offset: 0x1E0E310 VA: 0x1E0E310
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E0E318 Offset: 0x1E0E318 VA: 0x1E0E318
	public void <>iFixBaseProxy_OnUIDestory() { }
}
