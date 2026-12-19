// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Channels
[ComVisible(true)]
public interface IChannel // TypeDefIndex: 40650
{

	// Properties
	public abstract string ChannelName { get; }
	public abstract int ChannelPriority { get; }

	// Methods

	//  Slot: 0
	public abstract string get_ChannelName();

	//  Slot: 1
	public abstract int get_ChannelPriority();
}
