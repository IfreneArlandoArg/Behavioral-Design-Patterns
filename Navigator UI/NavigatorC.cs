using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Navigator_UI
{
    public class NavigatorC
    {
        public string Name { get; set; }


        private RouteDetails routeDetails;

        public RouteDetails RouteDetails
        {
            get { return routeDetails; }
            set 
            { 
                routeDetails = value;
                MessageBox.Show($"Route details set: \nStarting Point - {routeDetails.StartingPoint}, Destination - {routeDetails.Destination}\nConfirmed...");
            }
        }


        private IRouteStrategy _routeStrategy;


        public void buildRoute()
        {
            if(_routeStrategy == null)
                throw new InvalidOperationException("Route strategy is not set.");
            
            if(routeDetails == null)
                throw new InvalidOperationException("Route details are not set.");

            routeDetails = _routeStrategy.buildRoute(routeDetails);

            MessageBox.Show($"Route {routeDetails.StartingPoint} - {routeDetails.Destination} built successfully... ");
        }

        public void ChangeStrategy(IRouteStrategy newStrategy)
        {
            _routeStrategy = newStrategy;
            routeDetails.State = RouteState.Pending;
            MessageBox.Show($"{_routeStrategy.ToString()} set successfully...");
        }


    }
}