// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Channels
[Serializable]
internal class CrossAppDomainChannel : IChannel, IChannelSender, IChannelReceiver // TypeDefIndex: 40645
{

	// Fields
	private static object s_lock; // 0x0

	// Properties
	public virtual string ChannelName { get; }
	public virtual int ChannelPriority { get; }
	public virtual object ChannelData { get; }

	// Methods

	// RVA: 0x8A19314 Offset: 0x8A19314 VA: 0x8A19314
	internal static void RegisterCrossAppDomainChannel() { }

	// RVA: 0x8A194A0 Offset: 0x8A194A0 VA: 0x8A194A0 Slot: 9
	public virtual string get_ChannelName() { }

	// RVA: 0x8A194E4 Offset: 0x8A194E4 VA: 0x8A194E4 Slot: 10
	public virtual int get_ChannelPriority() { }

	// RVA: 0x8A194EC Offset: 0x8A194EC VA: 0x8A194EC Slot: 11
	public virtual object get_ChannelData() { }

	// RVA: 0x8A19550 Offset: 0x8A19550 VA: 0x8A19550 Slot: 12
	public virtual void StartListening(object data) { }

	// RVA: 0x8A19554 Offset: 0x8A19554 VA: 0x8A19554 Slot: 13
	public virtual IMessageSink CreateMessageSink(string url, object data, out string uri) { }

	// RVA: 0x8A19498 Offset: 0x8A19498 VA: 0x8A19498
	public void .ctor() { }

	// RVA: 0x8A199EC Offset: 0x8A199EC VA: 0x8A199EC
	private static void .cctor() { }
}
