using Godot;
using System;
using System.Collections.Generic;

public partial class JobsTabBtn : Button, IStateParent, IParentTriggerStateChange
{
        public Guid id { get; } =  Guid.NewGuid();// unique guid for Global Registry
	    public IState activeState { get; set; } = null;
	    [Export]
	    public Godot.Collections.Array<IState> states { get; set; }// list that holds all states
	    public Dictionary<string, IState> stateNameMap { get; set; }// used for O(1) access
	
	    public GlobalStateRegistry globalStateRegistry { get; set; }

    public override void _Ready()
    {
       stateNameMap = new Dictionary<string, IState>();
        
        globalStateRegistry = GlobalStateRegistry.instance;
        globalStateRegistry.stateParents.Add(this.id, this);

        foreach(IState state in states)
        {
            state.node = this;
            //GD.Print(state.name);
            try
            {
                stateNameMap.Add(state.name, state);
            }
            catch(Exception e)
            {
                GD.PrintErr(e.Message);
            }
        }//End of foreach

        activeState = stateNameMap["closeTab"];
        activeState.Enter();
    }//End of _Ready


     public override void _Process(double delta)
    {
        
    }//End of _Process
    public void switch_state(string stateName)
    {
        GD.Print("Switching state to:" +stateName);
        activeState = stateNameMap[stateName];
        activeState.Enter();
    }//End of switch_state

    public void parentTriggerStateChange()
    {
        GD.Print("Parent Trigger State Change Called");
        if(activeState is IState.IOptionalTriggerStateChange stateChange)
        {
            stateChange.triggerStateChange();
        }//End of if
    }//End of parentTriggerStateChange

}
