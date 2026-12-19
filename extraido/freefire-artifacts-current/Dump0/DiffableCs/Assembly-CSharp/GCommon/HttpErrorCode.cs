// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public enum HttpErrorCode // TypeDefIndex: 39032
{

	// Fields
	public int value__; // 0x0
	public const HttpErrorCode OK = 0;
	public const HttpErrorCode InvalidArgs = 1;
	public const HttpErrorCode Exception = 2;
	public const HttpErrorCode Timeout = 3;
	public const HttpErrorCode DataTypeError = 4;
	public const HttpErrorCode SSLAuthError = 5;
	public const HttpErrorCode SignatureCheckFailed = 6;
	public const HttpErrorCode DefaultHttpOK = 200;
	public const HttpErrorCode BadRequest = 400;
	public const HttpErrorCode Unauthorized = 401;
	public const HttpErrorCode Forbidden = 403;
	public const HttpErrorCode NotFound = 404;
	public const HttpErrorCode NotAcceptable = 406;
	public const HttpErrorCode RequestTimeout = 408;
	public const HttpErrorCode Conflict = 409;
	public const HttpErrorCode RequestLimit = 429;
	public const HttpErrorCode InternalServerError = 500;
	public const HttpErrorCode BadGateway = 502;
	public const HttpErrorCode ServiceUnavailable = 503;
	public const HttpErrorCode GatewayTimeout = 504;
}
