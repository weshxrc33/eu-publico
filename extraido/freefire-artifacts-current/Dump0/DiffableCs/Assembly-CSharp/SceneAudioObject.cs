// Dll : Assembly-CSharp.dll
// Namespace: 
public class SceneAudioObject : MonoBehaviour // TypeDefIndex: 43
{

	// Fields
	[SerializeField]
	private string m_ResourceID; // 0x20

	// Methods

	// RVA: 0x153EFDC Offset: 0x153EFDC VA: 0x153EFDC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EMultiPositionType // TypeDefIndex: 41
{

	// Fields
	public int value__; // 0x0
	public const SceneAudioObject.EMultiPositionType Simple_Mode = 0;
	public const SceneAudioObject.EMultiPositionType Large_Mode = 1;
	public const SceneAudioObject.EMultiPositionType MultiPosition_Mode = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EAttenuationSphere // TypeDefIndex: 42
{

	// Fields
	public int value__; // 0x0
	public const SceneAudioObject.EAttenuationSphere Dont_Show = 0;
	public const SceneAudioObject.EAttenuationSphere Current_Event_Only = 1;
	public const SceneAudioObject.EAttenuationSphere All_Events = 2;
}
