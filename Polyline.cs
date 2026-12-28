using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _20261228_AgregationDemo
{
    public class Polyline
    {
        private List<Point> _points;

        public int PointsCount
        {
            get
            { 
                return _points.Count;
            }
        }            

        public Polyline(Point p1, Point p2)
        {
            _points = new List<Point> { p1, p2 };
        }

        public void Add(Point p)
        {
            _points.Add(p);
        }

        public void Remove(int position)
        {
            _points.RemoveAt(position);
        }

        public void Update(int position, Point p)
        {
            // validate position
            if (position < 0 || position >= _points.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(position), 
                        "Position is out of range.");
            }

            _points[position] = p;
        }

        public bool Find(int x, int y)
        {
            bool result = false;

            for (int i = 0; i < _points.Count; i++)
            {
                if (_points[i].X == x && _points[i].Y == y)
                {
                    result = true;
                    break;
                }
            }

            return result;
        }

        public Point GetPoint(int position)
        {
            // validate position
            if (position < 0 || position >= _points.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(position),
                        "Position is out of range.");
            }

            return _points[position];
        }

        public Point this[int position]
        {
            get 
            { 
                return GetPoint(position); 
            }
        }
    }
}