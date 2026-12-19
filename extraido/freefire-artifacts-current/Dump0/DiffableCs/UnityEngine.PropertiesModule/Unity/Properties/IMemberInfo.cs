// Dll : UnityEngine.PropertiesModule.dll
// Namespace: Unity.Properties
internal interface IMemberInfo // TypeDefIndex: 44082
{

	// Properties
	public abstract string Name { get; }
	public abstract bool IsReadOnly { get; }
	public abstract Type ValueType { get; }

	// Methods

	//  Slot: 0
	public abstract string get_Name();

	//  Slot: 1
	public abstract bool get_IsReadOnly();

	//  Slot: 2
	public abstract Type get_ValueType();

	//  Slot: 3
	public abstract IEnumerable<Attribute> GetCustomAttributes();
}
