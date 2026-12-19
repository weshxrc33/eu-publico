// Dll : Assembly-CSharp.dll
// Namespace: GooglePlayInstant
public static class CookieApi // TypeDefIndex: 39552
{

	// Fields
	private const string Authority = "com.google.android.gms.instantapps.provider.api";
	private const string ContentAuthority = "content://com.google.android.gms.instantapps.provider.api/";
	private const string KeyCookie = "cookie";
	private const string KeyResult = "result";
	private const string KeyUid = "uid";
	private const string MethodGetInstantAppCookie = "getInstantAppCookie";
	private const string MethodGetInstantAppCookieMaxSize = "getInstantAppCookieMaxSize";
	private const string MethodSetInstantAppCookie = "setInstantAppCookie";
	private static bool _verifiedContentProvider; // 0x0

	// Methods

	// RVA: 0x732FDC8 Offset: 0x732FDC8 VA: 0x732FDC8
	public static int GetInstantAppCookieMaxSizeBytes() { }

	// RVA: 0x7330A5C Offset: 0x7330A5C VA: 0x7330A5C
	public static string GetInstantAppCookie() { }

	// RVA: 0x7330AC0 Offset: 0x7330AC0 VA: 0x7330AC0
	public static byte[] GetInstantAppCookieBytes() { }

	// RVA: 0x7331148 Offset: 0x7331148 VA: 0x7331148
	public static bool SetInstantAppCookie(string cookie) { }

	// RVA: 0x73311A0 Offset: 0x73311A0 VA: 0x73311A0
	public static bool SetInstantAppCookieBytes(byte[] cookie) { }

	// RVA: 0x7331754 Offset: 0x7331754 VA: 0x7331754
	private static void VerifyContentProvider() { }

	// RVA: 0x733013C Offset: 0x733013C VA: 0x733013C
	private static AndroidJavaObject CallMethod(string methodName, AndroidJavaObject extrasBundle) { }

	// RVA: 0x7330F68 Offset: 0x7330F68 VA: 0x7330F68
	private static int ProcessGetMyUid() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CookieApiException : Exception // TypeDefIndex: 39551
{

	// Methods

	// RVA: 0x733212C Offset: 0x733212C VA: 0x733212C
	public void .ctor(string message, Exception innerException) { }

	// RVA: 0x73320C0 Offset: 0x73320C0 VA: 0x73320C0
	public void .ctor(string message) { }
}
