using System;

namespace RemoteControlApp
{
    public interface IRemoteControl
    {
        void TurnOn();
        void TurnOff();
        void SetChannel(int channel);
    }

    public class Television : IRemoteControl
    {
        private bool isOn;
        private int currentChannel;

        public void TurnOn()
        {
            isOn = true;
            Console.WriteLine("Телевізор увімкнено.");
        }

        public void TurnOff()
        {
            isOn = false;
            Console.WriteLine("Телевізор вимкнено.");
        }

        public void SetChannel(int channel)
        {
            if (isOn)
            {
                currentChannel = channel;
                Console.WriteLine($"Телевізор: перемкнено на канал {currentChannel}.");
            }
            else
            {
                Console.WriteLine("Телевізор: неможливо перемкнути канал, пристрій вимкнено.");
            }
        }
    }

    public class Radio : IRemoteControl
    {
        private bool isOn;
        private int currentStation;

        public void TurnOn()
        {
            isOn = true;
            Console.WriteLine("Радіо увімкнено.");
        }

        public void TurnOff()
        {
            isOn = false;
            Console.WriteLine("Радіо вимкнено.");
        }

        public void SetChannel(int channel)
        {
            if (isOn)
            {
                currentStation = channel;
                Console.WriteLine($"Радіо: налаштовано на хвилю {currentStation}.");
            }
            else
            {
                Console.WriteLine("Радіо: неможливо змінити хвилю, пристрій вимкнено.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            IRemoteControl tv = new Television();
            tv.TurnOn();
            tv.SetChannel(5);
            tv.TurnOff();

            Console.WriteLine(new string('-', 40));

            IRemoteControl radio = new Radio();
            radio.SetChannel(101);
            radio.TurnOn();
            radio.SetChannel(101);
            radio.TurnOff();

            Console.ReadLine();
        }
    }
}