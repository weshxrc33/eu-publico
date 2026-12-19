// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class TransformerEventChecker // TypeDefIndex: 14493
{

	// Methods

	// RVA: 0x1637D0C Offset: 0x1637D0C VA: 0x1637D0C
	public static void CheckSkipRenameConsistency() { }

	// RVA: 0x1638260 Offset: 0x1638260 VA: 0x1638260
	private static int CountSkipRenameAttributes(Type type) { }

	// RVA: 0x1638854 Offset: 0x1638854 VA: 0x1638854
	private static bool HasSkipRenameAttribute(MethodInfo method) { }

	// RVA: 0x16383A4 Offset: 0x16383A4 VA: 0x16383A4
	public static void LogSkipRenameMethodDifferences() { }

	// RVA: 0x1638998 Offset: 0x1638998 VA: 0x1638998
	private static List<string> GetSkipRenameMethodNames(Type type) { }

	// RVA: 0x1638C1C Offset: 0x1638C1C VA: 0x1638C1C
	private static void FindMethodDifferences(List<string> transformerMethods, List<string> uiMaleAvatarMethods, List<string> onlyInTransformer, List<string> onlyInUIMaleAvatar) { }
}
