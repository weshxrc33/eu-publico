// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISH_GachaItemController : UIBaseController // TypeDefIndex: 20871
{

	// Fields
	protected Action<int, bool> m_onClickFunc; // 0xB0
	protected uint m_GachaID; // 0xB8
	protected UISH_GachaItemView m_View; // 0xC0
	private UIModelGacha m_ModelGacha; // 0xC8
	protected int m_Idx; // 0xD0
	protected GachaShowItem m_GachaShowItem; // 0xD8
	protected BaseItemInfo m_Info; // 0xE0
	private bool m_CDNReady; // 0xE8

	// Properties
	public int Index { get; }
	public BaseItemInfo Info { get; }

	// Methods

	// RVA: 0x32C0F94 Offset: 0x32C0F94 VA: 0x32C0F94
	public int get_Index() { }

	// RVA: 0x32BD324 Offset: 0x32BD324 VA: 0x32BD324
	public BaseItemInfo get_Info() { }

	// RVA: 0x32C0FF4 Offset: 0x32C0FF4 VA: 0x32C0FF4
	public static ResourceID GetResourceID() { }

	// RVA: 0x32C10A8 Offset: 0x32C10A8 VA: 0x32C10A8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32C1378 Offset: 0x32C1378 VA: 0x32C1378 Slot: 40
	public override void Hide() { }

	// RVA: 0x32C1570 Offset: 0x32C1570 VA: 0x32C1570 Slot: 39
	public override void Show() { }

	// RVA: 0x32BDF38 Offset: 0x32BDF38 VA: 0x32BDF38
	public void InitOnClickFunc(Action<int, bool> onClick) { }

	// RVA: 0x32C16E8 Offset: 0x32C16E8 VA: 0x32C16E8
	protected void OnBtnTipClick() { }

	// RVA: 0x32BE1A0 Offset: 0x32BE1A0 VA: 0x32BE1A0
	public void SetCDNReady(bool cndReady) { }

	// RVA: 0x32BE234 Offset: 0x32BE234 VA: 0x32BE234
	public void SetViewInfo(uint gachaID, int idx, GachaShowItem info, bool isShowDropUp = false) { }

	// RVA: 0x32C1864 Offset: 0x32C1864 VA: 0x32C1864 Slot: 56
	protected virtual void OnSetViewInfo() { }

	// RVA: 0x32C18C0 Offset: 0x32C18C0 VA: 0x32C18C0 Slot: 57
	protected virtual void SetQualityBG(int Quality, UISprite QualityBG, bool bRareItem) { }

	// RVA: 0x32BDFA8 Offset: 0x32BDFA8 VA: 0x32BDFA8
	public void ShowView(UISH_GachaItemController.ViewStage stage, float alpha = 1) { }

	// RVA: 0x32C1BB8 Offset: 0x32C1BB8 VA: 0x32C1BB8
	protected void PlayTranslucentAudio() { }

	// RVA: 0x32C1C98 Offset: 0x32C1C98 VA: 0x32C1C98
	protected void PlayGetRewardAudio() { }

	// RVA: 0x32C1D78 Offset: 0x32C1D78 VA: 0x32C1D78 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x32C1DDC Offset: 0x32C1DDC VA: 0x32C1DDC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x32C1B38 Offset: 0x32C1B38 VA: 0x32C1B38
	public void PlayLoopAnim() { }

	// RVA: 0x32C14F0 Offset: 0x32C14F0 VA: 0x32C14F0
	public void ResetAnim() { }

	// RVA: 0x32C176C Offset: 0x32C176C VA: 0x32C176C
	private void ResizeItemIconSize() { }

	// RVA: 0x32C1E40 Offset: 0x32C1E40 VA: 0x32C1E40
	public void .ctor() { }

	// RVA: 0x32C1EC8 Offset: 0x32C1EC8 VA: 0x32C1EC8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x32C1ED0 Offset: 0x32C1ED0 VA: 0x32C1ED0
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x32C1ED8 Offset: 0x32C1ED8 VA: 0x32C1ED8
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x32C1EE0 Offset: 0x32C1EE0 VA: 0x32C1EE0
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x32C1EE8 Offset: 0x32C1EE8 VA: 0x32C1EE8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ViewStage // TypeDefIndex: 20870
{

	// Fields
	public int value__; // 0x0
	public const UISH_GachaItemController.ViewStage NORMAL = 0;
	public const UISH_GachaItemController.ViewStage TRANSLUCENT = 1;
	public const UISH_GachaItemController.ViewStage HIGHLIGHT = 2;
	public const UISH_GachaItemController.ViewStage SELECTED = 3;
	public const UISH_GachaItemController.ViewStage GET_REWARD = 4;
}
