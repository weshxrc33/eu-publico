// Dll : Assembly-CSharp.dll
// Namespace: ReactUI
[RequireComponent]
[AddComponentMenu("ReactUI/UI/Bind/Variable Bind RectTrans By Bool")]
public class UIVariableBindRectTransByBool : UIVariableBindBool // TypeDefIndex: 2516
{

	// Fields
	private RectTransform rectTrans; // 0x58
	[SerializeField]
	private UIVariableBindRectTransByBool.RectTransModeEnum transMode; // 0x60
	[SerializeField]
	private Vector3 trueValue; // 0x64
	[SerializeField]
	private Vector3 falseValue; // 0x70
	[SerializeField]
	private float duration; // 0x7C

	// Methods

	// RVA: 0x232793C Offset: 0x232793C VA: 0x232793C Slot: 10
	protected override void OnValueChanged() { }

	// RVA: 0x2327D74 Offset: 0x2327D74 VA: 0x2327D74
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum RectTransModeEnum // TypeDefIndex: 2515
{

	// Fields
	public int value__; // 0x0
	public const UIVariableBindRectTransByBool.RectTransModeEnum AnchorPos = 0;
	public const UIVariableBindRectTransByBool.RectTransModeEnum SizeDelta = 1;
	public const UIVariableBindRectTransByBool.RectTransModeEnum Rotate = 2;
	public const UIVariableBindRectTransByBool.RectTransModeEnum Scale = 3;
	public const UIVariableBindRectTransByBool.RectTransModeEnum Pivot = 4;
	public const UIVariableBindRectTransByBool.RectTransModeEnum OffsetMin = 5;
	public const UIVariableBindRectTransByBool.RectTransModeEnum OffsetMax = 6;
}
