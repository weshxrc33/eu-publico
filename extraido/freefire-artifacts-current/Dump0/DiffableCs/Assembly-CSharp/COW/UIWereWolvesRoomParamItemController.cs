// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIWereWolvesRoomParamItemController : UIBaseController // TypeDefIndex: 24044
{

	// Fields
	private UIWereWolvesRoomParamItemView m_View; // 0xB0
	private uint m_CurParamValue; // 0xB8
	private CKINLJKOEAI m_ParamType; // 0xBC
	private Action<CKINLJKOEAI, uint> m_ParamChangeCallBack; // 0xC0
	private WereWolvesRoomSettingData m_SettingData; // 0xC8

	// Properties
	private uint CurParamValue { get; set; }

	// Methods

	// RVA: 0x424EF4C Offset: 0x424EF4C VA: 0x424EF4C
	private uint get_CurParamValue() { }

	// RVA: 0x424EFAC Offset: 0x424EFAC VA: 0x424EFAC
	private void set_CurParamValue(uint value) { }

	// RVA: 0x424F0A8 Offset: 0x424F0A8 VA: 0x424F0A8
	public static ResourceID GetResourceID() { }

	// RVA: 0x424F154 Offset: 0x424F154 VA: 0x424F154 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x424F490 Offset: 0x424F490 VA: 0x424F490
	public void InitSettingData(CKINLJKOEAI paramType, WereWolvesRoomSettingData settingData, Action<CKINLJKOEAI, uint> callBack) { }

	// RVA: 0x424F64C Offset: 0x424F64C VA: 0x424F64C
	public void UpdateCurParam(uint param) { }

	// RVA: 0x424F6B8 Offset: 0x424F6B8 VA: 0x424F6B8
	public void ResetMin(uint param) { }

	// RVA: 0x424F7C0 Offset: 0x424F7C0 VA: 0x424F7C0
	private void OnClickMin() { }

	// RVA: 0x424F82C Offset: 0x424F82C VA: 0x424F82C
	private void OnClickMax() { }

	// RVA: 0x424F898 Offset: 0x424F898 VA: 0x424F898
	private void OnClickPlus() { }

	// RVA: 0x424F944 Offset: 0x424F944 VA: 0x424F944
	private void OnClickSub() { }

	// RVA: 0x424F9F0 Offset: 0x424F9F0 VA: 0x424F9F0
	public void .ctor() { }

	// RVA: 0x424FA78 Offset: 0x424FA78 VA: 0x424FA78
	public void <>iFixBaseProxy_OnUIInit() { }
}
