using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LiquidityTradingClient.Containers.Motivation
{
    public partial class MottoPanel : UserControl
    {
        List<Image> _images = new List<Image>();
        int _index = -1;

        public MottoPanel()
        {
            InitializeComponent();
        }

        private void MottoPanel_Load(object sender, EventArgs e)
        {
            _images.Add(Properties.Resources._01_be_patience);
            _images.Add(Properties.Resources._02_be_consistent);
            _images.Add(Properties.Resources._03_think_ten_act_once);
            _images.Add(Properties.Resources._04_start_small);
            _images.Add(Properties.Resources._05_climb_not_jump);
            _images.Add(Properties.Resources._06_not_mine_off_limits);
            _images.Add(Properties.Resources._07_forget_luck);
            _images.Add(Properties.Resources._08_save_smart);
            _images.Add(Properties.Resources._09_keep_learning);
            _images.Add(Properties.Resources._10_never_give_up);

            timerSlide_Tick(sender, e);
        }

        public void EnableTimer(bool enabled)
        {
            timerSlide.Enabled = enabled;
            buttonPlay.Text = timerSlide.Enabled ? "◼" : "▶";
        }

        private void timerSlide_Tick(object sender, EventArgs e)
        {
            _index++;
            if (_index == _images.Count)
                _index = 0;

            ShowImage(_index);
        }

        private void ShowImage(int index)
        {
            pictureBoxMotto.Image = _images[index];

			pictureBoxMotto.SizeMode = PictureBoxSizeMode.CenterImage;
			timerSlide.Interval = 30000;
		}

        private void buttonPrev_Click(object sender, EventArgs e)
        {
            _index--;
            if (_index < 0)
                _index = _images.Count - 1;

            ShowImage(_index);
        }

        private void buttonPlay_Click(object sender, EventArgs e)
        {
            EnableTimer(!timerSlide.Enabled);
        }

        private void buttonNext_Click(object sender, EventArgs e)
        {
            _index++;
            if (_index == _images.Count)
                _index = 0;

            ShowImage(_index);
        }
    }
}
