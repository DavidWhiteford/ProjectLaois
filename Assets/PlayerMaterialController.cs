using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMaterialController : MonoBehaviour
{
    public void SetPlayerSwordMaterialBasedOnElementalEfftect(GlobalHelpers.ElementalEffects elementalEffects)
    {
        SpriteRenderer spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        if(spriteRenderer != null)
        {
            switch(elementalEffects)
            {
                case GlobalHelpers.ElementalEffects.None:
                    spriteRenderer.material = Assets.Instance.SpriteLitDefault2;
                    break;
                case GlobalHelpers.ElementalEffects.Fire:
                    spriteRenderer.material = Assets.Instance.fireSwordMat;
                    break;
                case GlobalHelpers.ElementalEffects.Stone:
                    spriteRenderer.material = Assets.Instance.stoneSwordMat;
                    break;
                case GlobalHelpers.ElementalEffects.Water:
                    spriteRenderer.material = Assets.Instance.waterSwordMat;
                    break;
                case GlobalHelpers.ElementalEffects.Air:
                    spriteRenderer.material = Assets.Instance.airSwordMat;
                    break;

            }
        }
    }
}
