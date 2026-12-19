// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaLimitItemController : UIBaseController // TypeDefIndex: 20723
{

	// Fields
	protected uint m_GachaID; // 0xAC
	protected UIGachaLimitItemView m_View; // 0xB0
	private GachaLimitItemState m_CurrentState; // 0xB8
	protected uint m_gachaItemID; // 0xBC
	protected int m_Idx; // 0xC0
	protected BaseItemInfo m_Info; // 0xC8
	protected GameObject m_RemoveVfx; // 0xD0
	protected GameObject m_ThirdVfx; // 0xD8
	protected GameObject m_SecondVfx; // 0xE0
	protected GameObject m_FlickerEffect; // 0xE8

	// Properties
	public int Index { get; }
	public BaseItemInfo Info { get; }

	// Methods

	// RVA: 0x31FAE38 Offset: 0x31FAE38 VA: 0x31FAE38
	public int get_Index() { }

	// RVA: 0x31FAE98 Offset: 0x31FAE98 VA: 0x31FAE98
	public BaseItemInfo get_Info() { }

	// RVA: 0x31FAEF8 Offset: 0x31FAEF8 VA: 0x31FAEF8
	public static ResourceID GetResourceID() { }

	// RVA: 0x31FAFA4 Offset: 0x31FAFA4 VA: 0x31FAFA4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x31FB734 Offset: 0x31FB734 VA: 0x31FB734
	public bool isOwnedorRemoved() { }

	// RVA: 0x31FB7A0 Offset: 0x31FB7A0 VA: 0x31FB7A0
	public uint GetGachaItemID() { }

	// RVA: 0x31FB26C Offset: 0x31FB26C VA: 0x31FB26C
	public void SetCurrentItemState(GachaLimitItemState state) { }

	// RVA: 0x31FB800 Offset: 0x31FB800 VA: 0x31FB800
	private void OnBtnTipClick() { }

	// RVA: 0x31FB8C8 Offset: 0x31FB8C8 VA: 0x31FB8C8
	private void OnChooseClick() { }

	// RVA: 0x31FBB10 Offset: 0x31FBB10 VA: 0x31FBB10
	public void SetViewInfo(uint gachaID, int idx, GachaShowItem info, bool isShowDropUp = false) { }

	// RVA: 0x31FBE60 Offset: 0x31FBE60 VA: 0x31FBE60
	public void SetQualityBG(int Quality, UISprite QualityBG, UISprite QualityNameBG01) { }

	// RVA: 0x31FC258 Offset: 0x31FC258 VA: 0x31FC258
	public void ShowView(UIGachaLimitItemController.ViewStage stage, float alpha = 1) { }

	// RVA: 0x31FC470 Offset: 0x31FC470 VA: 0x31FC470
	private void PlaySelectedAudio() { }

	// RVA: 0x31FC550 Offset: 0x31FC550 VA: 0x31FC550
	private void PlayGetRewardAudio() { }

	// RVA: 0x31FC630 Offset: 0x31FC630 VA: 0x31FC630 Slot: 56
	protected virtual GameObject GetRemoveVfx() { }

	// RVA: 0x31FC7D0 Offset: 0x31FC7D0 VA: 0x31FC7D0 Slot: 57
	protected virtual GameObject GetThirdVfx() { }

	// RVA: 0x31FC970 Offset: 0x31FC970 VA: 0x31FC970 Slot: 58
	protected virtual GameObject GetSecondVfx() { }

	// RVA: 0x31FCB10 Offset: 0x31FCB10 VA: 0x31FCB10 Slot: 59
	protected virtual GameObject GetFlickerEffect() { }

	// RVA: 0x31FCCB0 Offset: 0x31FCCB0 VA: 0x31FCCB0
	public void .ctor() { }

	// RVA: 0x31FCD38 Offset: 0x31FCD38 VA: 0x31FCD38
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ViewStage // TypeDefIndex: 20722
{

	// Fields
	public int value__; // 0x0
	public const UIGachaLimitItemController.ViewStage NORMAL = 0;
	public const UIGachaLimitItemController.ViewStage TRANSLUCENT = 1;
	public const UIGachaLimitItemController.ViewStage HIGHLIGHT = 2;
	public const UIGachaLimitItemController.ViewStage SELECTED = 3;
	public const UIGachaLimitItemController.ViewStage GET_REWARD = 4;
}
