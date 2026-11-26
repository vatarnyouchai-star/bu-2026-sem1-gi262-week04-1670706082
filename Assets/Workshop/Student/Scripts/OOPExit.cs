using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Solution
{

    public class OOPExit : Identity
    {
        public GameObject YouWin;
        public string ItemToOpen = "Key";
        public int ItemAmountToOpen = 2;
        // กำหนดชื่อไอเท็มและจำนวนที่ต้องการใช้ในการเปิดทางออก

        public override bool Hit()
        {
            // ตรวจสอบว่าผู้เล่นมีไอเท็มที่ต้องการหรือไม่
            bool isHasItemAmont = mapGenerator.player.inventory.HasItem(ItemToOpen, ItemAmountToOpen);
            if (isHasItemAmont)
            {
                YouWin.SetActive(true);
                Debug.Log("You win");
                return true;
            }
            else
            {
                Debug.Log("Nedd" + ItemToOpen + "" + ItemAmountToOpen + " To Open");
                return false;
            }
        }
    }
}