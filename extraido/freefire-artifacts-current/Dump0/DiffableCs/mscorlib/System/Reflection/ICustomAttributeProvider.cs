// Dll : mscorlib.dll
// Namespace: System.Reflection
public interface ICustomAttributeProvider // TypeDefIndex: 41000
{

	// Methods

	//  Slot: 0
	public abstract object[] GetCustomAttributes(bool inherit);

	//  Slot: 1
	public abstract object[] GetCustomAttributes(Type attributeType, bool inherit);

	//  Slot: 2
	public abstract bool IsDefined(Type attributeType, bool inherit);
}
