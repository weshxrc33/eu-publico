// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ResUpdateDelManager : TSingleton<ResUpdateDelManager> // TypeDefIndex: 32113
{

	// Fields
	private Queue<ResVersionInfo.FileInfo> m_DelFileQueue; // 0x10
	private List<ResVersionInfo.FileInfo> m_TempFileTrans; // 0x18
	private bool m_CanDel; // 0x20

	// Methods

	// RVA: 0x5526018 Offset: 0x5526018 VA: 0x5526018
	public void InitNeedDelFileGradual(List<ResVersionInfo.FileInfo> needGradualDelFiles) { }

	// RVA: 0x55261D4 Offset: 0x55261D4 VA: 0x55261D4
	public void PauseDel(bool del) { }

	// RVA: 0x5526238 Offset: 0x5526238 VA: 0x5526238
	public void UpdateDel() { }

	// RVA: 0x552647C Offset: 0x552647C VA: 0x552647C
	public void .ctor() { }
}
