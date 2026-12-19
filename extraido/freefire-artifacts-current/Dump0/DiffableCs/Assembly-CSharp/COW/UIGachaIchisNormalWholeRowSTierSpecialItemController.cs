// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaIchisNormalWholeRowSTierSpecialItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 17134
{

	// Fields
	private UIGachaIchisNormalWholeRowSTierSpecialItemView m_View; // 0xB0
	private UIModelIchis m_ModelIchis; // 0xB8
	private IchisItemStickerPlayer m_StickerPlayer; // 0xC0
	private UIModelCDNAd m_ModelCDNAd; // 0xC8
	private IchisTableRowData m_RowData; // 0xD0
	private string m_LoadedCdnUrl; // 0xD8
	private string m_LoadedSoldOutCdnUrl; // 0xE0
	private UILabel m_CDNItemNumberLabel; // 0xE8
	private UILabel m_TimeLimitLabel; // 0xF0
	private bool m_CDNLabelsResolved; // 0xF8
	private List<UIGachaIchisNoramlShowItemController> m_ShowItemCtrls; // 0x100
	private Transform[] m_Slots; // 0x108
	private const string MASKED_COUNT_TEXT = "?";
	private const float NUMBER_VFX_DURATION = 1;
	private uint m_PrevCdnUniqueId; // 0x110
	private uint m_PrevCdnRemaining; // 0x114
	private bool m_HasPrevCdnRemaining; // 0x118
	private bool m_NumberVFXPlaying; // 0x119
	private uint m_NumberVFXEndDelayCallID; // 0x11C

	// Methods

	// RVA: 0x20D8F0C Offset: 0x20D8F0C VA: 0x20D8F0C
	public static ResourceID GetResourceID() { }

	// RVA: 0x20D8FC0 Offset: 0x20D8FC0 VA: 0x20D8FC0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20D987C Offset: 0x20D987C VA: 0x20D987C
	private void RefreshBGCDNAd() { }

	// RVA: 0x20D9998 Offset: 0x20D9998 VA: 0x20D9998 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x20D9CF8 Offset: 0x20D9CF8 VA: 0x20D9CF8 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x20DA1F0 Offset: 0x20DA1F0 VA: 0x20DA1F0 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x20DA288 Offset: 0x20DA288 VA: 0x20DA288 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x20D9E4C Offset: 0x20D9E4C VA: 0x20D9E4C
	private void RefreshDisplay() { }

	// RVA: 0x20DA364 Offset: 0x20DA364 VA: 0x20DA364
	private void RefreshCdnImage() { }

	// RVA: 0x20DA5EC Offset: 0x20DA5EC VA: 0x20DA5EC
	private void RefreshRemainingLabel() { }

	// RVA: 0x20D9C00 Offset: 0x20D9C00 VA: 0x20D9C00
	private void StopCdnDownload() { }

	// RVA: 0x20DB58C Offset: 0x20DB58C VA: 0x20DB58C
	private void TryPlayCdnNumberVFX(IchisSortableGoodsData data, uint newRemaining, bool isSoldout) { }

	// RVA: 0x20DB9D0 Offset: 0x20DB9D0 VA: 0x20DB9D0
	public void PlayCountRefreshReveal() { }

	// RVA: 0x20DBB80 Offset: 0x20DBB80 VA: 0x20DBB80
	private void PlayCdnCountRefreshVFX() { }

	// RVA: 0x20DB86C Offset: 0x20DB86C VA: 0x20DB86C
	private void StartCdnNumberVFX() { }

	// RVA: 0x20DBD74 Offset: 0x20DBD74 VA: 0x20DBD74
	private void OnNumberVFXEnd() { }

	// RVA: 0x20D9A9C Offset: 0x20D9A9C VA: 0x20D9A9C
	private void CancelCdnNumberVFX() { }

	// RVA: 0x20DA914 Offset: 0x20DA914 VA: 0x20DA914
	private void RefreshCdnItemStates() { }

	// RVA: 0x20D9670 Offset: 0x20D9670 VA: 0x20D9670
	private void ResetCdnConditionalStates() { }

	// RVA: 0x20DC030 Offset: 0x20DC030 VA: 0x20DC030
	private void RefreshSoldOutCdnTexture(bool isSoldout) { }

	// RVA: 0x20DC49C Offset: 0x20DC49C VA: 0x20DC49C
	private void CopyCurrentCdnTextureToSoldOutTexture() { }

	// RVA: 0x20DB44C Offset: 0x20DB44C VA: 0x20DB44C
	private void SetSoldOutCdnTextureVisible(bool visible) { }

	// RVA: 0x20DC2C4 Offset: 0x20DC2C4 VA: 0x20DC2C4
	private void SetCdnBGSoldOut(bool isSoldout) { }

	// RVA: 0x20DB764 Offset: 0x20DB764 VA: 0x20DB764
	private void StopSoldOutCdnDownload() { }

	// RVA: 0x20DBE90 Offset: 0x20DBE90 VA: 0x20DBE90
	private void ResolveCdnLabels() { }

	// RVA: 0x20DC6B0 Offset: 0x20DC6B0 VA: 0x20DC6B0
	private void OnCDNItemClick() { }

	// RVA: 0x20DC918 Offset: 0x20DC918 VA: 0x20DC918
	private void OnPoolItemSelected(UiGachaPoolItemSelectContext ctx) { }

	// RVA: 0x20DAEF4 Offset: 0x20DAEF4 VA: 0x20DAEF4
	private void RefreshItemSlots() { }

	// RVA: 0x20DCE7C Offset: 0x20DCE7C VA: 0x20DCE7C
	private int GetCenterStartSlot(int count) { }

	// RVA: 0x20DCB4C Offset: 0x20DCB4C VA: 0x20DCB4C
	private void HideAllSlots() { }

	// RVA: 0x20DAD84 Offset: 0x20DAD84 VA: 0x20DAD84
	private void HideAllShowItems() { }

	// RVA: 0x20DCCC0 Offset: 0x20DCCC0 VA: 0x20DCCC0
	private void EnsureShowItemCount(int count) { }

	// RVA: 0x20DCEF8 Offset: 0x20DCEF8 VA: 0x20DCEF8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x20DCFB0 Offset: 0x20DCFB0 VA: 0x20DCFB0
	private UIGachaIchisNormalStickerController <RefreshDisplay>b__26_0(Transform parent) { }

	// RVA: 0x20DD048 Offset: 0x20DD048 VA: 0x20DD048
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20DD050 Offset: 0x20DD050 VA: 0x20DD050
	public void <>iFixBaseProxy_OnUIDestory() { }
}
