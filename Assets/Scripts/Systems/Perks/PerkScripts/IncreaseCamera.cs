using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObject/Perks/IncreaseCameraView")]
public class IncreaseCamera : Perk
{
    public float addAmountToCameraIncrease;

    public override void Apply(PlayerInfo player, Building building = null)
    {
        player.GetComponentInChildren<CinemachineVirtualCamera>().m_Lens.OrthographicSize += addAmountToCameraIncrease;
    }
}
