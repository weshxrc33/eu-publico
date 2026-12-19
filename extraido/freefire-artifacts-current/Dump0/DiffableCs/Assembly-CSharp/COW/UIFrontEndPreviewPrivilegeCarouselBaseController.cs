// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIFrontEndPreviewPrivilegeCarouselBaseController : UIFrontEndPreviewUIComponentTemplateBaseController<UIFrontEndPreviewPrivilegeCarouselBaseView> // TypeDefIndex: 24267
{

	// Fields
	private List<LegendClothPrivilege> m_DataList; // 0xD8
	private UIFrontEndPreviewPrivilegeCarouselBaseController.LegendClothGopos m_GoPos; // 0xE0
	private bool m_TweenProgrossBar; // 0xE8
	private uint m_LegendClothId; // 0xEC
	private int m_LastSelectedIndex; // 0xF0
	private float m_CarouselTimer; // 0xF4
	private const float CarouselInterval = 5;

	// Methods

	// RVA: 0x432D1BC Offset: 0x432D1BC VA: 0x432D1BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x432D2E0 Offset: 0x432D2E0 VA: 0x432D2E0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x432D344 Offset: 0x432D344 VA: 0x432D344 Slot: 60
	public override int GetAdditionalDepthOnPopWnd() { }

	// RVA: 0x432D3A4 Offset: 0x432D3A4 VA: 0x432D3A4
	public void SetScrollViewPanelDepth(int depth) { }

	// RVA: 0x432D418 Offset: 0x432D418 VA: 0x432D418
	private void OnGotoBtnClick() { }

	// RVA: 0x432D760 Offset: 0x432D760 VA: 0x432D760
	private void ResetData() { }

	// RVA: 0x432D7E0 Offset: 0x432D7E0 VA: 0x432D7E0
	public void SetViewData(List<LegendClothPrivilege> dataList, uint legendClothId) { }

	// RVA: 0x432D86C Offset: 0x432D86C VA: 0x432D86C
	protected void .ctor() { }

	// RVA: 0x432D91C Offset: 0x432D91C VA: 0x432D91C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x432D920 Offset: 0x432D920 VA: 0x432D920
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x432D928 Offset: 0x432D928 VA: 0x432D928
	public int <>iFixBaseProxy_GetAdditionalDepthOnPopWnd() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class LegendClothGopos // TypeDefIndex: 24266
{

	// Fields
	public GoPos GoPosData; // 0x10
	public bool IsOwned; // 0x18

	// Methods

	// RVA: 0x432D758 Offset: 0x432D758 VA: 0x432D758
	public void .ctor() { }
}
