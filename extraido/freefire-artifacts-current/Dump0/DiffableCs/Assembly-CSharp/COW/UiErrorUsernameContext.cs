// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UiErrorUsernameContext : IEventContext // TypeDefIndex: 12183
{

	// Fields
	public readonly UICreateCharacterController.ErrorNameType ErrorType; // 0x10
	public readonly string Message; // 0x18
	public readonly uint AvatarId; // 0x20
	public readonly bool HasAvatarId; // 0x24

	// Methods

	// RVA: 0x5349910 Offset: 0x5349910 VA: 0x5349910
	public void .ctor(UICreateCharacterController.ErrorNameType errorType, string message) { }

	// RVA: 0x5349960 Offset: 0x5349960 VA: 0x5349960
	public void .ctor(UICreateCharacterController.ErrorNameType errorType, string message, uint avatarId) { }
}
