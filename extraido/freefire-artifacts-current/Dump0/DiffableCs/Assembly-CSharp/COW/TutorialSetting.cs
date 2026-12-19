// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TutorialSetting // TypeDefIndex: 19333
{

	// Fields
	public TutorialEventEnum EventType; // 0x10
	public TutorialUIType DisplayType; // 0x14
	public float HideDelay; // 0x18
	public string HintText; // 0x20
	public string ParamText; // 0x28
	public bool FinishWhenUserInteract; // 0x30
	public bool OpenToNewBie; // 0x31
	public List<uint> ShowToNewbieChoice; // 0x38
	public bool ShowInWaitingRoom; // 0x40
	public bool ShowEveryLauncher; // 0x41
	public List<uint> MatchMode; // 0x48
	public List<uint> GameMode; // 0x50
	public List<uint> GroupMode; // 0x58
	public bool AboveBigMap; // 0x60
	public bool AbovePopup; // 0x61
	public float ShrinkInterval; // 0x64
	public bool TapOnEmptyClose; // 0x68
	public TutorialDepthType DepthType; // 0x6C
	public int DepthOffset; // 0x70
	public bool IsOpen; // 0x74
	public int DisplaySubType; // 0x78

	// Methods

	// RVA: 0x2B58EE4 Offset: 0x2B58EE4 VA: 0x2B58EE4
	public void .ctor(TutorialEventEnum eType, TutorialUIType dType, string hint, bool openToNewBie, List<uint> showToNewbieChoice, bool inWaitingRoom, List<uint> eMatchMode, List<uint> eGameMode, List<uint> eGroupMode, bool showLauncher, bool aboveBigMap, bool abovePopup, float delay, float shrinkInterval, bool tapOnEmptyClose, int depthType, bool isOpen, int displaySubType, int depthOffset = 1) { }
}
