// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaUnlimitedChestItemController : UIBaseController // TypeDefIndex: 20834
{

	// Fields
	protected Action<int> m_onClickFunc; // 0xB0
	protected uint m_GachaID; // 0xB8
	protected UIGachaUnlimitedChestItemView m_View; // 0xC0
	private UIModelGacha m_ModelGacha; // 0xC8
	protected int m_Idx; // 0xD0
	protected GachaShowItem m_GachaShowItem; // 0xD8
	protected BaseItemInfo m_Info; // 0xE0
	private bool m_CDNReady; // 0xE8
	[CompilerGenerated]
	private uint <LayoutType>k__BackingField; // 0xEC

	// Properties
	public int Index { get; }
	public BaseItemInfo Info { get; }
	public uint LayoutType { get; set; }

	// Methods

	// RVA: 0x329D980 Offset: 0x329D980 VA: 0x329D980
	public int get_Index() { }

	// RVA: 0x32944C4 Offset: 0x32944C4 VA: 0x32944C4
	public BaseItemInfo get_Info() { }

	// RVA: 0x329D9E0 Offset: 0x329D9E0 VA: 0x329D9E0
	public static ResourceID GetResourceID() { }

	// RVA: 0x329DA8C Offset: 0x329DA8C VA: 0x329DA8C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x329DD40 Offset: 0x329DD40 VA: 0x329DD40 Slot: 40
	public override void Hide() { }

	[CompilerGenerated]
	// RVA: 0x329DFA0 Offset: 0x329DFA0 VA: 0x329DFA0
	private void set_LayoutType(uint value) { }

	[CompilerGenerated]
	// RVA: 0x329DFA8 Offset: 0x329DFA8 VA: 0x329DFA8
	public uint get_LayoutType() { }

	// RVA: 0x3298EF4 Offset: 0x3298EF4 VA: 0x3298EF4
	public void SetLayoutType(uint layoutType) { }

	// RVA: 0x329DFB0 Offset: 0x329DFB0 VA: 0x329DFB0 Slot: 39
	public override void Show() { }

	// RVA: 0x3298BE8 Offset: 0x3298BE8 VA: 0x3298BE8
	public void InitOnClickFunc(Action<int> onClick) { }

	// RVA: 0x329E128 Offset: 0x329E128 VA: 0x329E128
	protected void OnBtnTipClick() { }

	// RVA: 0x3298E60 Offset: 0x3298E60 VA: 0x3298E60
	public void SetCDNReady(bool cndReady) { }

	// RVA: 0x3298F5C Offset: 0x3298F5C VA: 0x3298F5C
	public void SetViewInfo(uint gachaID, int idx, GachaShowItem info, bool isShowDropUp = false) { }

	// RVA: 0x329E2A0 Offset: 0x329E2A0 VA: 0x329E2A0 Slot: 56
	protected virtual void SetQualityBG(int Quality, UISprite QualityBG, bool bRareItem) { }

	// RVA: 0x3298C58 Offset: 0x3298C58 VA: 0x3298C58
	public void ShowView(UIGachaUnlimitedChestItemController.ViewStage stage, float alpha = 1) { }

	// RVA: 0x329E7A0 Offset: 0x329E7A0 VA: 0x329E7A0
	protected void PlayHilightAudio() { }

	// RVA: 0x329E638 Offset: 0x329E638 VA: 0x329E638
	protected void PlayTranslucentAudio() { }

	// RVA: 0x329E880 Offset: 0x329E880 VA: 0x329E880
	protected void PlayGetRewardAudio() { }

	// RVA: 0x329E9C0 Offset: 0x329E9C0 VA: 0x329E9C0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x329EA24 Offset: 0x329EA24 VA: 0x329EA24 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x329E718 Offset: 0x329E718 VA: 0x329E718
	public void PlayIdleAnim() { }

	// RVA: 0x329E57C Offset: 0x329E57C VA: 0x329E57C
	public void PlayLoopAnim() { }

	// RVA: 0x329DEB8 Offset: 0x329DEB8 VA: 0x329DEB8
	public void ResetAnim() { }

	// RVA: 0x329E1A8 Offset: 0x329E1A8 VA: 0x329E1A8
	private void ResizeItemIconSize() { }

	// RVA: 0x329EA88 Offset: 0x329EA88 VA: 0x329EA88
	public void .ctor() { }

	// RVA: 0x329EB10 Offset: 0x329EB10 VA: 0x329EB10
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x329EB18 Offset: 0x329EB18 VA: 0x329EB18
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x329EB20 Offset: 0x329EB20 VA: 0x329EB20
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x329EB28 Offset: 0x329EB28 VA: 0x329EB28
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x329EB30 Offset: 0x329EB30 VA: 0x329EB30
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ViewStage // TypeDefIndex: 20833
{

	// Fields
	public int value__; // 0x0
	public const UIGachaUnlimitedChestItemController.ViewStage NORMAL = 0;
	public const UIGachaUnlimitedChestItemController.ViewStage TRANSLUCENT = 1;
	public const UIGachaUnlimitedChestItemController.ViewStage HIGHLIGHT = 2;
	public const UIGachaUnlimitedChestItemController.ViewStage SELECTED = 3;
	public const UIGachaUnlimitedChestItemController.ViewStage GET_REWARD = 4;
}
