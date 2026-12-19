// Dll : Assembly-CSharp.dll
// Namespace: 
public class ItemFunctionUIButtonData // TypeDefIndex: 419
{

	// Fields
	public string Icon; // 0x10
	public ItemFunctionUIButtonData.EItemFuncUIBtnType Type; // 0x18
	public EventDelegate.Callback Callback; // 0x20

	// Methods

	// RVA: 0x35282B4 Offset: 0x35282B4 VA: 0x35282B4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EItemFuncUIBtnType // TypeDefIndex: 418
{

	// Fields
	public int value__; // 0x0
	public const ItemFunctionUIButtonData.EItemFuncUIBtnType Normal = 0;
	public const ItemFunctionUIButtonData.EItemFuncUIBtnType Compound = 1;
}
