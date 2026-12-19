// Dll : Assembly-CSharp.dll
// Namespace: GCommon
internal class UGCInputSystemActionHandler // TypeDefIndex: 38796
{

	// Fields
	public static HashSet<string> BlockedKey; // 0x0
	private Dictionary<uint, List<UGCInputSystemActionHandler.KeyInfo>> m_Action2KeyStateMapping; // 0x10
	private HashSet<uint> m_ActionOverride; // 0x18
	private HashSet<string> m_KeyOverride; // 0x20

	// Methods

	// RVA: 0x7154654 Offset: 0x7154654 VA: 0x7154654
	public void .ctor() { }

	// RVA: 0x7154F1C Offset: 0x7154F1C VA: 0x7154F1C
	public bool IsKeyOverride(string key) { }

	// RVA: 0x7154F80 Offset: 0x7154F80 VA: 0x7154F80
	public bool Update() { }

	// RVA: 0x71555F0 Offset: 0x71555F0 VA: 0x71555F0
	public bool IsButtonDown(string key, bool skipCheck = false) { }

	// RVA: 0x7155774 Offset: 0x7155774 VA: 0x7155774
	public bool IsButtonReleased(string key, bool skipCheck = false) { }

	// RVA: 0x71558D8 Offset: 0x71558D8 VA: 0x71558D8
	public bool IsButtonPressed(string key, bool skipCheck = false) { }

	// RVA: 0x7155A3C Offset: 0x7155A3C VA: 0x7155A3C
	public bool IsActionAcitve(CHHDNNGALJF action) { }

	// RVA: 0x7155CEC Offset: 0x7155CEC VA: 0x7155CEC
	public float GetActionAxisValue(CHHDNNGALJF action, Vector2 direction) { }

	// RVA: 0x7155F4C Offset: 0x7155F4C VA: 0x7155F4C
	private float GetAxisDirectionValue(string axisName, Vector2 direction) { }

	// RVA: 0x71560CC Offset: 0x71560CC VA: 0x71560CC
	public void OnDestroy() { }

	// RVA: 0x7156340 Offset: 0x7156340 VA: 0x7156340
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class KeyInfo // TypeDefIndex: 38795
{

	// Fields
	public string KeyCode; // 0x10
	public string CustomButton; // 0x18
	public MIPHKJKLMMB UGCKeyState; // 0x20

	// Methods

	// RVA: 0x7154D9C Offset: 0x7154D9C VA: 0x7154D9C
	public void .ctor(string keyCode, string customButton, MIPHKJKLMMB keyState) { }
}
