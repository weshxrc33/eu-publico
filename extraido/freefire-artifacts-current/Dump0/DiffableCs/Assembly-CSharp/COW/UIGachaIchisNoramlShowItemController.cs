// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaIchisNoramlShowItemController : UIBaseController // TypeDefIndex: 17120
{

	// Fields
	private UIGachaIchisNoramlShowItemView m_View; // 0xB0
	private UIGachaIchisShowItemBaseView m_BaseView; // 0xB8
	private UIModelIchis m_ModelIchis; // 0xC0
	private IchisItemStickerPlayer m_StickerPlayer; // 0xC8
	private IchisSortableGoodsData m_Data; // 0xD0
	private bool m_ShowFrame; // 0xD8
	private uint m_ChestId; // 0xDC
	private uint m_ChestSubId; // 0xE0
	private const string MASKED_COUNT_TEXT = "?";
	private const float NUMBER_VFX_DURATION = 1;
	private uint m_PrevUniqueId; // 0xE4
	private uint m_PrevRemaining; // 0xE8
	private bool m_HasPrevRemaining; // 0xEC
	private bool m_NumberVFXPlaying; // 0xED
	private uint m_NumberVFXEndDelayCallID; // 0xF0
	private uint m_IconAppliedUniqueId; // 0xF4
	private bool m_HasIconApplied; // 0xF8

	// Methods

	// RVA: 0x20BA178 Offset: 0x20BA178 VA: 0x20BA178
	public static ResourceID GetResourceID() { }

	// RVA: 0x20BA22C Offset: 0x20BA22C VA: 0x20BA22C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20BA5E0 Offset: 0x20BA5E0 VA: 0x20BA5E0
	private void ResetConditionalStates() { }

	// RVA: 0x20BABB8 Offset: 0x20BABB8 VA: 0x20BABB8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x20BAF70 Offset: 0x20BAF70 VA: 0x20BAF70 Slot: 40
	public override void Hide() { }

	// RVA: 0x20B9E30 Offset: 0x20B9E30 VA: 0x20B9E30
	public void SetItemData(IchisSortableGoodsData data, bool showFrame) { }

	// RVA: 0x20B9024 Offset: 0x20B9024 VA: 0x20B9024
	public void SetChestIds(uint chestId, uint chestSubId) { }

	// RVA: 0x20BB280 Offset: 0x20BB280 VA: 0x20BB280
	public uint GetUniqueId() { }

	// RVA: 0x20BB300 Offset: 0x20BB300 VA: 0x20BB300
	public void RefreshFromModel() { }

	// RVA: 0x20BB058 Offset: 0x20BB058 VA: 0x20BB058
	private void RefreshItemDisplay() { }

	// RVA: 0x20BB384 Offset: 0x20BB384 VA: 0x20BB384
	private void RefreshItemIcon(SharedGachaGoodsDesc goods) { }

	// RVA: 0x20BC6F8 Offset: 0x20BC6F8 VA: 0x20BC6F8
	private void RefreshQualityPlus(uint quality) { }

	// RVA: 0x20BB6C4 Offset: 0x20BB6C4 VA: 0x20BB6C4
	private void RefreshRemainingCount(uint remaining, uint total, bool isSoldout, ESharedGacha.RareType tier) { }

	// RVA: 0x20BC924 Offset: 0x20BC924 VA: 0x20BC924
	private void TryPlayNumberChangeVFX(uint newRemaining, bool isSoldout) { }

	// RVA: 0x20BCC3C Offset: 0x20BCC3C VA: 0x20BCC3C
	public void PlayCountRefreshVFX() { }

	// RVA: 0x20BCAD8 Offset: 0x20BCAD8 VA: 0x20BCAD8
	private void StartNumberVFX() { }

	// RVA: 0x20BCDC0 Offset: 0x20BCDC0 VA: 0x20BCDC0
	private void OnNumberVFXEnd() { }

	// RVA: 0x20BADBC Offset: 0x20BADBC VA: 0x20BADBC
	private void CancelNumberVFX() { }

	// RVA: 0x20BCF2C Offset: 0x20BCF2C VA: 0x20BCF2C
	private void RefreshMaxState() { }

	// RVA: 0x20BB97C Offset: 0x20BB97C VA: 0x20BB97C
	private void RefreshQuantityLabel(SharedGachaGoodsDesc goods, bool isOwned) { }

	// RVA: 0x20BBB80 Offset: 0x20BBB80 VA: 0x20BBB80
	private void RefreshDurationLabel(SharedGachaGoodsDesc goods) { }

	// RVA: 0x20BBDA4 Offset: 0x20BBDA4 VA: 0x20BBDA4
	private void RefreshOwnedState(bool isOwned) { }

	// RVA: 0x20BBF84 Offset: 0x20BBF84 VA: 0x20BBF84
	private void RefreshSoldoutState(bool isSoldout) { }

	// RVA: 0x20BC164 Offset: 0x20BC164 VA: 0x20BC164
	private void RefreshItemContainer() { }

	// RVA: 0x20BC278 Offset: 0x20BC278 VA: 0x20BC278
	private void RefreshVFX(SharedGachaGoodsDesc goods, bool isSoldout, bool isOwned) { }

	// RVA: 0x20BD09C Offset: 0x20BD09C VA: 0x20BD09C
	private static bool IsQualityPurpleOrAbove(uint quality) { }

	// RVA: 0x20BC658 Offset: 0x20BC658 VA: 0x20BC658
	private void RefreshSelectedState(SharedGachaGoodsDesc goods) { }

	// RVA: 0x20BD26C Offset: 0x20BD26C VA: 0x20BD26C
	private void OnItemClick() { }

	// RVA: 0x20BD418 Offset: 0x20BD418 VA: 0x20BD418
	private void OnPoolItemSelected(UiGachaPoolItemSelectContext ctx) { }

	// RVA: 0x20BD100 Offset: 0x20BD100 VA: 0x20BD100
	public void SetSelected(bool selected) { }

	// RVA: 0x20BD4E8 Offset: 0x20BD4E8 VA: 0x20BD4E8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x20BD580 Offset: 0x20BD580 VA: 0x20BD580
	private UIGachaIchisNormalStickerController <SetItemData>b__22_0(Transform parent) { }

	// RVA: 0x20BD618 Offset: 0x20BD618 VA: 0x20BD618
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20BD620 Offset: 0x20BD620 VA: 0x20BD620
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x20BD628 Offset: 0x20BD628 VA: 0x20BD628
	public void <>iFixBaseProxy_Hide() { }
}
