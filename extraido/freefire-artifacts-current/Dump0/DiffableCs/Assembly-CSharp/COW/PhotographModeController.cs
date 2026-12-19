// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PhotographModeController : UIBaseController // TypeDefIndex: 18194
{

	// Fields
	private PhotographModeView m_View; // 0xB0
	private Action m_TakePhotoCallBack; // 0xB8
	private ResourceID m_SoundId; // 0xC0
	private bool m_IsCoverDefaultSound; // 0xC4
	private PhotographModeController.PhotoHideMode m_CurHideMode; // 0xC8
	public static readonly string PARTY_PHOTOGRAPH_HIDEMODE_SHOW_ALL; // 0x0
	public static readonly string PARTY_PHOTOGRAPH_HIDEMODE_TEAMMATE_ONLY; // 0x8
	public static readonly string PARTY_PHOTOGRAPH_HIDEMODE_HIDE_ALL; // 0x10

	// Methods

	// RVA: 0x267DF54 Offset: 0x267DF54 VA: 0x267DF54
	public static ResourceID GetResourceID() { }

	// RVA: 0x267E000 Offset: 0x267E000 VA: 0x267E000 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x267E490 Offset: 0x267E490 VA: 0x267E490 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x267E5DC Offset: 0x267E5DC VA: 0x267E5DC Slot: 39
	public override void Show() { }

	// RVA: 0x267EB3C Offset: 0x267EB3C VA: 0x267EB3C Slot: 40
	public override void Hide() { }

	// RVA: 0x267ED1C Offset: 0x267ED1C VA: 0x267ED1C
	private void OnPlayerStateChange(GEvent data) { }

	// RVA: 0x267EE94 Offset: 0x267EE94 VA: 0x267EE94
	public void SetTakePhotoParam(Action takePhotoCallBack, ResourceID soundId, bool isCoverDefaultSound) { }

	// RVA: 0x267EFF0 Offset: 0x267EFF0 VA: 0x267EFF0
	private void TakePhoto() { }

	// RVA: 0x267F340 Offset: 0x267F340 VA: 0x267F340
	private void FromSharePage() { }

	// RVA: 0x267F3D0 Offset: 0x267F3D0 VA: 0x267F3D0
	private void OnHideOthersClick() { }

	// RVA: 0x267E8E8 Offset: 0x267E8E8 VA: 0x267E8E8
	private void UpdateHideOthersBtnIcon() { }

	// RVA: 0x267FA94 Offset: 0x267FA94 VA: 0x267FA94 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x267EA54 Offset: 0x267EA54 VA: 0x267EA54
	private void ScaleCamera() { }

	// RVA: 0x267FB14 Offset: 0x267FB14 VA: 0x267FB14
	private void ExitPhotographMode() { }

	// RVA: 0x267FBEC Offset: 0x267FBEC VA: 0x267FBEC
	private void OpenEmotePanel() { }

	// RVA: 0x267FC94 Offset: 0x267FC94 VA: 0x267FC94
	public void .ctor() { }

	// RVA: 0x267FD1C Offset: 0x267FD1C VA: 0x267FD1C
	private static void .cctor() { }

	// RVA: 0x267FDE0 Offset: 0x267FDE0 VA: 0x267FDE0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x267FDE8 Offset: 0x267FDE8 VA: 0x267FDE8
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x267FDF0 Offset: 0x267FDF0 VA: 0x267FDF0
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x267FDF8 Offset: 0x267FDF8 VA: 0x267FDF8
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x267FE00 Offset: 0x267FE00 VA: 0x267FE00
	public void <>iFixBaseProxy_BeforeScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum PhotoHideMode // TypeDefIndex: 18193
{

	// Fields
	public int value__; // 0x0
	public const PhotographModeController.PhotoHideMode PhotoHideMode_ShowAll = 0;
	public const PhotographModeController.PhotoHideMode PhotoHideMode_TeammateOnly = 1;
	public const PhotographModeController.PhotoHideMode PhotoHideMode_HideAll = 2;
}
