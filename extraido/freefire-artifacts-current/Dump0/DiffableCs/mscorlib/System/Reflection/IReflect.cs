// Dll : mscorlib.dll
// Namespace: System.Reflection
public interface IReflect // TypeDefIndex: 41001
{

	// Properties
	public abstract Type UnderlyingSystemType { get; }

	// Methods

	//  Slot: 0
	public abstract MethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers);

	//  Slot: 1
	public abstract MethodInfo GetMethod(string name, BindingFlags bindingAttr);

	//  Slot: 2
	public abstract MethodInfo[] GetMethods(BindingFlags bindingAttr);

	//  Slot: 3
	public abstract FieldInfo GetField(string name, BindingFlags bindingAttr);

	//  Slot: 4
	public abstract FieldInfo[] GetFields(BindingFlags bindingAttr);

	//  Slot: 5
	public abstract PropertyInfo GetProperty(string name, BindingFlags bindingAttr);

	//  Slot: 6
	public abstract PropertyInfo GetProperty(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers);

	//  Slot: 7
	public abstract PropertyInfo[] GetProperties(BindingFlags bindingAttr);

	//  Slot: 8
	public abstract MemberInfo[] GetMember(string name, BindingFlags bindingAttr);

	//  Slot: 9
	public abstract MemberInfo[] GetMembers(BindingFlags bindingAttr);

	//  Slot: 10
	public abstract object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters);

	//  Slot: 11
	public abstract Type get_UnderlyingSystemType();
}
