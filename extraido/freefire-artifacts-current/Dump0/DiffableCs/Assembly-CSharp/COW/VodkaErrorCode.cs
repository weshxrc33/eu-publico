// Dll : Assembly-CSharp.dll
// Namespace: COW
public enum VodkaErrorCode // TypeDefIndex: 14333
{

	// Fields
	public int value__; // 0x0
	public const VodkaErrorCode Ok = 0;
	public const VodkaErrorCode DataParseFailed = 1;
	public const VodkaErrorCode InvalidParameter = 2;
	public const VodkaErrorCode ServerError = 3;
	public const VodkaErrorCode InternalError = 4;
	public const VodkaErrorCode InvalidClientVersion = 5;
	public const VodkaErrorCode UnsupportedOperation = 6;
	public const VodkaErrorCode InvalidState = 9;
	public const VodkaErrorCode NetworkError = 1000;
	public const VodkaErrorCode MajorLoginFailed = 1001;
	public const VodkaErrorCode TcpConnectFailed = 1002;
	public const VodkaErrorCode TcpDisconnected = 1003;
	public const VodkaErrorCode TcpHeartbeatTimeout = 1004;
	public const VodkaErrorCode TcpMessageSendFailed = 1005;
	public const VodkaErrorCode TcpMessageReceiveFailed = 1006;
	public const VodkaErrorCode TcpMessageParseFailed = 1007;
	public const VodkaErrorCode TcpCloseFailed = 1008;
	public const VodkaErrorCode TcpReconnectFailed = 1009;
	public const VodkaErrorCode SignalingStreamDisconnected = 2001;
	public const VodkaErrorCode SignalingStreamInitFailed = 2002;
	public const VodkaErrorCode SignalingStreamHeartbeatTimeout = 2003;
	public const VodkaErrorCode JoinChannelFailed = 3001;
	public const VodkaErrorCode JoinChannelFull = 3002;
	public const VodkaErrorCode JoinChannelNotJoined = 3003;
	public const VodkaErrorCode JoinChannelReceivedTrickleError = 3004;
	public const VodkaErrorCode JoinChannelLocalSdpCreateFailed = 3005;
	public const VodkaErrorCode JoinChannelLocalSdpSetFailed = 3006;
	public const VodkaErrorCode JoinChannelRemoteSdpSetFailed = 3007;
	public const VodkaErrorCode JoinChannelRemoteSdpNotReceived = 3008;
	public const VodkaErrorCode JoinChannelRemoteTrickleNotReceived = 3009;
	public const VodkaErrorCode JoinChannelAlreadyConnected = 3010;
	public const VodkaErrorCode AccountMultiLogin = 4001;
	public const VodkaErrorCode AccountInvalidClient = 4002;
	public const VodkaErrorCode AccountInBlacklist = 4003;
	public const VodkaErrorCode AccountLevelUp = 4004;
	public const VodkaErrorCode AccountRoleChanged = 4005;
}
