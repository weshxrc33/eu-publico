// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UISceneEditPaintStepItemPickController : UIBaseController // TypeDefIndex: 23392
{

	// Fields
	private SceneEditAgent mAgent; // 0xB0
	private SceneEditPaintTool mPaintTool; // 0xB8
	private UIHudNewSceneEditItemPanelController mItemPanel; // 0xC0
	private bool m_IsSelect; // 0xC8
	private bool m_Ready; // 0xC9
	public Action<bool> m_OnSelectedCallback; // 0xD0
	public Action OnGridRepisionNow; // 0xD8
	private List<UGCAI_Procedural_ThemeInfo> m_Datas; // 0xE0
	private List<UGCAI_Procedural_Racing_Info> m_RaceDatas; // 0xE8
	private List<UISceneEditPaintThemeIconController> m_ThemeCtrls; // 0xF0
	private List<UISceneEditPaintThemeIconController> m_RaceCtrls; // 0xF8
	private List<UISceneEditPaintItemIconController> m_BasicItemCtrlList; // 0x100
	private List<UISceneEditPaintItemIconController> m_CloudItemCtrlList; // 0x108
	private UISceneEditPaintStepItemPickView m_View; // 0x110

	// Properties
	private SceneEditAgent Agent { get; }
	private SceneEditPaintTool PaintTool { get; }
	private UIHudNewSceneEditItemPanelController ItemPanel { get; }
	public bool IsSelect { get; set; }
	public bool IsReady { get; set; }
	public List<UGCAI_Procedural_ThemeInfo> Datas { get; }
	public List<UGCAI_Procedural_Racing_Info> RaceDatas { get; }

	// Methods

	// RVA: 0x3F579CC Offset: 0x3F579CC VA: 0x3F579CC
	private SceneEditAgent get_Agent() { }

	// RVA: 0x3F57ADC Offset: 0x3F57ADC VA: 0x3F57ADC
	private SceneEditPaintTool get_PaintTool() { }

	// RVA: 0x3F57BF8 Offset: 0x3F57BF8 VA: 0x3F57BF8
	private UIHudNewSceneEditItemPanelController get_ItemPanel() { }

	// RVA: 0x3F57D4C Offset: 0x3F57D4C VA: 0x3F57D4C
	public bool get_IsSelect() { }

	// RVA: 0x3F57DAC Offset: 0x3F57DAC VA: 0x3F57DAC
	public void set_IsSelect(bool value) { }

	// RVA: 0x3F581A4 Offset: 0x3F581A4 VA: 0x3F581A4
	public bool get_IsReady() { }

	// RVA: 0x3F58204 Offset: 0x3F58204 VA: 0x3F58204
	public void set_IsReady(bool value) { }

	// RVA: 0x3F582CC Offset: 0x3F582CC VA: 0x3F582CC
	public List<UGCAI_Procedural_ThemeInfo> get_Datas() { }

	// RVA: 0x3F5838C Offset: 0x3F5838C VA: 0x3F5838C
	public List<UGCAI_Procedural_Racing_Info> get_RaceDatas() { }

	// RVA: 0x3F5844C Offset: 0x3F5844C VA: 0x3F5844C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F584F8 Offset: 0x3F584F8 VA: 0x3F584F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F58B9C Offset: 0x3F58B9C VA: 0x3F58B9C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3F58C10 Offset: 0x3F58C10 VA: 0x3F58C10
	private void OnEnableMultiClick() { }

	// RVA: 0x3F58CB8 Offset: 0x3F58CB8 VA: 0x3F58CB8
	private void OnItemPanelSelectItem(uint itemID) { }

	// RVA: 0x3F58DD0 Offset: 0x3F58DD0 VA: 0x3F58DD0
	private void OnThemeSVDragStart() { }

	// RVA: 0x3F58E70 Offset: 0x3F58E70 VA: 0x3F58E70
	private void OnThemeSVDragFinish() { }

	// RVA: 0x3F58F10 Offset: 0x3F58F10 VA: 0x3F58F10
	public void RegisterStepSelectedCallback(Action<bool> callback) { }

	// RVA: 0x3F59018 Offset: 0x3F59018 VA: 0x3F59018
	public bool DownloadOptionalResIfNecessary() { }

	// RVA: 0x3F59194 Offset: 0x3F59194 VA: 0x3F59194
	public void ShowWarning() { }

	// RVA: 0x3F59248 Offset: 0x3F59248 VA: 0x3F59248
	public void RefreshCtrlByPaintStyle() { }

	// RVA: 0x3F59494 Offset: 0x3F59494 VA: 0x3F59494
	public void RefreshUIByPaintState() { }

	// RVA: 0x3F594F4 Offset: 0x3F594F4 VA: 0x3F594F4
	public void RefreshCtrlByCloudMode() { }

	// RVA: 0x3F5A8E4 Offset: 0x3F5A8E4 VA: 0x3F5A8E4
	public void RefreshCtrlByBasicMode() { }

	// RVA: 0x3F5B010 Offset: 0x3F5B010 VA: 0x3F5B010
	public void RefreshCtrlByRaceMode() { }

	// RVA: 0x3F57FC4 Offset: 0x3F57FC4 VA: 0x3F57FC4
	private void RefreshItemPanel() { }

	// RVA: 0x3F59628 Offset: 0x3F59628 VA: 0x3F59628
	private void RefreshReadyStatus() { }

	// RVA: 0x3F59770 Offset: 0x3F59770 VA: 0x3F59770
	private void RefreshItemSmallIcons() { }

	// RVA: 0x3F5A974 Offset: 0x3F5A974 VA: 0x3F5A974
	private void RefreshBasicGrid() { }

	// RVA: 0x3F59574 Offset: 0x3F59574 VA: 0x3F59574
	private void RefreshCloudToggle() { }

	// RVA: 0x3F5A034 Offset: 0x3F5A034 VA: 0x3F5A034
	private void RefreshCloudGrid() { }

	// RVA: 0x3F5B080 Offset: 0x3F5B080 VA: 0x3F5B080
	private void RefreshRaceThemeGrid() { }

	// RVA: 0x3F5B5EC Offset: 0x3F5B5EC VA: 0x3F5B5EC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3F5B6C8 Offset: 0x3F5B6C8 VA: 0x3F5B6C8
	private void <OnUIInit>b__31_0() { }

	[CompilerGenerated]
	// RVA: 0x3F5B744 Offset: 0x3F5B744 VA: 0x3F5B744
	private void <OnUIInit>b__31_1() { }

	[CompilerGenerated]
	// RVA: 0x3F5B768 Offset: 0x3F5B768 VA: 0x3F5B768
	private void <OnUIInit>b__31_2() { }

	[CompilerGenerated]
	// RVA: 0x3F5B78C Offset: 0x3F5B78C VA: 0x3F5B78C
	private void <RefreshItemSmallIcons>b__47_0() { }

	// RVA: 0x3F5B880 Offset: 0x3F5B880 VA: 0x3F5B880
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F5B888 Offset: 0x3F5B888 VA: 0x3F5B888
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass38_0 // TypeDefIndex: 23390
{

	// Fields
	public int themeId; // 0x10

	// Methods

	// RVA: 0x3F5B890 Offset: 0x3F5B890 VA: 0x3F5B890
	public void .ctor() { }

	// RVA: 0x3F5B898 Offset: 0x3F5B898 VA: 0x3F5B898
	internal bool <DownloadOptionalResIfNecessary>b__0(UISceneEditPaintThemeIconController x) { }

	// RVA: 0x3F5B8D4 Offset: 0x3F5B8D4 VA: 0x3F5B8D4
	internal bool <DownloadOptionalResIfNecessary>b__1(UISceneEditPaintThemeIconController x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass47_0 // TypeDefIndex: 23391
{

	// Fields
	public int id; // 0x10

	// Methods

	// RVA: 0x3F5B910 Offset: 0x3F5B910 VA: 0x3F5B910
	public void .ctor() { }

	// RVA: 0x3F5B918 Offset: 0x3F5B918 VA: 0x3F5B918
	internal bool <RefreshItemSmallIcons>b__1(UGCAI_Procedural_ThemeInfo x) { }

	// RVA: 0x3F5B93C Offset: 0x3F5B93C VA: 0x3F5B93C
	internal bool <RefreshItemSmallIcons>b__2(UGCAI_Procedural_Racing_Info x) { }
}
