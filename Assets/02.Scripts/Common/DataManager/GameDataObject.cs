using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DataInfo;

[CreateAssetMenu(fileName = "GameDataSo", menuName = "Create GameData", order  = 0)]
public class GameDataObject : ScriptableObject
{
    public int killCount = 0;
    public float hp = 120f;
    public float damage = 25f;
    public float speed = 6f;
    public List<Item>equipItem = new List<Item>();

    
    
}
