// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Activation
internal class ActivationServices // TypeDefIndex: 40658
{

	// Fields
	private static IActivator _constructionActivator; // 0x0

	// Properties
	private static IActivator ConstructionActivator { get; }

	// Methods

	// RVA: 0x8A1AF5C Offset: 0x8A1AF5C VA: 0x8A1AF5C
	private static IActivator get_ConstructionActivator() { }

	// RVA: 0x8A0EC2C Offset: 0x8A0EC2C VA: 0x8A0EC2C
	public static IMessage Activate(RemotingProxy proxy, ConstructionCall ctorCall) { }

	// RVA: 0x8A1B018 Offset: 0x8A1B018 VA: 0x8A1B018
	public static IMessage RemoteActivate(IConstructionCallMessage ctorCall) { }

	// RVA: 0x8A0CE68 Offset: 0x8A0CE68 VA: 0x8A0CE68
	public static ConstructionCall CreateConstructionCall(Type type, string activationUrl, object[] activationAttributes) { }

	// RVA: 0x8A1B2A0 Offset: 0x8A1B2A0 VA: 0x8A1B2A0
	public static IMessage CreateInstanceFromMessage(IConstructionCallMessage ctorCall) { }

	// RVA: 0x8A1B700 Offset: 0x8A1B700 VA: 0x8A1B700
	public static object CreateProxyForType(Type type) { }

	// RVA: 0x8A1B6FC Offset: 0x8A1B6FC VA: 0x8A1B6FC
	public static object AllocateUninitializedClassInstance(Type type) { }

	// RVA: 0x8A1B8AC Offset: 0x8A1B8AC VA: 0x8A1B8AC
	public static void EnableProxyActivation(Type type, bool enable) { }
}
