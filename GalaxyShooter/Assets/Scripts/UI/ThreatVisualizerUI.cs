using UnityEngine;

public class ThreatVisualizerUI : UObject, IObserver
{
    [SerializeField] GameObject Canvas;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Subject.Instance?.AddObsever(this);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDestroy()
    {
        Subject.Instance?.RemoveObsever(this);
    }

    public void OnNotify(params object[] param)
    {
        ECommands cmd = (ECommands)param[0];
        if (cmd.Equals(ECommands.EC_THREAT))
        {
            GameObject Obj = (GameObject)param[2];
            if (Obj != null)
            {
                
            }
        }
    }
}
