// Dll : mscorlib.dll
// Namespace: System.Reflection
public abstract class ReflectionContext // TypeDefIndex: 41028
{

	// Methods

	// RVA: 0x8A6F378 Offset: 0x8A6F378 VA: 0x8A6F378
	protected void .ctor() { }

	//  Slot: 4
	public abstract Assembly MapAssembly(Assembly assembly);

	//  Slot: 5
	public abstract TypeInfo MapType(TypeInfo type);

	// RVA: 0x8A6F380 Offset: 0x8A6F380 VA: 0x8A6F380 Slot: 6
	public virtual TypeInfo GetTypeForObject(object value) { }
}
