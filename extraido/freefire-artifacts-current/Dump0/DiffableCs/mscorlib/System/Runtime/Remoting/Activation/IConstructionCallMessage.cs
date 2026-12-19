// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Activation
[ComVisible(true)]
public interface IConstructionCallMessage : IMessage, IMethodCallMessage, IMethodMessage // TypeDefIndex: 40663
{

	// Properties
	public abstract Type ActivationType { get; }
	public abstract string ActivationTypeName { get; }
	public abstract IActivator Activator { get; set; }
	public abstract object[] CallSiteActivationAttributes { get; }
	public abstract IList ContextProperties { get; }

	// Methods

	//  Slot: 0
	public abstract Type get_ActivationType();

	//  Slot: 1
	public abstract string get_ActivationTypeName();

	//  Slot: 2
	public abstract IActivator get_Activator();

	//  Slot: 3
	public abstract void set_Activator(IActivator value);

	//  Slot: 4
	public abstract object[] get_CallSiteActivationAttributes();

	//  Slot: 5
	public abstract IList get_ContextProperties();
}
