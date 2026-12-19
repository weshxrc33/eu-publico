// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_ButtonWidgetController : UIHUDUGC_WidgetBaseController // TypeDefIndex: 19557
{

	// Fields
	private UGCHudButtonWidgetRepItem m_ButtonWidgetCmpt; // 0xB0
	private UGCHudButton m_Button; // 0xB8
	private UIEventTrigger m_Trigger; // 0xC0
	private EventDelegate m_OnPressButton; // 0xC8
	private EventDelegate m_OnReleaseButton; // 0xD0
	private EventDelegate m_OnDoubleClickButton; // 0xD8
	private EventDelegate m_OnDragOutButton; // 0xE0
	private bool m_Pressed; // 0xE8
	private bool m_VirtualPressed; // 0xE9
	private bool m_CustomActionBind; // 0xEA
	private object[] m_OnEventArgs; // 0xF0

	// Methods

	// RVA: 0x2C32C8C Offset: 0x2C32C8C VA: 0x2C32C8C Slot: 6
	protected override void InitEntityData() { }

	// RVA: 0x2C33494 Offset: 0x2C33494 VA: 0x2C33494 Slot: 8
	protected override void OnDestroy() { }

	// RVA: 0x2C336FC Offset: 0x2C336FC VA: 0x2C336FC Slot: 16
	protected override void InitWidget() { }

	// RVA: 0x2C33CBC Offset: 0x2C33CBC VA: 0x2C33CBC
	private void RegisterVirtualButton() { }

	// RVA: 0x2C33FC4 Offset: 0x2C33FC4 VA: 0x2C33FC4
	private void OnPress() { }

	// RVA: 0x2C340FC Offset: 0x2C340FC VA: 0x2C340FC
	private void OnRelease() { }

	// RVA: 0x2C34230 Offset: 0x2C34230 VA: 0x2C34230
	private void OnUniqueIDChanged(string cur) { }

	// RVA: 0x2C34318 Offset: 0x2C34318 VA: 0x2C34318 Slot: 17
	protected override void RefreshWidgetInfo() { }

	// RVA: 0x2C34EE4 Offset: 0x2C34EE4 VA: 0x2C34EE4
	private void OnButtonIsFEButtonChanged(bool cur) { }

	// RVA: 0x2C34CEC Offset: 0x2C34CEC VA: 0x2C34CEC
	private void OnButtonSpriteTypeChanged(int cur) { }

	// RVA: 0x2C348F4 Offset: 0x2C348F4 VA: 0x2C348F4
	private void OnButtonDisableColorChanged(int cur) { }

	// RVA: 0x2C34AF0 Offset: 0x2C34AF0 VA: 0x2C34AF0
	private void OnButtonPressedColorChanged(int cur) { }

	// RVA: 0x2C34504 Offset: 0x2C34504 VA: 0x2C34504
	private void OnSpriteNameChanged(string cur) { }

	// RVA: 0x2C35DDC Offset: 0x2C35DDC VA: 0x2C35DDC
	public void OnClickButton() { }

	// RVA: 0x2C36138 Offset: 0x2C36138 VA: 0x2C36138
	public void OnPressButton() { }

	// RVA: 0x2C364F4 Offset: 0x2C364F4 VA: 0x2C364F4
	public void OnReleaseButton() { }

	// RVA: 0x2C368AC Offset: 0x2C368AC VA: 0x2C368AC
	public void OnDoubleClickButton() { }

	// RVA: 0x2C36C08 Offset: 0x2C36C08 VA: 0x2C36C08
	public void OnDragOutButton() { }

	// RVA: 0x2C36D20 Offset: 0x2C36D20 VA: 0x2C36D20 Slot: 31
	protected override void OnAlphaChanged(float cur) { }

	// RVA: 0x2C346F8 Offset: 0x2C346F8 VA: 0x2C346F8
	private void OnButtonColorChanged(int cur) { }

	// RVA: 0x2C35098 Offset: 0x2C35098 VA: 0x2C35098
	private void OnFlipTypeChanged(int cur) { }

	// RVA: 0x2C35198 Offset: 0x2C35198 VA: 0x2C35198
	private void OnCenterInvisibleChanged(bool cur) { }

	// RVA: 0x2C352D4 Offset: 0x2C352D4 VA: 0x2C352D4
	private void OnFillDirChanged(int cur) { }

	// RVA: 0x2C353D4 Offset: 0x2C353D4 VA: 0x2C353D4
	private void OnFillAmountChanged(float cur) { }

	// RVA: 0x2C354D4 Offset: 0x2C354D4 VA: 0x2C354D4
	private void OnInvertFillChanged(bool cur) { }

	// RVA: 0x2C355D4 Offset: 0x2C355D4 VA: 0x2C355D4
	private void OnGradientChanged(int cur) { }

	// RVA: 0x2C356D4 Offset: 0x2C356D4 VA: 0x2C356D4
	private void OnGradientTopChanged(int cur) { }

	// RVA: 0x2C35834 Offset: 0x2C35834 VA: 0x2C35834
	private void OnGradientBottomChanged(int cur) { }

	// RVA: 0x2C35994 Offset: 0x2C35994 VA: 0x2C35994
	private void OnGradientTopAlphaChanged(float cur) { }

	// RVA: 0x2C35B24 Offset: 0x2C35B24 VA: 0x2C35B24
	private void OnGradientBottomAlphaChanged(float cur) { }

	// RVA: 0x2C35CB4 Offset: 0x2C35CB4 VA: 0x2C35CB4
	private void OnDisableColliderChanged(bool cur) { }

	// RVA: 0x2C37050 Offset: 0x2C37050 VA: 0x2C37050 Slot: 25
	public override void RefreshAlpha() { }

	// RVA: 0x2C305B0 Offset: 0x2C305B0 VA: 0x2C305B0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2C370E0 Offset: 0x2C370E0 VA: 0x2C370E0
	private bool <RegisterVirtualButton>b__14_0(JOEINBHPKLP e) { }

	// RVA: 0x2C371A0 Offset: 0x2C371A0 VA: 0x2C371A0
	public void <>iFixBaseProxy_InitEntityData() { }

	// RVA: 0x2C371A4 Offset: 0x2C371A4 VA: 0x2C371A4
	public void <>iFixBaseProxy_InitWidget() { }

	// RVA: 0x2C371A8 Offset: 0x2C371A8 VA: 0x2C371A8
	public void <>iFixBaseProxy_RefreshWidgetInfo() { }

	// RVA: 0x2C371AC Offset: 0x2C371AC VA: 0x2C371AC
	public void <>iFixBaseProxy_OnAlphaChanged(float P0) { }

	// RVA: 0x2C371B4 Offset: 0x2C371B4 VA: 0x2C371B4
	public void <>iFixBaseProxy_RefreshAlpha() { }
}
