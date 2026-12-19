// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMatchResultSpecialBonusItemController : UIBaseController // TypeDefIndex: 21672
{

	// Fields
	private UIHudMatchResultSpecialBonusItemView m_View; // 0xB0
	private string m_TipsDesc; // 0xB8

	// Methods

	// RVA: 0x36FB8E8 Offset: 0x36FB8E8 VA: 0x36FB8E8
	public static ResourceID GetResourceID() { }

	// RVA: 0x36FB994 Offset: 0x36FB994 VA: 0x36FB994 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36FBC98 Offset: 0x36FBC98 VA: 0x36FBC98 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x36FBCFC Offset: 0x36FBCFC VA: 0x36FBCFC
	public void SetViewData(uint specicalBonusType, uint matchMode, uint param = 0, bool isNoStar = false, bool isNoReward = false) { }

	// RVA: 0x36FC908 Offset: 0x36FC908 VA: 0x36FC908
	private void SetNormalStyleTip(string desc) { }

	// RVA: 0x36FCBAC Offset: 0x36FCBAC VA: 0x36FCBAC
	private void OnTipsBtnClick() { }

	// RVA: 0x36FC994 Offset: 0x36FC994 VA: 0x36FC994
	private void RefreshToxicLabels(bool isNoStar, bool isNoReward) { }

	// RVA: 0x36FCC98 Offset: 0x36FCC98 VA: 0x36FCC98
	public void .ctor() { }

	// RVA: 0x36FCD38 Offset: 0x36FCD38 VA: 0x36FCD38
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36FCD40 Offset: 0x36FCD40 VA: 0x36FCD40
	public void <>iFixBaseProxy_OnUIDestory() { }
}
