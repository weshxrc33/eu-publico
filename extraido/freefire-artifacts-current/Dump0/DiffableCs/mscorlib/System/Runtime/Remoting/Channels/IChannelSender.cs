// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Channels
[ComVisible(true)]
public interface IChannelSender : IChannel // TypeDefIndex: 40653
{

	// Methods

	//  Slot: 0
	public abstract IMessageSink CreateMessageSink(string url, object remoteChannelData, out string objectURI);
}
