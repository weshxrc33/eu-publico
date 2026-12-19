// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaSilverbladeBuyBtnController : UIGachaBuyBtnController // TypeDefIndex: 20743
{

	// Fields
	private UIGachaSilverbladeBuyBtnView m_SilverbladeBuyBtnView; // 0x140

	// Methods

	// RVA: 0x3230958 Offset: 0x3230958 VA: 0x3230958
	public static ResourceID GetResourceID() { }

	// RVA: 0x3230A0C Offset: 0x3230A0C VA: 0x3230A0C Slot: 58
	protected override void InitBuyBtnBaseView() { }

	// RVA: 0x3230A7C Offset: 0x3230A7C VA: 0x3230A7C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3230C38 Offset: 0x3230C38 VA: 0x3230C38 Slot: 70
	protected override UIGachaBuyBtnPopMenuItemController CreatePopMenuItem() { }

	// RVA: 0x3230D1C Offset: 0x3230D1C VA: 0x3230D1C Slot: 86
	public override void PurchaseSingle(uint chestID, UIModelGacha.GachaDrawType type, bool isRepurchase = false) { }

	// RVA: 0x3230FA4 Offset: 0x3230FA4 VA: 0x3230FA4 Slot: 87
	public override void PurchaseMulti(uint chestID, UIModelGacha.GachaDrawType type, bool isRepurchase = false) { }

	// RVA: 0x32312B0 Offset: 0x32312B0 VA: 0x32312B0 Slot: 80
	protected override void SetOneLimitPercentLabel(uint chestID) { }

	// RVA: 0x3231314 Offset: 0x3231314 VA: 0x3231314
	public void ShowOnceUIFX() { }

	// RVA: 0x3231370 Offset: 0x3231370 VA: 0x3231370
	public void .ctor() { }

	// RVA: 0x3231378 Offset: 0x3231378 VA: 0x3231378
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3231380 Offset: 0x3231380 VA: 0x3231380
	public UIGachaBuyBtnPopMenuItemController <>iFixBaseProxy_CreatePopMenuItem() { }

	// RVA: 0x3231388 Offset: 0x3231388 VA: 0x3231388
	public void <>iFixBaseProxy_PurchaseSingle(uint P0, UIModelGacha.GachaDrawType P1, bool P2) { }

	// RVA: 0x3231390 Offset: 0x3231390 VA: 0x3231390
	public void <>iFixBaseProxy_PurchaseMulti(uint P0, UIModelGacha.GachaDrawType P1, bool P2) { }

	// RVA: 0x3231398 Offset: 0x3231398 VA: 0x3231398
	public void <>iFixBaseProxy_SetOneLimitPercentLabel(uint P0) { }
}
