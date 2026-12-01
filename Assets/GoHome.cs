using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoHome : GAction
{
    public override bool PrePerform()
    {
        GameObject home = GameObject.FindWithTag("Home");
        if (home == null)
            return false;

        target = home;
        return true;
    }

    public override bool PostPerform()
    {
        GWorld.Instance.GetWorld().ModifyState("isHome", 1);
        Destroy(this.gameObject);
        return true;
    }
}