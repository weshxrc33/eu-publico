// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDHGTeammateReviveItem : MonoBehaviour // TypeDefIndex: 17036
{

	// Fields
	public GameObject SelectOnRoot; // 0x20
	public UIButton SelectBtn; // 0x28
	public UILabel NickNameLabel; // 0x30
	public UISprite IndexSprite; // 0x38
	public UILabel IndexLabel; // 0x40
	public UILabel AutoReviveLeftTimeLabel; // 0x48
	public List<Color> IndexColorList; // 0x50
	private uint m_EndTimeMs; // 0x58
	private bool m_IsSelected; // 0x5C
	private UITimeLabelHelper m_TimeHelper; // 0x60
	private HMGPJFPFGNN m_PlayerID; // 0x68
	private Action<HMGPJFPFGNN, bool> _OnSelectStateChangeCallBack; // 0x80

	// Properties
	private bool IsSelected { get; set; }
	public uint EndTimeMs { get; }

	// Methods

	// RVA: 0x2061374 Offset: 0x2061374 VA: 0x2061374
	private bool get_IsSelected() { }

	// RVA: 0x20613D4 Offset: 0x20613D4 VA: 0x20613D4
	private void set_IsSelected(bool value) { }

	// RVA: 0x206144C Offset: 0x206144C VA: 0x206144C
	public uint get_EndTimeMs() { }

	// RVA: 0x20614AC Offset: 0x20614AC VA: 0x20614AC
	private void Start() { }

	// RVA: 0x20615EC Offset: 0x20615EC VA: 0x20615EC
	private void OnDestroy() { }

	// RVA: 0x20616E8 Offset: 0x20616E8 VA: 0x20616E8
	public void InitSelectCallBack(Action<HMGPJFPFGNN, bool> callBack) { }

	// RVA: 0x2061758 Offset: 0x2061758 VA: 0x2061758
	public void BindPlayer(HMGPJFPFGNN playerId, uint reviveLeftTimeMS) { }

	// RVA: 0x2061AEC Offset: 0x2061AEC VA: 0x2061AEC
	public void UnBindPlayer() { }

	// RVA: 0x2061C08 Offset: 0x2061C08 VA: 0x2061C08
	private void OnItemClick() { }

	// RVA: 0x2061DB8 Offset: 0x2061DB8 VA: 0x2061DB8
	private void Update() { }

	// RVA: 0x2061EBC Offset: 0x2061EBC VA: 0x2061EBC
	public void .ctor() { }
}
