// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDebugInfoUploadController : UIToggleConfirmController // TypeDefIndex: 19070
{

	// Fields
	private List<FileInfo> m_LogInfos; // 0xF8
	private List<string> m_FileNames; // 0x100
	private FileInfo m_CurrentZipFile; // 0x108
	private string m_LatestError; // 0x110
	private Coroutine m_Coroutine; // 0x118
	private DebugInfoUploadTab m_CurrentTab; // 0x120

	// Methods

	// RVA: 0x2A0C82C Offset: 0x2A0C82C VA: 0x2A0C82C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A0C8D8 Offset: 0x2A0C8D8 VA: 0x2A0C8D8 Slot: 66
	protected override ResourceID GetFrameResourceId() { }

	// RVA: 0x2A0C94C Offset: 0x2A0C94C VA: 0x2A0C94C Slot: 58
	public override string CustomTitle() { }

	// RVA: 0x2A0C9D4 Offset: 0x2A0C9D4 VA: 0x2A0C9D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A0CC54 Offset: 0x2A0CC54 VA: 0x2A0CC54
	public void RefreshData() { }

	// RVA: 0x2A0D634 Offset: 0x2A0D634 VA: 0x2A0D634 Slot: 80
	protected override void OnConfirmBtn() { }

	// RVA: 0x2A0D8EC Offset: 0x2A0D8EC VA: 0x2A0D8EC
	private void OnVoiceTabClick() { }

	// RVA: 0x2A0D9C8 Offset: 0x2A0D9C8 VA: 0x2A0D9C8
	private void OnPCMDeleteClick() { }

	// RVA: 0x2A0DCB4 Offset: 0x2A0DCB4 VA: 0x2A0DCB4
	private void OnDebugTabClick() { }

	// RVA: 0x2A0DD18 Offset: 0x2A0DD18 VA: 0x2A0DD18
	private void OnDeleteBtn() { }

	// RVA: 0x2A0DFD4 Offset: 0x2A0DFD4 VA: 0x2A0DFD4
	private void DeleteLogsAndZip() { }

	// RVA: 0x2A0EDAC Offset: 0x2A0EDAC VA: 0x2A0EDAC
	private void VoiceLogUploadCB(int errCode, int progress) { }

	// RVA: 0x2A0D818 Offset: 0x2A0D818 VA: 0x2A0D818
	private FileInfo GetCurrentFileInfo() { }

	// RVA: 0x2A0F05C Offset: 0x2A0F05C VA: 0x2A0F05C
	public int SortLogs(FileInfo x, FileInfo y) { }

	// RVA: 0x2A0F1B4 Offset: 0x2A0F1B4 VA: 0x2A0F1B4 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x2A0F314 Offset: 0x2A0F314 VA: 0x2A0F314
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2A0F3D4 Offset: 0x2A0F3D4 VA: 0x2A0F3D4
	private void <OnPCMDeleteClick>b__13_0() { }

	[CompilerGenerated]
	// RVA: 0x2A0F43C Offset: 0x2A0F43C VA: 0x2A0F43C
	private void <OnDeleteBtn>b__15_0() { }

	// RVA: 0x2A0F440 Offset: 0x2A0F440 VA: 0x2A0F440
	public ResourceID <>iFixBaseProxy_GetFrameResourceId() { }

	// RVA: 0x2A0F448 Offset: 0x2A0F448 VA: 0x2A0F448
	public string <>iFixBaseProxy_CustomTitle() { }

	// RVA: 0x2A0F494 Offset: 0x2A0F494 VA: 0x2A0F494
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A0F49C Offset: 0x2A0F49C VA: 0x2A0F49C
	public void <>iFixBaseProxy_OnConfirmBtn() { }

	// RVA: 0x2A0F4A4 Offset: 0x2A0F4A4 VA: 0x2A0F4A4
	public void <>iFixBaseProxy_OnDestroy() { }
}
