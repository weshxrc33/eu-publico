// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDKUnity.GMSDK
public enum GGErrorCode // TypeDefIndex: 39555
{

	// Fields
	public int value__; // 0x0
	public const GGErrorCode SUCCESS = 0;
	public const GGErrorCode APP_NOT_INSTALLED = 2000;
	public const GGErrorCode UNSUPPORTED_API = 2001;
	public const GGErrorCode USER_CANCELLED = 2002;
	public const GGErrorCode USER_DENIED_REQUEST = 2003;
	public const GGErrorCode LOGIN_FAILED = 2004;
	public const GGErrorCode REFRESH_TOKEN_SUCCESS = 2005;
	public const GGErrorCode REFRESH_TOKEN_FAILED = 2006;
	public const GGErrorCode ACCESS_TOKEN_EXPIRED = 2007;
	public const GGErrorCode NETWORK_EXCEPTION = 2008;
	public const GGErrorCode ACCESS_TOKEN_EXCHANGE_FAILED = 2009;
	public const GGErrorCode NETWORK_CONNECTION_EXCEPTION = 2010;
	public const GGErrorCode CANNOT_GET_RESULT = 2011;
	public const GGErrorCode ERROR_IN_PARAMS = 2012;
	public const GGErrorCode CANNOT_START_ACTIVITY = 2013;
	public const GGErrorCode REQUEST_ID_MISMATCH = 2014;
	public const GGErrorCode ACCESS_TOKEN_INSPECTION_FAILED = 2015;
	public const GGErrorCode SESSION_NOT_INITIALIZED = 2016;
	public const GGErrorCode BATCH_SIZE_EXCEEDED = 2102;
	public const GGErrorCode BIND_FAILED = 2201;
	public const GGErrorCode GUEST_ACCOUNT_INVALID = 2202;
	public const GGErrorCode REDEEM_NOT_AVAILABLE = 2304;
	public const GGErrorCode ALREADY_REDEEMED = 2305;
	public const GGErrorCode REDEEM_LIMIT_REACHED = 2306;
	public const GGErrorCode SERVER_ERROR_TOKEN_SESSION = 2307;
	public const GGErrorCode GOP_ERROR_SERVER = 2300;
	public const GGErrorCode GOP_ERROR_TOKEN = 2302;
	public const GGErrorCode GOP_ERROR_SCOPE = 2303;
	public const GGErrorCode ERROR = 2999;
	public const GGErrorCode UNKNOWN_ERROR = -1;
	public const GGErrorCode ACCESS_TOKEN_INVALID_GRANT = 2017;
	public const GGErrorCode ERROR_USER_BANNED = 2018;
}
