using UnityEngine;

public class InheritPractice : MonoBehaviour
{
    [ContextMenu("상속 실습")]
    void UseItems()
    {
        Item stone = new Item();
        stone.name = "돌";

        Potion redPotion = new Potion();
        redPotion.name = "빨간 물약";
        redPotion.heal = 30;

        stone.Use();
        redPotion.Use();
    }
}