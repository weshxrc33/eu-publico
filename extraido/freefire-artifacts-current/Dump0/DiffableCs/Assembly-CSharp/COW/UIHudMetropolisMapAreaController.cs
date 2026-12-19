// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMetropolisMapAreaController : UIBaseController // TypeDefIndex: 17963
{

	// Fields
	private UIHudMetropolisMapAreaView m_View; // 0xB0
	private EIAAEAPNCFG m_Game; // 0xB8
	private uint m_CurSelectArea; // 0xC0
	private Dictionary<uint, UIHudMetropolisMapAreaItemController> m_AreaItemCtrlDict; // 0xC8

	// Methods

	// RVA: 0x252B174 Offset: 0x252B174 VA: 0x252B174
	public static ResourceID GetResourceID() { }

	// RVA: 0x252B220 Offset: 0x252B220 VA: 0x252B220 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x252B824 Offset: 0x252B824 VA: 0x252B824
	private int SortArea(Transform tr1, Transform tr2) { }

	// RVA: 0x252BA68 Offset: 0x252BA68 VA: 0x252BA68
	public void RefreshAreaOnShowMap() { }

	// RVA: 0x252BAE0 Offset: 0x252BAE0 VA: 0x252BAE0
	private void OnShowMetropolisAreaOnMap(UiMetropolisShowAreaMapiconContext ctx) { }

	// RVA: 0x252BE30 Offset: 0x252BE30 VA: 0x252BE30
	private void OnMetropolisAreaStateChange(uint areaid, uint id1) { }

	// RVA: 0x252C3E8 Offset: 0x252C3E8 VA: 0x252C3E8
	private void OnMetropolisAreaStateEndTimeChange(uint areaid) { }

	// RVA: 0x252C794 Offset: 0x252C794 VA: 0x252C794
	private void OnMetropolisAreaGameChange(uint areaid, uint id1) { }

	// RVA: 0x252C9B0 Offset: 0x252C9B0 VA: 0x252C9B0
	private void OnMetropolisAreaSelect(uint areaid, bool isSelect) { }

	// RVA: 0x252CDB8 Offset: 0x252CDB8 VA: 0x252CDB8
	private void OnMetropolisAreaTrack() { }

	// RVA: 0x252D114 Offset: 0x252D114 VA: 0x252D114
	public void OnBtnCloseClick() { }

	// RVA: 0x252D1A8 Offset: 0x252D1A8 VA: 0x252D1A8
	private void OnBtnOpenMissionClick() { }

	// RVA: 0x252D244 Offset: 0x252D244 VA: 0x252D244
	public void .ctor() { }

	// RVA: 0x252D2FC Offset: 0x252D2FC VA: 0x252D2FC
	public void <>iFixBaseProxy_OnUIInit() { }
}
