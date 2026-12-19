// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class LocUpdateDownloadContext : ResUpdateDownloadContext // TypeDefIndex: 39208
{

	// Fields
	public static readonly uint LOC_RESUPDATE_TAG; // 0x0
	public EventLogger.EventTypetOptionalBundleDelete NeedLogOptionalBundleDelete; // 0x190
	private string m_CurrentLoc; // 0x198
	private string m_LocConfigJson; // 0x1A0

	// Properties
	public override bool SupportBackgroundDownload { get; }

	// Methods

	// RVA: 0x723E590 Offset: 0x723E590 VA: 0x723E590 Slot: 8
	public override bool get_SupportBackgroundDownload() { }

	// RVA: 0x723E598 Offset: 0x723E598 VA: 0x723E598
	public void .ctor(ResUpdateDownloadEngine owned_engine, ResDownloadType type, int maxLoaderCountSimultaneously) { }

	// RVA: 0x723E63C Offset: 0x723E63C VA: 0x723E63C
	public bool CleanLastLanguageLocFile() { }

	// RVA: 0x723EA64 Offset: 0x723EA64 VA: 0x723EA64
	public bool CheckCurLocFile(LocLang lang, LocLang font_lang, string config_path, bool use_assets) { }

	// RVA: 0x723F118 Offset: 0x723F118 VA: 0x723F118
	public bool CheckCurLocFilesAreReady(LocLang lang, LocLang font_lang, string config_path, bool use_assets) { }

	// RVA: 0x723F564 Offset: 0x723F564 VA: 0x723F564 Slot: 25
	public override float GetFileDownloadProcess() { }

	// RVA: 0x723F5F0 Offset: 0x723F5F0 VA: 0x723F5F0
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x723F640 Offset: 0x723F640 VA: 0x723F640
	private void <CheckCurLocFile>b__8_0(UnityWebRequest www, ResWithTempFileLoader loader) { }

	[CompilerGenerated]
	// RVA: 0x723FA88 Offset: 0x723FA88 VA: 0x723FA88
	private void <CheckCurLocFile>b__8_1(string hashCode, ResUnzipFileLoader unzip_loader) { }
}
