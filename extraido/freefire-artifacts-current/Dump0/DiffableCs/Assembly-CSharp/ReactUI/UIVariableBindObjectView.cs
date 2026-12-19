// Dll : Assembly-CSharp.dll
// Namespace: ReactUI
[AddComponentMenu("ReactUI/UI/Bind/Variable Bind ObjectView")]
public sealed class UIVariableBindObjectView : UIVariableBind // TypeDefIndex: 2512
{

	// Fields
	[VariableName]
	[SerializeField()]
	private string paramBinds; // 0x40
	private UIVariable m_bindVariable; // 0x48
	[SerializeField]
	public UIVariableBindObjectView.EViewID ViewTypeID; // 0x50
	private BaseItemView2 m_baseItemView2; // 0x58

	// Methods

	// RVA: 0x23259DC Offset: 0x23259DC VA: 0x23259DC Slot: 6
	protected override void BindVariables() { }

	// RVA: 0x2325C44 Offset: 0x2325C44 VA: 0x2325C44 Slot: 7
	protected override void UnbindVariables() { }

	// RVA: 0x2325E68 Offset: 0x2325E68 VA: 0x2325E68
	private void RefreshObjectView() { }

	// RVA: 0x2325FC8 Offset: 0x2325FC8 VA: 0x2325FC8
	private void OnVariableInit() { }

	// RVA: 0x2325E6C Offset: 0x2325E6C VA: 0x2325E6C
	private void RefreshObjectViewImpl() { }

	// RVA: 0x2325FCC Offset: 0x2325FCC VA: 0x2325FCC
	private void Awake() { }

	// RVA: 0x2326058 Offset: 0x2326058 VA: 0x2326058
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EViewID // TypeDefIndex: 2511
{

	// Fields
	public int value__; // 0x0
	public const UIVariableBindObjectView.EViewID BaseItemView2 = 1;
}
