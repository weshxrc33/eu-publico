// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudSceneEditPlotEditorDialogueInspectorController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18772
{

	// Fields
	private UIHudSceneEditPlotEditorDialogueInspectorView m_View; // 0xB0
	private UIModelUGCPlotEdit m_Model; // 0xB8
	private UIHudSceneEditPlotEditorDropdownController m_IndexDropdown; // 0xC0
	private UIHudSceneEditPlotEditorDropdownController m_SpeakerDropdown; // 0xC8
	private UIHudSceneEditPlotEditorDropdownController m_SelectSpeakerDropdown; // 0xD0
	private UIHudSceneEditPlotEditorDropdownController m_ContentEffectDropdown; // 0xD8
	private UIHudSceneEditPlotEditorDropdownController m_PlaySoundDropdown; // 0xE0
	private UIHudSceneEditPlotEditorDialogueInspectorController.ESoundState m_SoundState; // 0xE8
	private GameObject m_SoundGameObject; // 0xF0
	private float m_SoundLength; // 0xF8
	private uint m_SoundDelayCallId; // 0xFC
	private UIHudSceneEditPlotEditorDialogueInspectorController.EMoreSettingsState m_MoreSettingsState; // 0x100
	private UIHudSceneEditPlotEditorDialogueInspectorController.EOptionsState m_OptionsState; // 0x104
	private List<UIHudSceneEditPlotEditorInspectorOptionItemController> m_OptionControllers; // 0x108

	// Properties
	private ANOEMAOLMFH m_CurSelectPlot { get; set; }
	private int m_CurSelectPlotIndex { get; }
	private OPOPPDBALIF m_CurSelectDialogue { get; set; }
	private int m_CurSelectDialogueIndex { get; }

	// Methods

	// RVA: 0x28D6D7C Offset: 0x28D6D7C VA: 0x28D6D7C
	private ANOEMAOLMFH get_m_CurSelectPlot() { }

	// RVA: 0x28D6DE4 Offset: 0x28D6DE4 VA: 0x28D6DE4
	private void set_m_CurSelectPlot(ANOEMAOLMFH value) { }

	// RVA: 0x28D6E58 Offset: 0x28D6E58 VA: 0x28D6E58
	private int get_m_CurSelectPlotIndex() { }

	// RVA: 0x28D6F98 Offset: 0x28D6F98 VA: 0x28D6F98
	private OPOPPDBALIF get_m_CurSelectDialogue() { }

	// RVA: 0x28D7000 Offset: 0x28D7000 VA: 0x28D7000
	private void set_m_CurSelectDialogue(OPOPPDBALIF value) { }

	// RVA: 0x28D7074 Offset: 0x28D7074 VA: 0x28D7074
	private int get_m_CurSelectDialogueIndex() { }

	// RVA: 0x28D71E8 Offset: 0x28D71E8 VA: 0x28D71E8
	public static ResourceID GetResourceID() { }

	// RVA: 0x28D7294 Offset: 0x28D7294 VA: 0x28D7294 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28D528C Offset: 0x28D528C VA: 0x28D528C
	public void RefreshViewData() { }

	// RVA: 0x28DA044 Offset: 0x28DA044 VA: 0x28DA044
	private void OnBtnNewDialogueClick() { }

	// RVA: 0x28D7594 Offset: 0x28D7594 VA: 0x28D7594
	private void OnUIInitFieldIndex() { }

	// RVA: 0x28D88F8 Offset: 0x28D88F8 VA: 0x28D88F8
	private void OnRefreshViewDataFieldIndex() { }

	// RVA: 0x28D76F8 Offset: 0x28D76F8 VA: 0x28D76F8
	private void OnUIInitFieldSpeaker() { }

	// RVA: 0x28D89A4 Offset: 0x28D89A4 VA: 0x28D89A4
	private void OnRefreshViewDataFieldSpeaker() { }

	// RVA: 0x28D79D0 Offset: 0x28D79D0 VA: 0x28D79D0
	private void OnUIInitFieldSelectSpeaker() { }

	// RVA: 0x28D8C8C Offset: 0x28D8C8C VA: 0x28D8C8C
	private void OnRefreshViewDataFieldSelectSpeaker() { }

	// RVA: 0x28D7B34 Offset: 0x28D7B34 VA: 0x28D7B34
	private void OnUIInitFieldSpeakerIcon() { }

	// RVA: 0x28D8E20 Offset: 0x28D8E20 VA: 0x28D8E20
	private void OnRefreshViewDataFieldSpeakerIcon() { }

	// RVA: 0x28D7C38 Offset: 0x28D7C38 VA: 0x28D7C38
	private void OnUIInitFieldSpeakContent() { }

	// RVA: 0x28D8F70 Offset: 0x28D8F70 VA: 0x28D8F70
	private void OnRefreshViewDataFieldSpeakContent() { }

	// RVA: 0x28D7E08 Offset: 0x28D7E08 VA: 0x28D7E08
	private void OnUIInitFieldFrameStyle() { }

	// RVA: 0x28D90F4 Offset: 0x28D90F4 VA: 0x28D90F4
	private void OnRefreshViewDataFieldFrameStyle() { }

	// RVA: 0x28D7F0C Offset: 0x28D7F0C VA: 0x28D7F0C
	private void OnUIInitFieldContentEffect() { }

	// RVA: 0x28D92EC Offset: 0x28D92EC VA: 0x28D92EC
	private void OnRefreshViewDataFieldContentEffect() { }

	// RVA: 0x28D8164 Offset: 0x28D8164 VA: 0x28D8164
	private void OnUIInitFieldPlaySound() { }

	// RVA: 0x28D9468 Offset: 0x28D9468 VA: 0x28D9468
	private void OnRefreshViewDataFieldPlaySound() { }

	// RVA: 0x28D83BC Offset: 0x28D83BC VA: 0x28D83BC
	private void OnUIInitFieldSelectSound() { }

	// RVA: 0x28D96C4 Offset: 0x28D96C4 VA: 0x28D96C4
	private void OnRefreshViewDataFieldSelectSound() { }

	// RVA: 0x28DA160 Offset: 0x28DA160 VA: 0x28DA160
	private string GetSoundShowLabel(string soundId) { }

	// RVA: 0x28DA4EC Offset: 0x28DA4EC VA: 0x28DA4EC
	private void OnFieldSelectSoundBtnPlayClick() { }

	// RVA: 0x28DA6F4 Offset: 0x28DA6F4 VA: 0x28DA6F4
	private void PlayDialogueSound() { }

	// RVA: 0x28DA578 Offset: 0x28DA578 VA: 0x28DA578
	private void StopDialogueSound() { }

	// RVA: 0x28D858C Offset: 0x28D858C VA: 0x28D858C
	private void OnUIInitFieldSoundVolume() { }

	// RVA: 0x28D9794 Offset: 0x28D9794 VA: 0x28D9794
	private void OnRefreshViewDataFieldSoundVolume() { }

	// RVA: 0x28D8690 Offset: 0x28D8690 VA: 0x28D8690
	private void OnUIInitGroupMoreSettings() { }

	// RVA: 0x28D98E0 Offset: 0x28D98E0 VA: 0x28D98E0
	private void OnRefreshViewDataGroupMoreSettings() { }

	// RVA: 0x28DAB30 Offset: 0x28DAB30 VA: 0x28DAB30
	private void MoreSettingsTurnToState(UIHudSceneEditPlotEditorDialogueInspectorController.EMoreSettingsState state) { }

	// RVA: 0x28D87A0 Offset: 0x28D87A0 VA: 0x28D87A0
	private void OnUIInitGroupOptions() { }

	// RVA: 0x28D993C Offset: 0x28D993C VA: 0x28D993C
	private void OnRefreshViewDataGroupOptions() { }

	// RVA: 0x28DAD80 Offset: 0x28DAD80 VA: 0x28DAD80
	private void OnBtnAddOptionClick() { }

	// RVA: 0x28DAEBC Offset: 0x28DAEBC VA: 0x28DAEBC
	private void OptionsTurnToState(UIHudSceneEditPlotEditorDialogueInspectorController.EOptionsState state) { }

	// RVA: 0x28DB09C Offset: 0x28DB09C VA: 0x28DB09C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x28DB128 Offset: 0x28DB128 VA: 0x28DB128 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x28DB2D0 Offset: 0x28DB2D0 VA: 0x28DB2D0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x28DB388 Offset: 0x28DB388 VA: 0x28DB388
	private void <OnUIInitFieldIndex>b__17_0() { }

	[CompilerGenerated]
	// RVA: 0x28DB544 Offset: 0x28DB544 VA: 0x28DB544
	private void <OnUIInitFieldSpeaker>b__20_0() { }

	[CompilerGenerated]
	// RVA: 0x28DB670 Offset: 0x28DB670 VA: 0x28DB670
	private void <OnUIInitFieldSpeaker>b__20_1() { }

	[CompilerGenerated]
	// RVA: 0x28DB7A0 Offset: 0x28DB7A0 VA: 0x28DB7A0
	private void <OnUIInitFieldSpeaker>b__20_2() { }

	[CompilerGenerated]
	// RVA: 0x28DB978 Offset: 0x28DB978 VA: 0x28DB978
	private void <OnUIInitFieldSelectSpeaker>b__23_0() { }

	[CompilerGenerated]
	// RVA: 0x28DBC84 Offset: 0x28DBC84 VA: 0x28DBC84
	private void <OnUIInitFieldSpeakerIcon>b__25_0() { }

	[CompilerGenerated]
	// RVA: 0x28DBD64 Offset: 0x28DBD64 VA: 0x28DBD64
	private void <OnUIInitFieldSpeakerIcon>b__25_1(string strValue, int intValue) { }

	[CompilerGenerated]
	// RVA: 0x28DBDE4 Offset: 0x28DBDE4 VA: 0x28DBDE4
	private void <OnRefreshViewDataFieldSpeakerIcon>b__26_0(UIAtlas atlas, string spriteName) { }

	[CompilerGenerated]
	// RVA: 0x28DBE38 Offset: 0x28DBE38 VA: 0x28DBE38
	private void <OnUIInitFieldSpeakContent>b__27_1() { }

	[CompilerGenerated]
	// RVA: 0x28DC020 Offset: 0x28DC020 VA: 0x28DC020
	private void <OnUIInitFieldSpeakContent>b__27_0() { }

	[CompilerGenerated]
	// RVA: 0x28DC0F4 Offset: 0x28DC0F4 VA: 0x28DC0F4
	private void <OnUIInitFieldFrameStyle>b__29_0() { }

	[CompilerGenerated]
	// RVA: 0x28DC1E0 Offset: 0x28DC1E0 VA: 0x28DC1E0
	private void <OnUIInitFieldFrameStyle>b__29_1(string strValue, int intValue) { }

	[CompilerGenerated]
	// RVA: 0x28DC258 Offset: 0x28DC258 VA: 0x28DC258
	private void <OnRefreshViewDataFieldFrameStyle>b__30_0(UIAtlas atlas, string spriteName) { }

	[CompilerGenerated]
	// RVA: 0x28DC2AC Offset: 0x28DC2AC VA: 0x28DC2AC
	private void <OnUIInitFieldContentEffect>b__32_0() { }

	[CompilerGenerated]
	// RVA: 0x28DC31C Offset: 0x28DC31C VA: 0x28DC31C
	private void <OnUIInitFieldContentEffect>b__32_1() { }

	[CompilerGenerated]
	// RVA: 0x28DC390 Offset: 0x28DC390 VA: 0x28DC390
	private void <OnUIInitFieldPlaySound>b__35_0() { }

	[CompilerGenerated]
	// RVA: 0x28DC404 Offset: 0x28DC404 VA: 0x28DC404
	private void <OnUIInitFieldPlaySound>b__35_1() { }

	[CompilerGenerated]
	// RVA: 0x28DC47C Offset: 0x28DC47C VA: 0x28DC47C
	private void <OnUIInitFieldSelectSound>b__42_0() { }

	[CompilerGenerated]
	// RVA: 0x28DC55C Offset: 0x28DC55C VA: 0x28DC55C
	private void <OnUIInitFieldSelectSound>b__42_1(string resourceName, int itemId) { }

	[CompilerGenerated]
	// RVA: 0x28DC5DC Offset: 0x28DC5DC VA: 0x28DC5DC
	private void <OnUIInitFieldSoundVolume>b__48_0() { }

	[CompilerGenerated]
	// RVA: 0x28DC6D0 Offset: 0x28DC6D0 VA: 0x28DC6D0
	private void <OnUIInitGroupMoreSettings>b__52_0() { }

	[CompilerGenerated]
	// RVA: 0x28DC6E0 Offset: 0x28DC6E0 VA: 0x28DC6E0
	private void <OnUIInitGroupOptions>b__58_0() { }

	// RVA: 0x28DC6F0 Offset: 0x28DC6F0 VA: 0x28DC6F0
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ESoundState // TypeDefIndex: 18766
{

	// Fields
	public int value__; // 0x0
	public const UIHudSceneEditPlotEditorDialogueInspectorController.ESoundState Playing = 0;
	public const UIHudSceneEditPlotEditorDialogueInspectorController.ESoundState Stop = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EMoreSettingsState // TypeDefIndex: 18767
{

	// Fields
	public int value__; // 0x0
	public const UIHudSceneEditPlotEditorDialogueInspectorController.EMoreSettingsState Open = 0;
	public const UIHudSceneEditPlotEditorDialogueInspectorController.EMoreSettingsState Close = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EOptionsState // TypeDefIndex: 18768
{

	// Fields
	public int value__; // 0x0
	public const UIHudSceneEditPlotEditorDialogueInspectorController.EOptionsState Open = 0;
	public const UIHudSceneEditPlotEditorDialogueInspectorController.EOptionsState Close = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18769
{

	// Fields
	public static readonly UIHudSceneEditPlotEditorDialogueInspectorController.<>c <>9; // 0x0
	public static EventDelegate.Callback <>9__23_1; // 0x8

	// Methods

	// RVA: 0x28DC6F8 Offset: 0x28DC6F8 VA: 0x28DC6F8
	private static void .cctor() { }

	// RVA: 0x28DC75C Offset: 0x28DC75C VA: 0x28DC75C
	public void .ctor() { }

	// RVA: 0x28DC764 Offset: 0x28DC764 VA: 0x28DC764
	internal void <OnUIInitFieldSelectSpeaker>b__23_1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 18770
{

	// Fields
	public int index; // 0x10
	public UIHudSceneEditPlotEditorDialogueInspectorController <>4__this; // 0x18

	// Methods

	// RVA: 0x28DB53C Offset: 0x28DB53C VA: 0x28DB53C
	public void .ctor() { }

	// RVA: 0x28DC838 Offset: 0x28DC838 VA: 0x28DC838
	internal void <OnUIInitFieldIndex>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 18771
{

	// Fields
	public OPOPPDBALIF dialogue; // 0x10
	public PFBDBEJNDOL actor; // 0x18
	public UIHudSceneEditPlotEditorDialogueInspectorController <>4__this; // 0x20

	// Methods

	// RVA: 0x28DBC7C Offset: 0x28DBC7C VA: 0x28DBC7C
	public void .ctor() { }

	// RVA: 0x28DC92C Offset: 0x28DC92C VA: 0x28DC92C
	internal void <OnUIInitFieldSelectSpeaker>b__2() { }
}
