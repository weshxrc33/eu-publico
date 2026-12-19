// Dll : UnityEngine.GameCenterModule.dll
// Namespace: UnityEngine.SocialPlatforms.Impl
public class LocalUser : UserProfile, ILocalUser, IUserProfile // TypeDefIndex: 44307
{

	// Fields
	private IUserProfile[] m_Friends; // 0x40
	private bool m_Authenticated; // 0x48
	private bool m_Underage; // 0x49

	// Properties
	public bool authenticated { get; }

	// Methods

	// RVA: 0x8DD0B34 Offset: 0x8DD0B34 VA: 0x8DD0B34
	public void .ctor() { }

	// RVA: 0x8DD0C94 Offset: 0x8DD0C94 VA: 0x8DD0C94
	public void SetFriends(IUserProfile[] friends) { }

	// RVA: 0x8DD0C9C Offset: 0x8DD0C9C VA: 0x8DD0C9C
	public void SetAuthenticated(bool value) { }

	// RVA: 0x8DD0CA4 Offset: 0x8DD0CA4 VA: 0x8DD0CA4
	public void SetUnderage(bool value) { }

	// RVA: 0x8DD0CAC Offset: 0x8DD0CAC VA: 0x8DD0CAC Slot: 8
	public bool get_authenticated() { }
}
