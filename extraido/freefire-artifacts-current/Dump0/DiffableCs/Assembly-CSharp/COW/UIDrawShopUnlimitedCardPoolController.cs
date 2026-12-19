// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopUnlimitedCardPoolController : UIBaseController // TypeDefIndex: 16559
{

	// Fields
	protected UIDrawShopUnlimitedCardPoolViewSetting m_ViewSetting; // 0xB0
	protected UIDrawShopCommonCardPoolShowController m_cardPoolShowController; // 0xB8
	protected UIModelDrawShop m_ModelDrawShop; // 0xC0
	protected uint m_DrawShopId; // 0xC8
	protected UIModelDrawShop.EDrawShopType m_DrawShopType; // 0xCC
	private string m_CardPoolCardBGCDNUrl; // 0xD0
	private string m_CardPoolCardBGVFXCDNUrl; // 0xD8
	protected string m_CardPoolCardTableUpCDNUrl; // 0xE0
	protected string m_CardPoolCardTableDownCDNUrl; // 0xE8
	protected string m_CardPoolCardTableVFXCDNUrl; // 0xF0
	protected string m_ChestName; // 0xF8
	protected uint[] m_AwardDataList; // 0x100
	protected Dictionary<uint, UIDrawShopUnlimitedCardPoolItemController> m_AwardItemCtrlDict; // 0x108
	protected UIModelDrawShop.DrawShopContentDataBase m_ContentData; // 0x110
	private UIModelDrawShop.EDrawShopWheelCustomType m_CardPoolShowCustomType; // 0x118
	private Dictionary<uint, Transform> m_PoolItemTransformDict; // 0x120
	protected string m_CardPoolTopBG1CDNUrl; // 0x128
	protected string m_CardPoolTopBG2CDNUrl; // 0x130
	protected string m_CardPoolTextColor; // 0x138
	protected string m_CardPoolEntranceUIFX; // 0x140
	private GameObject m_CardPoolEntranceVFXInstance; // 0x148
	private ResourceID m_CardPoolEntranceVFXResId; // 0x150
	private Color m_OriginalNameLabelColor; // 0x154
	private bool m_NameLabelColorCached; // 0x164
	private Color m_OriginalNameArrowColor; // 0x168
	private bool m_NameArrowColorCached; // 0x178
	private Color m_OriginalNameLineColor; // 0x17C
	private bool m_NameLineColorCached; // 0x18C
	private const float CARD_ANIMATION_INTERVAL = 0.2;
	private const float CARD_POOL_ANIMATION_DELAY = 0.5;
	private uint m_RefreshAllCardDelayCall; // 0x190
	private uint m_RefreshAllCardIndex; // 0x194
	private uint m_CardPoolAnimDelayCall; // 0x198
	private bool m_IsAnimationPlaying; // 0x19C
	private bool m_IsCurrentAnimSingle; // 0x19D
	private uint m_CurrentAnimSingleIndex; // 0x1A0
	private string m_ExpectedNormalInFinishEvt; // 0x1A8
	private string m_ExpectedBigInFinishEvt; // 0x1B0
	private string m_CurrentCardPoolAnimClip; // 0x1B8
	private bool m_IsPlayingEntranceAnim; // 0x1C0
	private uint m_EntranceAnimDelayCall; // 0x1C4
	private uint m_EntranceAnimIndex; // 0x1C8

	// Methods

	// RVA: 0x1E22C80 Offset: 0x1E22C80 VA: 0x1E22C80
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E22D2C Offset: 0x1E22D2C VA: 0x1E22D2C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E22FAC Offset: 0x1E22FAC VA: 0x1E22FAC
	private void InitPoolItemTransformDict() { }

	// RVA: 0x1E23180 Offset: 0x1E23180 VA: 0x1E23180
	public Transform GetPoolItemTransform(uint index) { }

	// RVA: 0x1E23244 Offset: 0x1E23244 VA: 0x1E23244
	public void SetViewData(UIModelDrawShop.DrawShopContentDataBase contentData, bool isRefreshAllUI = true) { }

	// RVA: 0x1E23304 Offset: 0x1E23304 VA: 0x1E23304
	private void RefreshAllUI() { }

	// RVA: 0x1E23C1C Offset: 0x1E23C1C VA: 0x1E23C1C Slot: 56
	protected virtual void SetCommonData(UIModelDrawShop.DrawShopContentDataBase contentData) { }

	// RVA: 0x1E2336C Offset: 0x1E2336C VA: 0x1E2336C
	private void RefreshChangeSkin() { }

	// RVA: 0x1E23F64 Offset: 0x1E23F64 VA: 0x1E23F64
	private void RefreshCardPoolEntranceVFX() { }

	// RVA: 0x1E24414 Offset: 0x1E24414 VA: 0x1E24414
	private void DestroyCardPoolEntranceVFX() { }

	// RVA: 0x1E242F4 Offset: 0x1E242F4 VA: 0x1E242F4
	private void RefreshCardPoolTextColor() { }

	// RVA: 0x1E24528 Offset: 0x1E24528 VA: 0x1E24528
	private void ApplyWidgetTextColor(UIWidget widget, string hexColor, ref Color originalColor, ref bool cached) { }

	// RVA: 0x1E246A0 Offset: 0x1E246A0 VA: 0x1E246A0
	private static bool TryParseHexColor(string hex, out Color color) { }

	// RVA: 0x1E24854 Offset: 0x1E24854 VA: 0x1E24854 Slot: 57
	protected virtual void CreatCardPoolShowUI() { }

	// RVA: 0x1E24A50 Offset: 0x1E24A50 VA: 0x1E24A50 Slot: 58
	protected virtual UIModelDrawShop.EDrawShopWheelCustomType GetCardPoolShowCustomType() { }

	// RVA: 0x1E24AC0 Offset: 0x1E24AC0 VA: 0x1E24AC0 Slot: 59
	protected virtual UIDrawShopCommonCardPoolShowController OpenCardPoolShowController(UIModelDrawShop.EDrawShopWheelCustomType customType) { }

	// RVA: 0x1E24FEC Offset: 0x1E24FEC VA: 0x1E24FEC Slot: 60
	protected virtual void RefreshTopCardPoolBG() { }

	// RVA: 0x1E25180 Offset: 0x1E25180 VA: 0x1E25180
	public void RefreshCDNTexture(UINetworkTexture cdnTexture, string cdnUrl) { }

	// RVA: 0x1E23E8C Offset: 0x1E23E8C VA: 0x1E23E8C
	protected string GetChangeSkinCDNUrl(string cdnUrl, string language) { }

	// RVA: 0x1E23660 Offset: 0x1E23660 VA: 0x1E23660
	private void RefreshVFX() { }

	// RVA: 0x1E23B84 Offset: 0x1E23B84 VA: 0x1E23B84
	private void RefreshAwardList() { }

	// RVA: 0x1E25470 Offset: 0x1E25470 VA: 0x1E25470 Slot: 61
	public virtual void RefreshAwardByIndex(uint index) { }

	// RVA: 0x1E2585C Offset: 0x1E2585C VA: 0x1E2585C Slot: 62
	protected virtual UIDrawShopUnlimitedCardPoolItemController OpenCardPoolItemController(Transform parentTransform) { }

	// RVA: 0x1E25934 Offset: 0x1E25934 VA: 0x1E25934 Slot: 63
	protected virtual bool TryGetGoodsInfo(uint goodsId, out BaseItemInfo itemInfo, out bool isRemove, out bool isRare, out UIModelDrawShop.RepeatChangeItemInfo repeatChangeInfo) { }

	// RVA: 0x1E25C90 Offset: 0x1E25C90 VA: 0x1E25C90 Slot: 64
	protected virtual void OnTitleClick() { }

	// RVA: 0x1E25FC0 Offset: 0x1E25FC0 VA: 0x1E25FC0
	public void ClearSelectedState() { }

	// RVA: 0x1E26270 Offset: 0x1E26270 VA: 0x1E26270
	public void RefreshCardPoolAnimationDisplay(bool isSingle, uint index) { }

	// RVA: 0x1E26B74 Offset: 0x1E26B74 VA: 0x1E26B74 Slot: 65
	public virtual string GetGrandPrizeAnimationClip01() { }

	// RVA: 0x1E26BF4 Offset: 0x1E26BF4 VA: 0x1E26BF4 Slot: 66
	public virtual string GetGrandPrizeAnimationClip02() { }

	// RVA: 0x1E26C74 Offset: 0x1E26C74 VA: 0x1E26C74
	private void RefreshSingleCard(uint index) { }

	// RVA: 0x1E26E28 Offset: 0x1E26E28 VA: 0x1E26E28
	private void RefreshOtherItemStates(uint excludeIndex) { }

	// RVA: 0x1E27030 Offset: 0x1E27030 VA: 0x1E27030
	public void RefreshAllItemStates() { }

	// RVA: 0x1E27218 Offset: 0x1E27218 VA: 0x1E27218
	private void RefreshAllCard() { }

	// RVA: 0x1E27330 Offset: 0x1E27330 VA: 0x1E27330
	private void DoRefreshNextCard() { }

	// RVA: 0x1E2727C Offset: 0x1E2727C VA: 0x1E2727C
	private void CancelRefreshAllCardDelayCall() { }

	// RVA: 0x1E26AC0 Offset: 0x1E26AC0 VA: 0x1E26AC0
	private void CancelCardPoolAnimDelayCall() { }

	// RVA: 0x1E274A8 Offset: 0x1E274A8 VA: 0x1E274A8
	private void CancelEntranceAnimDelayCall() { }

	// RVA: 0x1E2755C Offset: 0x1E2755C VA: 0x1E2755C
	public bool IsPlayingEntranceAnimation() { }

	// RVA: 0x1E275B4 Offset: 0x1E275B4 VA: 0x1E275B4
	public void HideAllItemsForEntrance() { }

	// RVA: 0x1E27800 Offset: 0x1E27800 VA: 0x1E27800
	public void PlayPoolEntranceAnimation() { }

	// RVA: 0x1E27BB0 Offset: 0x1E27BB0 VA: 0x1E27BB0
	private void DoPlayNextEntranceAnim() { }

	// RVA: 0x1E27FA0 Offset: 0x1E27FA0 VA: 0x1E27FA0
	public void StopEntranceAnimationDisplay() { }

	// RVA: 0x1E28548 Offset: 0x1E28548 VA: 0x1E28548
	public void StopCardPoolAnimationDisplay() { }

	// RVA: 0x1E287E0 Offset: 0x1E287E0 VA: 0x1E287E0
	public void RefreshCardPoolImmediateWithFlash(bool isSingle, uint index) { }

	// RVA: 0x1E28B6C Offset: 0x1E28B6C VA: 0x1E28B6C
	private void RefreshAllAwardsWithFlash() { }

	// RVA: 0x1E28A20 Offset: 0x1E28A20 VA: 0x1E28A20
	private void RefreshAwardByIndexWithFlash(uint index) { }

	// RVA: 0x1E268E0 Offset: 0x1E268E0 VA: 0x1E268E0
	private void SetAllItemsMaskActive(bool active) { }

	// RVA: 0x1E267A8 Offset: 0x1E267A8 VA: 0x1E267A8
	private void SetSingleItemMaskActive(uint index, bool active) { }

	// RVA: 0x1E28198 Offset: 0x1E28198 VA: 0x1E28198
	public void SkipToLastFrameOfCardPoolAnimation() { }

	// RVA: 0x1E28E34 Offset: 0x1E28E34 VA: 0x1E28E34
	private void OnAnimEvtOccur(string param) { }

	// RVA: 0x1E28EE0 Offset: 0x1E28EE0 VA: 0x1E28EE0
	private void NotifyAnimationEnd(bool isEntranceAnim = false) { }

	// RVA: 0x1E2912C Offset: 0x1E2912C VA: 0x1E2912C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1E291A8 Offset: 0x1E291A8 VA: 0x1E291A8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1E2942C Offset: 0x1E2942C VA: 0x1E2942C
	private void <RefreshChangeSkin>b__29_0() { }

	[CompilerGenerated]
	// RVA: 0x1E29550 Offset: 0x1E29550 VA: 0x1E29550
	private void <PlayPoolEntranceAnimation>b__81_0() { }

	// RVA: 0x1E29554 Offset: 0x1E29554 VA: 0x1E29554
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E2955C Offset: 0x1E2955C VA: 0x1E2955C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass45_0 // TypeDefIndex: 16557
{

	// Fields
	public UINetworkTexture cdnTexture; // 0x10
	public UIDrawShopUnlimitedCardPoolController <>4__this; // 0x18

	// Methods

	// RVA: 0x1E25468 Offset: 0x1E25468 VA: 0x1E25468
	public void .ctor() { }

	// RVA: 0x1E29564 Offset: 0x1E29564 VA: 0x1E29564
	internal void <RefreshCDNTexture>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass54_0 // TypeDefIndex: 16558
{

	// Fields
	public UIDrawShopUnlimitedCardPoolController <>4__this; // 0x10
	public uint index; // 0x18

	// Methods

	// RVA: 0x1E267A0 Offset: 0x1E267A0 VA: 0x1E267A0
	public void .ctor() { }

	// RVA: 0x1E296AC Offset: 0x1E296AC VA: 0x1E296AC
	internal void <RefreshCardPoolAnimationDisplay>b__0() { }

	// RVA: 0x1E296CC Offset: 0x1E296CC VA: 0x1E296CC
	internal void <RefreshCardPoolAnimationDisplay>b__1() { }
}
