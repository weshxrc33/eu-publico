// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudBlockEditColorSetterWndController : UIPopupWindowController // TypeDefIndex: 13871
{

	// Fields
	private UIHudBlockEditColorSetterWndView m_View; // 0xF0
	public ColorChangedEvent onValueChanged; // 0xF8
	public Action onClosed; // 0x100
	public Action OnColorSetOnce; // 0x108
	private Color mCurrentColor; // 0x110
	private float m_OriginalAlpha; // 0x120
	private int mWheelType; // 0x124
	private string[] mColorList; // 0x128
	private int mCurWheelsIndex; // 0x130
	private List<UIHudBlockEditColorSetterWheelsItem> mCachedWheelsColorList; // 0x138
	protected List<PopMenuData> m_PopMenuDataList; // 0x140
	private UIPopMenuSmallControler m_WheelsMenuCtrl; // 0x148
	private Dictionary<int, string> mWheelsPopMap; // 0x150
	private Dictionary<int, string> mWheelsColor; // 0x158
	private float mHue; // 0x160
	private float mSaturation; // 0x164
	private float mBrightness; // 0x168
	private Vector2 SVTextureSize; // 0x16C
	private const float m_HeightSpace = 40;
	private UIRoot m_UIRoot; // 0x178
	private int margineDis; // 0x180

	// Properties
	public Color CurrentColor { get; set; }
	public float OriginalAlpha { get; set; }
	public float H { get; set; }

	// Methods

	// RVA: 0x6C72798 Offset: 0x6C72798 VA: 0x6C72798
	public Color get_CurrentColor() { }

	// RVA: 0x6C72800 Offset: 0x6C72800 VA: 0x6C72800
	public void set_CurrentColor(Color value) { }

	// RVA: 0x6C72DCC Offset: 0x6C72DCC VA: 0x6C72DCC
	public float get_OriginalAlpha() { }

	// RVA: 0x6C72E24 Offset: 0x6C72E24 VA: 0x6C72E24
	public void set_OriginalAlpha(float value) { }

	// RVA: 0x6C7304C Offset: 0x6C7304C VA: 0x6C7304C
	public static ResourceID GetResourceID() { }

	// RVA: 0x6C730F0 Offset: 0x6C730F0 VA: 0x6C730F0
	public GameObject GetTutorialPopupContent() { }

	// RVA: 0x6C73160 Offset: 0x6C73160 VA: 0x6C73160 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x6C7420C Offset: 0x6C7420C VA: 0x6C7420C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x6C74280 Offset: 0x6C74280 VA: 0x6C74280
	private void OnToggleTab(UIToggleButton selectBtn) { }

	// RVA: 0x6C74448 Offset: 0x6C74448 VA: 0x6C74448
	public void SetCurrentColor(Color color) { }

	// RVA: 0x6C73AB4 Offset: 0x6C73AB4 VA: 0x6C73AB4
	private void GenerateWheels() { }

	// RVA: 0x6C744E8 Offset: 0x6C744E8 VA: 0x6C744E8
	private void OnClickWheelsColor(int index) { }

	// RVA: 0x6C73E3C Offset: 0x6C73E3C VA: 0x6C73E3C
	private void InitPopMenu() { }

	// RVA: 0x6C746D0 Offset: 0x6C746D0 VA: 0x6C746D0
	private void GenerateWheelsMenuData() { }

	// RVA: 0x6C74AB0 Offset: 0x6C74AB0 VA: 0x6C74AB0
	private void OnWheelsSelected(object obj) { }

	// RVA: 0x6C72E94 Offset: 0x6C72E94 VA: 0x6C72E94
	private void RefreshWheels() { }

	// RVA: 0x6C7295C Offset: 0x6C7295C VA: 0x6C7295C
	private void ResetWheelsColorSelect() { }

	// RVA: 0x6C74B7C Offset: 0x6C74B7C VA: 0x6C74B7C
	public void SetPos(Vector3 pos) { }

	[IteratorStateMachine]
	// RVA: 0x6C74C20 Offset: 0x6C74C20 VA: 0x6C74C20
	private IEnumerator SetPosition(Vector3 Pos) { }

	// RVA: 0x6C74D2C Offset: 0x6C74D2C VA: 0x6C74D2C
	public float get_H() { }

	// RVA: 0x6C74D84 Offset: 0x6C74D84 VA: 0x6C74D84
	public void set_H(float value) { }

	// RVA: 0x6C7517C Offset: 0x6C7517C VA: 0x6C7517C
	private void OnSVTextureDrag(GameObject go, Vector2 delta) { }

	// RVA: 0x6C7533C Offset: 0x6C7533C VA: 0x6C7533C
	private void OnSVTexturePress(GameObject go, bool state) { }

	// RVA: 0x6C751F8 Offset: 0x6C751F8 VA: 0x6C751F8
	private void OnSVTextureDragOrPress() { }

	// RVA: 0x6C753E8 Offset: 0x6C753E8 VA: 0x6C753E8
	private void OnHSVSliderBar() { }

	// RVA: 0x6C75458 Offset: 0x6C75458 VA: 0x6C75458
	private void OnHSVSliderBarEndChange() { }

	// RVA: 0x6C72CD8 Offset: 0x6C72CD8 VA: 0x6C72CD8
	private void OnColorChanged() { }

	// RVA: 0x6C72A20 Offset: 0x6C72A20 VA: 0x6C72A20
	private void GenerateAlphaTexture() { }

	// RVA: 0x6C75730 Offset: 0x6C75730 VA: 0x6C75730
	private void OnAlphaSliderBar() { }

	// RVA: 0x6C757B0 Offset: 0x6C757B0 VA: 0x6C757B0
	private void OnAlphaSliderBarEndChange() { }

	// RVA: 0x6C75824 Offset: 0x6C75824 VA: 0x6C75824
	private void OnAlphaInputSubmit() { }

	// RVA: 0x6C73914 Offset: 0x6C73914 VA: 0x6C73914
	private void GenerateHueBar() { }

	// RVA: 0x6C74ED8 Offset: 0x6C74ED8 VA: 0x6C74ED8
	private void GenerateSVTexture() { }

	// RVA: 0x6C758EC Offset: 0x6C758EC VA: 0x6C758EC
	private void OnColorInputSubmit() { }

	// RVA: 0x6C754CC Offset: 0x6C754CC VA: 0x6C754CC
	private void UpdateBoardPoint() { }

	// RVA: 0x6C755C0 Offset: 0x6C755C0 VA: 0x6C755C0
	private void UpdateColorLabel() { }

	// RVA: 0x6C75648 Offset: 0x6C75648 VA: 0x6C75648
	private void UpdateAlpha() { }

	// RVA: 0x6C74104 Offset: 0x6C74104 VA: 0x6C74104
	private void UpdateBG() { }

	// RVA: 0x6C759D8 Offset: 0x6C759D8 VA: 0x6C759D8
	public int GetTutorialWheelPresetCount() { }

	// RVA: 0x6C75A68 Offset: 0x6C75A68 VA: 0x6C75A68
	public UIWidget GetTutorialWheelPresetWidget(int index) { }

	// RVA: 0x6C75D6C Offset: 0x6C75D6C VA: 0x6C75D6C
	public string GetTutorialWheelPresetHex(int index) { }

	// RVA: 0x6C75E20 Offset: 0x6C75E20 VA: 0x6C75E20
	public void .ctor() { }

	// RVA: 0x6C7607C Offset: 0x6C7607C VA: 0x6C7607C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x6C76084 Offset: 0x6C76084 VA: 0x6C76084
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EWheelsType // TypeDefIndex: 13869
{

	// Fields
	public int value__; // 0x0
	public const UIHudBlockEditColorSetterWndController.EWheelsType Classic = 0;
	public const UIHudBlockEditColorSetterWndController.EWheelsType Beach = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetPosition>d__41 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 13870
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudBlockEditColorSetterWndController <>4__this; // 0x20
	public Vector3 Pos; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x6C74D00 Offset: 0x6C74D00 VA: 0x6C74D00
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x6C7608C Offset: 0x6C7608C VA: 0x6C7608C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6C76090 Offset: 0x6C76090 VA: 0x6C76090 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6C7627C Offset: 0x6C7627C VA: 0x6C7627C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6C76284 Offset: 0x6C76284 VA: 0x6C76284 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6C762C4 Offset: 0x6C762C4 VA: 0x6C762C4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
