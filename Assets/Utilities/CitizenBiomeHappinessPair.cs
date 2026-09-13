using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CitizenBiomeHappinessPair
{
    [SerializeField] BiomeDataSO biomeSO;
    [SerializeField] float biomeHappiness;

    public BiomeDataSO BiomeSO => biomeSO;
    public float BiomeHappiness => biomeHappiness;
}
