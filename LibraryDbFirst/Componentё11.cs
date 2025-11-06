using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryDbFirst
{
    public partial class Componentё11 : Component
    {
        public Componentё11()
        {
            InitializeComponent();
        }

        public Componentё11(IContainer container)
        {
            container.Add(this);

            InitializeComponent();
        }
    }
}
