// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIKolHudSelectPopWndController : UIPopupWindowController // TypeDefIndex: 19095
{

	// Fields
	private UIHudFastPreviewSelectPopupView m_View; // 0xF0
	private const int FastPreviewCount = 4;
	private List<UIKolHudFastPreviewController> m_FastPreviewList; // 0xF8
	private Coroutine m_CreateFastPreviewCoroutine; // 0x100
	private UIModelKolHud m_ModelKolHud; // 0x108
	private bool m_IsUseSensitivity; // 0x110
	private KolHudDetail m_SelectHudDetail; // 0x118
	private float m_BGLength; // 0x120
	private float[] m_sensitivitySettings; // 0x128
	private bool m_IsHudUpload; // 0x130
	private UIKolHudPopWndController m_UIKolHudPopWndController; // 0x138
	private EHudShareGetSource m_HudGetSource; // 0x140

	// Methods

	// RVA: 0x2A2C84C Offset: 0x2A2C84C VA: 0x2A2C84C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A2C900 Offset: 0x2A2C900 VA: 0x2A2C900 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A2CD30 Offset: 0x2A2CD30 VA: 0x2A2CD30 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2A2CEC8 Offset: 0x2A2CEC8 VA: 0x2A2CEC8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2A2CF4C Offset: 0x2A2CF4C VA: 0x2A2CF4C
	private void ClearFastPreviews() { }

	// RVA: 0x2A2CE48 Offset: 0x2A2CE48 VA: 0x2A2CE48
	private void CreateFastPreviewsAsync() { }

	[IteratorStateMachine]
	// RVA: 0x2A2D120 Offset: 0x2A2D120 VA: 0x2A2D120
	private IEnumerator CreateFastPreviewsCoroutine() { }

	// RVA: 0x2A24F00 Offset: 0x2A24F00 VA: 0x2A24F00
	public void RefreshFastPreviewsChosen() { }

	// RVA: 0x2A2D1FC Offset: 0x2A2D1FC VA: 0x2A2D1FC
	private void OnUseConfirmBtnClick() { }

	// RVA: 0x2A2D4CC Offset: 0x2A2D4CC VA: 0x2A2D4CC
	private void HadndleUseHudSetting() { }

	// RVA: 0x2A2D60C Offset: 0x2A2D60C VA: 0x2A2D60C
	private void OnUseSensitivityChange() { }

	// RVA: 0x2A2D684 Offset: 0x2A2D684 VA: 0x2A2D684
	private void OnPreviewSensivityEntranceClick() { }

	// RVA: 0x2A2AF9C Offset: 0x2A2AF9C VA: 0x2A2AF9C
	public void SetSelectHudInfo(KolHudDetail itemData, bool isUseSensitivity, string player_name, UIKolHudPopWndController kolHudPopWndCtrl) { }

	// RVA: 0x2A2A6A8 Offset: 0x2A2A6A8 VA: 0x2A2A6A8
	public void OnQrCodeSuccess(byte[] hud_settings, string playerName, ulong player_id, bool isUseSensitivity, UIKolHudPopWndController kolHudPopWndCtrl) { }

	// RVA: 0x2A2D81C Offset: 0x2A2D81C VA: 0x2A2D81C
	public void SetHudShareGetSource(EHudShareGetSource source) { }

	// RVA: 0x2A2D884 Offset: 0x2A2D884 VA: 0x2A2D884
	public void SetViewDataForHudUpload() { }

	// RVA: 0x2A2DA6C Offset: 0x2A2DA6C VA: 0x2A2DA6C
	private void OnEnableConfirmBtnClick() { }

	// RVA: 0x2A2DBD4 Offset: 0x2A2DBD4 VA: 0x2A2DBD4
	public void .ctor() { }

	// RVA: 0x2A2DC68 Offset: 0x2A2DC68 VA: 0x2A2DC68
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A2DC70 Offset: 0x2A2DC70 VA: 0x2A2DC70
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2A2DC78 Offset: 0x2A2DC78 VA: 0x2A2DC78
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CreateFastPreviewsCoroutine>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19094
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIKolHudSelectPopWndController <>4__this; // 0x20
	private int <i>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2A2D1D0 Offset: 0x2A2D1D0 VA: 0x2A2D1D0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2A2DC80 Offset: 0x2A2DC80 VA: 0x2A2DC80 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2A2DC84 Offset: 0x2A2DC84 VA: 0x2A2DC84 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2A2DEA8 Offset: 0x2A2DEA8 VA: 0x2A2DEA8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2A2DEB0 Offset: 0x2A2DEB0 VA: 0x2A2DEB0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2A2DEF0 Offset: 0x2A2DEF0 VA: 0x2A2DEF0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
