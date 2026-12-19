// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UiReceiveEmojiContext : IEventContext // TypeDefIndex: 12685
{

	// Fields
	public readonly string EmojiResName; // 0x10
	public readonly uint SourcePlayerID; // 0x18
	public readonly string FriendObName; // 0x20
	public readonly uint SendType; // 0x28

	// Methods

	// RVA: 0x54F9B2C Offset: 0x54F9B2C VA: 0x54F9B2C
	public void .ctor() { }

	// RVA: 0x54F9B78 Offset: 0x54F9B78 VA: 0x54F9B78
	public void .ctor(string emojiResName) { }

	// RVA: 0x54F9BC8 Offset: 0x54F9BC8 VA: 0x54F9BC8
	public void .ctor(string emojiResName, uint sourcePlayerID) { }

	// RVA: 0x54F9C24 Offset: 0x54F9C24 VA: 0x54F9C24
	public void .ctor(string emojiResName, uint sourcePlayerID, string friendObName) { }

	// RVA: 0x54F9C84 Offset: 0x54F9C84 VA: 0x54F9C84
	public void .ctor(string emojiResName, uint sourcePlayerID, string friendObName, uint sendType) { }
}
