using System;
using UnityEngine;

public class PositionOfLight : MonoBehaviour
{
    [SerializeField] Material lightMaterial;
    [SerializeField] Transform linternTransform;
    [SerializeField] Light linternLight;
    Vector3 offset = new Vector3(0,0,1);
    private void Update()
    {
        lightMaterial.SetVector("_LightLinternPosition", linternTransform.position + new Vector3(0,0,linternLight.range));
        lightMaterial.SetVector("_ForwardLinternPosition", linternTransform.forward);
    }
}
