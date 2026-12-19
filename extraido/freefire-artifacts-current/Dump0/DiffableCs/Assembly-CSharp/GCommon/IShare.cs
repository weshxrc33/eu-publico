// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public interface IShare // TypeDefIndex: 39319
{

	// Methods

	//  Slot: 0
	public abstract void BeforeScreenshot();

	//  Slot: 1
	public abstract void AfterScreenshot();

	//  Slot: 2
	public abstract void BeforeSharePreview();

	//  Slot: 3
	public abstract void AfterSharePreview();

	//  Slot: 4
	public abstract void OnShare(bool success, int platform);

	//  Slot: 5
	public abstract void OnSaveSharePhoto(bool success);

	//  Slot: 6
	public abstract void OnCopyShareLink(bool success);
}
