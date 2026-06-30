using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Navigator_UI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        NavigatorC navigatorC;
        List<IRouteStrategy> strategies;

        string filePath = "RouteDetails.json";

        private void Form1_Load(object sender, EventArgs e)
        {

            navigatorC = new NavigatorC();
            navigatorC.Name = "Map";
            strategies = new List<IRouteStrategy>();

            strategies.Add(new RoadStrategy());
            strategies.Add(new WalkingStrategy());
            strategies.Add(new PublicTransportStrategy());

            cbStrategy.DataSource = strategies;
            cbStrategy.SelectedIndex = 0;

            this.Text = $"{navigatorC.Name} navigator...";

            MostrarRoadDetailsDTGV();
        }

        static void MostrarDTGV (DataGridView dtgv, Object pO) 
        { 
           dtgv.DataSource = null;
           dtgv.DataSource = pO;
        }

        void MostrarRoadDetailsDTGV() 
        {
            MostrarDTGV(dtgvRouteDetailsHistory, GetRouteDetailsList());
        }

        public static List<RouteDetails> GetRouteDetailsList()
        {
            string filePath = "RouteDetails.json";

            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, JsonSerializer.Serialize(new List<RouteDetails>()));
                return new List<RouteDetails>();
            }

            return JsonSerializer.Deserialize<List<RouteDetails>>(File.ReadAllText(filePath));
            
        }

        private void btnSetRouteDetails_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtStartingPoint.Text == string.Empty)
                    throw new ArgumentException("Starting point cannot be empty...");
                if (txtDestination.Text == string.Empty)
                    throw new ArgumentException("Destination cannot be empty...");

                navigatorC.RouteDetails = new RouteDetails(txtStartingPoint.Text, txtDestination.Text);

                navigatorC.ChangeStrategy((IRouteStrategy)cbStrategy.SelectedItem);
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void btnChangeStrategy_Click(object sender, EventArgs e)
        {
            try
            {
   
                navigatorC.ChangeStrategy((IRouteStrategy)cbStrategy.SelectedItem);
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void btnSaveJSON_Click(object sender, EventArgs e)
        {
            try
            {
                if (navigatorC.RouteDetails is null)
                    throw new ArgumentException("Set Route details first");

                if(navigatorC.RouteDetails.State != RouteState.Ready)
                    throw new ArgumentException($"Current state :{navigatorC.RouteDetails.State}.\nShould be : {RouteState.Ready}");

                var data = GetRouteDetailsList();
                data.Add(navigatorC.RouteDetails);

                File.WriteAllText(filePath, JsonSerializer.Serialize(data));

                MessageBox.Show($"{navigatorC.Name} Saved succesfully");

                MostrarRoadDetailsDTGV();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void btnBuildRoute_Click(object sender, EventArgs e)
        {
            try
            {
                navigatorC.buildRoute();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
    }
}
