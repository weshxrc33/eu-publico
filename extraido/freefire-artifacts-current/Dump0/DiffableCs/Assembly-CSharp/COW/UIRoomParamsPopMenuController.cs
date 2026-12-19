// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIRoomParamsPopMenuController : UIBaseController, IRoomParamsBase // TypeDefIndex: 23334
{

	// Fields
	private UIRoomParamsPopMenuView m_View; // 0xB0
	private UIPopMenuSmallControler m_PopMenu; // 0xB8
	private List<PopMenuData> m_PopMenuList; // 0xC0
	private int m_CurrentSelection; // 0xC8
	private JJPFICKGFLK m_Data; // 0xD0
	private Dictionary<string, string> m_LocDict; // 0xD8

	// Properties
	public JJPFICKGFLK ParamData { get; set; }
	public Dictionary<string, string> LocDict { get; }

	// Methods

	// RVA: 0x3F28BE0 Offset: 0x3F28BE0 VA: 0x3F28BE0 Slot: 56
	public JJPFICKGFLK get_ParamData() { }

	// RVA: 0x3F28C40 Offset: 0x3F28C40 VA: 0x3F28C40 Slot: 57
	public void set_ParamData(JJPFICKGFLK value) { }

	// RVA: 0x3F28CB0 Offset: 0x3F28CB0 VA: 0x3F28CB0 Slot: 58
	public Dictionary<string, string> get_LocDict() { }

	// RVA: 0x3F28D10 Offset: 0x3F28D10 VA: 0x3F28D10
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F28DBC Offset: 0x3F28DBC VA: 0x3F28DBC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F26FFC Offset: 0x3F26FFC VA: 0x3F26FFC
	public void SetPopMenuDepth(int depth) { }

	// RVA: 0x3F28FF0 Offset: 0x3F28FF0 VA: 0x3F28FF0 Slot: 59
	public void SetViewData(JJPFICKGFLK data, Dictionary<string, string> dict) { }

	// RVA: 0x3F2963C Offset: 0x3F2963C VA: 0x3F2963C
	public string GetDefaultText(int id) { }

	// RVA: 0x3F2953C Offset: 0x3F2953C VA: 0x3F2953C
	public string GetLabelKey(int id) { }

	// RVA: 0x3F293E8 Offset: 0x3F293E8 VA: 0x3F293E8
	public int GetCurrentSelection() { }

	// RVA: 0x3F2973C Offset: 0x3F2973C VA: 0x3F2973C
	private void GeneratePopList() { }

	// RVA: 0x3F29BC8 Offset: 0x3F29BC8 VA: 0x3F29BC8 Slot: 63
	protected virtual void SelectItemCallback(object data) { }

	// RVA: 0x3F29CC4 Offset: 0x3F29CC4 VA: 0x3F29CC4 Slot: 60
	public void RefreshLocKey() { }

	// RVA: 0x3F292F8 Offset: 0x3F292F8 VA: 0x3F292F8 Slot: 62
	public string GetRoomParamsLoc(string key, string defaultText = "") { }

	// RVA: 0x3F29EC4 Offset: 0x3F29EC4 VA: 0x3F29EC4
	public void .ctor() { }

	// RVA: 0x3F29F7C Offset: 0x3F29F7C VA: 0x3F29F7C
	public void <>iFixBaseProxy_OnUIInit() { }
}
