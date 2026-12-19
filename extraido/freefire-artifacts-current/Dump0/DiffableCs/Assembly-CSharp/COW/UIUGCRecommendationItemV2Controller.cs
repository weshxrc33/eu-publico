// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCRecommendationItemV2Controller : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 18929
{

	// Fields
	private UIUGCRecommendationItemV2View m_View; // 0xB0
	private UIModelSceneEdit m_Model; // 0xB8
	private List<UIUGCUnifiedMapSlot1Controller> m_CachedMapItemList; // 0xC0
	private uint m_SourceMapPoolType; // 0xC8
	private ERecommendationType m_Type; // 0xCC
	private EUGCScene m_LogFromScene; // 0xD0
	private uint m_Id; // 0xD4
	private int m_DisplayCount; // 0xD8
	private int m_DisplayNum; // 0xDC
	private string m_DefaultSeriesName; // 0xE0

	// Properties
	public List<UIUGCUnifiedMapSlot1Controller> CachedMapItemList { get; }
	public uint SeriesID { get; }

	// Methods

	// RVA: 0x295936C Offset: 0x295936C VA: 0x295936C
	public List<UIUGCUnifiedMapSlot1Controller> get_CachedMapItemList() { }

	// RVA: 0x29593CC Offset: 0x29593CC VA: 0x29593CC
	public uint get_SeriesID() { }

	// RVA: 0x295942C Offset: 0x295942C VA: 0x295942C
	public static ResourceID GetResourceID() { }

	// RVA: 0x29594E0 Offset: 0x29594E0 VA: 0x29594E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29597BC Offset: 0x29597BC VA: 0x29597BC
	public void SetDescriptionData(WorkshopRecommendSeriesDesc desc) { }

	// RVA: 0x2959B30 Offset: 0x2959B30 VA: 0x2959B30
	public void SetViewData(List<SceneEditSlotInfo> data) { }

	// RVA: 0x2959950 Offset: 0x2959950 VA: 0x2959950
	private void SetTitleIcon(string name) { }

	// RVA: 0x2959FE0 Offset: 0x2959FE0 VA: 0x2959FE0
	private void OnMoreBtnClick() { }

	// RVA: 0x295A3D8 Offset: 0x295A3D8 VA: 0x295A3D8
	private static bool IsLeaderboardPool(uint poolType) { }

	// RVA: 0x295A440 Offset: 0x295A440 VA: 0x295A440
	private int GetLeaderboardConfigIdByPoolType(uint poolType) { }

	// RVA: 0x295A568 Offset: 0x295A568 VA: 0x295A568
	public Vector2 GetItemLocalPosition(Transform itemTransform) { }

	// RVA: 0x2950794 Offset: 0x2950794 VA: 0x2950794
	public void Reposition() { }

	// RVA: 0x295A714 Offset: 0x295A714 VA: 0x295A714 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x295A814 Offset: 0x295A814 VA: 0x295A814 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x295A8AC Offset: 0x295A8AC VA: 0x295A8AC Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x295A934 Offset: 0x295A934 VA: 0x295A934
	public void .ctor() { }

	// RVA: 0x295A9EC Offset: 0x295A9EC VA: 0x295A9EC
	public void <>iFixBaseProxy_OnUIInit() { }
}
