// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Activation
internal class RemoteActivationAttribute : Attribute, IContextAttribute // TypeDefIndex: 40665
{

	// Fields
	private IList _contextProperties; // 0x10

	// Methods

	// RVA: 0x8A1C344 Offset: 0x8A1C344 VA: 0x8A1C344
	public void .ctor(IList contextProperties) { }

	// RVA: 0x8A1C378 Offset: 0x8A1C378 VA: 0x8A1C378 Slot: 5
	public bool IsContextOK(Context ctx, IConstructionCallMessage ctor) { }

	// RVA: 0x8A1C380 Offset: 0x8A1C380 VA: 0x8A1C380 Slot: 4
	public void GetPropertiesForNewContext(IConstructionCallMessage ctor) { }
}
