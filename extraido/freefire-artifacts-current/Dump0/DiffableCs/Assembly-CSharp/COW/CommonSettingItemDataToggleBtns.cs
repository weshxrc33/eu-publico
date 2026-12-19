// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CommonSettingItemDataToggleBtns : CommonSettingItemDataBase // TypeDefIndex: 20237
{

	// Fields
	public bool ShowBtnBG; // 0x5C
	public List<CommonSettingItemToggleData> ToggleData; // 0x60
	public Func<int> GetBtnSelectFromRightToLeft; // 0x68
	public string CommonPrefsKey; // 0x70
	public List<int> CommonPrefsValue; // 0x78
	public List<string> CommonPrefsToggleKey; // 0x80
	public int DefalutValue; // 0x88
	public uint EHDResType; // 0x8C
	public ResDownloadType ResDownloadType; // 0x90
	public uint OptionalRedefID; // 0x94
	public uint DownLoadCtrlPos; // 0x98
	public bool NeedRestart; // 0x9C
	public bool doNotRevertLastToggleSprite; // 0x9D

	// Methods

	// RVA: 0x2FC2918 Offset: 0x2FC2918 VA: 0x2FC2918
	public void .ctor() { }
}
