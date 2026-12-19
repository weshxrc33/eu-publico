// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UITokenGameScene : UITeamModeBaseGameScene // TypeDefIndex: 27739
{

	// Fields
	private bool m_IntroInfoDone; // 0x1180
	private List<UIHudTokenComboController> m_ConboCtrls; // 0x1188

	// Methods

	// RVA: 0x4F19A3C Offset: 0x4F19A3C VA: 0x4F19A3C Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4F19CD0 Offset: 0x4F19CD0 VA: 0x4F19CD0 Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x4F19F64 Offset: 0x4F19F64 VA: 0x4F19F64 Slot: 66
	protected override void OnOpenHudInPregame() { }

	// RVA: 0x4F19FC0 Offset: 0x4F19FC0 VA: 0x4F19FC0
	public void OnIntroInfoDone() { }

	// RVA: 0x4F1A028 Offset: 0x4F1A028 VA: 0x4F1A028
	public void OnIntroInfoShow() { }

	// RVA: 0x4F1A164 Offset: 0x4F1A164 VA: 0x4F1A164
	private void OnShowCombo(UiHudShowComboContext ctx) { }

	// RVA: 0x4F1A4E8 Offset: 0x4F1A4E8 VA: 0x4F1A4E8
	public void ShowLastPointTip(string tipContent) { }

	// RVA: 0x4F1A5C8 Offset: 0x4F1A5C8 VA: 0x4F1A5C8 Slot: 35
	protected override Type GetMatchResultType() { }

	// RVA: 0x4F1A690 Offset: 0x4F1A690 VA: 0x4F1A690
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4F1A77C Offset: 0x4F1A77C VA: 0x4F1A77C
	private void <OnIntroInfoShow>b__6_0() { }

	// RVA: 0x4F1A908 Offset: 0x4F1A908 VA: 0x4F1A908
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4F1A90C Offset: 0x4F1A90C VA: 0x4F1A90C
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4F1A910 Offset: 0x4F1A910 VA: 0x4F1A910
	public void <>iFixBaseProxy_OnOpenHudInPregame() { }

	// RVA: 0x4F1A914 Offset: 0x4F1A914 VA: 0x4F1A914
	public Type <>iFixBaseProxy_GetMatchResultType() { }
}
