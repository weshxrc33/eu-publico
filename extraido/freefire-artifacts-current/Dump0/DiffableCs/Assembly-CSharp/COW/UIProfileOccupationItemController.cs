// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIProfileOccupationItemController : UIBaseController // TypeDefIndex: 23128
{

	// Fields
	private UIProfileOccupationItemView m_View; // 0xB0
	private OccupationItemViewData m_ViewData; // 0xB8
	private UIModelProfile m_Model; // 0xC0
	private UICommonGuideController m_GuideCtrl; // 0xC8
	private GameObject m_Upgrade; // 0xD0
	private GameObject m_EliteVFX; // 0xD8
	private uint m_DelayCall; // 0xE0

	// Properties
	public uint OccupationId { get; }

	// Methods

	// RVA: 0x3E2AF50 Offset: 0x3E2AF50 VA: 0x3E2AF50
	public uint get_OccupationId() { }

	// RVA: 0x3E2AFC8 Offset: 0x3E2AFC8 VA: 0x3E2AFC8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E2B074 Offset: 0x3E2B074 VA: 0x3E2B074 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E2B310 Offset: 0x3E2B310 VA: 0x3E2B310
	public void SetViewData(OccupationItemViewData viewData, bool isSelf) { }

	// RVA: 0x3E2BA7C Offset: 0x3E2BA7C VA: 0x3E2BA7C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3E2BB48 Offset: 0x3E2BB48 VA: 0x3E2BB48
	private void OnItemCliked() { }

	// RVA: 0x3E2BD68 Offset: 0x3E2BD68 VA: 0x3E2BD68
	public void UpdateClickedStates(uint id) { }

	// RVA: 0x3E2BE00 Offset: 0x3E2BE00 VA: 0x3E2BE00
	public void UpdateDisplayStatesByID(uint id) { }

	// RVA: 0x3E2BEA4 Offset: 0x3E2BEA4 VA: 0x3E2BEA4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3E2BF2C Offset: 0x3E2BF2C VA: 0x3E2BF2C
	private void <SetViewData>b__11_0() { }

	// RVA: 0x3E2C1C0 Offset: 0x3E2C1C0 VA: 0x3E2C1C0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E2C1C8 Offset: 0x3E2C1C8 VA: 0x3E2C1C8
	public void <>iFixBaseProxy_OnUIClose() { }
}
