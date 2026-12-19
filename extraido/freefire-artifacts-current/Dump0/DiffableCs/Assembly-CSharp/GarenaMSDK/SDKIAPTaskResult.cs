// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
public class SDKIAPTaskResult // TypeDefIndex: 39675
{

	// Fields
	public ErrorCode Code; // 0x10
	public string Msg; // 0x18
	public Dictionary<string, string> Extras; // 0x20
	public const string MSG_TOPUP_LIMIT_EXCEEDED = "topup_limit_exceeded";
	public const string MSG_LOCAL_CURRENCY_BANNED = "local_currency_ban";
	public const string TOTAL_LIMIT_IN_LOCAL_CURRENCY = "total_limit_in_local_currency";
	public const string REMAINING_AMOUNT_IN_LOCAL_CURRENCY = "remaining_amount_in_local_currency";
	public const string LOCAL_CURRENCY_CODE = "local_currency_code";

	// Methods

	// RVA: 0x734DF4C Offset: 0x734DF4C VA: 0x734DF4C
	public void .ctor() { }
}
