// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PhotoBackGroundData // TypeDefIndex: 27317
{

	// Fields
	public uint template_id; // 0x10
	public PhotoBackGroundData.EPhotoBackGroundType bg_type; // 0x14
	public string name; // 0x18
	public string dream_file_name; // 0x20
	public ulong end_time; // 0x28
	public string preview_icon_cdn; // 0x30
	public string bg_cdn; // 0x38
	public bool is_own; // 0x40
	public uint go_pos; // 0x44
	public string sub_go_pos; // 0x48
	public bool is_apply_dream; // 0x50
	public string front_bg_cdn; // 0x58
	public uint progress_value; // 0x60

	// Methods

	// RVA: 0x4D79220 Offset: 0x4D79220 VA: 0x4D79220
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EPhotoBackGroundType // TypeDefIndex: 27316
{

	// Fields
	public int value__; // 0x0
	public const PhotoBackGroundData.EPhotoBackGroundType Default = 0;
	public const PhotoBackGroundData.EPhotoBackGroundType BigEvent = 1;
	public const PhotoBackGroundData.EPhotoBackGroundType Goto = 2;
}
