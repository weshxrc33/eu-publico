// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UISPHudTeammateMissionItem : MonoBehaviour // TypeDefIndex: 18178
{

	// Fields
	public GameObject ItemBG; // 0x20
	public UISprite MissionIcon; // 0x28
	public UIProgressBar Progress; // 0x30
	public UILabel MissionLabel; // 0x38
	public UILabel CompleteLabel; // 0x40
	public UILabel FailedLabel; // 0x48
	public UILabel TimeLabel; // 0x50
	public Animation missionAnimation; // 0x58
	public UISprite MissionIconBG; // 0x60
	private float m_TimeCount; // 0x68
	private bool m_HasTimeWaring; // 0x6C
	private PBOCCFHCAPB m_GameMission; // 0x70
	private bool m_MissionClosed; // 0x78
	private uint m_DelayCallHideItemID; // 0x7C
	private uint m_DelayCallShowResultID; // 0x80
	private uint m_DelayCallPlayOutAnimID; // 0x84
	private uint m_DelayDestroyID; // 0x88

	// Methods

	// RVA: 0x266FEC8 Offset: 0x266FEC8 VA: 0x266FEC8
	public void .ctor() { }
}
