// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaPreviewItemController : UIBaseController // TypeDefIndex: 20909
{

	// Fields
	private UIGachaShowRewardItemView m_View; // 0xB0
	private GachaShowItem m_GachaShowItem; // 0xB8
	private BaseItemInfo m_Data; // 0xC0
	private UIModelGacha m_ModelGacha; // 0xC8
	private static bool m_IsShowDropUp; // 0x0
	private static uint m_CurrentGachaID; // 0x4

	// Properties
	public static uint CurrentGachaID { set; }
	public static bool IsShowDropUp { set; }

	// Methods

	// RVA: 0x32E3694 Offset: 0x32E3694 VA: 0x32E3694
	public static void set_CurrentGachaID(uint value) { }

	// RVA: 0x32E371C Offset: 0x32E371C VA: 0x32E371C
	public static void set_IsShowDropUp(bool value) { }

	// RVA: 0x32E37A4 Offset: 0x32E37A4 VA: 0x32E37A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x32E3850 Offset: 0x32E3850 VA: 0x32E3850 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32E3ADC Offset: 0x32E3ADC VA: 0x32E3ADC
	public void OnItemBtnUnSelect() { }

	// RVA: 0x32E3B50 Offset: 0x32E3B50 VA: 0x32E3B50
	public void OnItemBtnSelect() { }

	// RVA: 0x32E3D8C Offset: 0x32E3D8C VA: 0x32E3D8C
	public void SetViewData(GachaShowItem gachaShowItem) { }

	// RVA: 0x32E3E74 Offset: 0x32E3E74 VA: 0x32E3E74
	private void RefreshDataItem(BaseItemInfo data) { }

	// RVA: 0x32E431C Offset: 0x32E431C VA: 0x32E431C
	public void SetQualityBG(int Quality, UISprite QualityBG, UISprite QualityNameBG01) { }

	// RVA: 0x32E4700 Offset: 0x32E4700 VA: 0x32E4700
	public void .ctor() { }

	// RVA: 0x32E4788 Offset: 0x32E4788 VA: 0x32E4788
	public void <>iFixBaseProxy_OnUIInit() { }
}
