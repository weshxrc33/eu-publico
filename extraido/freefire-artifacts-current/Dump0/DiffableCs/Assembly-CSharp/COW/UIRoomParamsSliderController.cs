// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIRoomParamsSliderController : UIBaseController, IRoomParamsBase // TypeDefIndex: 23335
{

	// Fields
	private UIRoomParamsSliderView m_View; // 0xB0
	private JJPFICKGFLK m_Data; // 0xB8
	private Dictionary<string, string> m_LocDict; // 0xC0

	// Properties
	public JJPFICKGFLK ParamData { get; set; }
	public Dictionary<string, string> LocDict { get; }

	// Methods

	// RVA: 0x3F29F84 Offset: 0x3F29F84 VA: 0x3F29F84 Slot: 56
	public JJPFICKGFLK get_ParamData() { }

	// RVA: 0x3F29FE4 Offset: 0x3F29FE4 VA: 0x3F29FE4 Slot: 57
	public void set_ParamData(JJPFICKGFLK value) { }

	// RVA: 0x3F2A054 Offset: 0x3F2A054 VA: 0x3F2A054 Slot: 58
	public Dictionary<string, string> get_LocDict() { }

	// RVA: 0x3F2A0B4 Offset: 0x3F2A0B4 VA: 0x3F2A0B4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F2A160 Offset: 0x3F2A160 VA: 0x3F2A160 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F2A2FC Offset: 0x3F2A2FC VA: 0x3F2A2FC Slot: 59
	public void SetViewData(JJPFICKGFLK data, Dictionary<string, string> dict) { }

	// RVA: 0x3F2A75C Offset: 0x3F2A75C VA: 0x3F2A75C
	private void OnSliderChange() { }

	// RVA: 0x3F2ABB0 Offset: 0x3F2ABB0 VA: 0x3F2ABB0
	private void OnInputChange() { }

	// RVA: 0x3F2AE20 Offset: 0x3F2AE20 VA: 0x3F2AE20 Slot: 60
	public void RefreshLocKey() { }

	// RVA: 0x3F2A66C Offset: 0x3F2A66C VA: 0x3F2A66C Slot: 62
	public string GetRoomParamsLoc(string key, string defaultText = "") { }

	// RVA: 0x3F2AEB8 Offset: 0x3F2AEB8 VA: 0x3F2AEB8
	public void .ctor() { }

	// RVA: 0x3F2AF40 Offset: 0x3F2AF40 VA: 0x3F2AF40
	public void <>iFixBaseProxy_OnUIInit() { }
}
