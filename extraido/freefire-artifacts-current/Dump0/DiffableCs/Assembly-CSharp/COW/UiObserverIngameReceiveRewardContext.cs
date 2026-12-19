// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UiObserverIngameReceiveRewardContext : IEventContext // TypeDefIndex: 12640
{

	// Fields
	public readonly bool IsRewardSuccess; // 0x10
	public readonly string FriendName; // 0x18
	public readonly uint ReceivePlayerID; // 0x20
	public readonly uint RewardID; // 0x24
	public readonly ulong SendRewardID; // 0x28

	// Methods

	// RVA: 0x54F78A4 Offset: 0x54F78A4 VA: 0x54F78A4
	public void .ctor() { }

	// RVA: 0x54F78E0 Offset: 0x54F78E0 VA: 0x54F78E0
	public void .ctor(bool isRewardSuccess) { }

	// RVA: 0x54F7920 Offset: 0x54F7920 VA: 0x54F7920
	public void .ctor(bool isRewardSuccess, string friendName) { }

	// RVA: 0x54F796C Offset: 0x54F796C VA: 0x54F796C
	public void .ctor(bool isRewardSuccess, string friendName, uint receivePlayerID) { }

	// RVA: 0x54F79C0 Offset: 0x54F79C0 VA: 0x54F79C0
	public void .ctor(bool isRewardSuccess, string friendName, uint receivePlayerID, uint rewardID) { }

	// RVA: 0x54F7A20 Offset: 0x54F7A20 VA: 0x54F7A20
	public void .ctor(bool isRewardSuccess, string friendName, uint receivePlayerID, uint rewardID, ulong sendRewardID) { }
}
