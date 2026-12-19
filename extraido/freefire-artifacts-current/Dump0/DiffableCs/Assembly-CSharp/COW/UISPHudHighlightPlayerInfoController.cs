// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISPHudHighlightPlayerInfoController : UIBaseController // TypeDefIndex: 23497
{

	// Fields
	private UISPHudHighlightPlayerInfoView m_View; // 0xB0
	private ulong m_UserID; // 0xB8
	private UISPHudHighlightInfoListController m_ParentController; // 0xC0

	// Methods

	// RVA: 0x3FEC05C Offset: 0x3FEC05C VA: 0x3FEC05C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3FEC110 Offset: 0x3FEC110 VA: 0x3FEC110 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3FEABB4 Offset: 0x3FEABB4 VA: 0x3FEABB4
	public void SetData(ulong userID, string playerName, bool isExpanded) { }

	// RVA: 0x3FEB914 Offset: 0x3FEB914 VA: 0x3FEB914
	public void SetExpanded(bool isExpanded) { }

	// RVA: 0x3FEAB44 Offset: 0x3FEAB44 VA: 0x3FEAB44
	public void SetParentController(UISPHudHighlightInfoListController parent) { }

	// RVA: 0x3FEC344 Offset: 0x3FEC344 VA: 0x3FEC344
	private void OnPlayerNameClick() { }

	// RVA: 0x3FEC41C Offset: 0x3FEC41C VA: 0x3FEC41C
	public void .ctor() { }

	// RVA: 0x3FEC4A4 Offset: 0x3FEC4A4 VA: 0x3FEC4A4
	public void <>iFixBaseProxy_OnUIInit() { }
}
