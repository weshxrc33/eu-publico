// Dll : Assembly-CSharp.dll
// Namespace: ReactUI
[AddComponentMenu("ReactUI/UI/Bind/Variable Bind PosOffset")]
public sealed class UIVariableBindOffset : UIVariableBindBool // TypeDefIndex: 2513
{

	// Fields
	[SerializeField]
	public Vector3 positionIfTrue; // 0x54
	[SerializeField]
	public Vector3 positionIfFalse; // 0x60
	[SerializeField]
	public bool enableSetPosition; // 0x6C

	// Methods

	// RVA: 0x23260F0 Offset: 0x23260F0 VA: 0x23260F0 Slot: 10
	protected override void OnValueChanged() { }

	// RVA: 0x2326258 Offset: 0x2326258 VA: 0x2326258
	public void .ctor() { }
}
