// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILuckyBagItemController : UIEasyListItemController // TypeDefIndex: 22659
{

	// Fields
	private UILuckyBagItemView m_View; // 0xC8
	private ClanLuckyBag m_Data; // 0xD0
	private UIModelClan.LuckyBagState m_LuckyBagState; // 0xD8
	private UIModelClan m_ModelClan; // 0xE0

	// Methods

	// RVA: 0x3C01838 Offset: 0x3C01838 VA: 0x3C01838
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C018E4 Offset: 0x3C018E4 VA: 0x3C018E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C01C34 Offset: 0x3C01C34 VA: 0x3C01C34 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3C01C98 Offset: 0x3C01C98 VA: 0x3C01C98 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3C01DE4 Offset: 0x3C01DE4 VA: 0x3C01DE4
	private void RefreshView() { }

	// RVA: 0x3C01E88 Offset: 0x3C01E88 VA: 0x3C01E88
	private void RefreshDrawBtnByState() { }

	// RVA: 0x3C01FD4 Offset: 0x3C01FD4 VA: 0x3C01FD4
	private void RefreshDrawTimes() { }

	// RVA: 0x3C02568 Offset: 0x3C02568 VA: 0x3C02568
	private void RefreshCountDownLabel() { }

	// RVA: 0x3C026A8 Offset: 0x3C026A8 VA: 0x3C026A8
	private void OnCountDownFinish() { }

	// RVA: 0x3C020B4 Offset: 0x3C020B4 VA: 0x3C020B4
	private void RefreshLuckyBagMessage() { }

	// RVA: 0x3C02340 Offset: 0x3C02340 VA: 0x3C02340
	private void RefreshLuckyBagSprite() { }

	// RVA: 0x3C02768 Offset: 0x3C02768 VA: 0x3C02768
	private void OnDrawBtnClick() { }

	// RVA: 0x3C0296C Offset: 0x3C0296C VA: 0x3C0296C
	private void OnLuckyBagBtnClick() { }

	// RVA: 0x3C02B78 Offset: 0x3C02B78 VA: 0x3C02B78
	private void OnLuckyBagMessageClick() { }

	// RVA: 0x3C02A78 Offset: 0x3C02A78 VA: 0x3C02A78
	private string GetLuckyBagDescriptionByLevel(uint level) { }

	// RVA: 0x3C01024 Offset: 0x3C01024 VA: 0x3C01024
	public void EnbaleAnimation(bool v) { }

	// RVA: 0x3C02CFC Offset: 0x3C02CFC VA: 0x3C02CFC
	public void .ctor() { }

	// RVA: 0x3C02D04 Offset: 0x3C02D04 VA: 0x3C02D04
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C02D0C Offset: 0x3C02D0C VA: 0x3C02D0C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
