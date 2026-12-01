using Godot;
using System;

public partial class Menu : Control
{

    private Godot.Collections.Array<Godot.BaseButton> BtnGroup;
//TEMP (Until I figure out how to get all of this into an array)
    public Guid jobState;
    public Guid clueState;
    public Guid augmentState;
    public Guid settingsState;
    
	public GlobalStateRegistry globalStateRegistry { get; set; }

    private Control selectedTab;
    public override void _Ready()
    {

        globalStateRegistry = GlobalStateRegistry.instance;

        BtnGroup = GetNode<Button>("MenuBar/Panel/MarginContainer/HBoxContainer/JobsBtn").ButtonGroup.GetButtons();


        jobState = GetNode<IStateParent>("MenuBar/Panel/MarginContainer/HBoxContainer/JobsBtn").id;
        clueState = GetNode<IStateParent>("/root/MenuBar/Panel/MarginContainer/HBoxContainer/CluesBtn").id;
        augmentState = GetNode<IStateParent>("/root/MenuBar/Panel/MarginContainer/HBoxContainer/AugmentsBtn").id;
        settingsState = GetNode<IStateParent>("/root/MenuBar/Panel/MarginContainer/HBoxContainer/SettingsBtn").id;

        GD.Print(jobState);

        //Connects function to signal in Godot
        var BackBtn = GetNode<Button>("MenuBar/Panel/BackBtn");

        BackBtn.Pressed += OnBackBtnPressed;
        foreach(Button btn in BtnGroup)
        {
            btn.Pressed += () => OnBtnGroupPressed(btn);
        }

    }

    private void OnBackBtnPressed()
    {
       MenuManager.Instance.CheckMenuState();
    }


    private void OnBtnGroupPressed(Button btn)
    {
        GD.Print("Btn Pressed: "+ btn.Name);
        Guid target = Guid.Empty;

        try
        {
            switch (btn.Name)
            {
                case "JobsBtn":
                    target = jobState;
                    break;
                case "CluesBtn":
                    target = clueState;
                    break;
                case "AugmentsBtn":
                    target = augmentState;
                    break;
                case "SettingsBtn":
                    target = settingsState;
                    break;
                default:
                    throw new Exception("Button name not recognized");  
            }//End of switch
            IStateParent parent = globalStateRegistry.stateParents[target];
        }//End of try
        catch(Exception e)
        {
            GD.PrintErr(e.Message);
        }//End of catch
        if (globalStateRegistry.stateParents.ContainsKey(target) &&
		    globalStateRegistry.stateParents[target] is IParentTriggerStateChange stateParent)
		{
            GD.Print("Triggering state change for " +btn.Name);
			stateParent.parentTriggerStateChange();
		}

    }

}
