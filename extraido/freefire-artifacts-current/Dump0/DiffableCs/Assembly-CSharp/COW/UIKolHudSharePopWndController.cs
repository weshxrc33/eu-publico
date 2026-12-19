// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIKolHudSharePopWndController : UIPopupWindowController // TypeDefIndex: 19101
{

	// Fields
	private UIKolHudSharePopWndView m_View; // 0xF0
	private UIKolHudFastPreviewController m_HudFastPreviewController; // 0xF8
	private byte[] m_HudSettings; // 0x100
	private string m_PlayerName; // 0x108
	private ulong m_PlayerId; // 0x110
	private UIKolHudPopWndController m_KolHudPopWndCtrl; // 0x118
	private bool m_UseSensitivity; // 0x120
	private KolHudDetail m_DetailData; // 0x128
	private EUIKolHudShareOpenSource m_OpenSource; // 0x130
	private EHudShareGetSource m_HudGetSource; // 0x134
	private int m_PresetIndex; // 0x138
	private UIModelKolHud m_ModelKolHud; // 0x140
	private UIHudPreviewSettingController m_HudPreviewCtrl; // 0x148
	private UIHudCustomController m_HudCtrl; // 0x150
	private Dictionary<string, HudConfigItem> m_BackendShareCodeConfigs; // 0x158
	private int m_BackendGarenadeDir; // 0x160
	private int m_BackendGarenadeDir2; // 0x164

	// Methods

	// RVA: 0x2A2EE04 Offset: 0x2A2EE04 VA: 0x2A2EE04
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A2EEB8 Offset: 0x2A2EEB8 VA: 0x2A2EEB8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A2F284 Offset: 0x2A2F284 VA: 0x2A2F284 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2A2F348 Offset: 0x2A2F348 VA: 0x2A2F348
	private void OnClickUseButton() { }

	// RVA: 0x2A2FA88 Offset: 0x2A2FA88 VA: 0x2A2FA88
	private void OnPreviewSensivityEntranceClick() { }

	// RVA: 0x2A2FD38 Offset: 0x2A2FD38 VA: 0x2A2FD38
	private void OnPreviewHudClick() { }

	// RVA: 0x2A2FF34 Offset: 0x2A2FF34 VA: 0x2A2FF34 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2A2FF98 Offset: 0x2A2FF98 VA: 0x2A2FF98
	private void OnUseSensitivityChange() { }

	// RVA: 0x2A30010 Offset: 0x2A30010 VA: 0x2A30010
	public void SetQRWindowFromPreview(byte[] hud_settings, string playerName, ulong player_id, UIKolHudPopWndController kolHudPopWndCtrl, int presetIndex = 0, EUIKolHudShareOpenSource openSource = 1) { }

	// RVA: 0x2A300EC Offset: 0x2A300EC VA: 0x2A300EC
	internal void SetQRWindowController(UIHudPreviewSettingController hudPreviewCtrl, UIHudCustomController hudCtrl, Dictionary<string, HudConfigItem> backendShareCodeConfigs, int backendGarenadeDir, int backendGarenadeDir2) { }

	// RVA: 0x2A2A418 Offset: 0x2A2A418 VA: 0x2A2A418
	public void SetHudShareGetSource(EHudShareGetSource source) { }

	// RVA: 0x2A29FC0 Offset: 0x2A29FC0 VA: 0x2A29FC0
	public void SetQRWindowData(byte[] hud_settings, string playerName, ulong player_id, UIKolHudPopWndController kolHudPopWndCtrl, EUIKolHudShareOpenSource openSource = 0) { }

	// RVA: 0x2A301C0 Offset: 0x2A301C0 VA: 0x2A301C0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2A301C8 Offset: 0x2A301C8 VA: 0x2A301C8
	private void <OnClickUseButton>b__20_1() { }

	// RVA: 0x2A3063C Offset: 0x2A3063C VA: 0x2A3063C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A30644 Offset: 0x2A30644 VA: 0x2A30644
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2A3064C Offset: 0x2A3064C VA: 0x2A3064C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19100
{

	// Fields
	public static readonly UIKolHudSharePopWndController.<>c <>9; // 0x0
	public static Action <>9__20_0; // 0x8

	// Methods

	// RVA: 0x2A30654 Offset: 0x2A30654 VA: 0x2A30654
	private static void .cctor() { }

	// RVA: 0x2A306B8 Offset: 0x2A306B8 VA: 0x2A306B8
	public void .ctor() { }

	// RVA: 0x2A306C0 Offset: 0x2A306C0 VA: 0x2A306C0
	internal void <OnClickUseButton>b__20_0() { }
}
