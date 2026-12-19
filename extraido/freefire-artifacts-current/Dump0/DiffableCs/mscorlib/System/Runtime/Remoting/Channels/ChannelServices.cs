// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Channels
[ComVisible(true)]
public sealed class ChannelServices // TypeDefIndex: 40643
{

	// Fields
	private static ArrayList registeredChannels; // 0x0
	private static ArrayList delayedClientChannels; // 0x8
	private static CrossContextChannel _crossContextSink; // 0x10
	internal static string CrossContextUrl; // 0x18
	private static IList oldStartModeTypes; // 0x20

	// Properties
	internal static CrossContextChannel CrossContextChannel { get; }

	// Methods

	// RVA: 0x8A15D6C Offset: 0x8A15D6C VA: 0x8A15D6C
	internal static CrossContextChannel get_CrossContextChannel() { }

	// RVA: 0x8A15DE8 Offset: 0x8A15DE8 VA: 0x8A15DE8
	internal static IMessageSink CreateClientChannelSinkChain(string url, object remoteChannelData, out string objectUri) { }

	// RVA: 0x8A166C8 Offset: 0x8A166C8 VA: 0x8A166C8
	internal static IMessageSink CreateClientChannelSinkChain(IChannelSender sender, string url, object[] channelDataArray, out string objectUri) { }

	[Obsolete("Use RegisterChannel(IChannel,Boolean)")]
	// RVA: 0x8A16920 Offset: 0x8A16920 VA: 0x8A16920
	public static void RegisterChannel(IChannel chnl) { }

	// RVA: 0x8A169A8 Offset: 0x8A169A8 VA: 0x8A169A8
	public static void RegisterChannel(IChannel chnl, bool ensureSecurity) { }

	// RVA: 0x8A172A0 Offset: 0x8A172A0 VA: 0x8A172A0
	internal static void RegisterChannelConfig(ChannelData channel) { }

	// RVA: 0x8A18094 Offset: 0x8A18094 VA: 0x8A18094
	private static object CreateProvider(ProviderData prov) { }

	// RVA: 0x8A183B4 Offset: 0x8A183B4 VA: 0x8A183B4
	public static IMessage SyncDispatchMessage(IMessage msg) { }

	// RVA: 0x8A18498 Offset: 0x8A18498 VA: 0x8A18498
	private static ReturnMessage CheckIncomingMessage(IMessage msg) { }

	// RVA: 0x8A18780 Offset: 0x8A18780 VA: 0x8A18780
	internal static IMessage CheckReturnMessage(IMessage callMsg, IMessage retMsg) { }

	// RVA: 0x8A189A8 Offset: 0x8A189A8 VA: 0x8A189A8
	private static bool IsLocalCall(IMessage callMsg) { }

	// RVA: 0x8A18B14 Offset: 0x8A18B14 VA: 0x8A18B14
	internal static object[] GetCurrentChannelInfo() { }

	// RVA: 0x8A1907C Offset: 0x8A1907C VA: 0x8A1907C
	private static void .cctor() { }
}
