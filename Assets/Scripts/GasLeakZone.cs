using UnityEngine;

public class GasLeakZone : MonoBehaviour
{
	public bool isLeaking;
	public BurnerController burner; 
	
	public void SetLeaking(bool leaking)
	{
		isLeaking = leaking;
	}
}
