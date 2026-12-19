// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
[ComVisible(true)]
[CLSCompliant(false)]
[Serializable]
public class ConstructionResponse : MethodResponse, IConstructionReturnMessage, IMethodReturnMessage, IMethodMessage, IMessage // TypeDefIndex: 40691
{

	// Properties
	public override IDictionary Properties { get; }

	// Methods

	// RVA: 0x8A0E7E8 Offset: 0x8A0E7E8 VA: 0x8A0E7E8
	internal void .ctor(object resultObject, LogicalCallContext callCtx, IMethodCallMessage msg) { }

	// RVA: 0x8A1BE48 Offset: 0x8A1BE48 VA: 0x8A1BE48
	internal void .ctor(Exception e, IMethodCallMessage msg) { }

	// RVA: 0x8A25D50 Offset: 0x8A25D50 VA: 0x8A25D50
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A25DEC Offset: 0x8A25DEC VA: 0x8A25DEC Slot: 22
	public override IDictionary get_Properties() { }
}
