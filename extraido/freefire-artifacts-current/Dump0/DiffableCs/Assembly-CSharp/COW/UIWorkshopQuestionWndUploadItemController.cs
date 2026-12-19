// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWorkshopQuestionWndUploadItemController : UIBaseController // TypeDefIndex: 23934
{

	// Fields
	private const string LOC_KEY_ERR_FILE_SIZE = "T_54_GT_UGC_FEEDBACK_ERROR_FILE_SIZE";
	private UIWorkshopQuestionWndUploadItemView m_View; // 0xB0
	private UIModelSceneEdit m_Model; // 0xB8
	private UIWorkshopQuestionWndUploadItemController.EUploadItemState m_State; // 0xC0
	private string m_DownloadUrl; // 0xC8
	private byte[] m_PendingBytes; // 0xD0
	private Texture2D m_ThumbnailTex; // 0xD8
	private bool m_Aborted; // 0xE0
	[CompilerGenerated]
	private Action<UIWorkshopQuestionWndUploadItemController> OnStateChanged; // 0xE8
	[CompilerGenerated]
	private Action<UIWorkshopQuestionWndUploadItemController> OnRequestDelete; // 0xF0

	// Properties
	public bool HasUploadedContent { get; }
	public bool IsPendingOrFailed { get; }
	public bool IsUploadLoading { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x41E504C Offset: 0x41E504C VA: 0x41E504C
	public void add_OnStateChanged(Action<UIWorkshopQuestionWndUploadItemController> value) { }

	[CompilerGenerated]
	// RVA: 0x41E38C8 Offset: 0x41E38C8 VA: 0x41E38C8
	public void remove_OnStateChanged(Action<UIWorkshopQuestionWndUploadItemController> value) { }

	[CompilerGenerated]
	// RVA: 0x41E5100 Offset: 0x41E5100 VA: 0x41E5100
	public void add_OnRequestDelete(Action<UIWorkshopQuestionWndUploadItemController> value) { }

	[CompilerGenerated]
	// RVA: 0x41E397C Offset: 0x41E397C VA: 0x41E397C
	public void remove_OnRequestDelete(Action<UIWorkshopQuestionWndUploadItemController> value) { }

	// RVA: 0x41E55EC Offset: 0x41E55EC VA: 0x41E55EC
	public bool get_HasUploadedContent() { }

	// RVA: 0x41E40F4 Offset: 0x41E40F4 VA: 0x41E40F4
	public bool get_IsPendingOrFailed() { }

	// RVA: 0x41E58A4 Offset: 0x41E58A4 VA: 0x41E58A4
	public bool get_IsUploadLoading() { }

	// RVA: 0x41E63FC Offset: 0x41E63FC VA: 0x41E63FC
	public string GetDownloadUrl() { }

	// RVA: 0x41E6F48 Offset: 0x41E6F48 VA: 0x41E6F48
	public static ResourceID GetResourceID() { }

	// RVA: 0x41E6FFC Offset: 0x41E6FFC VA: 0x41E6FFC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x41E7620 Offset: 0x41E7620 VA: 0x41E7620 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x41E7830 Offset: 0x41E7830 VA: 0x41E7830
	private void OnClickUpload() { }

	// RVA: 0x41E7948 Offset: 0x41E7948 VA: 0x41E7948
	private void OnPickedImage(string path) { }

	// RVA: 0x41E7F58 Offset: 0x41E7F58 VA: 0x41E7F58
	private static bool IsPickedImageTypeAllowedByFeedbackFormat(UIUtils.ImageType imgType) { }

	// RVA: 0x41E8188 Offset: 0x41E8188 VA: 0x41E8188
	private void BeginUpload(byte[] bytes, string ext) { }

	// RVA: 0x41E82A4 Offset: 0x41E82A4 VA: 0x41E82A4
	private void OnUploadDone(bool success, string downloadUrl, string err) { }

	// RVA: 0x41E86D0 Offset: 0x41E86D0 VA: 0x41E86D0
	private void OnClickDelete() { }

	// RVA: 0x41E8490 Offset: 0x41E8490 VA: 0x41E8490
	private void ApplyThumbnailFromPendingBytes() { }

	// RVA: 0x41E7694 Offset: 0x41E7694 VA: 0x41E7694
	private void ReleaseThumbnail() { }

	// RVA: 0x41E7340 Offset: 0x41E7340 VA: 0x41E7340
	private void SetState(UIWorkshopQuestionWndUploadItemController.EUploadItemState state) { }

	// RVA: 0x41E8750 Offset: 0x41E8750 VA: 0x41E8750
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x41E87D8 Offset: 0x41E87D8 VA: 0x41E87D8
	private void <OnClickUpload>b__25_0(string path) { }

	// RVA: 0x41E8824 Offset: 0x41E8824 VA: 0x41E8824
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x41E882C Offset: 0x41E882C VA: 0x41E882C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EUploadItemState // TypeDefIndex: 23933
{

	// Fields
	public int value__; // 0x0
	public const UIWorkshopQuestionWndUploadItemController.EUploadItemState Empty = 0;
	public const UIWorkshopQuestionWndUploadItemController.EUploadItemState Loading = 1;
	public const UIWorkshopQuestionWndUploadItemController.EUploadItemState Filled = 2;
	public const UIWorkshopQuestionWndUploadItemController.EUploadItemState Error = 3;
}
