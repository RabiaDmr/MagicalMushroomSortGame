using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class GameObjectsSet : BaseScriptable
{
    [SerializeField]
    private List<OrderData> orderDatas = new(); // flag for disabled gridcell

    public List<OrderData> OrderDatas => orderDatas;

    [SerializeField]
    private List<Booster> boosterObjects;

    public IList<Booster> BoosterObjects { get { if (!enumerated) Enumerate(); return boosterObjects.AsReadOnly(); } }


    [SerializeField]
    private List<Feature> featureObjects= new(); // flag for disabled gridcell

    public List<Feature> FeatureObjects => featureObjects;

    private bool enumerated = false;


    private void Enumerate()
    {
        if (enumerated) return;
        int startIndex = 0;

        foreach (var item in boosterObjects)
        {
            item.Enumerate(startIndex++);
        }
        enumerated = true;
    }



}
