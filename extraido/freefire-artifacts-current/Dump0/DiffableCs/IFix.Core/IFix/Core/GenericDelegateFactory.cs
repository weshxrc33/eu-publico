// Dll : IFix.Core.dll
// Namespace: IFix.Core
internal class GenericDelegateFactory // TypeDefIndex: 43927
{

	// Fields
	private static MethodInfo[] genericAction; // 0x0
	private static MethodInfo[] genericFunc; // 0x8
	private static Dictionary<Type, Func<GenericDelegate, Delegate>> genericDelegateCreatorCache; // 0x10
	[CompilerGenerated]
	private static Func<MethodInfo, bool> <>f__am$cache0; // 0x18
	[CompilerGenerated]
	private static Func<MethodInfo, int> <>f__am$cache1; // 0x20
	[CompilerGenerated]
	private static Func<MethodInfo, bool> <>f__am$cache2; // 0x28
	[CompilerGenerated]
	private static Func<MethodInfo, int> <>f__am$cache3; // 0x30
	[CompilerGenerated]
	private static Func<ParameterInfo, bool> <>f__am$cache4; // 0x38
	[CompilerGenerated]
	private static Func<GenericDelegate, Delegate> <>f__am$cache5; // 0x40
	[CompilerGenerated]
	private static Func<ParameterInfo, Type> <>f__am$cache6; // 0x48

	// Methods

	// RVA: 0x87E97A4 Offset: 0x87E97A4 VA: 0x87E97A4
	private static void PreventStripping(object obj) { }

	// RVA: 0x87E9B00 Offset: 0x87E9B00 VA: 0x87E9B00
	internal static Delegate Create(Type delegateType, VirtualMachine virtualMachine, int methodId, object anonObj) { }

	// RVA: 0x87EA7C8 Offset: 0x87EA7C8 VA: 0x87EA7C8
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x87EA884 Offset: 0x87EA884 VA: 0x87EA884
	private static bool <Create>m__0(MethodInfo m) { }

	[CompilerGenerated]
	// RVA: 0x87EA8F4 Offset: 0x87EA8F4 VA: 0x87EA8F4
	private static int <Create>m__1(MethodInfo m) { }

	[CompilerGenerated]
	// RVA: 0x87EA940 Offset: 0x87EA940 VA: 0x87EA940
	private static bool <Create>m__2(MethodInfo m) { }

	[CompilerGenerated]
	// RVA: 0x87EA9B0 Offset: 0x87EA9B0 VA: 0x87EA9B0
	private static int <Create>m__3(MethodInfo m) { }

	[CompilerGenerated]
	// RVA: 0x87EA9FC Offset: 0x87EA9FC VA: 0x87EA9FC
	private static bool <Create>m__4(ParameterInfo p) { }

	[CompilerGenerated]
	// RVA: 0x87EAA80 Offset: 0x87EAA80 VA: 0x87EAA80
	private static Delegate <Create>m__5(GenericDelegate x) { }

	[CompilerGenerated]
	// RVA: 0x87EAA88 Offset: 0x87EAA88 VA: 0x87EAA88
	private static Type <Create>m__6(ParameterInfo pinfo) { }
}

// Dll : IFix.Core.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Create>c__AnonStorey0 // TypeDefIndex: 43924
{

	// Fields
	internal Type delegateType; // 0x10

	// Methods

	// RVA: 0x87EA7B0 Offset: 0x87EA7B0 VA: 0x87EA7B0
	public void .ctor() { }
}

// Dll : IFix.Core.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Create>c__AnonStorey1 // TypeDefIndex: 43925
{

	// Fields
	internal MethodInfo methodInfo; // 0x10
	internal GenericDelegateFactory.<Create>c__AnonStorey0 <>f__ref$0; // 0x18

	// Methods

	// RVA: 0x87EA7B8 Offset: 0x87EA7B8 VA: 0x87EA7B8
	public void .ctor() { }

	// RVA: 0x87EAAC8 Offset: 0x87EAAC8 VA: 0x87EAAC8
	internal Delegate <>m__0(GenericDelegate o) { }
}

// Dll : IFix.Core.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Create>c__AnonStorey2 // TypeDefIndex: 43926
{

	// Fields
	internal MethodInfo methodInfo; // 0x10
	internal GenericDelegateFactory.<Create>c__AnonStorey0 <>f__ref$0; // 0x18

	// Methods

	// RVA: 0x87EA7C0 Offset: 0x87EA7C0 VA: 0x87EA7C0
	public void .ctor() { }

	// RVA: 0x87EAAF0 Offset: 0x87EAAF0 VA: 0x87EAAF0
	internal Delegate <>m__0(GenericDelegate o) { }
}
