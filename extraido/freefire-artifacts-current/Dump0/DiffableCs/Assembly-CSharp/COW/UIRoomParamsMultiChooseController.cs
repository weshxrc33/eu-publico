// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIRoomParamsMultiChooseController : UIBaseController, IRoomParamsBase // TypeDefIndex: 23332
{

	// Fields
	private UIRoomParamsMultiChooseView m_View; // 0xB0
	private JJPFICKGFLK m_Data; // 0xB8
	private Dictionary<string, string> m_LocDict; // 0xC0
	private List<UIRoomParamsMultiChooseItemController> m_Ctrls; // 0xC8

	// Properties
	public JJPFICKGFLK ParamData { get; set; }
	public Dictionary<string, string> LocDict { get; }

	// Methods

	// RVA: 0x3F2743C Offset: 0x3F2743C VA: 0x3F2743C Slot: 56
	public JJPFICKGFLK get_ParamData() { }

	// RVA: 0x3F2749C Offset: 0x3F2749C VA: 0x3F2749C Slot: 57
	public void set_ParamData(JJPFICKGFLK value) { }

	// RVA: 0x3F2750C Offset: 0x3F2750C VA: 0x3F2750C Slot: 58
	public Dictionary<string, string> get_LocDict() { }

	// RVA: 0x3F2756C Offset: 0x3F2756C VA: 0x3F2756C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F27618 Offset: 0x3F27618 VA: 0x3F27618 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F277B4 Offset: 0x3F277B4 VA: 0x3F277B4 Slot: 59
	public void SetViewData(JJPFICKGFLK data, Dictionary<string, string> dict) { }

	// RVA: 0x3F27FC0 Offset: 0x3F27FC0 VA: 0x3F27FC0 Slot: 60
	public void RefreshLocKey() { }

	// RVA: 0x3F28208 Offset: 0x3F28208 VA: 0x3F28208
	public void RefreshValue() { }

	// RVA: 0x3F27D8C Offset: 0x3F27D8C VA: 0x3F27D8C Slot: 62
	public string GetRoomParamsLoc(string key, string defaultText = "") { }

	// RVA: 0x3F2851C Offset: 0x3F2851C VA: 0x3F2851C
	public void .ctor() { }

	// RVA: 0x3F285D4 Offset: 0x3F285D4 VA: 0x3F285D4
	public void <>iFixBaseProxy_OnUIInit() { }
}
