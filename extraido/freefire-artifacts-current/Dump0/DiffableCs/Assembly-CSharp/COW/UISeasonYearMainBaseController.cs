// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISeasonYearMainBaseController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 19003
{

	// Fields
	protected bool m_HasStartMainAnim; // 0xAA
	protected UIModelSeasonYear m_ModelSeasonYear; // 0xB0
	protected UIModelActivity m_ModelActivity; // 0xB8
	protected UIModelSeasonYear m_SeasonYear; // 0xC0
	protected uint m_SeasonYearId; // 0xC8
	protected bool m_GetCurSeasonYearBRHistoryStats; // 0xCC
	protected bool m_GetCurSeasonYearCSHistoryStats; // 0xCD
	protected List<UISeasonYearHeroicPointController> m_CSHeroicPointList; // 0xD0
	protected List<UISeasonYearHeroicPointController> m_BRHeroicPointList; // 0xD8
	protected List<UISeasonYearRewardItemController> m_RewardItemList; // 0xE0
	protected Dictionary<uint, float> m_ProgressValueDict; // 0xE8
	protected GameObject[] m_ProgressNode; // 0xF0
	protected ESeasonYearMainAnimType m_MainAnimType; // 0xF8

	// Methods

	// RVA: 0x29CC104 Offset: 0x29CC104 VA: 0x29CC104 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29CC308 Offset: 0x29CC308 VA: 0x29CC308 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x29CC394 Offset: 0x29CC394 VA: 0x29CC394 Slot: 58
	protected virtual void OnPlayStartAnim(UiSeasonyearPlaystartanimContext ctx) { }

	// RVA: 0x29CC3F8 Offset: 0x29CC3F8 VA: 0x29CC3F8 Slot: 59
	protected virtual void OnPlaySwitchAnim(uint seasonYearId) { }

	// RVA: 0x29CC45C Offset: 0x29CC45C VA: 0x29CC45C Slot: 60
	protected virtual void SetPointView() { }

	// RVA: 0x29CC4B8 Offset: 0x29CC4B8 VA: 0x29CC4B8 Slot: 61
	protected virtual void InitProgressDict() { }

	// RVA: 0x29CC514 Offset: 0x29CC514 VA: 0x29CC514 Slot: 62
	public virtual void PlayMainAnim(int animType) { }

	// RVA: 0x29CC5F8 Offset: 0x29CC5F8 VA: 0x29CC5F8 Slot: 63
	protected virtual void SetHeroicCntAndProgressView() { }

	// RVA: 0x29CC654 Offset: 0x29CC654 VA: 0x29CC654 Slot: 64
	protected virtual void SetBRHeroicPointsView() { }

	// RVA: 0x29CC6B0 Offset: 0x29CC6B0 VA: 0x29CC6B0 Slot: 65
	protected virtual void SetCSHeroicPointsView() { }

	// RVA: 0x29CC70C Offset: 0x29CC70C VA: 0x29CC70C Slot: 66
	protected virtual void SetRewardView() { }

	// RVA: 0x29CC768 Offset: 0x29CC768 VA: 0x29CC768 Slot: 67
	protected virtual uint GetSeasonYearId() { }

	// RVA: 0x29CC7D0 Offset: 0x29CC7D0 VA: 0x29CC7D0 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x29CC998 Offset: 0x29CC998 VA: 0x29CC998 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x29CCA48 Offset: 0x29CCA48 VA: 0x29CCA48
	public void .ctor() { }

	// RVA: 0x29CCBD8 Offset: 0x29CCBD8 VA: 0x29CCBD8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x29CCBE0 Offset: 0x29CCBE0 VA: 0x29CCBE0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
