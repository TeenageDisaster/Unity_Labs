using UnityEngine;

public class PrototypeClonedMarker : MonoBehaviour
{
    public string prototypeLabel;
    public int health;
    public float attackPower;

    public void ApplyCloneModification(Color color, Vector3 scaleMultiplier, int bonusHp)
    {
        health += bonusHp;
        transform.localScale = Vector3.Scale(transform.localScale, scaleMultiplier);

        var rendererComp = GetComponent<Renderer>();
        if (rendererComp != null)
            rendererComp.material.color = color;
    }
}