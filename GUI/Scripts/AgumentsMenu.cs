using Godot;
using System;
using System.Numerics;

//TODO: TWEEK TWEEN ANIMATION


public partial class AgumentsMenu : Control
{

         private ButtonGroup BtnGroup;
         private Tween SelectedTween;
         private Tween DeselectedTween;

    public override void _Ready()
    {        
        
        BtnGroup = GetNode<TextureButton>("Reptile").ButtonGroup;
        var BtnGroupList = BtnGroup.GetButtons();

        foreach (TextureButton btn in BtnGroupList)
        {
            btn.Toggled += (pressed) => OnBtnGroupToggled(pressed, btn);
            btn.Pressed += () => OnBtnGroupPressed(btn);
        }

    }

//Toggle Fnc for tweens!
    private void OnBtnGroupToggled(bool pressed, TextureButton btn)
    {
        GD.Print("Btn from group toggled; "+ pressed +", "+btn);
        btn.Disabled = true;

        if(pressed)
        {
            SelectedBtnTween(btn);
        }
        else
        {
            DeselectedBtnTween(btn);
        }

        btn.Disabled = false;

    }
//What I need:

// - Animate SelectedBtn to go back
// - Animate new selected btn forward
// - Have btn be the new SelectedBtn
    private void OnBtnGroupPressed(TextureButton btn)
    {
        GD.Print("Btn from group pressed; "+btn);
    }
    
    private void SelectedBtnTween(TextureButton btn)
    {
        SelectedTween = btn.CreateTween();
        SelectedTween.TweenProperty(btn,"position:x", btn.Position.X - 120.0f, 0.3f);
        SelectedTween.TweenProperty(btn,"position:x", btn.Position.X +30.0f, 0.1f);
        SelectedTween.TweenProperty(btn,"position:x", btn.Position.X -10.0f, 0.1f);


        SelectedTween.Play();
    }

    private void DeselectedBtnTween(TextureButton btn)
    {
        DeselectedTween = btn.CreateTween();
        DeselectedTween.TweenProperty(btn,"position:x", btn.Position.X + 10.0f, 0.1f);
        DeselectedTween.TweenProperty(btn,"position:x", btn.Position.X -30.0f, 0.1f);
        DeselectedTween.TweenProperty(btn,"position:x", btn.Position.X + 10.0f, 0.3f);
        DeselectedTween.Play();
    }


}
