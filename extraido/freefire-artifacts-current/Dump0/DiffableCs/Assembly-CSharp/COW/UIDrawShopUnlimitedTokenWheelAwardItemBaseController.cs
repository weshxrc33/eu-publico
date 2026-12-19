// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIDrawShopUnlimitedTokenWheelAwardItemBaseController : UIBaseController // TypeDefIndex: 16577
{

	// Fields
	private const string VFX_RED_QUALITY = "UIFX_DRAWSHOPWHEEL_BIGPRIZE_UP_RED";
	private const string VFX_YELLOW_QUALITY = "UIFX_DRAWSHOPWHEEL_BIGPRIZE_UP_YELLOW";
	public UIDrawShopUnlimitedTokenWheelAwardItemViewSetting m_View; // 0xB0
	protected UIModelDrawShop m_ModelDrawShop; // 0xB8
	protected UIModelGacha m_ModelGacha; // 0xC0
	public DrawShopWheelExchangeDesc m_ExchangeItemDesc; // 0xC8
	protected BaseItemInfo m_ItemInfo; // 0xD0
	protected bool m_IsCanClaim; // 0xD8
	protected int m_Index; // 0xDC
	protected uint m_DrawShopId; // 0xE0
	private bool m_UsingCustomItemIcon; // 0xE4
	private GameObject m_CanExchangeVFX; // 0xE8
	private ResourceID m_CanExchangeVFXResId; // 0xF0
	protected bool m_IsBigCDN; // 0xF4
	private Color m_DefaultPriceOrBGColor; // 0xF8

	// Methods

	// RVA: 0x1E39CF0 Offset: 0x1E39CF0 VA: 0x1E39CF0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E39F70 Offset: 0x1E39F70 VA: 0x1E39F70 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1E3A0F8 Offset: 0x1E3A0F8 VA: 0x1E3A0F8 Slot: 56
	public virtual void SetViewData(uint drawShopId, DrawShopWheelExchangeDesc exchangeItemDesc, bool usingCustomItemIcon = false) { }

	// RVA: 0x1E3A424 Offset: 0x1E3A424 VA: 0x1E3A424
	public uint GetDrawShopId() { }

	// RVA: 0x1E3A47C Offset: 0x1E3A47C VA: 0x1E3A47C Slot: 57
	protected virtual void RefreshItemShow() { }

	// RVA: 0x1E3A6C8 Offset: 0x1E3A6C8 VA: 0x1E3A6C8 Slot: 58
	protected virtual BaseItemInfo CreateBaseItemInfo(DrawShopWheelExchangeDesc exchangeItemDesc) { }

	// RVA: 0x1E3A78C Offset: 0x1E3A78C VA: 0x1E3A78C Slot: 59
	protected virtual bool IsItemOwned(DrawShopWheelExchangeDesc exchangeItemDesc) { }

	// RVA: 0x1E3A7FC Offset: 0x1E3A7FC VA: 0x1E3A7FC Slot: 60
	public virtual void UpdateStateDisplay() { }

	// RVA: 0x1E3A920 Offset: 0x1E3A920 VA: 0x1E3A920 Slot: 61
	protected virtual void RefreshTokenState() { }

	// RVA: 0x1E3A28C Offset: 0x1E3A28C VA: 0x1E3A28C
	private void RefreshPriceOrBGColor() { }

	// RVA: 0x1E3B128 Offset: 0x1E3B128 VA: 0x1E3B128 Slot: 62
	protected virtual void RefreshTokenNumberLabelWithDiamondText() { }

	// RVA: 0x1E3AE14 Offset: 0x1E3AE14 VA: 0x1E3AE14
	private void SetMainCurrencyIcon(UISprite sprite) { }

	// RVA: 0x1E3B1E4 Offset: 0x1E3B1E4 VA: 0x1E3B1E4 Slot: 63
	protected virtual void RefreshTokenStateVFX() { }

	// RVA: 0x1E3B37C Offset: 0x1E3B37C VA: 0x1E3B37C
	private void LoadCanExchangeVFX(string vfxName) { }

	// RVA: 0x1E39FD4 Offset: 0x1E39FD4 VA: 0x1E39FD4
	private void DestroyCanExchangeVFX() { }

	// RVA: 0x1E3B6C4 Offset: 0x1E3B6C4 VA: 0x1E3B6C4 Slot: 64
	protected virtual void SetQualityBG(int quality, UISprite qualityBG, bool isRareItem) { }

	// RVA: 0x1E3B86C Offset: 0x1E3B86C VA: 0x1E3B86C
	private void OnAwardBtnClick() { }

	// RVA: 0x1E3AF74 Offset: 0x1E3AF74 VA: 0x1E3AF74
	private static bool TryParseHexColor(string hex, out Color color) { }

	// RVA: 0x1E3BAB4 Offset: 0x1E3BAB4 VA: 0x1E3BAB4
	public void .ctor() { }

	// RVA: 0x1E3BB6C Offset: 0x1E3BB6C VA: 0x1E3BB6C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E3BB74 Offset: 0x1E3BB74 VA: 0x1E3BB74
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 16575
{

	// Fields
	public int savedLeftAbs; // 0x10
	public int savedRightAbs; // 0x14
	public UIDrawShopUnlimitedTokenWheelAwardItemBaseController <>4__this; // 0x18

	// Methods

	// RVA: 0x1E3AE0C Offset: 0x1E3AE0C VA: 0x1E3AE0C
	public void .ctor() { }

	// RVA: 0x1E3BB7C Offset: 0x1E3BB7C VA: 0x1E3BB7C
	internal void <RefreshTokenState>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_1 // TypeDefIndex: 16576
{

	// Fields
	public int savedLeftAbs; // 0x10
	public int savedRightAbs; // 0x14
	public UIDrawShopUnlimitedTokenWheelAwardItemBaseController <>4__this; // 0x18

	// Methods

	// RVA: 0x1E3AF6C Offset: 0x1E3AF6C VA: 0x1E3AF6C
	public void .ctor() { }

	// RVA: 0x1E3BCE4 Offset: 0x1E3BCE4 VA: 0x1E3BCE4
	internal void <RefreshTokenState>b__1() { }
}
