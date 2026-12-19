// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISPHudHighlightPlayItemController : UIBaseController // TypeDefIndex: 23498
{

	// Fields
	private UISPHudHighlightPlayItemView m_View; // 0xB0
	private ulong m_UserID; // 0xB8
	private UISPHudHighlightInfoListController m_ParentController; // 0xC0
	[CompilerGenerated]
	private EHighLightPlayType <HighlightType>k__BackingField; // 0xC8

	// Properties
	public EHighLightPlayType HighlightType { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x3FEC4AC Offset: 0x3FEC4AC VA: 0x3FEC4AC
	public EHighLightPlayType get_HighlightType() { }

	[CompilerGenerated]
	// RVA: 0x3FEC4B4 Offset: 0x3FEC4B4 VA: 0x3FEC4B4
	private void set_HighlightType(EHighLightPlayType value) { }

	// RVA: 0x3FEC4BC Offset: 0x3FEC4BC VA: 0x3FEC4BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3FEC570 Offset: 0x3FEC570 VA: 0x3FEC570 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3FEC7C0 Offset: 0x3FEC7C0 VA: 0x3FEC7C0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3FEB648 Offset: 0x3FEB648 VA: 0x3FEB648
	public void SetData(ulong userID, EHighLightPlayType highlightType, int highlightCount) { }

	// RVA: 0x3FE87C4 Offset: 0x3FE87C4 VA: 0x3FE87C4
	public void RefreshPlayingState() { }

	// RVA: 0x3FEB334 Offset: 0x3FEB334 VA: 0x3FEB334
	public void SetParentController(UISPHudHighlightInfoListController parent) { }

	// RVA: 0x3FEC9F4 Offset: 0x3FEC9F4 VA: 0x3FEC9F4
	private void OnPlayBtnClick() { }

	// RVA: 0x3FEC824 Offset: 0x3FEC824 VA: 0x3FEC824
	private string GetHighlightTypeLabel(EHighLightPlayType type) { }

	// RVA: 0x3FECAD4 Offset: 0x3FECAD4 VA: 0x3FECAD4
	public void .ctor() { }

	// RVA: 0x3FECB5C Offset: 0x3FECB5C VA: 0x3FECB5C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3FECB64 Offset: 0x3FECB64 VA: 0x3FECB64
	public void <>iFixBaseProxy_OnUIDestory() { }
}
