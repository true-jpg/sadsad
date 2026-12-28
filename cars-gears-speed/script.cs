using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Mod
{
    public class Mod
    {
        public static void Main()
        {
            if (UnityEngine.Object.FindObjectOfType<CarGearController>() == null)
            {
                GameObject go = new GameObject("CarGearController");
                UnityEngine.Object.DontDestroyOnLoad(go);
                go.AddComponent<CarGearController>();
            }
        }
    }

    public class CarGearController : MonoBehaviour
    {
        public static float[] GearSpeeds = new float[] { 1200f, 2400f, 4800f, 9600f };
        public static int CurrentGear = 0;
        public static float GearStep = 600f;

        private readonly HashSet<CarBehaviour> cars = new HashSet<CarBehaviour>();
        private float scanTimer;

        private void Update()
        {
            float speed = Mathf.Max(1f, GearSpeeds[CurrentGear]);
            foreach (CarBehaviour car in cars)
            {
                if (car == null)
                {
                    continue;
                }
                float sign = car.MotorSpeed < 0f ? -1f : 1f;
                car.MotorSpeed = sign * speed;
            }
            scanTimer += Time.deltaTime;
            if (scanTimer >= 2f)
            {
                scanTimer = 0f;
                Scan();
            }
        }

        private void Scan()
        {
            CarBehaviour[] found = UnityEngine.Object.FindObjectsOfType<CarBehaviour>();
            for (int i = 0; i < found.Length; i++)
            {
                CarBehaviour car = found[i];
                if (!cars.Contains(car) && car.Phys != null)
                {
                    AddButtons(car);
                    cars.Add(car);
                }
            }
        }

        private void AddButtons(CarBehaviour car)
        {
            var buttons = car.Phys.ContextMenuOptions.Buttons;
            buttons.Add(new ContextMenuButton("carGearNext", delegate
            {
                return string.Format("Gear {0}: {1}", CurrentGear + 1, Mathf.Round(GearSpeeds[CurrentGear]));
            }, "Switch to the next gear", new UnityAction(NextGear)));
            buttons.Add(new ContextMenuButton("carGearSpeedUp", delegate
            {
                return string.Format("Gear speed + (now {0})", Mathf.Round(GearSpeeds[CurrentGear]));
            }, "Increase motor speed of the current gear", new UnityAction(SpeedUp)));
            buttons.Add(new ContextMenuButton("carGearSpeedDown", delegate
            {
                return string.Format("Gear speed - (now {0})", Mathf.Round(GearSpeeds[CurrentGear]));
            }, "Decrease motor speed of the current gear", new UnityAction(SpeedDown)));
        }

        private static void NextGear()
        {
            CurrentGear = (CurrentGear + 1) % GearSpeeds.Length;
        }

        private static void SpeedUp()
        {
            GearSpeeds[CurrentGear] += GearStep;
        }

        private static void SpeedDown()
        {
            GearSpeeds[CurrentGear] = Mathf.Max(100f, GearSpeeds[CurrentGear] - GearStep);
        }
    }
}
