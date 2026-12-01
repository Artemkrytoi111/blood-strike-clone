// Хитбокс: какая часть тела у этого коллайдера.
// Вешается на тело (Chest/Limbs) и на голову (Head) персонажа.
using BloodStrikeClone.Logic;
using UnityEngine;

namespace BloodStrikeClone.Weapons
{
    public class Hitbox : MonoBehaviour
    {
        public BodyPart bodyPart = BodyPart.Chest;
    }
}
