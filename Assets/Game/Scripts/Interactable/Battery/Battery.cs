using UnityEngine;

public class Battery : Item 
{
    public override void Pickup(PlayerCharacter player)
    {
        base.Pickup(player);
        player.Flashlight.RefillBatteryLevel();
    }
}
