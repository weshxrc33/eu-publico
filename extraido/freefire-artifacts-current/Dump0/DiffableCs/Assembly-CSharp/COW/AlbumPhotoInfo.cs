// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AlbumPhotoInfo // TypeDefIndex: 27285
{

	// Fields
	public string native_identifier; // 0x10
	public string file_path; // 0x18
	public string photo_thumbnail_path; // 0x20
	public EAlbumPhotoSceneType scene_type; // 0x28
	public string ingame_mode_name; // 0x30
	public string ingame_map_name; // 0x38
	public long time_ticks; // 0x40
	public long photo_size; // 0x48
	public string check_sum; // 0x50
	public bool is_screenshot; // 0x58
	public bool is_vertical; // 0x59
	public bool is_mark_delete; // 0x5A
	public bool is_cutting_result; // 0x5B
	public HighlightInfo highlightInfo; // 0x60
	public UGCExtraInfo ugcExtraInfo; // 0x68

	// Methods

	// RVA: 0x4D652EC Offset: 0x4D652EC VA: 0x4D652EC
	public string GetTrueFilePath() { }

	// RVA: 0x4D656FC Offset: 0x4D656FC VA: 0x4D656FC
	public string GetTrueThumbnailPath() { }

	// RVA: 0x4D657F0 Offset: 0x4D657F0 VA: 0x4D657F0
	public void .ctor() { }
}
