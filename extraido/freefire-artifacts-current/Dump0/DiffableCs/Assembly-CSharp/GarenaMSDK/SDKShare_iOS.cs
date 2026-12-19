// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
public static class SDKShare_iOS // TypeDefIndex: 39736
{

	// Methods

	// RVA: 0x778AA40 Offset: 0x778AA40 VA: 0x778AA40
	public static void SendGameToSession(int scene, string title, string description, string mediaTag, string imagePath) { }

	// RVA: 0x778ACD0 Offset: 0x778ACD0 VA: 0x778ACD0
	public static void SendMediaToSession(int scene, string mediaTag, string imagePath) { }

	// RVA: 0x778AF58 Offset: 0x778AF58 VA: 0x778AF58
	public static void SendLinkToSession(int scene, string mediaTag, string url, string title, string caption, string description, string mediaUrl) { }

	// RVA: 0x778B1FC Offset: 0x778B1FC VA: 0x778B1FC
	public static void ShareToFacebook(int scene, string description, string imagePath) { }

	// RVA: 0x778B440 Offset: 0x778B440 VA: 0x778B440
	public static void SendLinkToFacebook(string name, string caption, string description, string link, string mediaUrl) { }

	// RVA: 0x778B6BC Offset: 0x778B6BC VA: 0x778B6BC
	public static void SendRequestInvitationToFacebook(string title, string message) { }

	// RVA: 0x778C25C Offset: 0x778C25C VA: 0x778C25C
	public static void SendGameRequestToFacebookUser(ulong userID, string title, string message, string data) { }

	// RVA: 0x778B948 Offset: 0x778B948 VA: 0x778B948
	public static void ShareLinkToVKontakte(string message, string url) { }

	// RVA: 0x778BBE0 Offset: 0x778BBE0 VA: 0x778BBE0
	public static void ShareImageToVKontakte(string message, string url, string imageFilePath) { }

	// RVA: 0x778BE48 Offset: 0x778BE48 VA: 0x778BE48
	public static void ShareVideoToTikTok(string localIdentifier) { }

	// RVA: 0x778C508 Offset: 0x778C508 VA: 0x778C508
	internal static void OnShareNotify(string shareResultString) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private static class _ // TypeDefIndex: 39734
{

	// Methods

	// RVA: 0x778C888 Offset: 0x778C888 VA: 0x778C888
	public static extern bool GarenaMSDK_SendGameToSessionSceneAvailable(int scene) { }

	// RVA: 0x778C8A4 Offset: 0x778C8A4 VA: 0x778C8A4
	public static extern bool GarenaMSDK_SendMediaToSessionSceneAvailable(int scene) { }

	// RVA: 0x778BF38 Offset: 0x778BF38 VA: 0x778BF38
	public static extern void GarenaMSDK_SendGameToSession(int scene, string title, string description, string mediaTagName, string imageFilePath) { }

	// RVA: 0x778BFD4 Offset: 0x778BFD4 VA: 0x778BFD4
	public static extern void GarenaMSDK_SendMediaToSession(int scene, string mediaTagName, string imageFilePath) { }

	// RVA: 0x778C030 Offset: 0x778C030 VA: 0x778C030
	public static extern void GarenaMSDK_SendLinkToSession(int scene, string mediaTagName, string url, string title, string caption, string description, string mediaUrl) { }

	// RVA: 0x778C168 Offset: 0x778C168 VA: 0x778C168
	public static extern void GarenaMSDK_SendLinkToFacebook(string title, string caption, string description, string url, string mediaUrl) { }

	// RVA: 0x778C10C Offset: 0x778C10C VA: 0x778C10C
	public static extern void GarenaMSDK_SendMediaToFacebook(int scene, string text, string imageFilePath) { }

	// RVA: 0x778C214 Offset: 0x778C214 VA: 0x778C214
	public static extern void GarenaMSDK_SendRequestInvitationToFacebook(string message, string title) { }

	// RVA: 0x778C3B4 Offset: 0x778C3B4 VA: 0x778C3B4
	public static extern void GarenaMSDK_SendGameRequestToFacebookUser(ulong userID, string title, string message, string data) { }

	// RVA: 0x778C42C Offset: 0x778C42C VA: 0x778C42C
	public static extern void GarenaMSDK_ShareLinkToVKontakte(string message, string url) { }

	// RVA: 0x778C474 Offset: 0x778C474 VA: 0x778C474
	public static extern void GarenaMSDK_ShareImageToVKontakte(string message, string url, string imageFilePath) { }

	// RVA: 0x778C4E0 Offset: 0x778C4E0 VA: 0x778C4E0
	public static extern void GarenaMSDK_ShareVideoToTikTok(string localIdentifier) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class ShareResult // TypeDefIndex: 39735
{

	// Fields
	public int platform; // 0x10
	public int flag; // 0x14
	public string desc; // 0x18
	public string flag_msg; // 0x20

	// Methods

	// RVA: 0x778C8C0 Offset: 0x778C8C0 VA: 0x778C8C0
	public void .ctor() { }
}
