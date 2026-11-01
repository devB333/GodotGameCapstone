using Godot;
using System;

public partial class Menu : Control
{

    public override void _Ready()
    {
        //Connects function to signal in Godot
        var btn = GetNode<Button>("ResumeBtn");
        var barMenu = GetNode<Control>("MenuBar");
        btn.Pressed += OnButtonPressed;

        if (Input.IsActionJustPressed("menu"))
        {
            OnButtonPressed();
        }
    }

    private void OnButtonPressed()
    {
       MenuManager.Instance.CheckMenuState();
    }

}
