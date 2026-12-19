// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public enum DisconnectedReason // TypeDefIndex: 39098
{

	// Fields
	public uint value__; // 0x0
	public const DisconnectedReason Unknown = 0;
	public const DisconnectedReason MultiLogin = 1;
	public const DisconnectedReason InvalidClientVersion = 2;
	public const DisconnectedReason InBlackList = 3;
	public const DisconnectedReason LevelUp = 4;
	public const DisconnectedReason RoleChange = 5;
	public const DisconnectedReason AccountDelete = 6;
	public const DisconnectedReason HighReleaseVersionLogin = 7;
	public const DisconnectedReason SocketException = 8;
	public const DisconnectedReason GameServerByeBye = 9;
	public const DisconnectedReason DeactiveDisconnect = 10;
	public const DisconnectedReason NonSocketException = 11;
	public const DisconnectedReason NoSessionFound = 12;
	public const DisconnectedReason ReachMaxResendCount = 999;
}
