// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIRoomParamsSwitchController : UIBaseController, IRoomParamsBase // TypeDefIndex: 23337
{

	// Fields
	private UIRoomParamsSwitchView m_View; // 0xB0
	private JJPFICKGFLK m_Data; // 0xB8
	private Dictionary<string, string> m_LocDict; // 0xC0

	// Properties
	public JJPFICKGFLK ParamData { get; set; }
	public Dictionary<string, string> LocDict { get; }

	// Methods

	// RVA: 0x3F2AF48 Offset: 0x3F2AF48 VA: 0x3F2AF48 Slot: 56
	public JJPFICKGFLK get_ParamData() { }

	// RVA: 0x3F2AFA8 Offset: 0x3F2AFA8 VA: 0x3F2AFA8 Slot: 57
	public void set_ParamData(JJPFICKGFLK value) { }

	// RVA: 0x3F2B018 Offset: 0x3F2B018 VA: 0x3F2B018 Slot: 58
	public Dictionary<string, string> get_LocDict() { }

	// RVA: 0x3F2B078 Offset: 0x3F2B078 VA: 0x3F2B078
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F2B124 Offset: 0x3F2B124 VA: 0x3F2B124 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F2B2C0 Offset: 0x3F2B2C0 VA: 0x3F2B2C0 Slot: 59
	public void SetViewData(JJPFICKGFLK data, Dictionary<string, string> dict) { }

	// RVA: 0x3F2B580 Offset: 0x3F2B580 VA: 0x3F2B580
	private void OnToggle(UIToggleButton btn) { }

	// RVA: 0x3F2B658 Offset: 0x3F2B658 VA: 0x3F2B658 Slot: 60
	public void RefreshLocKey() { }

	// RVA: 0x3F2B490 Offset: 0x3F2B490 VA: 0x3F2B490 Slot: 62
	public string GetRoomParamsLoc(string key, string defaultText = "") { }

	// RVA: 0x3F2B6F0 Offset: 0x3F2B6F0 VA: 0x3F2B6F0
	public void .ctor() { }

	// RVA: 0x3F2B778 Offset: 0x3F2B778 VA: 0x3F2B778
	public void <>iFixBaseProxy_OnUIInit() { }
}
