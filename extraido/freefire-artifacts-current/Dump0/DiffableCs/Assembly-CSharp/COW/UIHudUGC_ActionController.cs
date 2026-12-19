// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudUGC_ActionController : UIHUDUGC_InternalHudController // TypeDefIndex: 22206
{

	// Fields
	private UIHudUGC_ActionView m_View; // 0xC8
	private UGCActionHudRepItem m_ViewData; // 0xD0
	private string m_TriggerEntityID; // 0xD8
	private List<object> m_ParamsList; // 0xE0
	private bool m_IsIconRefreshed; // 0xE8

	// Methods

	// RVA: 0x39B60C8 Offset: 0x39B60C8 VA: 0x39B60C8
	public static ResourceID GetResourceID() { }

	// RVA: 0x39B6174 Offset: 0x39B6174 VA: 0x39B6174 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39B640C Offset: 0x39B640C VA: 0x39B640C Slot: 58
	public override void SetEntityID(string entityID) { }

	// RVA: 0x39B69B0 Offset: 0x39B69B0 VA: 0x39B69B0 Slot: 59
	public override void DestroyEntity() { }

	// RVA: 0x39B6A30 Offset: 0x39B6A30 VA: 0x39B6A30
	private void OnOpenStateChanged(bool cur) { }

	// RVA: 0x39B6AA0 Offset: 0x39B6AA0 VA: 0x39B6AA0
	private void OnEntityIDChanged(string cur) { }

	// RVA: 0x39B6B18 Offset: 0x39B6B18 VA: 0x39B6B18
	private void OnParamsChanged(List<object> cur) { }

	// RVA: 0x39B6638 Offset: 0x39B6638 VA: 0x39B6638
	private void RefreshUIByTriggerEntity() { }

	// RVA: 0x39B6B88 Offset: 0x39B6B88 VA: 0x39B6B88
	private void OnBtnActionClick() { }

	// RVA: 0x39B6F20 Offset: 0x39B6F20 VA: 0x39B6F20
	private void OnBlockClick() { }

	// RVA: 0x39B6F7C Offset: 0x39B6F7C VA: 0x39B6F7C
	public void .ctor() { }

	// RVA: 0x39B6F84 Offset: 0x39B6F84 VA: 0x39B6F84
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39B6F8C Offset: 0x39B6F8C VA: 0x39B6F8C
	public void <>iFixBaseProxy_SetEntityID(string P0) { }

	// RVA: 0x39B6F94 Offset: 0x39B6F94 VA: 0x39B6F94
	public void <>iFixBaseProxy_DestroyEntity() { }
}
