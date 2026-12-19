// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHDLobbyIPMusicController : MonoBehaviour // TypeDefIndex: 16859
{

	// Fields
	public GameObject m_Root; // 0x20
	public Transform MusicDiscTrans; // 0x28
	public GameObject PlayIconObj; // 0x30
	public GameObject StopIconObj; // 0x38
	private bool m_IsInTeam; // 0x40
	private bool m_IsMusicActive; // 0x41

	// Properties
	public bool IsMusicActive { get; set; }

	// Methods

	// RVA: 0x1F713F4 Offset: 0x1F713F4 VA: 0x1F713F4
	public bool get_IsMusicActive() { }

	// RVA: 0x1F71454 Offset: 0x1F71454 VA: 0x1F71454
	public void set_IsMusicActive(bool value) { }

	// RVA: 0x1F715B4 Offset: 0x1F715B4 VA: 0x1F715B4
	private void Awake() { }

	// RVA: 0x1F71964 Offset: 0x1F71964 VA: 0x1F71964
	private void OnDestroy() { }

	// RVA: 0x1F71C9C Offset: 0x1F71C9C VA: 0x1F71C9C
	private void Update() { }

	// RVA: 0x1F71D8C Offset: 0x1F71D8C VA: 0x1F71D8C
	private void OnIPMusicDiscRotateActivated(bool isActive) { }

	// RVA: 0x1F71DF8 Offset: 0x1F71DF8 VA: 0x1F71DF8
	private void UpdateLobbyMusic() { }

	// RVA: 0x1F721E4 Offset: 0x1F721E4 VA: 0x1F721E4
	private void OnIPMusicContainerClick() { }

	// RVA: 0x1F722A0 Offset: 0x1F722A0 VA: 0x1F722A0
	private void ShowIPMusicContainer(bool isActive) { }

	// RVA: 0x1F72348 Offset: 0x1F72348 VA: 0x1F72348
	private void OnLobbyControllerVisibleChanged(bool visible) { }

	// RVA: 0x1F724BC Offset: 0x1F724BC VA: 0x1F724BC
	private void OnLobbyGroupEnter(bool flag) { }

	// RVA: 0x1F725C4 Offset: 0x1F725C4 VA: 0x1F725C4
	private void OnGroupQuit() { }

	// RVA: 0x1F726AC Offset: 0x1F726AC VA: 0x1F726AC
	public void .ctor() { }
}
