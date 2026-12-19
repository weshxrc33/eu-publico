// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudSpeedRoyaleTeammateItem : MonoBehaviour // TypeDefIndex: 24501
{

	// Fields
	public UILabel Name; // 0x20
	public GameObject HPBarGO; // 0x28
	public UISprite HP; // 0x30
	public UISprite Mark; // 0x38
	public GameObject KillerGO; // 0x40
	public UILabel TeamIndex; // 0x48
	public UISprite Offline; // 0x50
	public UISprite DisFlag; // 0x58
	public GameObject VoiceGO; // 0x60
	private ETeammateState m_CurrentState; // 0x68

	// Methods

	// RVA: 0x4410EB0 Offset: 0x4410EB0 VA: 0x4410EB0
	public void Show(bool v) { }

	// RVA: 0x4410F2C Offset: 0x4410F2C VA: 0x4410F2C
	public void InitInfo(Player p) { }

	// RVA: 0x4411834 Offset: 0x4411834 VA: 0x4411834
	public void InitWithPlayerInfo(FFHIKBLJNPL playerInfo) { }

	// RVA: 0x44117C0 Offset: 0x44117C0 VA: 0x44117C0
	public void SetVoiceVisible(bool flag) { }

	// RVA: 0x4411AE8 Offset: 0x4411AE8 VA: 0x4411AE8
	public void SetMarkShow(bool show) { }

	// RVA: 0x441160C Offset: 0x441160C VA: 0x441160C
	public void SetTeammateState(ETeammateState nextState) { }

	// RVA: 0x4411524 Offset: 0x4411524 VA: 0x4411524
	public void SetDisconnected(bool disconnected) { }

	// RVA: 0x4411374 Offset: 0x4411374 VA: 0x4411374
	public void OnHPChanged(Player p) { }

	// RVA: 0x4411B68 Offset: 0x4411B68 VA: 0x4411B68
	public void .ctor() { }
}
