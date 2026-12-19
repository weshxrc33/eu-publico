// Dll : UnityEngine.GameCenterModule.dll
// Namespace: UnityEngine.SocialPlatforms.Impl
public class UserProfile : IUserProfile // TypeDefIndex: 44308
{

	// Fields
	protected string m_UserName; // 0x10
	protected string m_ID; // 0x18
	private string m_legacyID; // 0x20
	protected bool m_IsFriend; // 0x28
	protected UserState m_State; // 0x2C
	protected Texture2D m_Image; // 0x30
	private string m_gameID; // 0x38

	// Properties
	public string userName { get; }
	public string id { get; }
	public bool isFriend { get; }
	public UserState state { get; }

	// Methods

	// RVA: 0x8DD0BA8 Offset: 0x8DD0BA8 VA: 0x8DD0BA8
	public void .ctor() { }

	// RVA: 0x8DD0CB4 Offset: 0x8DD0CB4 VA: 0x8DD0CB4
	public void .ctor(string name, string teamId, string gameId, bool friend, UserState state, Texture2D image) { }

	// RVA: 0x8DD0D4C Offset: 0x8DD0D4C VA: 0x8DD0D4C Slot: 3
	public override string ToString() { }

	// RVA: 0x8DD0F44 Offset: 0x8DD0F44 VA: 0x8DD0F44
	public void SetUserName(string name) { }

	// RVA: 0x8DD0F4C Offset: 0x8DD0F4C VA: 0x8DD0F4C
	public void SetUserID(string id) { }

	// RVA: 0x8DD0F54 Offset: 0x8DD0F54 VA: 0x8DD0F54
	public void SetLegacyUserID(string id) { }

	// RVA: 0x8DD0F5C Offset: 0x8DD0F5C VA: 0x8DD0F5C
	public void SetUserGameID(string id) { }

	// RVA: 0x8DD0F64 Offset: 0x8DD0F64 VA: 0x8DD0F64
	public void SetImage(Texture2D image) { }

	// RVA: 0x8DD0F2C Offset: 0x8DD0F2C VA: 0x8DD0F2C Slot: 4
	public string get_userName() { }

	// RVA: 0x8DD0F24 Offset: 0x8DD0F24 VA: 0x8DD0F24 Slot: 5
	public string get_id() { }

	// RVA: 0x8DD0F34 Offset: 0x8DD0F34 VA: 0x8DD0F34 Slot: 6
	public bool get_isFriend() { }

	// RVA: 0x8DD0F3C Offset: 0x8DD0F3C VA: 0x8DD0F3C Slot: 7
	public UserState get_state() { }
}
