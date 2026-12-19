// Dll : Assembly-CSharp.dll
// Namespace: COW
public enum OTPState // TypeDefIndex: 26715
{

	// Fields
	public int value__; // 0x0
	public const OTPState None = 0;
	public const OTPState ChooseVerifyAccess = 1;
	public const OTPState VerifyEmail = 2;
	public const OTPState VerifyPhone = 3;
	public const OTPState SetPassword = 4;
	public const OTPState SavePassword = 5;
	public const OTPState BindSuccess = 6;
	public const OTPState VerifyPassword = 7;
	public const OTPState ForgetPasswordVerifyEmail = 8;
	public const OTPState ForgetPasswordVerifyPhone = 9;
	public const OTPState Warning = 10;
	public const OTPState ChooseSwapAccess = 11;
	public const OTPState SwapVerifyEmail = 12;
	public const OTPState SwapVerifyPhone = 13;
	public const OTPState AccountInfomation = 14;
	public const OTPState CoolDownWarning = 15;
}
