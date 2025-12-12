using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]

public class Booster : ScriptableObject
{
	#region properties
	public static Booster ActiveBooster { get; private set; }
	public int ID { get { return id; } private set { id = value; } }
	public int Count { get; private set; }
	public bool Use { get; private set; }
	public bool IsActive => (ActiveBooster && ID == ActiveBooster.ID);
	#endregion properties

	#region temp vars
	private string SaveKey => "booster_id_" + ID.ToString();
	[HideInInspector]
	[SerializeField]
	private int id = Int32.MinValue;
    #endregion temp vars

    #region events
    public Action<int> ChangeCountEvent; //count
	public Action<int> LoadEvent; // count
	public Action<Booster> ActivateEvent;
	public Action DeActivateEvent;
	public Action<Booster> ChangeUseEvent;
	#endregion events

	#region count
	public void AddCount(int count)
	{
		SetCount(count + Count);
	}

	public void SetCount(int count)
	{
		count = Mathf.Max(0, count);
		bool changed = (count != Count);
		Count = count;

		if (changed)
		{
			SaveCount();
			ChangeCountEvent?.Invoke(count);
		}
	}

	private void LoadCount()
	{
		Count = PlayerPrefs.GetInt(SaveKey, 0);
		LoadEvent?.Invoke(Count);
	}

	private void SaveCount()
	{
		PlayerPrefs.SetInt(SaveKey, Count);
	}

	public void LogCount()
	{
		Debug.Log(name + "; " + Count);
	}
	#endregion count

	internal void Enumerate(int id)
	{
		this.id = id;
		//name = (ObjectImage == null) ? "null" + "-" + id : ObjectImage.name + "; ID : " + id;
		LoadCount();
		Use = false;
	}

	

}
