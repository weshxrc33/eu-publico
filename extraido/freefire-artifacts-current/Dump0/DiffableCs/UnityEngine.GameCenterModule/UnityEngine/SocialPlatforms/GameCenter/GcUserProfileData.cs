// Dll : UnityEngine.GameCenterModule.dll
// Namespace: UnityEngine.SocialPlatforms.GameCenter
[RequiredByNativeCode]
internal struct GcUserProfileData // TypeDefIndex: 44313
{

	// Fields
	public string userName; // 0x0
	public string teamID; // 0x8
	public string gameID; // 0x10
	public int isFriend; // 0x18
	public Texture2D image; // 0x20

	// Methods

	// RVA: 0x8DD2180 Offset: 0x8DD2180 VA: 0x8DD2180
	public UserProfile ToUserProfile() { }

	// RVA: 0x8DD2258 Offset: 0x8DD2258 VA: 0x8DD2258
	public void AddToArray(ref UserProfile[] array, int number) { }
}
