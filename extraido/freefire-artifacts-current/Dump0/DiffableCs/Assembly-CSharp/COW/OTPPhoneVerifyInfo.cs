// Dll : Assembly-CSharp.dll
// Namespace: COW
public class OTPPhoneVerifyInfo // TypeDefIndex: 26725
{

	// Fields
	public string CountryCode; // 0x10
	public string AreaCode; // 0x18
	public OTPPhoneVerifyAccess Access; // 0x20
	public string PhoneNumber; // 0x28
	public string VerifyCode; // 0x30
	public int TodaySendTimes; // 0x38
	public int TodayVerifyTimes; // 0x3C
	public ulong NextCanSendOTPTimeStamp; // 0x40

	// Methods

	// RVA: 0x4B88FE8 Offset: 0x4B88FE8 VA: 0x4B88FE8
	public void .ctor() { }
}
