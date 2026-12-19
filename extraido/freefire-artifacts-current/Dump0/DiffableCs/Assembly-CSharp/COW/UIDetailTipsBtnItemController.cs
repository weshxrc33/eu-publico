// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDetailTipsBtnItemController : UIBaseController // TypeDefIndex: 27779
{

	// Fields
	private UIDetailTipsBtnItemView m_View; // 0xB0
	private uint m_Gopos; // 0xB8
	private string m_SubGopos; // 0xC0
	private uint m_DetailId; // 0xC8
	private Action m_GoClickCallback; // 0xD0
	private LabelPosStyle m_LabelPosStyle; // 0xD8
	private UIModelBigEvent.TokenGoposTipWayType m_wayType; // 0xDC
	private int m_from; // 0xE0
	private UIModelUser m_ModelUser; // 0xE8

	// Methods

	// RVA: 0x4F63F38 Offset: 0x4F63F38 VA: 0x4F63F38
	public static ResourceID GetResourceID() { }

	// RVA: 0x4F63FE4 Offset: 0x4F63FE4 VA: 0x4F63FE4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4F64270 Offset: 0x4F64270 VA: 0x4F64270 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4F642D4 Offset: 0x4F642D4 VA: 0x4F642D4
	public void SetBigEventData(UIModelBigEvent.TokenTipsData tokenTipsData, Action goClickCallback) { }

	// RVA: 0x4F643B0 Offset: 0x4F643B0 VA: 0x4F643B0
	public void SetBigEventLabelByTokenType(uint tokenId, uint gameMode, string wayStr) { }

	// RVA: 0x4F649C0 Offset: 0x4F649C0 VA: 0x4F649C0
	public void SetBigEventTemplate(BigEventTemplateTokenTips tokenTipsData, uint detailId, Action goClickCallback) { }

	// RVA: 0x4F64A98 Offset: 0x4F64A98 VA: 0x4F64A98
	public void SetBigEventTemplateLabelByTokenType(uint useType, uint gameMode, string wayStr) { }

	// RVA: 0x4F64D10 Offset: 0x4F64D10 VA: 0x4F64D10
	public void SetData(string des, Action goClickCallback, LabelPosStyle style = 0) { }

	// RVA: 0x4F64EE8 Offset: 0x4F64EE8 VA: 0x4F64EE8
	private void OnGoClick() { }

	// RVA: 0x4F65128 Offset: 0x4F65128 VA: 0x4F65128
	private void OnCustomClick() { }

	// RVA: 0x4F64628 Offset: 0x4F64628 VA: 0x4F64628
	private void CheckShowState(string desc) { }

	// RVA: 0x4F6519C Offset: 0x4F6519C VA: 0x4F6519C
	public void .ctor() { }

	// RVA: 0x4F65234 Offset: 0x4F65234 VA: 0x4F65234
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4F6523C Offset: 0x4F6523C VA: 0x4F6523C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
