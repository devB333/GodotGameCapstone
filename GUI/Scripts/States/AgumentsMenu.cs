using Godot;
using System;
using System.Numerics;

//TODO: TWEEK TWEEN ANIMATION


public partial class AgumentsMenu : Control
{
         private Label AugName;
         private Tween SelectedTween;
         private Tween DeselectedTween;

        //TEMP ARRAY! (Once state machine is all done, replace this with referenceable data)
         private string[] AugNames =  new string[]{"Limbic Reception", "Reptile", "Occipital Reconnaissance", "Cognitive Reserve", "Synaptic Tension","Cerebral Database"};
    public override void _Ready()
    {        
        AugName = GetNode<Label>("AugName");
        
        var BtnGroupList = GetNode<TextureButton>("Rep").ButtonGroup.GetButtons();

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
            //TEMP CODE!
            var lableName = "";
            switch (btn.Name)
            {
                case "Lim":
                    lableName = AugNames[0];
                    break;
                case "Rep":
                    lableName = AugNames[1];
                    break;
                case "Occ":
                    lableName = AugNames[2];
                    break;
                case "Cog":
                    lableName = AugNames[3];
                    break;
                case "Syn":
                    lableName = AugNames[4];
                    break;
                case "Cer":
                    lableName = AugNames[5];
                    break;
                default:
                    break;
            }//End of Switch
            AugName.Text = lableName;
        }
        else
        {
            DeselectedBtnTween(btn);
            AugName.Text = "";
        }

        btn.Disabled = false;

    }
//What I need:

// - Animate SelectedBtn to go back
// - Animate new selected btn forward
// - Have btn be the new SelectedBtn
    private void OnBtnGroupPressed(TextureButton btn)
    {
        GD.Print("Btn from group pressed; "+btn.Name);
    }
    
    private void SelectedBtnTween(TextureButton btn)
    {
        SelectedTween = btn.CreateTween();
        SelectedTween.TweenProperty(btn,"position:x", btn.Position.X -70.0f, 0.07f);
        SelectedTween.SetEase(Tween.EaseType.InOut);



        SelectedTween.Play();
    }

    private void DeselectedBtnTween(TextureButton btn)
    {
        DeselectedTween = btn.CreateTween();
        DeselectedTween.TweenProperty(btn,"position:x", btn.Position.X +70.0f, 0.07f);
        DeselectedTween.SetEase(Tween.EaseType.InOut);

        DeselectedTween.Play();
    }


}
