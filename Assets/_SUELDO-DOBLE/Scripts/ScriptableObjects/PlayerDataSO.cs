using System;
using UnityEngine;

/*
[Serializable]
public class PlayerHitData
{
    public HitData hitOnGround;
    public HitData hitOnTrampolin;
    public HitData hitOnBalcon;
    public HitData hitOnTecho;
    public HitData hitOnParedSolida;
}
*/

[CreateAssetMenu(fileName = "PlayerDataSO", menuName = "Scriptable Objects/PlayerDataSO")]
public class PlayerDataSO : ScriptableObject
{
    public float velocidadRompeLosa = 25f;

    //[Header("configuracion de cambio de velocidad")]
    //public PlayerHitData playerOnHitData;

    [Header("Dinamita")]
    public DinamitaData dinamitaData;

}
