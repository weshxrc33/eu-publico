// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSceneEditSkyBoxPanelController : UIBaseController // TypeDefIndex: 18614
{

	// Fields
	private UIHudSceneEditSkyBoxPanelView m_View; // 0xB0
	private BNOIPMIBMLF m_Game; // 0xB8
	private List<object> m_SkyEnvResList; // 0xC0
	private int m_Index; // 0xC8
	private List<GameObject> m_GridContainers; // 0xD0
	private List<UIHudSceneEditSkyBoxItem> m_Items; // 0xD8
	private List<GameObject> m_CachedDotList; // 0xE0
	private bool m_SkyBoxCollapsed; // 0xE8
	private bool m_FogCollapsed; // 0xE9
	private Dictionary<int, UIHudSceneEditSkyBoxAttributeSliderController> m_Sliders; // 0xF0
	private Dictionary<int, UIHudSceneEditSkyBoxAttributeColorController> m_Colors; // 0xF8
	private Dictionary<int, UIHudSceneEditSkyBoxAttributeToggleController> m_Toggles; // 0x100
	private Dictionary<int, UIHudSceneEditSkyBoxAttributeNumbericController> m_Numberics; // 0x108
	private Dictionary<int, UIHudSceneEditSkyBoxPanelController.BasicConfig> m_AttributeConfigs; // 0x110
	private const int GridCount = 6;
	private const uint CustomId = 999;
	private bool m_IsCustomSkyEnvInited; // 0x118

	// Methods

	// RVA: 0x2826488 Offset: 0x2826488 VA: 0x2826488 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28292C0 Offset: 0x28292C0 VA: 0x28292C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2826AB8 Offset: 0x2826AB8 VA: 0x2826AB8
	private void InitializeAttributeConfigs() { }

	// RVA: 0x282939C Offset: 0x282939C VA: 0x282939C
	private void OnEditValueModify(int id, string text1) { }

	// RVA: 0x28298BC Offset: 0x28298BC VA: 0x28298BC
	private void OnModeSettingVarCtrlJump(UGCSetParamData ctx) { }

	[IteratorStateMachine]
	// RVA: 0x2829A50 Offset: 0x2829A50 VA: 0x2829A50
	private IEnumerator Jump2TargetCtrl(GameObject targetObj, UIWidget targetWidget) { }

	// RVA: 0x2829B68 Offset: 0x2829B68 VA: 0x2829B68
	private void SetSkyBoxCollapsed(bool collapsed) { }

	// RVA: 0x2829E60 Offset: 0x2829E60 VA: 0x2829E60
	private void SetFogCollapsed(bool collapsed) { }

	// RVA: 0x282A13C Offset: 0x282A13C VA: 0x282A13C
	private void ShowPanel() { }

	// RVA: 0x282A234 Offset: 0x282A234 VA: 0x282A234
	private void OnClickToHide(List<GameObject> hits) { }

	// RVA: 0x282A458 Offset: 0x282A458 VA: 0x282A458
	private void HidePanel() { }

	// RVA: 0x282A534 Offset: 0x282A534 VA: 0x282A534
	private void GetCenterItem(GameObject centerGo) { }

	// RVA: 0x282A674 Offset: 0x282A674 VA: 0x282A674
	private void ShowDotSelected(int index) { }

	// RVA: 0x28289CC Offset: 0x28289CC VA: 0x28289CC
	private void RefreshSkyEnvList() { }

	// RVA: 0x2828DD8 Offset: 0x2828DD8 VA: 0x2828DD8
	private void GenerateContainer() { }

	// RVA: 0x282A88C Offset: 0x282A88C VA: 0x282A88C
	private void ResetContainerState() { }

	// RVA: 0x282AB78 Offset: 0x282AB78 VA: 0x282AB78
	private void HandleCustomSkyEnv(EFPAIPBFPCG sceneBuilder) { }

	// RVA: 0x282ACC8 Offset: 0x282ACC8 VA: 0x282ACC8
	private void GenerateSkyBoxItems(EFPAIPBFPCG sceneBuilder) { }

	// RVA: 0x282B038 Offset: 0x282B038 VA: 0x282B038
	private GameObject GetOrCreateGridContainer(int itemIndex) { }

	// RVA: 0x282B2EC Offset: 0x282B2EC VA: 0x282B2EC
	private GameObject GetOrCreateSkyBoxItem(int index) { }

	// RVA: 0x282B428 Offset: 0x282B428 VA: 0x282B428
	private void SetupSkyBoxItem(GameObject item, UIGrid grid, int index, EFPAIPBFPCG sceneBuilder) { }

	// RVA: 0x282AE70 Offset: 0x282AE70 VA: 0x282AE70
	private void ConfigureScrollView() { }

	// RVA: 0x282AF58 Offset: 0x282AF58 VA: 0x282AF58
	private void GenerateNavigationDots() { }

	// RVA: 0x282B784 Offset: 0x282B784 VA: 0x282B784
	private GameObject GetOrCreateNavigationDot(int index) { }

	// RVA: 0x2828EC0 Offset: 0x2828EC0 VA: 0x2828EC0
	private void GenerateAttributes() { }

	// RVA: 0x282C764 Offset: 0x282C764 VA: 0x282C764
	private void RefreshTableHeight() { }

	// RVA: 0x282BA24 Offset: 0x282BA24 VA: 0x282BA24
	private void CreateOrUpdateAttribute(int attributeType, CHCGJOIPIHB data) { }

	// RVA: 0x282CD04 Offset: 0x282CD04 VA: 0x282CD04
	private void OnAttributeValueChange(int attributeType, string value) { }

	// RVA: 0x282D0A0 Offset: 0x282D0A0 VA: 0x282D0A0
	private void OnClickItem(int index, DBNKLMPHLCF data) { }

	// RVA: 0x28295FC Offset: 0x28295FC VA: 0x28295FC
	private void RefreshCurrentSkyEnv() { }

	// RVA: 0x282CACC Offset: 0x282CACC VA: 0x282CACC
	private static UIHudSceneEditSkyBoxPanelController.FloatRange GetFieldRange(Type hostType, string fieldName, float defaultMin, float defaultMax) { }

	// RVA: 0x282D2E0 Offset: 0x282D2E0 VA: 0x282D2E0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x282D418 Offset: 0x282D418 VA: 0x282D418
	private void <OnUIInit>b__23_0() { }

	[CompilerGenerated]
	// RVA: 0x282D41C Offset: 0x282D41C VA: 0x282D41C
	private void <OnUIInit>b__23_1() { }

	[CompilerGenerated]
	// RVA: 0x282D42C Offset: 0x282D42C VA: 0x282D42C
	private void <OnUIInit>b__23_2() { }

	[CompilerGenerated]
	// RVA: 0x282D43C Offset: 0x282D43C VA: 0x282D43C
	private void <InitializeAttributeConfigs>b__25_14(CHCGJOIPIHB data, bool value) { }

	// RVA: 0x282D454 Offset: 0x282D454 VA: 0x282D454
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum AttributeType // TypeDefIndex: 18601
{

	// Fields
	public int value__; // 0x0
	public const UIHudSceneEditSkyBoxPanelController.AttributeType LightColor = 0;
	public const UIHudSceneEditSkyBoxPanelController.AttributeType LightIntensity = 1;
	public const UIHudSceneEditSkyBoxPanelController.AttributeType Darkness = 2;
	public const UIHudSceneEditSkyBoxPanelController.AttributeType ShadowStrength = 3;
	public const UIHudSceneEditSkyBoxPanelController.AttributeType TerrainWetness = 4;
	public const UIHudSceneEditSkyBoxPanelController.AttributeType LensFlare = 5;
	public const UIHudSceneEditSkyBoxPanelController.AttributeType AmbientColor = 6;
	public const UIHudSceneEditSkyBoxPanelController.AttributeType FogEnable = 7;
	public const UIHudSceneEditSkyBoxPanelController.AttributeType FogColor = 8;
	public const UIHudSceneEditSkyBoxPanelController.AttributeType FogStartDistance = 9;
	public const UIHudSceneEditSkyBoxPanelController.AttributeType FogEndDistance = 10;
	public const UIHudSceneEditSkyBoxPanelController.AttributeType SkyboxFogBlend = 11;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class BasicConfig // TypeDefIndex: 18602
{

	// Fields
	public string DisplayName; // 0x10
	public string FieldName; // 0x18
	public bool RequiresAdvanceMode; // 0x20
	public Transform RootTransform; // 0x28
	public Func<CHCGJOIPIHB, bool> GetEnable; // 0x30

	// Methods

	// RVA: 0x282D45C Offset: 0x282D45C VA: 0x282D45C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class SliderConfig : UIHudSceneEditSkyBoxPanelController.BasicConfig // TypeDefIndex: 18603
{

	// Fields
	public float DefaultMin; // 0x38
	public float DefaultMax; // 0x3C
	public Action<CHCGJOIPIHB, float> SetValue; // 0x40
	public Func<CHCGJOIPIHB, float> GetValue; // 0x48
	public UIHudSceneEditSkyBoxPanelController.FloatRange Range; // 0x50

	// Methods

	// RVA: 0x2829384 Offset: 0x2829384 VA: 0x2829384
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ColorConfig : UIHudSceneEditSkyBoxPanelController.BasicConfig // TypeDefIndex: 18604
{

	// Fields
	public Action<CHCGJOIPIHB, int> SetValue; // 0x38
	public Func<CHCGJOIPIHB, int> GetValue; // 0x40
	public float DefaultAlpha; // 0x48

	// Methods

	// RVA: 0x2829374 Offset: 0x2829374 VA: 0x2829374
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ToggleConfig : UIHudSceneEditSkyBoxPanelController.BasicConfig // TypeDefIndex: 18605
{

	// Fields
	public Action<CHCGJOIPIHB, bool> SetValue; // 0x38
	public Func<CHCGJOIPIHB, bool> GetValue; // 0x40

	// Methods

	// RVA: 0x282938C Offset: 0x282938C VA: 0x282938C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class NumbericConfig : UIHudSceneEditSkyBoxPanelController.BasicConfig // TypeDefIndex: 18606
{

	// Fields
	public float DefaultMin; // 0x38
	public float DefaultMax; // 0x3C
	public Action<CHCGJOIPIHB, float> SetValue; // 0x40
	public Func<CHCGJOIPIHB, float> GetValue; // 0x48
	public UIHudSceneEditSkyBoxPanelController.FloatRange Range; // 0x50

	// Methods

	// RVA: 0x2829394 Offset: 0x2829394 VA: 0x2829394
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct FloatRange // TypeDefIndex: 18607
{

	// Fields
	public float Min; // 0x0
	public float Max; // 0x4
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18608
{

	// Fields
	public static readonly UIHudSceneEditSkyBoxPanelController.<>c <>9; // 0x0
	public static Action<CHCGJOIPIHB, int> <>9__25_0; // 0x8
	public static Func<CHCGJOIPIHB, int> <>9__25_1; // 0x10
	public static Action<CHCGJOIPIHB, float> <>9__25_2; // 0x18
	public static Func<CHCGJOIPIHB, float> <>9__25_3; // 0x20
	public static Action<CHCGJOIPIHB, float> <>9__25_4; // 0x28
	public static Func<CHCGJOIPIHB, float> <>9__25_5; // 0x30
	public static Action<CHCGJOIPIHB, float> <>9__25_6; // 0x38
	public static Func<CHCGJOIPIHB, float> <>9__25_7; // 0x40
	public static Action<CHCGJOIPIHB, float> <>9__25_8; // 0x48
	public static Func<CHCGJOIPIHB, float> <>9__25_9; // 0x50
	public static Action<CHCGJOIPIHB, float> <>9__25_10; // 0x58
	public static Func<CHCGJOIPIHB, float> <>9__25_11; // 0x60
	public static Action<CHCGJOIPIHB, int> <>9__25_12; // 0x68
	public static Func<CHCGJOIPIHB, int> <>9__25_13; // 0x70
	public static Func<CHCGJOIPIHB, bool> <>9__25_15; // 0x78
	public static Action<CHCGJOIPIHB, int> <>9__25_16; // 0x80
	public static Func<CHCGJOIPIHB, int> <>9__25_17; // 0x88
	public static Func<CHCGJOIPIHB, bool> <>9__25_18; // 0x90
	public static Action<CHCGJOIPIHB, float> <>9__25_19; // 0x98
	public static Func<CHCGJOIPIHB, float> <>9__25_20; // 0xA0
	public static Func<CHCGJOIPIHB, bool> <>9__25_21; // 0xA8
	public static Action<CHCGJOIPIHB, float> <>9__25_22; // 0xB0
	public static Func<CHCGJOIPIHB, float> <>9__25_23; // 0xB8
	public static Func<CHCGJOIPIHB, bool> <>9__25_24; // 0xC0
	public static Action<CHCGJOIPIHB, bool> <>9__25_25; // 0xC8
	public static Func<CHCGJOIPIHB, bool> <>9__25_26; // 0xD0
	public static Func<CHCGJOIPIHB, bool> <>9__25_27; // 0xD8
	public static Action<GameObject> <>9__38_0; // 0xE0
	public static Action<UIHudSceneEditSkyBoxItem> <>9__38_1; // 0xE8
	public static Action<GameObject> <>9__38_2; // 0xF0

	// Methods

	// RVA: 0x282D464 Offset: 0x282D464 VA: 0x282D464
	private static void .cctor() { }

	// RVA: 0x282D4C8 Offset: 0x282D4C8 VA: 0x282D4C8
	public void .ctor() { }

	// RVA: 0x282D4D0 Offset: 0x282D4D0 VA: 0x282D4D0
	internal void <InitializeAttributeConfigs>b__25_0(CHCGJOIPIHB data, int value) { }

	// RVA: 0x282D4E8 Offset: 0x282D4E8 VA: 0x282D4E8
	internal int <InitializeAttributeConfigs>b__25_1(CHCGJOIPIHB data) { }

	// RVA: 0x282D500 Offset: 0x282D500 VA: 0x282D500
	internal void <InitializeAttributeConfigs>b__25_2(CHCGJOIPIHB data, float value) { }

	// RVA: 0x282D518 Offset: 0x282D518 VA: 0x282D518
	internal float <InitializeAttributeConfigs>b__25_3(CHCGJOIPIHB data) { }

	// RVA: 0x282D530 Offset: 0x282D530 VA: 0x282D530
	internal void <InitializeAttributeConfigs>b__25_4(CHCGJOIPIHB data, float value) { }

	// RVA: 0x282D548 Offset: 0x282D548 VA: 0x282D548
	internal float <InitializeAttributeConfigs>b__25_5(CHCGJOIPIHB data) { }

	// RVA: 0x282D560 Offset: 0x282D560 VA: 0x282D560
	internal void <InitializeAttributeConfigs>b__25_6(CHCGJOIPIHB data, float value) { }

	// RVA: 0x282D578 Offset: 0x282D578 VA: 0x282D578
	internal float <InitializeAttributeConfigs>b__25_7(CHCGJOIPIHB data) { }

	// RVA: 0x282D590 Offset: 0x282D590 VA: 0x282D590
	internal void <InitializeAttributeConfigs>b__25_8(CHCGJOIPIHB data, float value) { }

	// RVA: 0x282D5A8 Offset: 0x282D5A8 VA: 0x282D5A8
	internal float <InitializeAttributeConfigs>b__25_9(CHCGJOIPIHB data) { }

	// RVA: 0x282D5C0 Offset: 0x282D5C0 VA: 0x282D5C0
	internal void <InitializeAttributeConfigs>b__25_10(CHCGJOIPIHB data, float value) { }

	// RVA: 0x282D5D8 Offset: 0x282D5D8 VA: 0x282D5D8
	internal float <InitializeAttributeConfigs>b__25_11(CHCGJOIPIHB data) { }

	// RVA: 0x282D5F0 Offset: 0x282D5F0 VA: 0x282D5F0
	internal void <InitializeAttributeConfigs>b__25_12(CHCGJOIPIHB data, int value) { }

	// RVA: 0x282D608 Offset: 0x282D608 VA: 0x282D608
	internal int <InitializeAttributeConfigs>b__25_13(CHCGJOIPIHB data) { }

	// RVA: 0x282D620 Offset: 0x282D620 VA: 0x282D620
	internal bool <InitializeAttributeConfigs>b__25_15(CHCGJOIPIHB data) { }

	// RVA: 0x282D638 Offset: 0x282D638 VA: 0x282D638
	internal void <InitializeAttributeConfigs>b__25_16(CHCGJOIPIHB data, int value) { }

	// RVA: 0x282D650 Offset: 0x282D650 VA: 0x282D650
	internal int <InitializeAttributeConfigs>b__25_17(CHCGJOIPIHB data) { }

	// RVA: 0x282D668 Offset: 0x282D668 VA: 0x282D668
	internal bool <InitializeAttributeConfigs>b__25_18(CHCGJOIPIHB data) { }

	// RVA: 0x282D680 Offset: 0x282D680 VA: 0x282D680
	internal void <InitializeAttributeConfigs>b__25_19(CHCGJOIPIHB data, float value) { }

	// RVA: 0x282D698 Offset: 0x282D698 VA: 0x282D698
	internal float <InitializeAttributeConfigs>b__25_20(CHCGJOIPIHB data) { }

	// RVA: 0x282D6B0 Offset: 0x282D6B0 VA: 0x282D6B0
	internal bool <InitializeAttributeConfigs>b__25_21(CHCGJOIPIHB data) { }

	// RVA: 0x282D6C8 Offset: 0x282D6C8 VA: 0x282D6C8
	internal void <InitializeAttributeConfigs>b__25_22(CHCGJOIPIHB data, float value) { }

	// RVA: 0x282D6E0 Offset: 0x282D6E0 VA: 0x282D6E0
	internal float <InitializeAttributeConfigs>b__25_23(CHCGJOIPIHB data) { }

	// RVA: 0x282D6F8 Offset: 0x282D6F8 VA: 0x282D6F8
	internal bool <InitializeAttributeConfigs>b__25_24(CHCGJOIPIHB data) { }

	// RVA: 0x282D710 Offset: 0x282D710 VA: 0x282D710
	internal void <InitializeAttributeConfigs>b__25_25(CHCGJOIPIHB data, bool value) { }

	// RVA: 0x282D728 Offset: 0x282D728 VA: 0x282D728
	internal bool <InitializeAttributeConfigs>b__25_26(CHCGJOIPIHB data) { }

	// RVA: 0x282D740 Offset: 0x282D740 VA: 0x282D740
	internal bool <InitializeAttributeConfigs>b__25_27(CHCGJOIPIHB data) { }

	// RVA: 0x282D758 Offset: 0x282D758 VA: 0x282D758
	internal void <ResetContainerState>b__38_0(GameObject data) { }

	// RVA: 0x282D778 Offset: 0x282D778 VA: 0x282D778
	internal void <ResetContainerState>b__38_1(UIHudSceneEditSkyBoxItem data) { }

	// RVA: 0x282D7A8 Offset: 0x282D7A8 VA: 0x282D7A8
	internal void <ResetContainerState>b__38_2(GameObject data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass34_0 // TypeDefIndex: 18609
{

	// Fields
	public GameObject centerGo; // 0x10

	// Methods

	// RVA: 0x282A66C Offset: 0x282A66C VA: 0x282A66C
	public void .ctor() { }

	// RVA: 0x282D7C8 Offset: 0x282D7C8 VA: 0x282D7C8
	internal bool <GetCenterItem>b__0(GameObject data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass36_0 // TypeDefIndex: 18610
{

	// Fields
	public WorkShopCollaborationResources res; // 0x10

	// Methods

	// RVA: 0x282A844 Offset: 0x282A844 VA: 0x282A844
	public void .ctor() { }

	// RVA: 0x282D86C Offset: 0x282D86C VA: 0x282D86C
	internal bool <RefreshSkyEnvList>b__0(object e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass49_0 // TypeDefIndex: 18611
{

	// Fields
	public UIHudSceneEditSkyBoxPanelController <>4__this; // 0x10
	public int attributeType; // 0x18

	// Methods

	// RVA: 0x282CAC4 Offset: 0x282CAC4 VA: 0x282CAC4
	public void .ctor() { }

	// RVA: 0x282D904 Offset: 0x282D904 VA: 0x282D904
	internal void <CreateOrUpdateAttribute>b__0(string value) { }

	// RVA: 0x282D928 Offset: 0x282D928 VA: 0x282D928
	internal void <CreateOrUpdateAttribute>b__1(string value) { }

	// RVA: 0x282D94C Offset: 0x282D94C VA: 0x282D94C
	internal void <CreateOrUpdateAttribute>b__2(string value) { }

	// RVA: 0x282D970 Offset: 0x282D970 VA: 0x282D970
	internal void <CreateOrUpdateAttribute>b__3(string value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass52_0 // TypeDefIndex: 18612
{

	// Fields
	public string currentSkyEnv; // 0x10

	// Methods

	// RVA: 0x282D2D8 Offset: 0x282D2D8 VA: 0x282D2D8
	public void .ctor() { }

	// RVA: 0x282D994 Offset: 0x282D994 VA: 0x282D994
	internal bool <RefreshCurrentSkyEnv>b__0(object data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Jump2TargetCtrl>d__28 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18613
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GameObject targetObj; // 0x20
	public UIWidget targetWidget; // 0x28
	public UIHudSceneEditSkyBoxPanelController <>4__this; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2829B3C Offset: 0x2829B3C VA: 0x2829B3C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x282DA24 Offset: 0x282DA24 VA: 0x282DA24 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x282DA28 Offset: 0x282DA28 VA: 0x282DA28 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x282DC6C Offset: 0x282DC6C VA: 0x282DC6C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x282DC74 Offset: 0x282DC74 VA: 0x282DC74 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x282DCB4 Offset: 0x282DCB4 VA: 0x282DCB4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
