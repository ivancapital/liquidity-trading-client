using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;

namespace LiquidityTradingClient.Helpers
{
    public enum SoundType
    {
        NONE = 0,
        PRICE_ALERT,
        TRADE_ALERT,
        NOTIFICATION
    }

    public class SoundHelper
    {
        static SoundPlayer _player = new SoundPlayer();

        public static void PlayAlertSound(SoundType type)
        {
            switch (type)
            {
                case SoundType.PRICE_ALERT:
                    Play("./Resources/alert1.wav");
                    break;
                case SoundType.TRADE_ALERT:
                    Play("./Resources/alert2.wav");
                    break;
                case SoundType.NOTIFICATION:
                    SystemSounds.Hand.Play();
                    break;
            }
        }

        private static void Play(string file)
        {
            _player.Stop();
            _player.SoundLocation = file;
            _player.Play();
        }
    }
}
