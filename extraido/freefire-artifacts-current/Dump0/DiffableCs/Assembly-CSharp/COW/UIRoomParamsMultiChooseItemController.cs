// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIRoomParamsMultiChooseItemController : UIBaseController // TypeDefIndex: 23333
{

	// Fields
	private UIRoomParamsMultiChooseItemView m_View; // 0xB0
	private JKBJIKBHADN m_Data; // 0xB8
	private Dictionary<string, string> m_LocDict; // 0xC0

	// Properties
	public JKBJIKBHADN Data { get; }

	// Methods

	// RVA: 0x3F285DC Offset: 0x3F285DC VA: 0x3F285DC
	public JKBJIKBHADN get_Data() { }

	// RVA: 0x3F2863C Offset: 0x3F2863C VA: 0x3F2863C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F286E8 Offset: 0x3F286E8 VA: 0x3F286E8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F27EBC Offset: 0x3F27EBC VA: 0x3F27EBC
	public void SetViewData(JKBJIKBHADN data, bool isChecked, Dictionary<string, string> dict) { }

	// RVA: 0x3F284AC Offset: 0x3F284AC VA: 0x3F284AC
	public bool IsChoose() { }

	// RVA: 0x3F28170 Offset: 0x3F28170 VA: 0x3F28170
	public void RefreshLocKey() { }

	// RVA: 0x3F28A28 Offset: 0x3F28A28 VA: 0x3F28A28
	private void OnCheckBtnClick() { }

	// RVA: 0x3F28938 Offset: 0x3F28938 VA: 0x3F28938
	public string GetRoomParamsLoc(string key, string defaultText = "") { }

	// RVA: 0x3F28B50 Offset: 0x3F28B50 VA: 0x3F28B50
	public void .ctor() { }

	// RVA: 0x3F28BD8 Offset: 0x3F28BD8 VA: 0x3F28BD8
	public void <>iFixBaseProxy_OnUIInit() { }
}
