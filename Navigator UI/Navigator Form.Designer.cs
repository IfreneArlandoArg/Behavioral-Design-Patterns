namespace Navigator_UI
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dtgvRouteDetailsHistory = new System.Windows.Forms.DataGridView();
            this.gbNewRoute = new System.Windows.Forms.GroupBox();
            this.btnBuildRoute = new System.Windows.Forms.Button();
            this.btnSaveJSON = new System.Windows.Forms.Button();
            this.btnChangeStrategy = new System.Windows.Forms.Button();
            this.btnSetRouteDetails = new System.Windows.Forms.Button();
            this.lblStartingPoint = new System.Windows.Forms.Label();
            this.txtStartingPoint = new System.Windows.Forms.TextBox();
            this.lblDestination = new System.Windows.Forms.Label();
            this.txtDestination = new System.Windows.Forms.TextBox();
            this.lblStrategy = new System.Windows.Forms.Label();
            this.cbStrategy = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dtgvRouteDetailsHistory)).BeginInit();
            this.gbNewRoute.SuspendLayout();
            this.SuspendLayout();
            // 
            // dtgvRouteDetailsHistory
            // 
            this.dtgvRouteDetailsHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgvRouteDetailsHistory.Location = new System.Drawing.Point(727, 73);
            this.dtgvRouteDetailsHistory.Name = "dtgvRouteDetailsHistory";
            this.dtgvRouteDetailsHistory.RowHeadersWidth = 51;
            this.dtgvRouteDetailsHistory.RowTemplate.Height = 24;
            this.dtgvRouteDetailsHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgvRouteDetailsHistory.Size = new System.Drawing.Size(735, 339);
            this.dtgvRouteDetailsHistory.TabIndex = 0;
            // 
            // gbNewRoute
            // 
            this.gbNewRoute.Controls.Add(this.btnBuildRoute);
            this.gbNewRoute.Controls.Add(this.btnSaveJSON);
            this.gbNewRoute.Controls.Add(this.btnChangeStrategy);
            this.gbNewRoute.Controls.Add(this.btnSetRouteDetails);
            this.gbNewRoute.Controls.Add(this.lblStartingPoint);
            this.gbNewRoute.Controls.Add(this.txtStartingPoint);
            this.gbNewRoute.Controls.Add(this.lblDestination);
            this.gbNewRoute.Controls.Add(this.txtDestination);
            this.gbNewRoute.Controls.Add(this.lblStrategy);
            this.gbNewRoute.Controls.Add(this.cbStrategy);
            this.gbNewRoute.Location = new System.Drawing.Point(26, 46);
            this.gbNewRoute.Name = "gbNewRoute";
            this.gbNewRoute.Size = new System.Drawing.Size(671, 582);
            this.gbNewRoute.TabIndex = 1;
            this.gbNewRoute.TabStop = false;
            this.gbNewRoute.Text = "New Route";
            // 
            // btnBuildRoute
            // 
            this.btnBuildRoute.Location = new System.Drawing.Point(407, 323);
            this.btnBuildRoute.Name = "btnBuildRoute";
            this.btnBuildRoute.Size = new System.Drawing.Size(157, 40);
            this.btnBuildRoute.TabIndex = 9;
            this.btnBuildRoute.Text = "Build Route";
            this.btnBuildRoute.UseVisualStyleBackColor = true;
            this.btnBuildRoute.Click += new System.EventHandler(this.btnBuildRoute_Click);
            // 
            // btnSaveJSON
            // 
            this.btnSaveJSON.Location = new System.Drawing.Point(407, 509);
            this.btnSaveJSON.Name = "btnSaveJSON";
            this.btnSaveJSON.Size = new System.Drawing.Size(157, 40);
            this.btnSaveJSON.TabIndex = 8;
            this.btnSaveJSON.Text = "Save JSON";
            this.btnSaveJSON.UseVisualStyleBackColor = true;
            this.btnSaveJSON.Click += new System.EventHandler(this.btnSaveJSON_Click);
            // 
            // btnChangeStrategy
            // 
            this.btnChangeStrategy.Location = new System.Drawing.Point(218, 250);
            this.btnChangeStrategy.Name = "btnChangeStrategy";
            this.btnChangeStrategy.Size = new System.Drawing.Size(157, 40);
            this.btnChangeStrategy.TabIndex = 7;
            this.btnChangeStrategy.Text = "Change Strategy";
            this.btnChangeStrategy.UseVisualStyleBackColor = true;
            this.btnChangeStrategy.Click += new System.EventHandler(this.btnChangeStrategy_Click);
            // 
            // btnSetRouteDetails
            // 
            this.btnSetRouteDetails.Location = new System.Drawing.Point(407, 250);
            this.btnSetRouteDetails.Name = "btnSetRouteDetails";
            this.btnSetRouteDetails.Size = new System.Drawing.Size(157, 40);
            this.btnSetRouteDetails.TabIndex = 6;
            this.btnSetRouteDetails.Text = "Set Route Details";
            this.btnSetRouteDetails.UseVisualStyleBackColor = true;
            this.btnSetRouteDetails.Click += new System.EventHandler(this.btnSetRouteDetails_Click);
            // 
            // lblStartingPoint
            // 
            this.lblStartingPoint.AutoSize = true;
            this.lblStartingPoint.Location = new System.Drawing.Point(52, 61);
            this.lblStartingPoint.Name = "lblStartingPoint";
            this.lblStartingPoint.Size = new System.Drawing.Size(91, 16);
            this.lblStartingPoint.TabIndex = 5;
            this.lblStartingPoint.Text = "Starting Point :";
            // 
            // txtStartingPoint
            // 
            this.txtStartingPoint.Location = new System.Drawing.Point(161, 59);
            this.txtStartingPoint.Name = "txtStartingPoint";
            this.txtStartingPoint.Size = new System.Drawing.Size(401, 22);
            this.txtStartingPoint.TabIndex = 4;
            // 
            // lblDestination
            // 
            this.lblDestination.AutoSize = true;
            this.lblDestination.Location = new System.Drawing.Point(52, 114);
            this.lblDestination.Name = "lblDestination";
            this.lblDestination.Size = new System.Drawing.Size(80, 16);
            this.lblDestination.TabIndex = 3;
            this.lblDestination.Text = "Destination :";
            // 
            // txtDestination
            // 
            this.txtDestination.Location = new System.Drawing.Point(161, 112);
            this.txtDestination.Name = "txtDestination";
            this.txtDestination.Size = new System.Drawing.Size(401, 22);
            this.txtDestination.TabIndex = 2;
            // 
            // lblStrategy
            // 
            this.lblStrategy.AutoSize = true;
            this.lblStrategy.Location = new System.Drawing.Point(52, 170);
            this.lblStrategy.Name = "lblStrategy";
            this.lblStrategy.Size = new System.Drawing.Size(63, 16);
            this.lblStrategy.TabIndex = 1;
            this.lblStrategy.Text = "Strategy :";
            // 
            // cbStrategy
            // 
            this.cbStrategy.FormattingEnabled = true;
            this.cbStrategy.Location = new System.Drawing.Point(163, 167);
            this.cbStrategy.Name = "cbStrategy";
            this.cbStrategy.Size = new System.Drawing.Size(401, 24);
            this.cbStrategy.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1493, 664);
            this.Controls.Add(this.gbNewRoute);
            this.Controls.Add(this.dtgvRouteDetailsHistory);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgvRouteDetailsHistory)).EndInit();
            this.gbNewRoute.ResumeLayout(false);
            this.gbNewRoute.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dtgvRouteDetailsHistory;
        private System.Windows.Forms.GroupBox gbNewRoute;
        private System.Windows.Forms.ComboBox cbStrategy;
        private System.Windows.Forms.Label lblStrategy;
        private System.Windows.Forms.Label lblStartingPoint;
        private System.Windows.Forms.TextBox txtStartingPoint;
        private System.Windows.Forms.Label lblDestination;
        private System.Windows.Forms.TextBox txtDestination;
        private System.Windows.Forms.Button btnSaveJSON;
        private System.Windows.Forms.Button btnChangeStrategy;
        private System.Windows.Forms.Button btnSetRouteDetails;
        private System.Windows.Forms.Button btnBuildRoute;
    }
}

