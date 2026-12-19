// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaLimitChestItemController : UIBaseController // TypeDefIndex: 20712
{

	// Fields
	private GachaShowItem m_gachaShowItemInfo; // 0xB0
	protected uint m_GachaID; // 0xB8
	protected UIGachaLimitChestItemView m_View; // 0xC0
	protected GachaLimitItemState m_CurrentState; // 0xC8
	protected uint m_gachaItemID; // 0xCC
	protected int m_Idx; // 0xD0
	protected BaseItemInfo m_Info; // 0xD8
	private Action<int, bool> m_onClickFunc; // 0xE0

	// Properties
	public GachaShowItem ShowItemInfo { get; }
	public int Index { get; }
	public BaseItemInfo Info { get; }

	// Methods

	// RVA: 0x31F0900 Offset: 0x31F0900 VA: 0x31F0900
	public GachaShowItem get_ShowItemInfo() { }

	// RVA: 0x31F1A58 Offset: 0x31F1A58 VA: 0x31F1A58
	public int get_Index() { }

	// RVA: 0x31EE4CC Offset: 0x31EE4CC VA: 0x31EE4CC
	public BaseItemInfo get_Info() { }

	// RVA: 0x31F1AB8 Offset: 0x31F1AB8 VA: 0x31F1AB8
	public static ResourceID GetResourceID() { }

	// RVA: 0x31F1B64 Offset: 0x31F1B64 VA: 0x31F1B64 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x31EABC4 Offset: 0x31EABC4 VA: 0x31EABC4
	public void PlayerLightningEffect() { }

	// RVA: 0x31EBC40 Offset: 0x31EBC40 VA: 0x31EBC40
	public void CloseLightningEffect() { }

	// RVA: 0x31F09F0 Offset: 0x31F09F0 VA: 0x31F09F0
	public void RefreshState() { }

	// RVA: 0x31F1E38 Offset: 0x31F1E38 VA: 0x31F1E38
	protected void OnBtnTipClick() { }

	// RVA: 0x31EE52C Offset: 0x31EE52C VA: 0x31EE52C
	public void SetViewInfo(uint gachaID, int idx, GachaShowItem info, bool isShowDropUp = false) { }

	// RVA: 0x31F1EBC Offset: 0x31F1EBC VA: 0x31F1EBC
	public void SetQualityBG(int Quality) { }

	// RVA: 0x31F207C Offset: 0x31F207C VA: 0x31F207C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x31F20E0 Offset: 0x31F20E0 VA: 0x31F20E0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x31EA904 Offset: 0x31EA904 VA: 0x31EA904
	public void InitOnClickFunc(Action<int, bool> action) { }

	// RVA: 0x31EE2CC Offset: 0x31EE2CC VA: 0x31EE2CC
	public void PlayLoadingEndAniEffect() { }

	// RVA: 0x31ED76C Offset: 0x31ED76C VA: 0x31ED76C
	public void StopLoadingEndAniEffect() { }

	// RVA: 0x31F2144 Offset: 0x31F2144 VA: 0x31F2144
	public void .ctor() { }

	// RVA: 0x31F21CC Offset: 0x31F21CC VA: 0x31F21CC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x31F21D4 Offset: 0x31F21D4 VA: 0x31F21D4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x31F21DC Offset: 0x31F21DC VA: 0x31F21DC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
