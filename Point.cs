using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _20261228_AgregationDemo
{
    public class Point
    {
        #region ---===###    DATA    ###===---

        private int _x;
        private int _y;

        #endregion

        #region PROPERTIES

        public int X
        {
            get
            {
                return _x;
            }
            set
            {
                if (value < 0)
                {
                    return;
                }

                _x = value;
            }
        }

        public int Y
        {
            get
            {
                return _y;
            }
            set
            {
                if (value < 0)
                {
                    return;
                }

                _y = value;
            }
        }


        #endregion

        #region  ---===###    CTORs    ###===---

        public Point(int x, int y)
        {
            _x = x;
            _y = y;
        }

        public Point() : this(0, 0)
        {
            //_x = 0;
            //_y = 0;
        }

        public Point(int coord) : this(coord, coord)
        {
            //_x = coord;
            //_y = coord;
        }

        #endregion

        #region ---===###    METHODS    ###===---


        #endregion
    }
}