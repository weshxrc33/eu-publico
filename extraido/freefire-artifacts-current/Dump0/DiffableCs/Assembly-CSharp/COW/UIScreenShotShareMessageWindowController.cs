// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIScreenShotShareMessageWindowController : UIPopupWindowController // TypeDefIndex: 23403
{

	// Fields
	protected UIScreenShotShareMessageWindowView m_View; // 0xF0
	protected float m_BeginTime; // 0xF8
	protected float m_EndTime; // 0xFC
	private UIModelShare m_ModelShare; // 0x100
	private UIUtils.ShareUrlType m_ShareUrlType; // 0x108
	protected ShareSettingDesc m_ShareSetting; // 0x110
	private const string SCREEN_SHOT_SHARE_MESSAGE_WINDOW_KEY = "T_37_W_CUTSHARE";
	private uint TimeDelayCallID; // 0x118
	private uint AnimationDelayCallID; // 0x11C
	private string ImageUrl; // 0x120
	private ShareImageData m_Data; // 0x128
	private string ScreenShotUrl; // 0x130
	private const string OUTANIM = "VFX_UIScreenShotShareMessageWindow_Out";

	// Methods

	// RVA: 0x3F6343C Offset: 0x3F6343C VA: 0x3F6343C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F634E8 Offset: 0x3F634E8 VA: 0x3F634E8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F641C4 Offset: 0x3F641C4 VA: 0x3F641C4
	private void OnScreenShot(object[] data) { }

	// RVA: 0x3F64230 Offset: 0x3F64230 VA: 0x3F64230
	private void OnOtherClick() { }

	// RVA: 0x3F64558 Offset: 0x3F64558 VA: 0x3F64558
	private void OnInviteClick() { }

	// RVA: 0x3F64BD8 Offset: 0x3F64BD8 VA: 0x3F64BD8
	private void OnLineClick() { }

	// RVA: 0x3F64EC8 Offset: 0x3F64EC8 VA: 0x3F64EC8
	private void OnWhatsAppClick() { }

	// RVA: 0x3F651B8 Offset: 0x3F651B8 VA: 0x3F651B8
	private void OnInstagramClick() { }

	// RVA: 0x3F63D14 Offset: 0x3F63D14 VA: 0x3F63D14
	private void ShowDynamicContent() { }

	// RVA: 0x3F654A8 Offset: 0x3F654A8 VA: 0x3F654A8
	private void CloseBtn() { }

	// RVA: 0x3F659B4 Offset: 0x3F659B4 VA: 0x3F659B4
	private void CloseByTime() { }

	// RVA: 0x3F656FC Offset: 0x3F656FC VA: 0x3F656FC
	private void Animation() { }

	// RVA: 0x3F655F0 Offset: 0x3F655F0 VA: 0x3F655F0
	private void SendReturnTimeLog() { }

	// RVA: 0x3F65A70 Offset: 0x3F65A70 VA: 0x3F65A70 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3F65B70 Offset: 0x3F65B70 VA: 0x3F65B70
	private void OnPreviewBtnClick() { }

	// RVA: 0x3F65D74 Offset: 0x3F65D74 VA: 0x3F65D74
	public void .ctor() { }

	// RVA: 0x3F65D7C Offset: 0x3F65D7C VA: 0x3F65D7C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F65D84 Offset: 0x3F65D84 VA: 0x3F65D84
	public void <>iFixBaseProxy_OnUIClose() { }
}
