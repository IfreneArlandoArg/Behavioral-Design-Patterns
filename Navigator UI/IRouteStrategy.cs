using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Navigator_UI
{
    public interface IRouteStrategy
    {
        RouteDetails buildRoute(RouteDetails routeDetails);

        string ToString();
    }
}