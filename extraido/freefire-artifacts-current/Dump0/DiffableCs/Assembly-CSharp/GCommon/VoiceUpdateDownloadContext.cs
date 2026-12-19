// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class VoiceUpdateDownloadContext : ResUpdateDownloadContext // TypeDefIndex: 39207
{

	// Fields
	public static readonly uint VOICE_RESUPDATE_TAG; // 0x0
	public EventLogger.EventTypetOptionalBundleDelete NeedLogOptionalBundleDelete; // 0x190

	// Methods

	// RVA: 0x723C3F0 Offset: 0x723C3F0 VA: 0x723C3F0
	public void .ctor(ResUpdateDownloadEngine owned_engine, ResDownloadType type, int maxLoaderCountSimultaneously) { }

	// RVA: 0x723C3F8 Offset: 0x723C3F8 VA: 0x723C3F8 Slot: 15
	public override void StartGetLocalVersion(Action<ResDownloadType> on_version_check_finished) { }

	// RVA: 0x723C55C Offset: 0x723C55C VA: 0x723C55C Slot: 13
	public override void DeleteAllFile() { }

	// RVA: 0x723C604 Offset: 0x723C604 VA: 0x723C604 Slot: 18
	public override void StartVersionCheck() { }

	// RVA: 0x723C944 Offset: 0x723C944 VA: 0x723C944 Slot: 19
	protected override void onRemoteVersionInfoLoaded(bool result) { }

	// RVA: 0x723CB20 Offset: 0x723CB20 VA: 0x723CB20 Slot: 24
	public override ResVersionInfo.FileInfo GetLocalFileInfo(string path, bool exceptLoginFile = false, bool isForDeleteCase = false) { }

	// RVA: 0x723CCB4 Offset: 0x723CCB4 VA: 0x723CCB4
	public ResVersionInfo.FileInfo GetNoFiltLocalFileInfo(string path, bool exceptLoginFile = false) { }

	// RVA: 0x723CD90 Offset: 0x723CD90 VA: 0x723CD90
	public bool CleanupOtherLanguageVoiceFiles() { }

	// RVA: 0x723CE40 Offset: 0x723CE40 VA: 0x723CE40
	private bool ShouldDeleteVoiceFilesByTime() { }

	// RVA: 0x723CFA0 Offset: 0x723CFA0 VA: 0x723CFA0
	public bool DeleteOtherLanguageVoiceFiles() { }

	// RVA: 0x723D760 Offset: 0x723D760 VA: 0x723D760
	private void onLocalFileInfoLoaded_Pass(bool result) { }

	// RVA: 0x723D890 Offset: 0x723D890 VA: 0x723D890 Slot: 20
	protected override void onRemoteFileInfoLoaded(bool result) { }

	// RVA: 0x723E540 Offset: 0x723E540 VA: 0x723E540
	private static void .cctor() { }
}
