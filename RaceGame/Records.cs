using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Race
{
    public partial class Records : Form
    {
        public Records()
        {
            InitializeComponent();
        }

        private void Records_Load(object sender, EventArgs e)
        {
            var data = UserResults.GetUserResults();
            foreach (var item in data)
            {
                resultsdataGridView.Rows.Add(item.Name, item.Score, item.Coins, item.lastTime);
            }
        }
    }
}
