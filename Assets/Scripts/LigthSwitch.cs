using UnityEngine;

public class LightSwitch : MonoBehaviour
{
    public Light targetLight;

    public void ToggleLight()
    {
        if (targetLight != null)
        {
            targetLight.enabled = !targetLight.enabled;
        }
    }
}