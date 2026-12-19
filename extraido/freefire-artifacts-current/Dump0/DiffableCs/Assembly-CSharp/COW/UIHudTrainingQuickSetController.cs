// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudTrainingQuickSetController : UIBaseController // TypeDefIndex: 22155
{

	// Fields
	private UIHudTrainingQuickSetView m_View; // 0xB0
	private CommonSettingContentData m_Data; // 0xB8
	private UICommonSettingContentShortController m_Ctrl; // 0xC0
	private bool m_IsUGCModel1P; // 0xC8

	// Methods

	// RVA: 0x3962E98 Offset: 0x3962E98 VA: 0x3962E98
	public static ResourceID GetResourceID() { }

	// RVA: 0x3962F4C Offset: 0x3962F4C VA: 0x3962F4C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39638FC Offset: 0x39638FC VA: 0x39638FC
	private void AddSetData(CommonSettingItemDataBase data) { }

	// RVA: 0x396351C Offset: 0x396351C VA: 0x396351C
	private InGameSettingItemDataToggleBtns CreatexSkillCdToggleData() { }

	// RVA: 0x3964F94 Offset: 0x3964F94 VA: 0x3964F94
	private void SendSetTrainingCDInfo() { }

	// RVA: 0x3963CF0 Offset: 0x3963CF0 VA: 0x3963CF0
	private InGameSettingItemDataSlider CreateSensitivityData() { }

	// RVA: 0x39639D4 Offset: 0x39639D4 VA: 0x39639D4
	private InGameSettingItemDataSlider CreateSensitivity1PData() { }

	// RVA: 0x396400C Offset: 0x396400C VA: 0x396400C
	private InGameSettingItemDataSlider Createx1ScopeData() { }

	// RVA: 0x3964328 Offset: 0x3964328 VA: 0x3964328
	private InGameSettingItemDataSlider Createx2ScopeData() { }

	// RVA: 0x3964640 Offset: 0x3964640 VA: 0x3964640
	private InGameSettingItemDataSlider Createx4ScopeData() { }

	// RVA: 0x396495C Offset: 0x396495C VA: 0x396495C
	private InGameSettingItemDataSlider Createx8ScopeData() { }

	// RVA: 0x3964C78 Offset: 0x3964C78 VA: 0x3964C78
	private InGameSettingItemDataSlider CreateAuxAimSensitivityData() { }

	// RVA: 0x39650A0 Offset: 0x39650A0 VA: 0x39650A0
	private float GetMinusValue() { }

	// RVA: 0x3965100 Offset: 0x3965100 VA: 0x3965100
	private float GetPlusValue() { }

	// RVA: 0x3965160 Offset: 0x3965160 VA: 0x3965160
	private void OnMiniGameStart(int value) { }

	// RVA: 0x39651DC Offset: 0x39651DC VA: 0x39651DC
	private void OnCloseBtnClick() { }

	// RVA: 0x3965250 Offset: 0x3965250 VA: 0x3965250
	private void OnCloseQuickSet() { }

	// RVA: 0x39652C4 Offset: 0x39652C4 VA: 0x39652C4
	private void OnLocalPlayerZoneChanged(int zoneType) { }

	// RVA: 0x3965340 Offset: 0x3965340 VA: 0x3965340
	private void OnOpenQuickSet() { }

	// RVA: 0x39653B4 Offset: 0x39653B4 VA: 0x39653B4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x39655A0 Offset: 0x39655A0 VA: 0x39655A0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3965604 Offset: 0x3965604 VA: 0x3965604
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x39656B8 Offset: 0x39656B8 VA: 0x39656B8
	private void <CreatexSkillCdToggleData>b__9_0() { }

	[CompilerGenerated]
	// RVA: 0x39657E8 Offset: 0x39657E8 VA: 0x39657E8
	private void <CreatexSkillCdToggleData>b__9_1() { }

	// RVA: 0x3965918 Offset: 0x3965918 VA: 0x3965918
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3965920 Offset: 0x3965920 VA: 0x3965920
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3965928 Offset: 0x3965928 VA: 0x3965928
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class UITraingSliderSettingItemController : UIInGameSliderSettingItemController // TypeDefIndex: 22152
{

	// Methods

	// RVA: 0x3965930 Offset: 0x3965930 VA: 0x3965930
	public static ResourceID GetResourceID() { }

	// RVA: 0x39659E4 Offset: 0x39659E4 VA: 0x39659E4 Slot: 56
	public override void SetViewData(CommonSettingItemDataBase baseData, int type) { }

	// RVA: 0x3965B38 Offset: 0x3965B38 VA: 0x3965B38 Slot: 60
	protected override void UpdateWidgetBounds() { }

	// RVA: 0x3965B94 Offset: 0x3965B94 VA: 0x3965B94
	public void .ctor() { }

	// RVA: 0x3965B9C Offset: 0x3965B9C VA: 0x3965B9C
	public void <>iFixBaseProxy_SetViewData(CommonSettingItemDataBase P0, int P1) { }

	// RVA: 0x3965BA4 Offset: 0x3965BA4 VA: 0x3965BA4
	public void <>iFixBaseProxy_UpdateWidgetBounds() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class UITrainingToggleSettingItemController : UIInGameSettingItemController // TypeDefIndex: 22153
{

	// Methods

	// RVA: 0x3965BAC Offset: 0x3965BAC VA: 0x3965BAC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3965C60 Offset: 0x3965C60 VA: 0x3965C60 Slot: 60
	protected override void UpdateWidgetBounds() { }

	// RVA: 0x3965CBC Offset: 0x3965CBC VA: 0x3965CBC
	public void .ctor() { }

	// RVA: 0x3965CC4 Offset: 0x3965CC4 VA: 0x3965CC4
	public void <>iFixBaseProxy_UpdateWidgetBounds() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22154
{

	// Fields
	public static readonly UIHudTrainingQuickSetController.<>c <>9; // 0x0
	public static Action<float> <>9__11_0; // 0x8
	public static Action<float> <>9__12_0; // 0x10
	public static Action<float> <>9__13_0; // 0x18
	public static Action<float> <>9__14_0; // 0x20
	public static Action<float> <>9__15_0; // 0x28
	public static Action<float> <>9__16_0; // 0x30
	public static Action<float> <>9__17_0; // 0x38

	// Methods

	// RVA: 0x3965CCC Offset: 0x3965CCC VA: 0x3965CCC
	private static void .cctor() { }

	// RVA: 0x3965D30 Offset: 0x3965D30 VA: 0x3965D30
	public void .ctor() { }

	// RVA: 0x3965D38 Offset: 0x3965D38 VA: 0x3965D38
	internal void <CreateSensitivityData>b__11_0(float value) { }

	// RVA: 0x3965DC0 Offset: 0x3965DC0 VA: 0x3965DC0
	internal void <CreateSensitivity1PData>b__12_0(float value) { }

	// RVA: 0x3965E48 Offset: 0x3965E48 VA: 0x3965E48
	internal void <Createx1ScopeData>b__13_0(float value) { }

	// RVA: 0x3965ED0 Offset: 0x3965ED0 VA: 0x3965ED0
	internal void <Createx2ScopeData>b__14_0(float value) { }

	// RVA: 0x3965F58 Offset: 0x3965F58 VA: 0x3965F58
	internal void <Createx4ScopeData>b__15_0(float value) { }

	// RVA: 0x3965FE0 Offset: 0x3965FE0 VA: 0x3965FE0
	internal void <Createx8ScopeData>b__16_0(float value) { }

	// RVA: 0x3966068 Offset: 0x3966068 VA: 0x3966068
	internal void <CreateAuxAimSensitivityData>b__17_0(float value) { }
}
