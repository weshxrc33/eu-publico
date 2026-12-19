// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class ReplayKitVideoInfo : IEventContext // TypeDefIndex: 455
{

	// Fields
	public string filePath; // 0x10
	public string video_path; // 0x18
	public string bitmap_path; // 0x20
	public long size; // 0x28
	public int duration; // 0x30
	public long time; // 0x38
	public bool saved; // 0x40
	public uint match_mode; // 0x44
	public uint game_mode; // 0x48
	public int game_type; // 0x4C
	public bool is_highlight_video; // 0x50
	public string highlight_cover_label; // 0x58
	public string video_record_path; // 0x60
	public string audio_record_path; // 0x68
	public string sandbox_video_path; // 0x70
	public bool stoped; // 0x78

	// Methods

	// RVA: 0x353ED68 Offset: 0x353ED68 VA: 0x353ED68
	public string GetVideoPath() { }

	// RVA: 0x353EDE4 Offset: 0x353EDE4 VA: 0x353EDE4
	public string GetVideoName() { }

	// RVA: 0x353AD20 Offset: 0x353AD20 VA: 0x353AD20
	public int GetLogType() { }

	// RVA: 0x3538F10 Offset: 0x3538F10 VA: 0x3538F10
	public void SetGameType() { }

	// RVA: 0x3539038 Offset: 0x3539038 VA: 0x3539038
	public string ToPrefix() { }

	// RVA: 0x353EF48 Offset: 0x353EF48 VA: 0x353EF48
	public static string ToTime(long time, bool isNeedToLocal = false) { }

	// RVA: 0x353F024 Offset: 0x353F024 VA: 0x353F024
	public static string GetMemorySize(long size) { }

	// RVA: 0x353F188 Offset: 0x353F188 VA: 0x353F188
	public string GetDuration() { }

	// RVA: 0x353F24C Offset: 0x353F24C VA: 0x353F24C
	public static string GetDuration(int value) { }

	// RVA: 0x3538F08 Offset: 0x3538F08 VA: 0x3538F08
	public void .ctor() { }
}
