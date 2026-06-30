using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Navigator_UI
{
    public class RoadStrategy : IRouteStrategy
    {
        public RouteDetails buildRoute(RouteDetails routeDetails)
        {
            routeDetails.State = RouteState.Calculating;
            routeDetails.RouteStrategy = this.ToString();
            routeDetails.TimeEstimation = TimeSpan.FromHours(1.2);
            routeDetails.State = RouteState.Ready;

            //we can also implement failure sample here..in if statement...

            return routeDetails;
        }
        public override string ToString()
        {
            return "Road Strategy";
        }
    }
    
}