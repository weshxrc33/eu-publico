// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudUploadSensiSettingPopWindowController : UIPopupWindowController // TypeDefIndex: 22227
{

	// Fields
	private UIHudUploadSensiSettingPopWindowView m_View; // 0xF0
	private CommonSettingContentData m_Data; // 0xF8
	private UICommonSettingContentShortController m_Ctrl; // 0x100
	private Dictionary<uint, float> m_OriginalSensitivitySettings; // 0x108
	private Dictionary<uint, float> m_WorkingSensitivitySettings; // 0x110
	private HudUploadInfoItem m_HudUploadInfoItem; // 0x118

	// Methods

	// RVA: 0x39C690C Offset: 0x39C690C VA: 0x39C690C
	public static ResourceID GetResourceID() { }

	// RVA: 0x39C69C0 Offset: 0x39C69C0 VA: 0x39C69C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39C6BF4 Offset: 0x39C6BF4 VA: 0x39C6BF4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x39C6D64 Offset: 0x39C6D64 VA: 0x39C6D64 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x39C6DC8 Offset: 0x39C6DC8 VA: 0x39C6DC8
	public void SetViewData(HudUploadInfoItem hudUploadInfoItem) { }

	// RVA: 0x39C6FF4 Offset: 0x39C6FF4 VA: 0x39C6FF4
	private Dictionary<uint, float> ConvertArrayToDict(float[] array) { }

	// RVA: 0x39C7434 Offset: 0x39C7434 VA: 0x39C7434
	private float[] ConvertDictToArray(Dictionary<uint, float> dict) { }

	// RVA: 0x39C7688 Offset: 0x39C7688 VA: 0x39C7688
	private void OnCloseBtnClick() { }

	// RVA: 0x39C79C4 Offset: 0x39C79C4 VA: 0x39C79C4
	private bool DictEqual(Dictionary<uint, float> dict1, Dictionary<uint, float> dict2) { }

	// RVA: 0x39C7C34 Offset: 0x39C7C34 VA: 0x39C7C34
	private void SaveSensitivityData() { }

	// RVA: 0x39C7198 Offset: 0x39C7198 VA: 0x39C7198
	private void InitSensitivityUI() { }

	// RVA: 0x39C8BAC Offset: 0x39C8BAC VA: 0x39C8BAC
	private void OnConfirmBtnClick() { }

	// RVA: 0x39C8C18 Offset: 0x39C8C18 VA: 0x39C8C18
	private float GetSensitivityValue(SensiSettingKey key) { }

	// RVA: 0x39C8D00 Offset: 0x39C8D00 VA: 0x39C8D00
	private void SetSensitivityValue(SensiSettingKey key, float value) { }

	// RVA: 0x39C7E44 Offset: 0x39C7E44 VA: 0x39C7E44
	private UIKolSensiSettingSlider CreateSensitivityData() { }

	// RVA: 0x39C8080 Offset: 0x39C8080 VA: 0x39C8080
	private UIKolSensiSettingSlider Createx1ScopeData() { }

	// RVA: 0x39C82BC Offset: 0x39C82BC VA: 0x39C82BC
	private UIKolSensiSettingSlider Createx2ScopeData() { }

	// RVA: 0x39C84F8 Offset: 0x39C84F8 VA: 0x39C84F8
	private UIKolSensiSettingSlider Createx4ScopeData() { }

	// RVA: 0x39C8734 Offset: 0x39C8734 VA: 0x39C8734
	private UIKolSensiSettingSlider Createx8ScopeData() { }

	// RVA: 0x39C8970 Offset: 0x39C8970 VA: 0x39C8970
	private UIKolSensiSettingSlider CreateAuxAimSensitivityData() { }

	// RVA: 0x39C8DD4 Offset: 0x39C8DD4 VA: 0x39C8DD4
	private float GetMinusValue() { }

	// RVA: 0x39C8E34 Offset: 0x39C8E34 VA: 0x39C8E34
	private float GetPlusValue() { }

	// RVA: 0x39C8E94 Offset: 0x39C8E94 VA: 0x39C8E94
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x39C8F0C Offset: 0x39C8F0C VA: 0x39C8F0C
	private void <OnCloseBtnClick>b__13_0() { }

	[CompilerGenerated]
	// RVA: 0x39C8F14 Offset: 0x39C8F14 VA: 0x39C8F14
	private void <OnCloseBtnClick>b__13_1() { }

	[CompilerGenerated]
	// RVA: 0x39C8F3C Offset: 0x39C8F3C VA: 0x39C8F3C
	private float <CreateSensitivityData>b__20_0() { }

	[CompilerGenerated]
	// RVA: 0x39C8F44 Offset: 0x39C8F44 VA: 0x39C8F44
	private void <CreateSensitivityData>b__20_1(float value) { }

	[CompilerGenerated]
	// RVA: 0x39C8F4C Offset: 0x39C8F4C VA: 0x39C8F4C
	private float <Createx1ScopeData>b__21_0() { }

	[CompilerGenerated]
	// RVA: 0x39C8F54 Offset: 0x39C8F54 VA: 0x39C8F54
	private void <Createx1ScopeData>b__21_1(float value) { }

	[CompilerGenerated]
	// RVA: 0x39C8F5C Offset: 0x39C8F5C VA: 0x39C8F5C
	private float <Createx2ScopeData>b__22_0() { }

	[CompilerGenerated]
	// RVA: 0x39C8F64 Offset: 0x39C8F64 VA: 0x39C8F64
	private void <Createx2ScopeData>b__22_1(float value) { }

	[CompilerGenerated]
	// RVA: 0x39C8F6C Offset: 0x39C8F6C VA: 0x39C8F6C
	private float <Createx4ScopeData>b__23_0() { }

	[CompilerGenerated]
	// RVA: 0x39C8F74 Offset: 0x39C8F74 VA: 0x39C8F74
	private void <Createx4ScopeData>b__23_1(float value) { }

	[CompilerGenerated]
	// RVA: 0x39C8F7C Offset: 0x39C8F7C VA: 0x39C8F7C
	private float <Createx8ScopeData>b__24_0() { }

	[CompilerGenerated]
	// RVA: 0x39C8F84 Offset: 0x39C8F84 VA: 0x39C8F84
	private void <Createx8ScopeData>b__24_1(float value) { }

	[CompilerGenerated]
	// RVA: 0x39C8F8C Offset: 0x39C8F8C VA: 0x39C8F8C
	private float <CreateAuxAimSensitivityData>b__25_0() { }

	[CompilerGenerated]
	// RVA: 0x39C8F94 Offset: 0x39C8F94 VA: 0x39C8F94
	private void <CreateAuxAimSensitivityData>b__25_1(float value) { }

	// RVA: 0x39C8F9C Offset: 0x39C8F9C VA: 0x39C8F9C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39C8FA4 Offset: 0x39C8FA4 VA: 0x39C8FA4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x39C8FAC Offset: 0x39C8FAC VA: 0x39C8FAC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
