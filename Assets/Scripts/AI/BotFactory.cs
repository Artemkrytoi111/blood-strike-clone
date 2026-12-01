// Фабрика ботов: строит бота из примитивов, без префабов.
// Структура: корень (CharacterController) + Body (капсула, хитбокс груди)
// + Head (сфера, хитбокс головы). Фаза 2 заменит визуал на FBX Ethan.
using BloodStrikeClone.Player;
using BloodStrikeClone.Weapons;
using UnityEngine;

namespace BloodStrikeClone.AI
{
    public static class BotFactory
    {
        public static GameObject BuildBot(string name, Vector3 spawn, Transform target, WeaponData weaponData)
        {
            GameObject bot = new GameObject(name);
            bot.tag = "Bot";
            bot.transform.position = spawn;

            CharacterController controller = bot.AddComponent<CharacterController>();
            controller.radius = 0.4f;
            controller.height = 1.8f;
            controller.center = new Vector3(0f, 0.9f, 0f);

            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body";
            body.transform.SetParent(bot.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            body.transform.localScale = new Vector3(0.8f, 0.9f, 0.8f);
            body.AddComponent<Hitbox>().bodyPart = Logic.BodyPart.Chest;

            GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Head";
            head.transform.SetParent(bot.transform, false);
            head.transform.localPosition = new Vector3(0f, 1.65f, 0f);
            head.transform.localScale = Vector3.one * 0.35f;
            head.AddComponent<Hitbox>().bodyPart = Logic.BodyPart.Head;

            bot.AddComponent<HealthController>();
            bot.AddComponent<ArmorController>();

            BotController botController = bot.AddComponent<BotController>();
            botController.Initialize(target, weaponData);
            bot.AddComponent<BotBrain>();

            return bot;
        }
    }
}
