// Dll : Firebase.Messaging.dll
// Namespace: Firebase.Messaging
public sealed class FirebaseMessaging // TypeDefIndex: 44520
{

	// Fields
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static EventHandler<MessageReceivedEventArgs> MessageReceivedInternal; // 0x0
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static EventHandler<TokenReceivedEventArgs> TokenReceivedInternal; // 0x8
	private static FirebaseMessaging.Listener listener; // 0x10

	// Properties
	public static bool TokenRegistrationOnInitEnabled { set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x783CBB8 Offset: 0x783CBB8 VA: 0x783CBB8
	internal static void add_MessageReceivedInternal(EventHandler<MessageReceivedEventArgs> value) { }

	[CompilerGenerated]
	// RVA: 0x783CCC8 Offset: 0x783CCC8 VA: 0x783CCC8
	internal static void remove_MessageReceivedInternal(EventHandler<MessageReceivedEventArgs> value) { }

	[CompilerGenerated]
	// RVA: 0x783CDD8 Offset: 0x783CDD8 VA: 0x783CDD8
	internal static void add_TokenReceivedInternal(EventHandler<TokenReceivedEventArgs> value) { }

	[CompilerGenerated]
	// RVA: 0x783CEEC Offset: 0x783CEEC VA: 0x783CEEC
	internal static void remove_TokenReceivedInternal(EventHandler<TokenReceivedEventArgs> value) { }

	// RVA: 0x783D000 Offset: 0x783D000 VA: 0x783D000
	internal static void CreateOrDestroyListener() { }

	// RVA: 0x783D6A8 Offset: 0x783D6A8 VA: 0x783D6A8
	private static void .cctor() { }

	// RVA: 0x783D6FC Offset: 0x783D6FC VA: 0x783D6FC
	public static void set_TokenRegistrationOnInitEnabled(bool value) { }

	// RVA: 0x783D878 Offset: 0x783D878 VA: 0x783D878
	public static Task<string> GetTokenAsync() { }

	// RVA: 0x783DA38 Offset: 0x783DA38 VA: 0x783DA38
	public static Task DeleteTokenAsync() { }

	// RVA: 0x783DB60 Offset: 0x783DB60 VA: 0x783DB60
	public static void add_MessageReceived(EventHandler<MessageReceivedEventArgs> value) { }

	// RVA: 0x783DCBC Offset: 0x783DCBC VA: 0x783DCBC
	public static void remove_MessageReceived(EventHandler<MessageReceivedEventArgs> value) { }

	// RVA: 0x783DE18 Offset: 0x783DE18 VA: 0x783DE18
	public static void add_TokenReceived(EventHandler<TokenReceivedEventArgs> value) { }

	// RVA: 0x783DF74 Offset: 0x783DF74 VA: 0x783DF74
	public static void remove_TokenReceived(EventHandler<TokenReceivedEventArgs> value) { }

	// RVA: 0x783D77C Offset: 0x783D77C VA: 0x783D77C
	internal static void SetTokenRegistrationOnInitEnabledInternal(bool enable) { }

	// RVA: 0x783E0D0 Offset: 0x783E0D0 VA: 0x783E0D0
	public static Task SubscribeAsync(string topic) { }

	// RVA: 0x783E1A8 Offset: 0x783E1A8 VA: 0x783E1A8
	public static Task UnsubscribeAsync(string topic) { }

	// RVA: 0x783D8E0 Offset: 0x783D8E0 VA: 0x783D8E0
	internal static Task<string> GetTokenInternalAsync() { }

	// RVA: 0x783DAA0 Offset: 0x783DAA0 VA: 0x783DAA0
	internal static Task DeleteTokenInternalAsync() { }

	// RVA: 0x783E280 Offset: 0x783E280 VA: 0x783E280
	private static void SetListenerCallbacks(FirebaseMessaging.Listener.MessageReceivedDelegate messageCallback, FirebaseMessaging.Listener.TokenReceivedDelegate tokenCallback) { }

	// RVA: 0x783D4B8 Offset: 0x783D4B8 VA: 0x783D4B8
	private static void SetListenerCallbacksEnabled(bool message_callback_enabled, bool token_callback_enabled) { }

	// RVA: 0x783D5C0 Offset: 0x783D5C0 VA: 0x783D5C0
	private static void SendPendingEvents() { }

	// RVA: 0x7839FA4 Offset: 0x7839FA4 VA: 0x7839FA4
	internal static IntPtr MessageCopyNotification(IntPtr message) { }
}

// Dll : Firebase.Messaging.dll
// Namespace: 
internal class Listener : IDisposable // TypeDefIndex: 44519
{

