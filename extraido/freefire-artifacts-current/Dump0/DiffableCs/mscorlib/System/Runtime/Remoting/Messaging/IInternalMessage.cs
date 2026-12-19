// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
internal interface IInternalMessage // TypeDefIndex: 40696
{

	// Properties
	public abstract Identity TargetIdentity { get; set; }
	public abstract string Uri { get; set; }

	// Methods

	//  Slot: 0
	public abstract Identity get_TargetIdentity();

	//  Slot: 1
	public abstract void set_TargetIdentity(Identity value);

	//  Slot: 2
	public abstract string get_Uri();

	//  Slot: 3
	public abstract void set_Uri(string value);
}
