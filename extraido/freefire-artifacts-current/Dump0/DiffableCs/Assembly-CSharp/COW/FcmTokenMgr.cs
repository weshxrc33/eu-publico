// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class FcmTokenMgr // TypeDefIndex: 13485
{

	// Fields
	private static FcmTokenMgr _I; // 0x0
	private const string PLAYER_PREFS_KEY_FCM_TOKEN = "FcmToken";
	private const string PLAYER_PREFS_KEY_TOKEN_INSPECTION_TIMESTAMP = "RNM_FCM_TOKEN_INSPECTION_TIMESTAMP";
	private Action<string, bool> _OnTokenReceived; // 0x10

	// Properties
	public static FcmTokenMgr I { get; }
	public string CachedToken { get; set; }
	private ulong LastTokenInpectionTimeStamp { get; set; }

	// Methods

	// RVA: 0x5A7E450 Offset: 0x5A7E450 VA: 0x5A7E450
	private void .ctor() { }

	// RVA: 0x5A7E458 Offset: 0x5A7E458 VA: 0x5A7E458
	public static FcmTokenMgr get_I() { }

	// RVA: 0x5A7E520 Offset: 0x5A7E520 VA: 0x5A7E520
	private void ShowDebugTips(string tips) { }

	// RVA: 0x5A7E57C Offset: 0x5A7E57C VA: 0x5A7E57C
	public string get_CachedToken() { }

	// RVA: 0x5A7E64C Offset: 0x5A7E64C VA: 0x5A7E64C
	private void set_CachedToken(string value) { }

	// RVA: 0x5A7E710 Offset: 0x5A7E710 VA: 0x5A7E710
	private ulong get_LastTokenInpectionTimeStamp() { }

	// RVA: 0x5A7E80C Offset: 0x5A7E80C VA: 0x5A7E80C
	private void set_LastTokenInpectionTimeStamp(ulong value) { }

	// RVA: 0x5A7E8F4 Offset: 0x5A7E8F4 VA: 0x5A7E8F4
	public void EnsureToken(Action<FcmTokenMgr.TokenOperation> before, Action<FcmTokenMgr.TokenOperation> after, Action<string, bool> onTokenReceived) { }

	// RVA: 0x5A7FB44 Offset: 0x5A7FB44 VA: 0x5A7FB44
	private void OnTokenReceived(string token) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TokenOperation // TypeDefIndex: 13484
{

	// Fields
	public int value__; // 0x0
	public const FcmTokenMgr.TokenOperation None = 0;
	public const FcmTokenMgr.TokenOperation Inspect = 1;
	public const FcmTokenMgr.TokenOperation ForceUpdate = 2;
}
