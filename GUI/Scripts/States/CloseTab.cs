using Godot;
using System;

public partial class CloseTab : IState, IState.IOptionalTriggerStateChange
{
    public override void _Ready()
    {
        this.Name = "closeTab";
    }//End of _Ready

    public override void Enter()
    {
        GD.Print("State Enter; CloseTab");
    }//End of Enter

    public override void Exit()
    {
        
    }//End of Exit

    public override void Process()
    {
        
    }//End of Process

    public void triggerStateChange()
    {
        if(node is IStateParent stateParent)
        {
            base.switchState("openTab");
        }//End of if
    }//End of triggerStateChange

}
