// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelSecretMessage : UIBaseModel // TypeDefIndex: 27142
{

	// Fields
	public const char SECRET_MESSAGE_SEPARATOR = '@';
	public const uint PropID_SecretMessageDescReceived = 1;
	public const uint PropID_SecretMessageReceived = 2;
	public const uint PropID_SecretMessageExchanged = 4;
	private readonly WaitingResponseHandler m_WaitingResponseHandler; // 0x20
	private List<SecretMissionDesc> m_SecretMessageDescList; // 0x28

	// Properties
	private bool IsReady { get; }

	// Methods

	// RVA: 0x4CF6650 Offset: 0x4CF6650 VA: 0x4CF6650
	private bool get_IsReady() { }

	// RVA: 0x4CF66B0 Offset: 0x4CF66B0 VA: 0x4CF66B0 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4CF6710 Offset: 0x4CF6710 VA: 0x4CF6710 Slot: 4
	public override void Init() { }

	// RVA: 0x4CF6774 Offset: 0x4CF6774 VA: 0x4CF6774 Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x4CF67D8 Offset: 0x4CF67D8 VA: 0x4CF67D8 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4CF68C0 Offset: 0x4CF68C0 VA: 0x4CF68C0
	public void RequestSecretMessageDesc() { }

	// RVA: 0x4CF6AA4 Offset: 0x4CF6AA4 VA: 0x4CF6AA4
	private void OnRequestSecretMessageDescFinished(HttpErrorCode errorCode, object result) { }

	// RVA: 0x4CF6C7C Offset: 0x4CF6C7C VA: 0x4CF6C7C
	public void RequestSecretMessageKey(uint activityID) { }

	// RVA: 0x4CF7118 Offset: 0x4CF7118 VA: 0x4CF7118
	public void RequestExchangeSecretMessageKey(uint secretMissionID, ulong suffixCode) { }

	// RVA: 0x4CF73C4 Offset: 0x4CF73C4 VA: 0x4CF73C4
	private void OnRequestExchangeSecretMessageKey(HttpErrorCode errorCode, object result) { }

	// RVA: 0x4CF6F64 Offset: 0x4CF6F64 VA: 0x4CF6F64
	private uint GetSecretMessageIDWithActivityIDInternal(uint activityID) { }

	// RVA: 0x4CF7558 Offset: 0x4CF7558 VA: 0x4CF7558
	private SecretMissionDesc GetSecretMessageDescWithIDInternal(uint secretMessageID) { }

	// RVA: 0x4CF7748 Offset: 0x4CF7748 VA: 0x4CF7748
	public static string GetSecretMessageContent(string prefixKey, ulong secretCode) { }

	// RVA: 0x4CF78A4 Offset: 0x4CF78A4 VA: 0x4CF78A4
	public bool IsSystemAvailable() { }

	// RVA: 0x4CF7924 Offset: 0x4CF7924 VA: 0x4CF7924
	public uint GetSecretMessageIDWithActivityID(uint activityID) { }

	// RVA: 0x4CF7988 Offset: 0x4CF7988 VA: 0x4CF7988
	public uint GetSecretMessageExchangeLimit(uint secretMessageID) { }

	// RVA: 0x4CF7A4C Offset: 0x4CF7A4C VA: 0x4CF7A4C
	public string GetSecretMessageTitleKey(uint secretMessageID) { }

	// RVA: 0x4CF7B48 Offset: 0x4CF7B48 VA: 0x4CF7B48
	public string GetSecretMessageCompleteContent(uint secretMessageID, string secretMessageContent) { }

	// RVA: 0x4CF7DB4 Offset: 0x4CF7DB4 VA: 0x4CF7DB4
	public UIModelSecretMessage.ExchangeErrorCode TryExchangeSecretMessageWithRawContent(uint secretMessageID, string rawContent) { }

	// RVA: 0x4CF820C Offset: 0x4CF820C VA: 0x4CF820C
	public void .ctor() { }

	// RVA: 0x4CF8284 Offset: 0x4CF8284 VA: 0x4CF8284
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4CF828C Offset: 0x4CF828C VA: 0x4CF828C
	public void <>iFixBaseProxy_OnCleanup() { }

	// RVA: 0x4CF8294 Offset: 0x4CF8294 VA: 0x4CF8294
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ExchangeErrorCode // TypeDefIndex: 27140
{

	// Fields
	public int value__; // 0x0
	public const UIModelSecretMessage.ExchangeErrorCode Unknown = 0;
	public const UIModelSecretMessage.ExchangeErrorCode Success = 1;
	public const UIModelSecretMessage.ExchangeErrorCode ModelNotReady = 2;
	public const UIModelSecretMessage.ExchangeErrorCode SeparatorNotFound = 3;
	public const UIModelSecretMessage.ExchangeErrorCode SecretMessageBorderNotFound = 4;
	public const UIModelSecretMessage.ExchangeErrorCode PrefixCodeNotFound = 5;
	public const UIModelSecretMessage.ExchangeErrorCode SecretCodeNotFound = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 27141
{

	// Fields
	public UIModelSecretMessage <>4__this; // 0x10
	public uint secretMessageID; // 0x18
	public uint activityID; // 0x1C

	// Methods

	// RVA: 0x4CF6F5C Offset: 0x4CF6F5C VA: 0x4CF6F5C
	public void .ctor() { }

	// RVA: 0x4CF829C Offset: 0x4CF829C VA: 0x4CF829C
	internal void <RequestSecretMessageKey>b__0(HttpErrorCode errorCode, object result) { }
}
