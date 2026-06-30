using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Navigator_UI
{
    public class RouteDetails
    {
        public string StartingPoint { get; set; }
        public string Destination { get; set; }
        public RouteState State { get; set; }
        public TimeSpan TimeEstimation { get; set; }

        public string RouteStrategy { get; set; }

        public RouteDetails(string startingPoint, string destination)
        {
            StartingPoint = startingPoint;
            Destination = destination;
            State = RouteState.Pending;
            TimeEstimation = TimeSpan.Zero;
        }
    }

}