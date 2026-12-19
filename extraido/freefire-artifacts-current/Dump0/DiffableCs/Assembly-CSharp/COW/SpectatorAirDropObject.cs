// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SpectatorAirDropObject : MonoBehaviour // TypeDefIndex: 31936
{

	// Fields
	private const uint AIRDROP_COLOR_ACTIVE = 285147322;
	private const uint AIRDROP_COLOR_DISACTIVE = 285190055;
	public UISprite AirDropSprite; // 0x20
	public UILabel IndexLadel; // 0x28
	public UIButton GotoBtn; // 0x30
	private Vector3 m_Pos; // 0x38
	private int m_Index; // 0x44
	private bool m_IsActive; // 0x48

	// Properties
	public bool Active { get; set; }
	public Vector3 Scale { get; set; }
	public Vector3 Position { get; set; }

	// Methods

	// RVA: 0x548A5C0 Offset: 0x548A5C0 VA: 0x548A5C0
	public void set_Active(bool value) { }

	// RVA: 0x548A6EC Offset: 0x548A6EC VA: 0x548A6EC
	public bool get_Active() { }

	// RVA: 0x548A74C Offset: 0x548A74C VA: 0x548A74C
	public void set_Scale(Vector3 value) { }

	// RVA: 0x548A7F8 Offset: 0x548A7F8 VA: 0x548A7F8
	public Vector3 get_Scale() { }

	// RVA: 0x548A868 Offset: 0x548A868 VA: 0x548A868
	public void set_Position(Vector3 value) { }

	// RVA: 0x548A914 Offset: 0x548A914 VA: 0x548A914
	public Vector3 get_Position() { }

	// RVA: 0x548A984 Offset: 0x548A984 VA: 0x548A984
	public void SetIndex(int index) { }

	// RVA: 0x548AAA4 Offset: 0x548AAA4 VA: 0x548AAA4
	public void SetPostion(Vector3 pos) { }

	// RVA: 0x548ABD8 Offset: 0x548ABD8 VA: 0x548ABD8
	private void OnGotoClick() { }

	// RVA: 0x548AD48 Offset: 0x548AD48 VA: 0x548AD48
	public void .ctor() { }
}
