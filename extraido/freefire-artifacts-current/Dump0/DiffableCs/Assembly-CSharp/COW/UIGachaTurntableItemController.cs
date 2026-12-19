// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaTurntableItemController : UIBaseController // TypeDefIndex: 20820
{

	// Fields
	private uint m_GachaID; // 0xAC
	private UIGachaTurntableItemView m_View; // 0xB0
	private int m_Idx; // 0xB8
	private BaseItemInfo m_Info; // 0xC0
	private GameObject m_FlickerEffect; // 0xC8

	// Properties
	public int Index { get; }
	public BaseItemInfo Info { get; }

	// Methods

	// RVA: 0x328F8E8 Offset: 0x328F8E8 VA: 0x328F8E8
	public int get_Index() { }

	// RVA: 0x328F948 Offset: 0x328F948 VA: 0x328F948
	public BaseItemInfo get_Info() { }

	// RVA: 0x328F9A8 Offset: 0x328F9A8 VA: 0x328F9A8
	public static ResourceID GetResourceID() { }

	// RVA: 0x328FA54 Offset: 0x328FA54 VA: 0x328FA54 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x328FCB0 Offset: 0x328FCB0 VA: 0x328FCB0
	private void OnBtnTipClick() { }

	// RVA: 0x328FE78 Offset: 0x328FE78 VA: 0x328FE78
	public void SetViewInfo(uint gachaID, int idx, BaseItemInfo info, bool isShowDropUp = false) { }

	// RVA: 0x3290270 Offset: 0x3290270 VA: 0x3290270
	public void ShowView(UIGachaTurntableItemController.ViewStage stage, float alpha = 1) { }

	// RVA: 0x3290474 Offset: 0x3290474 VA: 0x3290474
	private void PlaySelectedAudio() { }

	// RVA: 0x32906F4 Offset: 0x32906F4 VA: 0x32906F4
	private void PlayGetRewardAudio() { }

	// RVA: 0x32907D4 Offset: 0x32907D4 VA: 0x32907D4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3290838 Offset: 0x3290838 VA: 0x3290838 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x329089C Offset: 0x329089C VA: 0x329089C
	public void PlayAnim() { }

	// RVA: 0x32909A4 Offset: 0x32909A4 VA: 0x32909A4
	public void ResetAnim() { }

	// RVA: 0x3290554 Offset: 0x3290554 VA: 0x3290554
	private GameObject GetFlickerEffect() { }

	// RVA: 0x3290A8C Offset: 0x3290A8C VA: 0x3290A8C
	public void .ctor() { }

	// RVA: 0x3290B14 Offset: 0x3290B14 VA: 0x3290B14
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3290B1C Offset: 0x3290B1C VA: 0x3290B1C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3290B24 Offset: 0x3290B24 VA: 0x3290B24
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ViewStage // TypeDefIndex: 20819
{

	// Fields
	public int value__; // 0x0
	public const UIGachaTurntableItemController.ViewStage NORMAL = 0;
	public const UIGachaTurntableItemController.ViewStage TRANSLUCENT = 1;
	public const UIGachaTurntableItemController.ViewStage HIGHLIGHT = 2;
	public const UIGachaTurntableItemController.ViewStage SELECTED = 3;
	public const UIGachaTurntableItemController.ViewStage GET_REWARD = 4;
}
