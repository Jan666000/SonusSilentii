using UnityEngine;

public class TemporaryObject : MonoBehaviour
{
    SaveManager saveManager;
    [SerializeField] private int maximumFight = 13;

    private void Awake()
    {
        saveManager = GameObject.Find("SaveManager").GetComponent<SaveManager>();
    }

    private void Start()
    {
        if(saveManager.GetFightStatus(maximumFight) == 1) 
        {
            Destroy(this.gameObject);
        }
    }
}
