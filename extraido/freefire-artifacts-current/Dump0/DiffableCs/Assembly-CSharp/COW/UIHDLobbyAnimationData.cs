// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class UIHDLobbyAnimationData // TypeDefIndex: 16857
{

	// Fields
	public static string m_CurrentAnimationName; // 0x0
	private static Dictionary<string, Dictionary<int, int>> m_AnimationIndexData; // 0x8
	private static Dictionary<string, List<UIHDLobbyAnimationData.AnimationData>> m_AnimationData; // 0x10
	private static float m_ScreenRate; // 0x18
	private static int m_LastIndex; // 0x1C
	private static bool m_hasInited; // 0x20
	private static ResourceID[] m_ResourceData; // 0x28
	private static string[] m_AnimationNames; // 0x30

	// Methods

	// RVA: 0x1F6FFA0 Offset: 0x1F6FFA0 VA: 0x1F6FFA0
	public static void InitData() { }

	// RVA: 0x1F701F4 Offset: 0x1F701F4 VA: 0x1F701F4
	private static bool InitDataWithSingleFile(ResourceID resourceID, string name) { }

	// RVA: 0x1F70824 Offset: 0x1F70824 VA: 0x1F70824
	public static UIHDLobbyAnimationData.AnimationData GetData(float rate) { }

	// RVA: 0x1F70DB4 Offset: 0x1F70DB4 VA: 0x1F70DB4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AnimationData // TypeDefIndex: 16856
{

	// Fields
	public int m_Frame; // 0x10
	public double m_Speed; // 0x18
	public double m_PositionX; // 0x20

	// Methods

	// RVA: 0x1F70DAC Offset: 0x1F70DAC VA: 0x1F70DAC
	public void .ctor() { }
}
