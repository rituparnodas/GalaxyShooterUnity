using UnityEngine;

public interface IObserver
{
    public void OnNotify(params object[] param);
}
