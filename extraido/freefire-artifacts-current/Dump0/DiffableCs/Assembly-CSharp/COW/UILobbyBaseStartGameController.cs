// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyBaseStartGameController : UIBaseController // TypeDefIndex: 24067
{

	// Fields
	public bool ShowBigTeamMode; // 0xAA
	public string FILTER_GROUP_KEY; // 0xB0

	// Methods

	// RVA: 0x4267504 Offset: 0x4267504 VA: 0x4267504 Slot: 56
	public virtual bool CheckPlayerLimits(MHDHIJFMCHE groupMode, bool showTips = true) { }

	// RVA: 0x4267578 Offset: 0x4267578 VA: 0x4267578 Slot: 57
	public virtual bool CheckIntraTeamDuel() { }

	// RVA: 0x42675D4 Offset: 0x42675D4 VA: 0x42675D4
	public void .ctor() { }
}
