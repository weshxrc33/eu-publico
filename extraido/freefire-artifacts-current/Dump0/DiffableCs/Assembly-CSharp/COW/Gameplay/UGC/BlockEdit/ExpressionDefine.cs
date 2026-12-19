// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class ExpressionDefine // TypeDefIndex: 33689
{

	// Fields
	private static Regex TokenReg; // 0x0
	private readonly Stack<string> ExpressionStack; // 0x10
	private string[] ExpressionTokens; // 0x18
	private bool AssignToReturnType; // 0x20
	private int AssignToValueByIndex; // 0x24
	private string SourceExpression; // 0x28

	// Methods

	// RVA: 0x5A22F28 Offset: 0x5A22F28 VA: 0x5A22F28
	public bool FromExpression(string source, int valueCount) { }

	// RVA: 0x5A23308 Offset: 0x5A23308 VA: 0x5A23308
	public void Execute(BlockData blockData) { }

	// RVA: 0x5A23700 Offset: 0x5A23700 VA: 0x5A23700
	private string CalculateExpression(BlockData blockData) { }

	// RVA: 0x5A23840 Offset: 0x5A23840 VA: 0x5A23840
	private bool CalculateToken(Stack<string> stack, string token, BlockData blockData, ref int valueIndex) { }

	// RVA: 0x5A22E94 Offset: 0x5A22E94 VA: 0x5A22E94
	public void .ctor() { }

	// RVA: 0x5A240E8 Offset: 0x5A240E8 VA: 0x5A240E8
	private static void .cctor() { }
}
