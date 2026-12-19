// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
internal class CADMessageBase // TypeDefIndex: 40684
{

	// Fields
	protected object[] _args; // 0x10
	protected byte[] _serializedArgs; // 0x18
	protected int _propertyCount; // 0x20
	protected CADArgHolder _callContext; // 0x28
	internal byte[] serializedMethod; // 0x30

	// Methods

	// RVA: 0x8A20200 Offset: 0x8A20200 VA: 0x8A20200
	public void .ctor(IMethodMessage msg) { }

	// RVA: 0x8A202B0 Offset: 0x8A202B0 VA: 0x8A202B0
	internal MethodBase GetMethod() { }

	// RVA: 0x8A20334 Offset: 0x8A20334 VA: 0x8A20334
	protected static Type[] GetSignature(MethodBase methodBase, bool load) { }

	// RVA: 0x8A20660 Offset: 0x8A20660 VA: 0x8A20660
	internal static int MarshalProperties(IDictionary dict, ref ArrayList args) { }

	// RVA: 0x8A21078 Offset: 0x8A21078 VA: 0x8A21078
	internal static void UnmarshalProperties(IDictionary dict, int count, ArrayList args) { }

	// RVA: 0x8A21220 Offset: 0x8A21220 VA: 0x8A21220
	private static bool IsPossibleToIgnoreMarshal(object obj) { }

	// RVA: 0x8A21404 Offset: 0x8A21404 VA: 0x8A21404
	protected object MarshalArgument(object arg, ref ArrayList args) { }

	// RVA: 0x8A2162C Offset: 0x8A2162C VA: 0x8A2162C
	protected object UnmarshalArgument(object arg, ArrayList args) { }

	// RVA: 0x8A21DB4 Offset: 0x8A21DB4 VA: 0x8A21DB4
	internal object[] MarshalArguments(object[] arguments, ref ArrayList args) { }

	// RVA: 0x8A21EE0 Offset: 0x8A21EE0 VA: 0x8A21EE0
	internal object[] UnmarshalArguments(object[] arguments, ArrayList args) { }

	// RVA: 0x8A2200C Offset: 0x8A2200C VA: 0x8A2200C
	protected void SaveLogicalCallContext(IMethodMessage msg, ref ArrayList serializeList) { }

	// RVA: 0x8A22310 Offset: 0x8A22310 VA: 0x8A22310
	internal LogicalCallContext GetLogicalCallContext(ArrayList args) { }
}
