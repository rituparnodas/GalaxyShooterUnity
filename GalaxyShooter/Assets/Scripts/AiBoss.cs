using UnityEngine;

public class AiBoss : SpaceShip
{
    [Space(25)]
    public float ForwardInput;
    public float SideInput;
    public float PitchInput;
    public float RollInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    public override void Update()  
    {
        Debug.Log("Child");
        base.Update();

        MoveForward(ForwardInput);
        MoveSide(SideInput);
        MoveUpInput(RollInput);
        MoveRightInput(PitchInput);
    }
}
