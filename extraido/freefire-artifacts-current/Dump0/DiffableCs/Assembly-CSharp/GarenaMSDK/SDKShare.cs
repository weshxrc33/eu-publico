// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
public static class SDKShare // TypeDefIndex: 39733
{

	// Fields
	public static int WorkaroundForSendingLinkToVKontakte; // 0x0
	public static int WorkaroundForSendingImageToVKontakte; // 0x4
	internal static Action<int, string, long> _SendGameRequestToFacebookUserCallback; // 0x8
	internal static long _CallBackFBUid; // 0x10
	internal static Action<int, string> _ShareVideoToTikTokCallback; // 0x18

	// Methods

	// RVA: 0x778A8DC Offset: 0x778A8DC VA: 0x778A8DC
	public static void SendGameToSession(int scene, string title, string description, string mediaTag, string caption, string url, string imagePath, int compressRate) { }

	// RVA: 0x778ABB8 Offset: 0x778ABB8 VA: 0x778ABB8
	public static void SendMediaToSession(int scene, string mediaTag, string messageExt, string imagePath) { }

	// RVA: 0x778ADFC Offset: 0x778ADFC VA: 0x778ADFC
	public static void SendLinkToSession(int scene, string mediaTag, string url, string title, string caption, string description, string mediaUrl) { }

	// RVA: 0x778B0B4 Offset: 0x778B0B4 VA: 0x778B0B4
	public static void ShareToFacebook(int scene, string name, string caption, string description, string link, string imagePath, int compressRate, string mediaUrl) { }

	// RVA: 0x778B320 Offset: 0x778B320 VA: 0x778B320
	public static void SendLinkToFacebook(string name, string caption, string description, string link, string mediaUrl) { }

	// RVA: 0x778B5C4 Offset: 0x778B5C4 VA: 0x778B5C4
	public static void SendRequestInvitationToFacebook(string title, string message) { }

	// RVA: 0x778B7DC Offset: 0x778B7DC VA: 0x778B7DC
	public static void SendLinkToVKontakte(string message, string url) { }

	// RVA: 0x778BA54 Offset: 0x778BA54 VA: 0x778BA54
	public static void ShareToVKontakte(string message, string url, string imagePath, int compressRate) { }

	// RVA: 0x778BD18 Offset: 0x778BD18 VA: 0x778BD18
	public static void ShareVideoToTikTok(string file, Action<int, string> callback) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ShareScene // TypeDefIndex: 39732
{

	// Fields
	public int value__; // 0x0
	public const SDKShare.ShareScene Chat = 0;
	public const SDKShare.ShareScene Buzz = 1;
}
