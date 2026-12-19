// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
[Serializable]
internal class EnvoyTerminatorSink : IMessageSink // TypeDefIndex: 40692
{

	// Fields
	public static EnvoyTerminatorSink Instance; // 0x0

	// Methods

	// RVA: 0x8A25ED0 Offset: 0x8A25ED0 VA: 0x8A25ED0 Slot: 4
	public IMessage SyncProcessMessage(IMessage msg) { }

	// RVA: 0x8A25F9C Offset: 0x8A25F9C VA: 0x8A25F9C Slot: 5
	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	// RVA: 0x8A2607C Offset: 0x8A2607C VA: 0x8A2607C
	public void .ctor() { }

	// RVA: 0x8A26084 Offset: 0x8A26084 VA: 0x8A26084
	private static void .cctor() { }
}
