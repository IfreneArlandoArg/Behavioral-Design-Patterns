using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Navigator_UI
{
    public class WalkingStrategy : IRouteStrategy
    {

        public RouteDetails buildRoute(RouteDetails routeDetails)
        {
            routeDetails.State = RouteState.Calculating;
            routeDetails.RouteStrategy = this.ToString();
            routeDetails.TimeEstimation = TimeSpan.FromHours(2.5);
            routeDetails.State = RouteState.Ready;
            
            //we can also implement failure sample here..in if statement...

            return routeDetails;
        }

        public override string ToString()
        {
            return "Walking Strategy";
        }
    }
}