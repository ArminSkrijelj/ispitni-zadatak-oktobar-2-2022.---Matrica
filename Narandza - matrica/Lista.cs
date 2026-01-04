using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace Narandza___matrica
{
    public class Lista
    {
        //public List<Narandza> narandze = new List<Narandza>();
        public Narandza[,] narandza { get; private set; }

        public Lista(int row, int col)
        {
            narandza = new Narandza[row, col];
        }

        public event Action<Narandza> NarandzaSePokvarila;

        public void Obavestenje_Pokvarena_Narandza(Narandza n)
        {
            if (n == null) return;
                NarandzaSePokvarila?.Invoke(n);
        }
    }
}
