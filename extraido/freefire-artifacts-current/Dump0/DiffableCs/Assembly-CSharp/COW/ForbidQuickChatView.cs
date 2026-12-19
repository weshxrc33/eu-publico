// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ForbidQuickChatView : MonoBehaviour // TypeDefIndex: 24369
{

	// Fields
	public Action OnMuteBtnClick; // 0x20
	public UISprite TeamIndexBG; // 0x28
	public UILabel TeamIndexLabel; // 0x30
	public UILabel TeamName; // 0x38
	public UIButton MuteBtn; // 0x40
	public UISprite NotMuteIcon; // 0x48
	public UISprite MuteIcon; // 0x50
	private HMGPJFPFGNN m_PlayerID; // 0x58
	private int m_TeamIndex; // 0x70
	private bool m_IsMute; // 0x74

	// Methods

	// RVA: 0x4381EC4 Offset: 0x4381EC4 VA: 0x4381EC4
	public void InitView(int team_index, string nick_name, HMGPJFPFGNN playerID) { }

	// RVA: 0x438214C Offset: 0x438214C VA: 0x438214C
	public void SetMuteState(bool isMute) { }

	// RVA: 0x43822E0 Offset: 0x43822E0 VA: 0x43822E0
	public bool GetMuteState() { }

	// RVA: 0x4382340 Offset: 0x4382340 VA: 0x4382340
	private void OnClickMuteBtn() { }

	// RVA: 0x438242C Offset: 0x438242C VA: 0x438242C
	public void .ctor() { }
}
