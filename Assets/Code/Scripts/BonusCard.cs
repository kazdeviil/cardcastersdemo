using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/CardCastersBonusCard")]
public class BonusCard : ScriptableObject
{
    public string Name;
    public string Description;
    public string Icon; // string is only for the purposes of having a visual indicator since i dont have the original assets, replace with sprite
}
