// Dll : mscorlib.dll
// Namespace: Mono
internal static class RuntimeStructs // TypeDefIndex: 39845
{
}

// Dll : mscorlib.dll
// Namespace: 
internal struct RemoteClass // TypeDefIndex: 39841
{

	// Fields
	internal IntPtr default_vtable; // 0x0
	internal IntPtr xdomain_vtable; // 0x8
	internal RuntimeStructs.MonoClass* proxy_class; // 0x10
	internal IntPtr proxy_class_name; // 0x18
	internal uint interface_count; // 0x20
}

// Dll : mscorlib.dll
// Namespace: 
internal struct MonoClass // TypeDefIndex: 39842
{
}

// Dll : mscorlib.dll
// Namespace: 
internal struct GenericParamInfo // TypeDefIndex: 39843
{

	// Fields
	internal RuntimeStructs.MonoClass* pklass; // 0x0
	internal IntPtr name; // 0x8
	internal ushort flags; // 0x10
	internal uint token; // 0x14
	internal RuntimeStructs.MonoClass** constraints; // 0x18
}

// Dll : mscorlib.dll
// Namespace: 
internal struct GPtrArray // TypeDefIndex: 39844
{

	// Fields
	internal IntPtr* data; // 0x0
	internal int len; // 0x8
}
