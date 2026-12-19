// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIFrontEndPreviewHairStyleLevelBaseController : UIFrontEndPreviewUIComponentTemplateBaseController<UIFrontEndPreviewHairStyleLevelBaseView> // TypeDefIndex: 24245
{

	// Fields
	private List<UIToggleButton> m_HairStyleBtn; // 0xD8
	private UIFrontEndPreviewHairStyleLevelBaseController.EClothesStyleLevel m_SelectStyle; // 0xE0

	// Methods

	// RVA: 0x4320D08 Offset: 0x4320D08 VA: 0x4320D08 Slot: 57
	protected override void InitView() { }

	// RVA: 0x4320E74 Offset: 0x4320E74 VA: 0x4320E74
	private void InitHairStyleBtnList() { }

	// RVA: 0x4321538 Offset: 0x4321538 VA: 0x4321538
	private void OnBtnHairStyleConClick() { }

	// RVA: 0x4321690 Offset: 0x4321690 VA: 0x4321690
	private void OnBtnSpreadCLick() { }

	// RVA: 0x4321758 Offset: 0x4321758 VA: 0x4321758
	public void ClickDefaultHairStyle() { }

	// RVA: 0x4321878 Offset: 0x4321878 VA: 0x4321878
	public void ClickDefaultEpicClothStyle() { }

	[UnityMessage]
	// RVA: 0x43219E4 Offset: 0x43219E4 VA: 0x43219E4
	private void RefreshHairStyleItemByLv(int level) { }

	// RVA: 0x4321E38 Offset: 0x4321E38 VA: 0x4321E38
	public void RefreshHairStyleShow() { }

	// RVA: 0x4321FC8 Offset: 0x4321FC8 VA: 0x4321FC8
	public bool IsSelectItemAbReady() { }

	// RVA: 0x43220AC Offset: 0x43220AC VA: 0x43220AC
	public bool IsHairUpStyle() { }

	// RVA: 0x4322144 Offset: 0x4322144 VA: 0x4322144
	public void SetHairStyleIconVisble(bool isVisble) { }

	// RVA: 0x43222CC Offset: 0x43222CC VA: 0x43222CC
	public void SetEpicClothStyleIconVisble(bool isVisble) { }

	// RVA: 0x43223FC Offset: 0x43223FC VA: 0x43223FC
	protected void .ctor() { }

	// RVA: 0x4322454 Offset: 0x4322454 VA: 0x4322454
	public void <>iFixBaseProxy_InitView() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EClothesStyleLevel // TypeDefIndex: 24244
{

	// Fields
	public int value__; // 0x0
	public const UIFrontEndPreviewHairStyleLevelBaseController.EClothesStyleLevel Level0 = 0;
	public const UIFrontEndPreviewHairStyleLevelBaseController.EClothesStyleLevel Level1 = 1;
	public const UIFrontEndPreviewHairStyleLevelBaseController.EClothesStyleLevel Level2 = 2;
	public const UIFrontEndPreviewHairStyleLevelBaseController.EClothesStyleLevel Level3 = 3;
}
