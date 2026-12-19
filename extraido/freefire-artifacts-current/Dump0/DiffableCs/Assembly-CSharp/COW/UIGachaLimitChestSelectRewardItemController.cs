// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaLimitChestSelectRewardItemController : UIBaseController // TypeDefIndex: 20715
{

	// Fields
	private Action<int> m_onClickFunc; // 0xB0
	private bool m_bIsSelected; // 0xB8
	private uint m_itemID; // 0xBC
	protected uint m_GachaID; // 0xC0
	protected UIGachaLimitChestSelectRewardItemView m_View; // 0xC8
	private GachaLimitItemState m_CurrentState; // 0xD0
	protected uint m_gachaItemID; // 0xD4
	protected int m_Idx; // 0xD8
	protected BaseItemInfo m_Info; // 0xE0
	protected GameObject m_RemoveVfx; // 0xE8
	protected GameObject m_ThirdVfx; // 0xF0
	protected GameObject m_SecondVfx; // 0xF8
	protected GameObject m_FlickerEffect; // 0x100

	// Properties
	public int Index { get; }
	public BaseItemInfo Info { get; }

	// Methods

	// RVA: 0x31F2A08 Offset: 0x31F2A08 VA: 0x31F2A08
	public int get_Index() { }

	// RVA: 0x31EB220 Offset: 0x31EB220 VA: 0x31EB220
	public BaseItemInfo get_Info() { }

	// RVA: 0x31F2A68 Offset: 0x31F2A68 VA: 0x31F2A68
	public static ResourceID GetResourceID() { }

	// RVA: 0x31F2B14 Offset: 0x31F2B14 VA: 0x31F2B14 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x31F32C0 Offset: 0x31F32C0 VA: 0x31F32C0
	protected void OnBtnTipClick() { }

	// RVA: 0x31EA798 Offset: 0x31EA798 VA: 0x31EA798
	public void InitOnClickFunc(Action<int> onClick) { }

	// RVA: 0x31EEBB8 Offset: 0x31EEBB8 VA: 0x31EEBB8
	public void RefreshState() { }

	// RVA: 0x31EE87C Offset: 0x31EE87C VA: 0x31EE87C
	public void SetViewData(uint gachaID, int idx, GachaShowItem info) { }

	// RVA: 0x31EB3D0 Offset: 0x31EB3D0 VA: 0x31EB3D0
	public uint GetGachaItemID() { }

	// RVA: 0x31F2DF8 Offset: 0x31F2DF8 VA: 0x31F2DF8
	public void SetCurrentItemState(GachaLimitItemState state) { }

	// RVA: 0x31F3724 Offset: 0x31F3724 VA: 0x31F3724
	private void OnChooseClick() { }

	// RVA: 0x31F3340 Offset: 0x31F3340 VA: 0x31F3340
	public void SetQualityBG(int Quality, UISprite QualityBG, UISprite QualityNameBG01) { }

	// RVA: 0x31F396C Offset: 0x31F396C VA: 0x31F396C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x31F39D0 Offset: 0x31F39D0 VA: 0x31F39D0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x31F3A34 Offset: 0x31F3A34 VA: 0x31F3A34 Slot: 56
	protected virtual GameObject GetRemoveVfx() { }

	// RVA: 0x31F3BD4 Offset: 0x31F3BD4 VA: 0x31F3BD4
	public void .ctor() { }

	// RVA: 0x31F3C5C Offset: 0x31F3C5C VA: 0x31F3C5C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x31F3C64 Offset: 0x31F3C64 VA: 0x31F3C64
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x31F3C6C Offset: 0x31F3C6C VA: 0x31F3C6C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ViewStage // TypeDefIndex: 20714
{

	// Fields
	public int value__; // 0x0
	public const UIGachaLimitChestSelectRewardItemController.ViewStage NORMAL = 0;
	public const UIGachaLimitChestSelectRewardItemController.ViewStage TRANSLUCENT = 1;
	public const UIGachaLimitChestSelectRewardItemController.ViewStage HIGHLIGHT = 2;
	public const UIGachaLimitChestSelectRewardItemController.ViewStage SELECTED = 3;
	public const UIGachaLimitChestSelectRewardItemController.ViewStage GET_REWARD = 4;
}
