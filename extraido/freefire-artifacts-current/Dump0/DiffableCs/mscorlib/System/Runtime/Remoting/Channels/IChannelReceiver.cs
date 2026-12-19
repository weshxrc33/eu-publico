// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Channels
[ComVisible(true)]
public interface IChannelReceiver : IChannel // TypeDefIndex: 40652
{

	// Properties
	public abstract object ChannelData { get; }

	// Methods

	//  Slot: 0
	public abstract object get_ChannelData();

	//  Slot: 1
	public abstract void StartListening(object data);
}
