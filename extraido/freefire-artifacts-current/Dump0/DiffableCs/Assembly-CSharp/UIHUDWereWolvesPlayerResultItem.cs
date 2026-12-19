// Dll : Assembly-CSharp.dll
// Namespace: 
public class UIHUDWereWolvesPlayerResultItem : MonoBehaviour // TypeDefIndex: 496
{

	// Fields
	public UILabel IndexLabel; // 0x20
	public UISprite IndexBg; // 0x28
	public UISprite PetIcon; // 0x30
	public UILabel NameLabel; // 0x38
	public UISprite KillOrTaskSprite; // 0x40
	public UILabel KillOrTaskCount; // 0x48
	public GameObject OtherPlayerRoot; // 0x50
	public UIButton AddFriendeBtn; // 0x58
	public UISprite AddFriendSprite; // 0x60
	public UIButton ThumbUPBtn; // 0x68
	public UISprite ThumbUPSprite; // 0x70
	public GameObject IsDeadRoot; // 0x78
	public GameObject SelfColorBg; // 0x80
	public UISprite IconBg1; // 0x88
	public UISprite IconBg2; // 0x90
	public GameObject Mic; // 0x98
	private bool m_IsInited; // 0xA0
	private ulong m_UserID; // 0xA8
	private string m_LockRegion; // 0xB0
	private bool m_IsThumbUP; // 0xB8

	// Properties
	public bool IsThumbUp { get; }

	// Methods

	// RVA: 0x3FA072C Offset: 0x3FA072C VA: 0x3FA072C
	public bool get_IsThumbUp() { }

	// RVA: 0x3FA0734 Offset: 0x3FA0734 VA: 0x3FA0734
	public void InitShowData(ulong userID, HMGPJFPFGNN playerID, string nickName, int roleColorIndex, bool isDead, bool isWolf, int taskOrKillCount, string lockRegion) { }

	// RVA: 0x3FA0C3C Offset: 0x3FA0C3C VA: 0x3FA0C3C
	private void SetFriendBtnState() { }

	// RVA: 0x3FA0B5C Offset: 0x3FA0B5C VA: 0x3FA0B5C
	private void SetPetIcon(int colorIndex) { }

	// RVA: 0x3FA0D98 Offset: 0x3FA0D98 VA: 0x3FA0D98
	private void OnAddFriend() { }

	// RVA: 0x3FA0EB0 Offset: 0x3FA0EB0 VA: 0x3FA0EB0
	private void OnThumbUp() { }

	// RVA: 0x3FA0D7C Offset: 0x3FA0D7C VA: 0x3FA0D7C
	public void SetMicActive(bool isActive) { }

	// RVA: 0x3FA0F28 Offset: 0x3FA0F28 VA: 0x3FA0F28
	public void .ctor() { }
}
