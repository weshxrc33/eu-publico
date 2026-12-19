// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudLWSOBattleInfoController : UIBaseController // TypeDefIndex: 17627
{

	// Fields
	private UIHudLWSOBattleInfoView m_View; // 0xB0
	private UIModelMatch m_ModelMatch; // 0xB8
	private bool m_IsOpen; // 0xC0
	private List<UIHudLWSOBattleInfoItemController> m_ItemCtrlList; // 0xC8
	private Dictionary<int, List<NDMBFNHPDMG>> m_VSTeamInfoDict; // 0xD0

	// Methods

	// RVA: 0x2394D48 Offset: 0x2394D48 VA: 0x2394D48
	public static ResourceID GetResourceID() { }

	// RVA: 0x2394DF4 Offset: 0x2394DF4 VA: 0x2394DF4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2395154 Offset: 0x2395154 VA: 0x2395154
	public void RefreshInfo() { }

	// RVA: 0x239573C Offset: 0x239573C VA: 0x239573C
	public void ArrowOpenOnClick() { }

	// RVA: 0x2395820 Offset: 0x2395820 VA: 0x2395820
	public void ArrowCloseOnClick() { }

	// RVA: 0x2395908 Offset: 0x2395908 VA: 0x2395908
	private void OnNewItemOnHand(UiNewitemOnHandContext ctx) { }

	// RVA: 0x2395A70 Offset: 0x2395A70 VA: 0x2395A70
	public void .ctor() { }

	// RVA: 0x2395B84 Offset: 0x2395B84 VA: 0x2395B84
	public void <>iFixBaseProxy_OnUIInit() { }
}
