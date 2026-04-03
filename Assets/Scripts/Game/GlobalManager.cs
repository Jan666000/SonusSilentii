using UnityEngine;

public class GlobalManager : MonoBehaviour
{
    public static GlobalManager instance;
    private void Awake()
    {
        //Make sure there is only one global manager so no weird bugs
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
    }
}
