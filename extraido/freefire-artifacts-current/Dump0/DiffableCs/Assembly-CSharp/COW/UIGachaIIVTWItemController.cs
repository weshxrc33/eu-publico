// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaIIVTWItemController : UIBaseController // TypeDefIndex: 20666
{

	// Fields
	protected Action<int, bool> m_onClickFunc; // 0xB0
	protected uint m_GachaID; // 0xB8
	protected UIGachaIIV1_TWIIVItemView m_View; // 0xC0
	private UIModelGacha m_ModelGacha; // 0xC8
	protected int m_Idx; // 0xD0
	protected GachaShowItem m_GachaShowItem; // 0xD8
	protected BaseItemInfo m_Info; // 0xE0
	private bool m_CDNReady; // 0xE8

	// Properties
	public int Index { get; }
	public BaseItemInfo Info { get; }

	// Methods

	// RVA: 0x31ADB94 Offset: 0x31ADB94 VA: 0x31ADB94
	public int get_Index() { }

	// RVA: 0x31A8F7C Offset: 0x31A8F7C VA: 0x31A8F7C
	public BaseItemInfo get_Info() { }

	// RVA: 0x31ADBF4 Offset: 0x31ADBF4 VA: 0x31ADBF4
	public static ResourceID GetResourceID() { }

	// RVA: 0x31ADCA8 Offset: 0x31ADCA8 VA: 0x31ADCA8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x31ADF78 Offset: 0x31ADF78 VA: 0x31ADF78 Slot: 40
	public override void Hide() { }

	// RVA: 0x31AE170 Offset: 0x31AE170 VA: 0x31AE170 Slot: 39
	public override void Show() { }

	// RVA: 0x31A9D60 Offset: 0x31A9D60 VA: 0x31A9D60
	public void InitOnClickFunc(Action<int, bool> onClick) { }

	// RVA: 0x31AE2E8 Offset: 0x31AE2E8 VA: 0x31AE2E8
	protected void OnBtnTipClick() { }

	// RVA: 0x31A9FC8 Offset: 0x31A9FC8 VA: 0x31A9FC8
	public void SetCDNReady(bool cndReady) { }

	// RVA: 0x31AA05C Offset: 0x31AA05C VA: 0x31AA05C
	public void SetViewInfo(uint gachaID, int idx, GachaShowItem info, bool isShowDropUp = false) { }

	// RVA: 0x31AE464 Offset: 0x31AE464 VA: 0x31AE464 Slot: 56
	protected virtual void OnSetViewInfo() { }

	// RVA: 0x31AE4C0 Offset: 0x31AE4C0 VA: 0x31AE4C0 Slot: 57
	protected virtual void SetQualityBG(int Quality, UISprite QualityBG, bool bRareItem) { }

	// RVA: 0x31A9DD0 Offset: 0x31A9DD0 VA: 0x31A9DD0
	public void ShowView(UIGachaIIVTWItemController.ViewStage stage, float alpha = 1) { }

	// RVA: 0x31AE7B8 Offset: 0x31AE7B8 VA: 0x31AE7B8
	protected void PlayTranslucentAudio() { }

	// RVA: 0x31AE898 Offset: 0x31AE898 VA: 0x31AE898
	protected void PlayGetRewardAudio() { }

	// RVA: 0x31AE978 Offset: 0x31AE978 VA: 0x31AE978 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x31AE9DC Offset: 0x31AE9DC VA: 0x31AE9DC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x31AE738 Offset: 0x31AE738 VA: 0x31AE738
	public void PlayLoopAnim() { }

	// RVA: 0x31AE0F0 Offset: 0x31AE0F0 VA: 0x31AE0F0
	public void ResetAnim() { }

	// RVA: 0x31AE36C Offset: 0x31AE36C VA: 0x31AE36C
	private void ResizeItemIconSize() { }

	// RVA: 0x31AEA40 Offset: 0x31AEA40 VA: 0x31AEA40
	public void .ctor() { }

	// RVA: 0x31AEAC8 Offset: 0x31AEAC8 VA: 0x31AEAC8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x31AEAD0 Offset: 0x31AEAD0 VA: 0x31AEAD0
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x31AEAD8 Offset: 0x31AEAD8 VA: 0x31AEAD8
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x31AEAE0 Offset: 0x31AEAE0 VA: 0x31AEAE0
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x31AEAE8 Offset: 0x31AEAE8 VA: 0x31AEAE8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ViewStage // TypeDefIndex: 20665
{

	// Fields
	public int value__; // 0x0
	public const UIGachaIIVTWItemController.ViewStage NORMAL = 0;
	public const UIGachaIIVTWItemController.ViewStage TRANSLUCENT = 1;
	public const UIGachaIIVTWItemController.ViewStage HIGHLIGHT = 2;
	public const UIGachaIIVTWItemController.ViewStage SELECTED = 3;
	public const UIGachaIIVTWItemController.ViewStage GET_REWARD = 4;
}
