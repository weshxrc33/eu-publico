// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class AIWarningRegionTool // TypeDefIndex: 38598
{

	// Methods

	// RVA: -1 Offset: -1
	public static IAIWarningRegion CreateWarningRegion<T0, T>(ResourceID regionResID, Vector3 Pos, Quaternion Rot, T initParam) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x786085C Offset: 0x786085C VA: 0x786085C
	|-AIWarningRegionTool.CreateWarningRegion<object, object>
	|
	|-RVA: 0x7860A58 Offset: 0x7860A58 VA: 0x7860A58
	|-AIWarningRegionTool.CreateWarningRegion<object, __Il2CppFullySharedGenericType>
	*/

	// RVA: 0x70E114C Offset: 0x70E114C VA: 0x70E114C
	public static IAIWarningRegion CreateCircleRegion(ResourceID regionResID, Vector3 Pos, Quaternion Rot, float radius) { }

	// RVA: 0x70E1234 Offset: 0x70E1234 VA: 0x70E1234
	public static IAIWarningRegion CreateQuadRegion(ResourceID regionResID, Vector3 Pos, Quaternion Rot, float width, float height, float length) { }

	// RVA: 0x70E1324 Offset: 0x70E1324 VA: 0x70E1324
	public void .ctor() { }
}
