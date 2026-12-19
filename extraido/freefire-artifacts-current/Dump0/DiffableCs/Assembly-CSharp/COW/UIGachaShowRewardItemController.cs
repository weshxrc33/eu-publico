// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaShowRewardItemController : UIEasyListItemController // TypeDefIndex: 20742
{

	// Fields
	private UIGachaShowRewardItemView m_View; // 0xC8
	private GachaShowItem m_GachaShowItem; // 0xD0
	private BaseItemInfo m_Data; // 0xD8
	private UIModelGacha m_ModelGacha; // 0xE0
	private static bool m_IsShowDropUp; // 0x0
	private static uint m_CurrentGachaID; // 0x4

	// Properties
	public static uint CurrentGachaID { set; }
	public static bool IsShowDropUp { set; }

	// Methods

	// RVA: 0x322F604 Offset: 0x322F604 VA: 0x322F604
	public static void set_CurrentGachaID(uint value) { }

	// RVA: 0x322F68C Offset: 0x322F68C VA: 0x322F68C
	public static void set_IsShowDropUp(bool value) { }

	// RVA: 0x322F714 Offset: 0x322F714 VA: 0x322F714
	public static ResourceID GetResourceID() { }

	// RVA: 0x322F7C0 Offset: 0x322F7C0 VA: 0x322F7C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x322FA4C Offset: 0x322FA4C VA: 0x322FA4C Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x322FACC Offset: 0x322FACC VA: 0x322FACC Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x322FC58 Offset: 0x322FC58 VA: 0x322FC58 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x322FDFC Offset: 0x322FDFC VA: 0x322FDFC
	private void RefreshDataItem(BaseItemInfo data) { }

	// RVA: 0x32302A4 Offset: 0x32302A4 VA: 0x32302A4
	public void SetQualityBG(int Quality, UISprite QualityBG, UISprite QualityNameBG01) { }

	// RVA: 0x3230688 Offset: 0x3230688 VA: 0x3230688
	public void SetIsLegendRewardPool() { }

	// RVA: 0x3230784 Offset: 0x3230784 VA: 0x3230784
	private void OnLegendItemBtnClick() { }

	// RVA: 0x3230938 Offset: 0x3230938 VA: 0x3230938
	public void .ctor() { }

	// RVA: 0x3230940 Offset: 0x3230940 VA: 0x3230940
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3230948 Offset: 0x3230948 VA: 0x3230948
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }

	// RVA: 0x3230950 Offset: 0x3230950 VA: 0x3230950
	public void <>iFixBaseProxy_OnItemBtnSelect() { }
}