	// Fields
	private FirebaseMessaging.Listener.MessageReceivedDelegate messageReceivedDelegate; // 0x10
	private FirebaseMessaging.Listener.TokenReceivedDelegate tokenReceivedDelegate; // 0x18
	private FirebaseApp app; // 0x20
	private static FirebaseMessaging.Listener listener; // 0x0

	// Methods

	// RVA: 0x783D1D0 Offset: 0x783D1D0 VA: 0x783D1D0
	internal static FirebaseMessaging.Listener Create() { }

	// RVA: 0x783D368 Offset: 0x783D368 VA: 0x783D368
	internal static void Destroy() { }

	// RVA: 0x783E5A4 Offset: 0x783E5A4 VA: 0x783E5A4
	private void .ctor() { }

	// RVA: 0x783EAD4 Offset: 0x783EAD4 VA: 0x783EAD4 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x783E7D4 Offset: 0x783E7D4 VA: 0x783E7D4 Slot: 4
	public void Dispose() { }

	[MonoPInvokeCallback]
	// RVA: 0x783E3BC Offset: 0x783E3BC VA: 0x783E3BC
	private static int MessageReceivedDelegateMethod(IntPtr message) { }

	[MonoPInvokeCallback]
	// RVA: 0x783E4E0 Offset: 0x783E4E0 VA: 0x783E4E0
	private static void TokenReceivedDelegateMethod(string token) { }
}

// Dll : Firebase.Messaging.dll
// Namespace: 
internal sealed class MessageReceivedDelegate : MulticastDelegate // TypeDefIndex: 44515
{

	// Methods

	// RVA: 0x783E97C Offset: 0x783E97C VA: 0x783E97C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x783EBF8 Offset: 0x783EBF8 VA: 0x783EBF8 Slot: 13
	public virtual int Invoke(IntPtr message);
}

// Dll : Firebase.Messaging.dll
// Namespace: 
internal sealed class TokenReceivedDelegate : MulticastDelegate // TypeDefIndex: 44516
{

	// Methods

	// RVA: 0x783EA20 Offset: 0x783EA20 VA: 0x783EA20
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x783ECC0 Offset: 0x783ECC0 VA: 0x783ECC0 Slot: 13
	public virtual void Invoke(string token);
}

// Dll : Firebase.Messaging.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass13_0 // TypeDefIndex: 44517
{

	// Fields
	public IntPtr message; // 0x10

	// Methods

	// RVA: 0x783EB64 Offset: 0x783EB64 VA: 0x783EB64
	public void .ctor() { }

	// RVA: 0x783ECD4 Offset: 0x783ECD4 VA: 0x783ECD4
	internal int <MessageReceivedDelegateMethod>b__0() { }
}

// Dll : Firebase.Messaging.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 44518
{

	// Fields
	public string token; // 0x10

	// Methods

	// RVA: 0x783EB6C Offset: 0x783EB6C VA: 0x783EB6C
	public void .ctor() { }

	// RVA: 0x783EE70 Offset: 0x783EE70 VA: 0x783EE70
	internal void <TokenReceivedDelegateMethod>b__0() { }
}
