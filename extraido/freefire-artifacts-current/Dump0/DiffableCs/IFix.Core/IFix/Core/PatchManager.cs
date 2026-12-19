// Dll : IFix.Core.dll
// Namespace: IFix.Core
public static class PatchManager // TypeDefIndex: 43913
{

	// Fields
	private static Dictionary<Assembly, Action> removers; // 0x0
	[CompilerGenerated]
	private static Func<ParameterInfo, Type> <>f__am$cache0; // 0x8

	// Methods

	// RVA: 0x87E1664 Offset: 0x87E1664 VA: 0x87E1664
	private static MethodBase readMethod(BinaryReader reader, Type[] externTypes) { }

	// RVA: 0x87E2404 Offset: 0x87E2404 VA: 0x87E2404
	private static int getMapId(List<Type> idMapArray, MethodBase method) { }

	// RVA: 0x87E2738 Offset: 0x87E2738 VA: 0x87E2738
	private static int[] readSlotInfo(BinaryReader reader, Dictionary<MethodInfo, int> itfMethodToId, Type[] externTypes, int maxId) { }

	// RVA: 0x87E2B18 Offset: 0x87E2B18 VA: 0x87E2B18
	public static VirtualMachine OptimizeLoadVerified(Func<string, bool> unitylog, Func<MethodBase, int> posindex, Stream envelopeStream, PatchSignatureVerifier verifySignature, bool checkNew = true) { }

	// RVA: 0x87E6C68 Offset: 0x87E6C68 VA: 0x87E6C68
	public static VirtualMachine OptimizeLoadVerifiedBase64(Func<string, bool> unitylog, Func<MethodBase, int> posindex, string base64Envelope, PatchSignatureVerifier verifySignature, bool checkNew = true) { }

	// RVA: 0x87E6E48 Offset: 0x87E6E48 VA: 0x87E6E48
	private static byte[] DecodeBase64Envelope(string base64Envelope) { }

	// RVA: 0x87E3594 Offset: 0x87E3594 VA: 0x87E3594
	public static VirtualMachine OptimizeLoad(Func<string, bool> unitylog, Func<MethodBase, int> posindex, Stream stream, bool checkNew = true) { }

	// RVA: 0x87E7078 Offset: 0x87E7078 VA: 0x87E7078
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x87E710C Offset: 0x87E710C VA: 0x87E710C
	private static Type <readMethod>m__0(ParameterInfo p) { }
}

// Dll : IFix.Core.dll
// Namespace: 
[CompilerGenerated]
private sealed class <readMethod>c__AnonStorey0 // TypeDefIndex: 43910
{

	// Fields
	internal Type[] genericArgInfos; // 0x10

	// Methods

	// RVA: 0x87E23FC Offset: 0x87E23FC VA: 0x87E23FC
	public void .ctor() { }

	// RVA: 0x87E714C Offset: 0x87E714C VA: 0x87E714C
	internal string <>m__0(Match m) { }
}

// Dll : IFix.Core.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OptimizeLoad>c__AnonStorey5 // TypeDefIndex: 43911
{

	// Fields
	internal List<IntPtr> nativePointers; // 0x10

	// Methods

	// RVA: 0x87E7000 Offset: 0x87E7000 VA: 0x87E7000
	public void .ctor() { }
}

// Dll : IFix.Core.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OptimizeLoad>c__AnonStorey6 // TypeDefIndex: 43912
{

	// Fields
	internal WrappersManager wrapperManager; // 0x10
	internal PatchManager.<OptimizeLoad>c__AnonStorey5 <>f__ref$5; // 0x18

	// Methods

	// RVA: 0x87E7008 Offset: 0x87E7008 VA: 0x87E7008
	public void .ctor() { }

	// RVA: 0x87E71CC Offset: 0x87E71CC VA: 0x87E71CC
	internal void <>m__0() { }

	// RVA: 0x87E72A8 Offset: 0x87E72A8 VA: 0x87E72A8
	internal void <>m__1() { }
}
