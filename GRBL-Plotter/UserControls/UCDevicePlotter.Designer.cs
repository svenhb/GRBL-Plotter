namespace GrblPlotter.UserControls
{
    partial class UCDevicePlotter
    {
        /// <summary> 
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Komponenten-Designer generierter Code

        /// <summary> 
        /// Erforderliche Methode für die Designerunterstützung. 
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UCDevicePlotter));
            this.TcServoZAxis = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.PanelAdvancedS = new System.Windows.Forms.Panel();
            this.tBImportGCPWMTextP94 = new System.Windows.Forms.TextBox();
            this.nUDImportGCDlyP94 = new System.Windows.Forms.NumericUpDown();
            this.nUDImportGCPWMP94 = new System.Windows.Forms.NumericUpDown();
            this.tBImportGCPWMTextP93 = new System.Windows.Forms.TextBox();
            this.nUDImportGCDlyP93 = new System.Windows.Forms.NumericUpDown();
            this.nUDImportGCPWMP93 = new System.Windows.Forms.NumericUpDown();
            this.BtnAdvancedS = new System.Windows.Forms.Button();
            this.btnGCPWMZero = new System.Windows.Forms.Button();
            this.nUDImportGCPWMZero = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnGCPWMDown = new System.Windows.Forms.Button();
            this.nUDImportGCDlyDown = new System.Windows.Forms.NumericUpDown();
            this.nUDImportGCPWMDown = new System.Windows.Forms.NumericUpDown();
            this.nUDImportGCDlyUp = new System.Windows.Forms.NumericUpDown();
            this.btnGCPWMUp = new System.Windows.Forms.Button();
            this.nUDImportGCPWMUp = new System.Windows.Forms.NumericUpDown();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.PanelAdvancedZ = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.NudDevicePlotterZP94 = new System.Windows.Forms.NumericUpDown();
            this.NudDevicePlotterZP93 = new System.Windows.Forms.NumericUpDown();
            this.BtnAdvancedZ = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.CbUseLaser = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.NudDevicePlotterFeedZ = new System.Windows.Forms.NumericUpDown();
            this.NudDevicePlotterZDown = new System.Windows.Forms.NumericUpDown();
            this.NudDevicePlotterZUp = new System.Windows.Forms.NumericUpDown();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.label9 = new System.Windows.Forms.Label();
            this.BtnFill = new System.Windows.Forms.Button();
            this.BtnSplit = new System.Windows.Forms.Button();
            this.BtnPenChange = new System.Windows.Forms.Button();
            this.BtnNoise = new System.Windows.Forms.Button();
            this.BtnHelp = new System.Windows.Forms.Button();
            this.CbDepthControl = new System.Windows.Forms.CheckBox();
            this.NudDevicePlotterFeedXY = new System.Windows.Forms.NumericUpDown();
            this.BtnSetup = new System.Windows.Forms.Button();
            this.PanelTranslation = new System.Windows.Forms.Panel();
            this.LblBrushAngle = new System.Windows.Forms.Label();
            this.LblBrushOffset = new System.Windows.Forms.Label();
            this.LblBrushEnable = new System.Windows.Forms.Label();
            this.LblBrushInfo = new System.Windows.Forms.Label();
            this.LblBrushHeadline = new System.Windows.Forms.Label();
            this.LblSetupPenChangeScriptProbe = new System.Windows.Forms.Label();
            this.LblSetupPenChangeScriptGet = new System.Windows.Forms.Label();
            this.LblSetupPenChangeScriptSelect = new System.Windows.Forms.Label();
            this.LblSetupPenChangeScriptPut = new System.Windows.Forms.Label();
            this.LblSetupPenChangeSkipM30 = new System.Windows.Forms.Label();
            this.LblSetupPenChangeCmdGripperClose = new System.Windows.Forms.Label();
            this.LblSetupPenChangeCmdGripperOpen = new System.Windows.Forms.Label();
            this.LblSetupPenChangePenInGripper = new System.Windows.Forms.Label();
            this.LblZProfileRampLength = new System.Windows.Forms.Label();
            this.LblZProfileStep = new System.Windows.Forms.Label();
            this.LblZProfileEnable = new System.Windows.Forms.Label();
            this.LblZProfileInfo = new System.Windows.Forms.Label();
            this.LblZProfileHeadline = new System.Windows.Forms.Label();
            this.LblNoiseDistance = new System.Windows.Forms.Label();
            this.LblNoiseAmplitude = new System.Windows.Forms.Label();
            this.LblNoiseEnable = new System.Windows.Forms.Label();
            this.LblNoiseInfo = new System.Windows.Forms.Label();
            this.LblNoiseHeadline = new System.Windows.Forms.Label();
            this.LblSplitSubPenUpDown = new System.Windows.Forms.Label();
            this.LblSplitSubFirst = new System.Windows.Forms.Label();
            this.LblSplitSubroutine = new System.Windows.Forms.Label();
            this.LblSplitSubEnable = new System.Windows.Forms.Label();
            this.LblSplitSegmentEquidistant = new System.Windows.Forms.Label();
            this.LblSplitSegmentLength = new System.Windows.Forms.Label();
            this.LblSplitEnable = new System.Windows.Forms.Label();
            this.LblSplitInfo = new System.Windows.Forms.Label();
            this.LblSplitHeadline = new System.Windows.Forms.Label();
            this.LblSetupFlowControlText = new System.Windows.Forms.Label();
            this.LblSetupFlowControlEnable = new System.Windows.Forms.Label();
            this.LblSetupPenChangeRBAutomatic = new System.Windows.Forms.Label();
            this.LblSetupPenChangeRBManual = new System.Windows.Forms.Label();
            this.LblSetupPenChangeRBNo = new System.Windows.Forms.Label();
            this.LblSetupToolDiameter = new System.Windows.Forms.Label();
            this.LblSetupHeadline = new System.Windows.Forms.Label();
            this.BtnZProfile = new System.Windows.Forms.Button();
            this.BtnBrush = new System.Windows.Forms.Button();
            this.TcServoZAxis.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.PanelAdvancedS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nUDImportGCDlyP94)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDImportGCPWMP94)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDImportGCDlyP93)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDImportGCPWMP93)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDImportGCPWMZero)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDImportGCDlyDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDImportGCPWMDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDImportGCDlyUp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDImportGCPWMUp)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.PanelAdvancedZ.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NudDevicePlotterZP94)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NudDevicePlotterZP93)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NudDevicePlotterFeedZ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NudDevicePlotterZDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NudDevicePlotterZUp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NudDevicePlotterFeedXY)).BeginInit();
            this.PanelTranslation.SuspendLayout();
            this.SuspendLayout();
            // 
            // TcServoZAxis
            // 
            this.TcServoZAxis.Controls.Add(this.tabPage1);
            this.TcServoZAxis.Controls.Add(this.tabPage2);
            this.TcServoZAxis.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            resources.ApplyResources(this.TcServoZAxis, "TcServoZAxis");
            this.TcServoZAxis.Multiline = true;
            this.TcServoZAxis.Name = "TcServoZAxis";
            this.TcServoZAxis.SelectedIndex = 0;
            this.TcServoZAxis.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.TcServoZAxis_DrawItem);
            this.TcServoZAxis.SelectedIndexChanged += new System.EventHandler(this.TabControl1_SelectedIndexChanged);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.PanelAdvancedS);
            this.tabPage1.Controls.Add(this.BtnAdvancedS);
            this.tabPage1.Controls.Add(this.btnGCPWMZero);
            this.tabPage1.Controls.Add(this.nUDImportGCPWMZero);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.btnGCPWMDown);
            this.tabPage1.Controls.Add(this.nUDImportGCDlyDown);
            this.tabPage1.Controls.Add(this.nUDImportGCPWMDown);
            this.tabPage1.Controls.Add(this.nUDImportGCDlyUp);
            this.tabPage1.Controls.Add(this.btnGCPWMUp);
            this.tabPage1.Controls.Add(this.nUDImportGCPWMUp);
            resources.ApplyResources(this.tabPage1, "tabPage1");
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // PanelAdvancedS
            // 
            this.PanelAdvancedS.BackColor = System.Drawing.Color.LightGray;
            this.PanelAdvancedS.Controls.Add(this.tBImportGCPWMTextP94);
            this.PanelAdvancedS.Controls.Add(this.nUDImportGCDlyP94);
            this.PanelAdvancedS.Controls.Add(this.nUDImportGCPWMP94);
            this.PanelAdvancedS.Controls.Add(this.tBImportGCPWMTextP93);
            this.PanelAdvancedS.Controls.Add(this.nUDImportGCDlyP93);
            this.PanelAdvancedS.Controls.Add(this.nUDImportGCPWMP93);
            resources.ApplyResources(this.PanelAdvancedS, "PanelAdvancedS");
            this.PanelAdvancedS.Name = "PanelAdvancedS";
            // 
            // tBImportGCPWMTextP94
            // 
            this.tBImportGCPWMTextP94.DataBindings.Add(new System.Windows.Forms.Binding("Text", global::GrblPlotter.Properties.Settings.Default, "importGCPWMTextP94", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            resources.ApplyResources(this.tBImportGCPWMTextP94, "tBImportGCPWMTextP94");
            this.tBImportGCPWMTextP94.Name = "tBImportGCPWMTextP94";
            this.tBImportGCPWMTextP94.Text = global::GrblPlotter.Properties.Settings.Default.importGCPWMTextP94;
            this.tBImportGCPWMTextP94.TextChanged += new System.EventHandler(this.TbImportGCPWMTextP94_TextChanged);
            // 
            // nUDImportGCDlyP94
            // 
            this.nUDImportGCDlyP94.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::GrblPlotter.Properties.Settings.Default, "importGCPWMDlyP94", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.nUDImportGCDlyP94.DecimalPlaces = 2;
            this.nUDImportGCDlyP94.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            resources.ApplyResources(this.nUDImportGCDlyP94, "nUDImportGCDlyP94");
            this.nUDImportGCDlyP94.Name = "nUDImportGCDlyP94";
            this.toolTip1.SetToolTip(this.nUDImportGCDlyP94, resources.GetString("nUDImportGCDlyP94.ToolTip"));
            this.nUDImportGCDlyP94.Value = global::GrblPlotter.Properties.Settings.Default.importGCPWMDlyP94;
            // 
            // nUDImportGCPWMP94
            // 
            this.nUDImportGCPWMP94.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::GrblPlotter.Properties.Settings.Default, "importGCPWMP94", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            resources.ApplyResources(this.nUDImportGCPWMP94, "nUDImportGCPWMP94");
            this.nUDImportGCPWMP94.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nUDImportGCPWMP94.Name = "nUDImportGCPWMP94";
            this.toolTip1.SetToolTip(this.nUDImportGCPWMP94, resources.GetString("nUDImportGCPWMP94.ToolTip"));
            this.nUDImportGCPWMP94.Value = global::GrblPlotter.Properties.Settings.Default.importGCPWMP94;
            // 
            // tBImportGCPWMTextP93
            // 
            this.tBImportGCPWMTextP93.DataBindings.Add(new System.Windows.Forms.Binding("Text", global::GrblPlotter.Properties.Settings.Default, "importGCPWMTextP93", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            resources.ApplyResources(this.tBImportGCPWMTextP93, "tBImportGCPWMTextP93");
            this.tBImportGCPWMTextP93.Name = "tBImportGCPWMTextP93";
            this.tBImportGCPWMTextP93.Text = global::GrblPlotter.Properties.Settings.Default.importGCPWMTextP93;
            this.tBImportGCPWMTextP93.TextChanged += new System.EventHandler(this.TbImportGCPWMTextP93_TextChanged);
            // 
            // nUDImportGCDlyP93
            // 
            this.nUDImportGCDlyP93.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::GrblPlotter.Properties.Settings.Default, "importGCPWMDlyP93", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.nUDImportGCDlyP93.DecimalPlaces = 2;
            this.nUDImportGCDlyP93.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            resources.ApplyResources(this.nUDImportGCDlyP93, "nUDImportGCDlyP93");
            this.nUDImportGCDlyP93.Name = "nUDImportGCDlyP93";
            this.toolTip1.SetToolTip(this.nUDImportGCDlyP93, resources.GetString("nUDImportGCDlyP93.ToolTip"));
            this.nUDImportGCDlyP93.Value = global::GrblPlotter.Properties.Settings.Default.importGCPWMDlyP93;
            // 
            // nUDImportGCPWMP93
            // 
            this.nUDImportGCPWMP93.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::GrblPlotter.Properties.Settings.Default, "importGCPWMP93", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            resources.ApplyResources(this.nUDImportGCPWMP93, "nUDImportGCPWMP93");
            this.nUDImportGCPWMP93.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nUDImportGCPWMP93.Name = "nUDImportGCPWMP93";
            this.toolTip1.SetToolTip(this.nUDImportGCPWMP93, resources.GetString("nUDImportGCPWMP93.ToolTip"));
            this.nUDImportGCPWMP93.Value = global::GrblPlotter.Properties.Settings.Default.importGCPWMP93;
            // 
            // BtnAdvancedS
            // 
            resources.ApplyResources(this.BtnAdvancedS, "BtnAdvancedS");
            this.BtnAdvancedS.Name = "BtnAdvancedS";
            this.toolTip1.SetToolTip(this.BtnAdvancedS, resources.GetString("BtnAdvancedS.ToolTip"));
            this.BtnAdvancedS.UseVisualStyleBackColor = true;
            this.BtnAdvancedS.Click += new System.EventHandler(this.BtnAdvancedS_Click);
            // 
            // btnGCPWMZero
            // 
            resources.ApplyResources(this.btnGCPWMZero, "btnGCPWMZero");
            this.btnGCPWMZero.Name = "btnGCPWMZero";
            this.toolTip1.SetToolTip(this.btnGCPWMZero, resources.GetString("btnGCPWMZero.ToolTip"));
            this.btnGCPWMZero.UseVisualStyleBackColor = true;
            this.btnGCPWMZero.Click += new System.EventHandler(this.BtnGCPWMZero_Click);
            // 
            // nUDImportGCPWMZero
            // 
            this.nUDImportGCPWMZero.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::GrblPlotter.Properties.Settings.Default, "importGCPWMZero", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            resources.ApplyResources(this.nUDImportGCPWMZero, "nUDImportGCPWMZero");
            this.nUDImportGCPWMZero.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nUDImportGCPWMZero.Name = "nUDImportGCPWMZero";
            this.toolTip1.SetToolTip(this.nUDImportGCPWMZero, resources.GetString("nUDImportGCPWMZero.ToolTip"));
            this.nUDImportGCPWMZero.Value = global::GrblPlotter.Properties.Settings.Default.importGCPWMZero;
            this.nUDImportGCPWMZero.ValueChanged += new System.EventHandler(this.NudImportGCPWMZero_ValueChanged);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // btnGCPWMDown
            // 
            resources.ApplyResources(this.btnGCPWMDown, "btnGCPWMDown");
            this.btnGCPWMDown.Name = "btnGCPWMDown";
            this.toolTip1.SetToolTip(this.btnGCPWMDown, resources.GetString("btnGCPWMDown.ToolTip"));
            this.btnGCPWMDown.UseVisualStyleBackColor = true;
            this.btnGCPWMDown.Click += new System.EventHandler(this.BtnGCPWMDown_Click);
            // 
            // nUDImportGCDlyDown
            // 
            this.nUDImportGCDlyDown.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::GrblPlotter.Properties.Settings.Default, "importGCPWMDlyDown", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.nUDImportGCDlyDown.DecimalPlaces = 2;
            this.nUDImportGCDlyDown.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            resources.ApplyResources(this.nUDImportGCDlyDown, "nUDImportGCDlyDown");
            this.nUDImportGCDlyDown.Name = "nUDImportGCDlyDown";
            this.toolTip1.SetToolTip(this.nUDImportGCDlyDown, resources.GetString("nUDImportGCDlyDown.ToolTip"));
            this.nUDImportGCDlyDown.Value = global::GrblPlotter.Properties.Settings.Default.importGCPWMDlyDown;
            // 
            // nUDImportGCPWMDown
            // 
            this.nUDImportGCPWMDown.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::GrblPlotter.Properties.Settings.Default, "importGCPWMDown", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            resources.ApplyResources(this.nUDImportGCPWMDown, "nUDImportGCPWMDown");
            this.nUDImportGCPWMDown.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nUDImportGCPWMDown.Name = "nUDImportGCPWMDown";
            this.toolTip1.SetToolTip(this.nUDImportGCPWMDown, resources.GetString("nUDImportGCPWMDown.ToolTip"));
            this.nUDImportGCPWMDown.Value = global::GrblPlotter.Properties.Settings.Default.importGCPWMDown;
            this.nUDImportGCPWMDown.ValueChanged += new System.EventHandler(this.NudImportGCPWMDown_ValueChanged);
            // 
            // nUDImportGCDlyUp
            // 
            this.nUDImportGCDlyUp.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::GrblPlotter.Properties.Settings.Default, "importGCPWMDlyUp", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.nUDImportGCDlyUp.DecimalPlaces = 2;
            this.nUDImportGCDlyUp.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            resources.ApplyResources(this.nUDImportGCDlyUp, "nUDImportGCDlyUp");
            this.nUDImportGCDlyUp.Name = "nUDImportGCDlyUp";
            this.toolTip1.SetToolTip(this.nUDImportGCDlyUp, resources.GetString("nUDImportGCDlyUp.ToolTip"));
            this.nUDImportGCDlyUp.Value = global::GrblPlotter.Properties.Settings.Default.importGCPWMDlyUp;
            // 
            // btnGCPWMUp
            // 
            resources.ApplyResources(this.btnGCPWMUp, "btnGCPWMUp");
            this.btnGCPWMUp.Name = "btnGCPWMUp";
            this.toolTip1.SetToolTip(this.btnGCPWMUp, resources.GetString("btnGCPWMUp.ToolTip"));
            this.btnGCPWMUp.UseVisualStyleBackColor = true;
            this.btnGCPWMUp.Click += new System.EventHandler(this.BtnGCPWMUp_Click);
            // 
            // nUDImportGCPWMUp
            // 
            this.nUDImportGCPWMUp.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::GrblPlotter.Properties.Settings.Default, "importGCPWMUp", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            resources.ApplyResources(this.nUDImportGCPWMUp, "nUDImportGCPWMUp");
            this.nUDImportGCPWMUp.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nUDImportGCPWMUp.Name = "nUDImportGCPWMUp";
            this.toolTip1.SetToolTip(this.nUDImportGCPWMUp, resources.GetString("nUDImportGCPWMUp.ToolTip"));
            this.nUDImportGCPWMUp.Value = global::GrblPlotter.Properties.Settings.Default.importGCPWMUp;
            this.nUDImportGCPWMUp.ValueChanged += new System.EventHandler(this.NudImportGCPWMUp_ValueChanged);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.PanelAdvancedZ);
            this.tabPage2.Controls.Add(this.BtnAdvancedZ);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.CbUseLaser);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Controls.Add(this.label3);
            this.tabPage2.Controls.Add(this.NudDevicePlotterFeedZ);
            this.tabPage2.Controls.Add(this.NudDevicePlotterZDown);
            this.tabPage2.Controls.Add(this.NudDevicePlotterZUp);
            resources.ApplyResources(this.tabPage2, "tabPage2");
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // PanelAdvancedZ
            // 
            this.PanelAdvancedZ.BackColor = System.Drawing.Color.LightGray;
            this.PanelAdvancedZ.Controls.Add(this.label6);
            this.PanelAdvancedZ.Controls.Add(this.label7);
            this.PanelAdvancedZ.Controls.Add(this.NudDevicePlotterZP94);
            this.PanelAdvancedZ.Controls.Add(this.NudDevicePlotterZP93);
            resources.ApplyResources(this.PanelAdvancedZ, "PanelAdvancedZ");
            this.PanelAdvancedZ.Name = "PanelAdvancedZ";
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // NudDevicePlotterZP94
            // 
            this.NudDevicePlotterZP94.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::GrblPlotter.Properties.Settings.Default, "DevicePlotterZP94", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.NudDevicePlotterZP94.DecimalPlaces = 1;
            this.NudDevicePlotterZP94.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            resources.ApplyResources(this.NudDevicePlotterZP94, "NudDevicePlotterZP94");
            this.NudDevicePlotterZP94.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.NudDevicePlotterZP94.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.NudDevicePlotterZP94.Name = "NudDevicePlotterZP94";
            this.toolTip1.SetToolTip(this.NudDevicePlotterZP94, resources.GetString("NudDevicePlotterZP94.ToolTip"));
            this.NudDevicePlotterZP94.Value = global::GrblPlotter.Properties.Settings.Default.DevicePlotterZP94;
            // 
            // NudDevicePlotterZP93
            // 
            this.NudDevicePlotterZP93.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::GrblPlotter.Properties.Settings.Default, "DevicePlotterZP93", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.NudDevicePlotterZP93.DecimalPlaces = 1;
            this.NudDevicePlotterZP93.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            resources.ApplyResources(this.NudDevicePlotterZP93, "NudDevicePlotterZP93");
            this.NudDevicePlotterZP93.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.NudDevicePlotterZP93.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.NudDevicePlotterZP93.Name = "NudDevicePlotterZP93";
            this.toolTip1.SetToolTip(this.NudDevicePlotterZP93, resources.GetString("NudDevicePlotterZP93.ToolTip"));
            this.NudDevicePlotterZP93.Value = global::GrblPlotter.Properties.Settings.Default.DevicePlotterZP93;
            // 
            // BtnAdvancedZ
            // 
            resources.ApplyResources(this.BtnAdvancedZ, "BtnAdvancedZ");
            this.BtnAdvancedZ.Name = "BtnAdvancedZ";
            this.toolTip1.SetToolTip(this.BtnAdvancedZ, resources.GetString("BtnAdvancedZ.ToolTip"));
            this.BtnAdvancedZ.UseVisualStyleBackColor = true;
            this.BtnAdvancedZ.Click += new System.EventHandler(this.BtnAdvancedZ_Click);
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // CbUseLaser
            // 
            resources.ApplyResources(this.CbUseLaser, "CbUseLaser");
            this.CbUseLaser.Name = "CbUseLaser";
            this.CbUseLaser.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            this.toolTip1.SetToolTip(this.label3, resources.GetString("label3.ToolTip"));
            // 
            // NudDevicePlotterFeedZ
            // 
            this.NudDevicePlotterFeedZ.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::GrblPlotter.Properties.Settings.Default, "DevicePlotterSpeedZ", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.NudDevicePlotterFeedZ.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            resources.ApplyResources(this.NudDevicePlotterFeedZ, "NudDevicePlotterFeedZ");
            this.NudDevicePlotterFeedZ.Maximum = new decimal(new int[] {
            20000,
            0,
            0,
            0});
            this.NudDevicePlotterFeedZ.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NudDevicePlotterFeedZ.Name = "NudDevicePlotterFeedZ";
            this.toolTip1.SetToolTip(this.NudDevicePlotterFeedZ, resources.GetString("NudDevicePlotterFeedZ.ToolTip"));
            this.NudDevicePlotterFeedZ.Value = global::GrblPlotter.Properties.Settings.Default.DevicePlotterSpeedZ;
            this.NudDevicePlotterFeedZ.ValueChanged += new System.EventHandler(this.NudDevicePlotter_ValueChanged);
            // 
            // NudDevicePlotterZDown
            // 
            this.NudDevicePlotterZDown.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::GrblPlotter.Properties.Settings.Default, "DevicePlotterZDown", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.NudDevicePlotterZDown.DecimalPlaces = 1;
            this.NudDevicePlotterZDown.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            resources.ApplyResources(this.NudDevicePlotterZDown, "NudDevicePlotterZDown");
            this.NudDevicePlotterZDown.Maximum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.NudDevicePlotterZDown.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.NudDevicePlotterZDown.Name = "NudDevicePlotterZDown";
            this.toolTip1.SetToolTip(this.NudDevicePlotterZDown, resources.GetString("NudDevicePlotterZDown.ToolTip"));
            this.NudDevicePlotterZDown.Value = global::GrblPlotter.Properties.Settings.Default.DevicePlotterZDown;
            this.NudDevicePlotterZDown.ValueChanged += new System.EventHandler(this.NudDevicePlotter_ValueChanged);
            // 
            // NudDevicePlotterZUp
            // 
            this.NudDevicePlotterZUp.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::GrblPlotter.Properties.Settings.Default, "DevicePlotterZUp", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.NudDevicePlotterZUp.DecimalPlaces = 1;
            this.NudDevicePlotterZUp.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            resources.ApplyResources(this.NudDevicePlotterZUp, "NudDevicePlotterZUp");
            this.NudDevicePlotterZUp.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.NudDevicePlotterZUp.Name = "NudDevicePlotterZUp";
            this.toolTip1.SetToolTip(this.NudDevicePlotterZUp, resources.GetString("NudDevicePlotterZUp.ToolTip"));
            this.NudDevicePlotterZUp.Value = global::GrblPlotter.Properties.Settings.Default.DevicePlotterZUp;
            this.NudDevicePlotterZUp.ValueChanged += new System.EventHandler(this.NudDevicePlotter_ValueChanged);
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            this.toolTip1.SetToolTip(this.label9, resources.GetString("label9.ToolTip"));
            // 
            // BtnFill
            // 
            resources.ApplyResources(this.BtnFill, "BtnFill");
            this.BtnFill.Name = "BtnFill";
            this.toolTip1.SetToolTip(this.BtnFill, resources.GetString("BtnFill.ToolTip"));
            this.BtnFill.UseVisualStyleBackColor = true;
            this.BtnFill.Click += new System.EventHandler(this.BtnFill_Click);
            // 
            // BtnSplit
            // 
            resources.ApplyResources(this.BtnSplit, "BtnSplit");
            this.BtnSplit.Name = "BtnSplit";
            this.toolTip1.SetToolTip(this.BtnSplit, resources.GetString("BtnSplit.ToolTip"));
            this.BtnSplit.UseVisualStyleBackColor = true;
            this.BtnSplit.Click += new System.EventHandler(this.BtnSplit_Click);
            // 
            // BtnPenChange
            // 
            resources.ApplyResources(this.BtnPenChange, "BtnPenChange");
            this.BtnPenChange.Name = "BtnPenChange";
            this.toolTip1.SetToolTip(this.BtnPenChange, resources.GetString("BtnPenChange.ToolTip"));
            this.BtnPenChange.UseVisualStyleBackColor = true;
            this.BtnPenChange.Click += new System.EventHandler(this.BtnPenChange_Click);
            // 
            // BtnNoise
            // 
            resources.ApplyResources(this.BtnNoise, "BtnNoise");
            this.BtnNoise.Name = "BtnNoise";
            this.toolTip1.SetToolTip(this.BtnNoise, resources.GetString("BtnNoise.ToolTip"));
            this.BtnNoise.UseVisualStyleBackColor = true;
            this.BtnNoise.Click += new System.EventHandler(this.BtnNoise_Click);
            // 
            // BtnHelp
            // 
            this.BtnHelp.BackColor = System.Drawing.Color.SkyBlue;
            resources.ApplyResources(this.BtnHelp, "BtnHelp");
            this.BtnHelp.Name = "BtnHelp";
            this.BtnHelp.Tag = "id=device#plotter";
            this.toolTip1.SetToolTip(this.BtnHelp, resources.GetString("BtnHelp.ToolTip"));
            this.BtnHelp.UseVisualStyleBackColor = false;
            this.BtnHelp.Click += new System.EventHandler(this.BtnHelp_Click);
            // 
            // CbDepthControl
            // 
            resources.ApplyResources(this.CbDepthControl, "CbDepthControl");
            this.CbDepthControl.Checked = global::GrblPlotter.Properties.Settings.Default.DevicePlotterDepthControl;
            this.CbDepthControl.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::GrblPlotter.Properties.Settings.Default, "DevicePlotterDepthControl", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.CbDepthControl.Name = "CbDepthControl";
            this.toolTip1.SetToolTip(this.CbDepthControl, resources.GetString("CbDepthControl.ToolTip"));
            this.CbDepthControl.UseVisualStyleBackColor = true;
            this.CbDepthControl.CheckedChanged += new System.EventHandler(this.CbDepthControl_CheckedChanged);
            // 
            // NudDevicePlotterFeedXY
            // 
            this.NudDevicePlotterFeedXY.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::GrblPlotter.Properties.Settings.Default, "DevicePlotterSpeed", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.NudDevicePlotterFeedXY.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            resources.ApplyResources(this.NudDevicePlotterFeedXY, "NudDevicePlotterFeedXY");
            this.NudDevicePlotterFeedXY.Maximum = new decimal(new int[] {
            20000,
            0,
            0,
            0});
            this.NudDevicePlotterFeedXY.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NudDevicePlotterFeedXY.Name = "NudDevicePlotterFeedXY";
            this.toolTip1.SetToolTip(this.NudDevicePlotterFeedXY, resources.GetString("NudDevicePlotterFeedXY.ToolTip"));
            this.NudDevicePlotterFeedXY.Value = global::GrblPlotter.Properties.Settings.Default.DevicePlotterSpeed;
            this.NudDevicePlotterFeedXY.ValueChanged += new System.EventHandler(this.NudDevicePlotter_ValueChanged);
            // 
            // BtnSetup
            // 
            resources.ApplyResources(this.BtnSetup, "BtnSetup");
            this.BtnSetup.Name = "BtnSetup";
            this.BtnSetup.UseVisualStyleBackColor = true;
            this.BtnSetup.Click += new System.EventHandler(this.BtnSetup_Click);
            // 
            // PanelTranslation
            // 
            this.PanelTranslation.Controls.Add(this.LblBrushAngle);
            this.PanelTranslation.Controls.Add(this.LblBrushOffset);
            this.PanelTranslation.Controls.Add(this.LblBrushEnable);
            this.PanelTranslation.Controls.Add(this.LblBrushInfo);
            this.PanelTranslation.Controls.Add(this.LblBrushHeadline);
            this.PanelTranslation.Controls.Add(this.LblSetupPenChangeScriptProbe);
            this.PanelTranslation.Controls.Add(this.LblSetupPenChangeScriptGet);
            this.PanelTranslation.Controls.Add(this.LblSetupPenChangeScriptSelect);
            this.PanelTranslation.Controls.Add(this.LblSetupPenChangeScriptPut);
            this.PanelTranslation.Controls.Add(this.LblSetupPenChangeSkipM30);
            this.PanelTranslation.Controls.Add(this.LblSetupPenChangeCmdGripperClose);
            this.PanelTranslation.Controls.Add(this.LblSetupPenChangeCmdGripperOpen);
            this.PanelTranslation.Controls.Add(this.LblSetupPenChangePenInGripper);
            this.PanelTranslation.Controls.Add(this.LblZProfileRampLength);
            this.PanelTranslation.Controls.Add(this.LblZProfileStep);
            this.PanelTranslation.Controls.Add(this.LblZProfileEnable);
            this.PanelTranslation.Controls.Add(this.LblZProfileInfo);
            this.PanelTranslation.Controls.Add(this.LblZProfileHeadline);
            this.PanelTranslation.Controls.Add(this.LblNoiseDistance);
            this.PanelTranslation.Controls.Add(this.LblNoiseAmplitude);
            this.PanelTranslation.Controls.Add(this.LblNoiseEnable);
            this.PanelTranslation.Controls.Add(this.LblNoiseInfo);
            this.PanelTranslation.Controls.Add(this.LblNoiseHeadline);
            this.PanelTranslation.Controls.Add(this.LblSplitSubPenUpDown);
            this.PanelTranslation.Controls.Add(this.LblSplitSubFirst);
            this.PanelTranslation.Controls.Add(this.LblSplitSubroutine);
            this.PanelTranslation.Controls.Add(this.LblSplitSubEnable);
            this.PanelTranslation.Controls.Add(this.LblSplitSegmentEquidistant);
            this.PanelTranslation.Controls.Add(this.LblSplitSegmentLength);
            this.PanelTranslation.Controls.Add(this.LblSplitEnable);
            this.PanelTranslation.Controls.Add(this.LblSplitInfo);
            this.PanelTranslation.Controls.Add(this.LblSplitHeadline);
            this.PanelTranslation.Controls.Add(this.LblSetupFlowControlText);
            this.PanelTranslation.Controls.Add(this.LblSetupFlowControlEnable);
            this.PanelTranslation.Controls.Add(this.LblSetupPenChangeRBAutomatic);
            this.PanelTranslation.Controls.Add(this.LblSetupPenChangeRBManual);
            this.PanelTranslation.Controls.Add(this.LblSetupPenChangeRBNo);
            this.PanelTranslation.Controls.Add(this.LblSetupToolDiameter);
            this.PanelTranslation.Controls.Add(this.LblSetupHeadline);
            resources.ApplyResources(this.PanelTranslation, "PanelTranslation");
            this.PanelTranslation.Name = "PanelTranslation";
            // 
            // LblBrushAngle
            // 
            resources.ApplyResources(this.LblBrushAngle, "LblBrushAngle");
            this.LblBrushAngle.Name = "LblBrushAngle";
            // 
            // LblBrushOffset
            // 
            resources.ApplyResources(this.LblBrushOffset, "LblBrushOffset");
            this.LblBrushOffset.Name = "LblBrushOffset";
            // 
            // LblBrushEnable
            // 
            resources.ApplyResources(this.LblBrushEnable, "LblBrushEnable");
            this.LblBrushEnable.Name = "LblBrushEnable";
            // 
            // LblBrushInfo
            // 
            resources.ApplyResources(this.LblBrushInfo, "LblBrushInfo");
            this.LblBrushInfo.Name = "LblBrushInfo";
            // 
            // LblBrushHeadline
            // 
            resources.ApplyResources(this.LblBrushHeadline, "LblBrushHeadline");
            this.LblBrushHeadline.Name = "LblBrushHeadline";
            // 
            // LblSetupPenChangeScriptProbe
            // 
            resources.ApplyResources(this.LblSetupPenChangeScriptProbe, "LblSetupPenChangeScriptProbe");
            this.LblSetupPenChangeScriptProbe.Name = "LblSetupPenChangeScriptProbe";
            // 
            // LblSetupPenChangeScriptGet
            // 
            resources.ApplyResources(this.LblSetupPenChangeScriptGet, "LblSetupPenChangeScriptGet");
            this.LblSetupPenChangeScriptGet.Name = "LblSetupPenChangeScriptGet";
            // 
            // LblSetupPenChangeScriptSelect
            // 
            resources.ApplyResources(this.LblSetupPenChangeScriptSelect, "LblSetupPenChangeScriptSelect");
            this.LblSetupPenChangeScriptSelect.Name = "LblSetupPenChangeScriptSelect";
            // 
            // LblSetupPenChangeScriptPut
            // 
            resources.ApplyResources(this.LblSetupPenChangeScriptPut, "LblSetupPenChangeScriptPut");
            this.LblSetupPenChangeScriptPut.Name = "LblSetupPenChangeScriptPut";
            // 
            // LblSetupPenChangeSkipM30
            // 
            resources.ApplyResources(this.LblSetupPenChangeSkipM30, "LblSetupPenChangeSkipM30");
            this.LblSetupPenChangeSkipM30.Name = "LblSetupPenChangeSkipM30";
            // 
            // LblSetupPenChangeCmdGripperClose
            // 
            resources.ApplyResources(this.LblSetupPenChangeCmdGripperClose, "LblSetupPenChangeCmdGripperClose");
            this.LblSetupPenChangeCmdGripperClose.Name = "LblSetupPenChangeCmdGripperClose";
            // 
            // LblSetupPenChangeCmdGripperOpen
            // 
            resources.ApplyResources(this.LblSetupPenChangeCmdGripperOpen, "LblSetupPenChangeCmdGripperOpen");
            this.LblSetupPenChangeCmdGripperOpen.Name = "LblSetupPenChangeCmdGripperOpen";
            // 
            // LblSetupPenChangePenInGripper
            // 
            resources.ApplyResources(this.LblSetupPenChangePenInGripper, "LblSetupPenChangePenInGripper");
            this.LblSetupPenChangePenInGripper.Name = "LblSetupPenChangePenInGripper";
            // 
            // LblZProfileRampLength
            // 
            resources.ApplyResources(this.LblZProfileRampLength, "LblZProfileRampLength");
            this.LblZProfileRampLength.Name = "LblZProfileRampLength";
            // 
            // LblZProfileStep
            // 
            resources.ApplyResources(this.LblZProfileStep, "LblZProfileStep");
            this.LblZProfileStep.Name = "LblZProfileStep";
            // 
            // LblZProfileEnable
            // 
            resources.ApplyResources(this.LblZProfileEnable, "LblZProfileEnable");
            this.LblZProfileEnable.Name = "LblZProfileEnable";
            // 
            // LblZProfileInfo
            // 
            resources.ApplyResources(this.LblZProfileInfo, "LblZProfileInfo");
            this.LblZProfileInfo.Name = "LblZProfileInfo";
            // 
            // LblZProfileHeadline
            // 
            resources.ApplyResources(this.LblZProfileHeadline, "LblZProfileHeadline");
            this.LblZProfileHeadline.Name = "LblZProfileHeadline";
            // 
            // LblNoiseDistance
            // 
            resources.ApplyResources(this.LblNoiseDistance, "LblNoiseDistance");
            this.LblNoiseDistance.Name = "LblNoiseDistance";
            // 
            // LblNoiseAmplitude
            // 
            resources.ApplyResources(this.LblNoiseAmplitude, "LblNoiseAmplitude");
            this.LblNoiseAmplitude.Name = "LblNoiseAmplitude";
            // 
            // LblNoiseEnable
            // 
            resources.ApplyResources(this.LblNoiseEnable, "LblNoiseEnable");
            this.LblNoiseEnable.Name = "LblNoiseEnable";
            // 
            // LblNoiseInfo
            // 
            resources.ApplyResources(this.LblNoiseInfo, "LblNoiseInfo");
            this.LblNoiseInfo.Name = "LblNoiseInfo";
            // 
            // LblNoiseHeadline
            // 
            resources.ApplyResources(this.LblNoiseHeadline, "LblNoiseHeadline");
            this.LblNoiseHeadline.Name = "LblNoiseHeadline";
            // 
            // LblSplitSubPenUpDown
            // 
            resources.ApplyResources(this.LblSplitSubPenUpDown, "LblSplitSubPenUpDown");
            this.LblSplitSubPenUpDown.Name = "LblSplitSubPenUpDown";
            // 
            // LblSplitSubFirst
            // 
            resources.ApplyResources(this.LblSplitSubFirst, "LblSplitSubFirst");
            this.LblSplitSubFirst.Name = "LblSplitSubFirst";
            // 
            // LblSplitSubroutine
            // 
            resources.ApplyResources(this.LblSplitSubroutine, "LblSplitSubroutine");
            this.LblSplitSubroutine.Name = "LblSplitSubroutine";
            // 
            // LblSplitSubEnable
            // 
            resources.ApplyResources(this.LblSplitSubEnable, "LblSplitSubEnable");
            this.LblSplitSubEnable.Name = "LblSplitSubEnable";
            // 
            // LblSplitSegmentEquidistant
            // 
            resources.ApplyResources(this.LblSplitSegmentEquidistant, "LblSplitSegmentEquidistant");
            this.LblSplitSegmentEquidistant.Name = "LblSplitSegmentEquidistant";
            // 
            // LblSplitSegmentLength
            // 
            resources.ApplyResources(this.LblSplitSegmentLength, "LblSplitSegmentLength");
            this.LblSplitSegmentLength.Name = "LblSplitSegmentLength";
            // 
            // LblSplitEnable
            // 
            resources.ApplyResources(this.LblSplitEnable, "LblSplitEnable");
            this.LblSplitEnable.Name = "LblSplitEnable";
            // 
            // LblSplitInfo
            // 
            resources.ApplyResources(this.LblSplitInfo, "LblSplitInfo");
            this.LblSplitInfo.Name = "LblSplitInfo";
            // 
            // LblSplitHeadline
            // 
            resources.ApplyResources(this.LblSplitHeadline, "LblSplitHeadline");
            this.LblSplitHeadline.Name = "LblSplitHeadline";
            // 
            // LblSetupFlowControlText
            // 
            resources.ApplyResources(this.LblSetupFlowControlText, "LblSetupFlowControlText");
            this.LblSetupFlowControlText.Name = "LblSetupFlowControlText";
            // 
            // LblSetupFlowControlEnable
            // 
            resources.ApplyResources(this.LblSetupFlowControlEnable, "LblSetupFlowControlEnable");
            this.LblSetupFlowControlEnable.Name = "LblSetupFlowControlEnable";
            // 
            // LblSetupPenChangeRBAutomatic
            // 
            resources.ApplyResources(this.LblSetupPenChangeRBAutomatic, "LblSetupPenChangeRBAutomatic");
            this.LblSetupPenChangeRBAutomatic.Name = "LblSetupPenChangeRBAutomatic";
            // 
            // LblSetupPenChangeRBManual
            // 
            resources.ApplyResources(this.LblSetupPenChangeRBManual, "LblSetupPenChangeRBManual");
            this.LblSetupPenChangeRBManual.Name = "LblSetupPenChangeRBManual";
            // 
            // LblSetupPenChangeRBNo
            // 
            resources.ApplyResources(this.LblSetupPenChangeRBNo, "LblSetupPenChangeRBNo");
            this.LblSetupPenChangeRBNo.Name = "LblSetupPenChangeRBNo";
            // 
            // LblSetupToolDiameter
            // 
            resources.ApplyResources(this.LblSetupToolDiameter, "LblSetupToolDiameter");
            this.LblSetupToolDiameter.Name = "LblSetupToolDiameter";
            // 
            // LblSetupHeadline
            // 
            resources.ApplyResources(this.LblSetupHeadline, "LblSetupHeadline");
            this.LblSetupHeadline.Name = "LblSetupHeadline";
            // 
            // BtnZProfile
            // 
            resources.ApplyResources(this.BtnZProfile, "BtnZProfile");
            this.BtnZProfile.Name = "BtnZProfile";
            this.BtnZProfile.UseVisualStyleBackColor = true;
            this.BtnZProfile.Click += new System.EventHandler(this.BtnZProfile_Click);
            // 
            // BtnBrush
            // 
            resources.ApplyResources(this.BtnBrush, "BtnBrush");
            this.BtnBrush.Name = "BtnBrush";
            this.BtnBrush.UseVisualStyleBackColor = true;
            this.BtnBrush.Click += new System.EventHandler(this.BtnBrush_Click);
            // 
            // UCDevicePlotter
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.BtnBrush);
            this.Controls.Add(this.BtnZProfile);
            this.Controls.Add(this.BtnHelp);
            this.Controls.Add(this.CbDepthControl);
            this.Controls.Add(this.BtnNoise);
            this.Controls.Add(this.BtnPenChange);
            this.Controls.Add(this.PanelTranslation);
            this.Controls.Add(this.BtnSplit);
            this.Controls.Add(this.BtnSetup);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.NudDevicePlotterFeedXY);
            this.Controls.Add(this.TcServoZAxis);
            this.Controls.Add(this.BtnFill);
            this.Name = "UCDevicePlotter";
            this.Load += new System.EventHandler(this.UCDevicePlotter_Load);
            this.Resize += new System.EventHandler(this.UCDevicePlotter_Resize);
            this.TcServoZAxis.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.PanelAdvancedS.ResumeLayout(false);
            this.PanelAdvancedS.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nUDImportGCDlyP94)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDImportGCPWMP94)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDImportGCDlyP93)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDImportGCPWMP93)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDImportGCPWMZero)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDImportGCDlyDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDImportGCPWMDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDImportGCDlyUp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDImportGCPWMUp)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.PanelAdvancedZ.ResumeLayout(false);
            this.PanelAdvancedZ.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NudDevicePlotterZP94)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NudDevicePlotterZP93)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NudDevicePlotterFeedZ)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NudDevicePlotterZDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NudDevicePlotterZUp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NudDevicePlotterFeedXY)).EndInit();
            this.PanelTranslation.ResumeLayout(false);
            this.PanelTranslation.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.NumericUpDown nUDImportGCPWMUp;
        private System.Windows.Forms.NumericUpDown nUDImportGCDlyUp;
        internal System.Windows.Forms.NumericUpDown nUDImportGCPWMDown;
        private System.Windows.Forms.NumericUpDown nUDImportGCDlyDown;
        internal System.Windows.Forms.TabControl TcServoZAxis;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label label1;
        internal System.Windows.Forms.Button btnGCPWMDown;
        internal System.Windows.Forms.Button btnGCPWMUp;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ToolTip toolTip1;
        internal System.Windows.Forms.Button btnGCPWMZero;
        internal System.Windows.Forms.NumericUpDown nUDImportGCPWMZero;
        internal System.Windows.Forms.NumericUpDown NudDevicePlotterZDown;
        internal System.Windows.Forms.NumericUpDown NudDevicePlotterZUp;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown NudDevicePlotterFeedXY;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown NudDevicePlotterFeedZ;
        private System.Windows.Forms.Button BtnSetup;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button BtnFill;
        private System.Windows.Forms.CheckBox CbUseLaser;
        private System.Windows.Forms.Button BtnAdvancedZ;
        private System.Windows.Forms.Button BtnAdvancedS;
        private System.Windows.Forms.Button BtnSplit;
        private System.Windows.Forms.Panel PanelTranslation;
        private System.Windows.Forms.Label LblSetupFlowControlText;
        private System.Windows.Forms.Label LblSetupFlowControlEnable;
        private System.Windows.Forms.Label LblSetupPenChangeRBAutomatic;
        private System.Windows.Forms.Label LblSetupPenChangeRBManual;
        private System.Windows.Forms.Label LblSetupPenChangeRBNo;
        private System.Windows.Forms.Label LblSetupToolDiameter;
        private System.Windows.Forms.Label LblSetupHeadline;
        private System.Windows.Forms.Panel PanelAdvancedZ;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        internal System.Windows.Forms.NumericUpDown NudDevicePlotterZP94;
        internal System.Windows.Forms.NumericUpDown NudDevicePlotterZP93;
        private System.Windows.Forms.Panel PanelAdvancedS;
        private System.Windows.Forms.TextBox tBImportGCPWMTextP94;
        private System.Windows.Forms.NumericUpDown nUDImportGCDlyP94;
        internal System.Windows.Forms.NumericUpDown nUDImportGCPWMP94;
        private System.Windows.Forms.TextBox tBImportGCPWMTextP93;
        private System.Windows.Forms.NumericUpDown nUDImportGCDlyP93;
        internal System.Windows.Forms.NumericUpDown nUDImportGCPWMP93;
        private System.Windows.Forms.Label LblSplitSubPenUpDown;
        private System.Windows.Forms.Label LblSplitSubFirst;
        private System.Windows.Forms.Label LblSplitSubroutine;
        private System.Windows.Forms.Label LblSplitSubEnable;
        private System.Windows.Forms.Label LblSplitSegmentEquidistant;
        private System.Windows.Forms.Label LblSplitSegmentLength;
        private System.Windows.Forms.Label LblSplitEnable;
        private System.Windows.Forms.Label LblSplitInfo;
        private System.Windows.Forms.Label LblSplitHeadline;
        private System.Windows.Forms.Label LblNoiseDistance;
        private System.Windows.Forms.Label LblNoiseAmplitude;
        private System.Windows.Forms.Label LblNoiseEnable;
        private System.Windows.Forms.Label LblNoiseInfo;
        private System.Windows.Forms.Label LblNoiseHeadline;
        private System.Windows.Forms.Button BtnPenChange;
        private System.Windows.Forms.Button BtnNoise;
        private System.Windows.Forms.CheckBox CbDepthControl;
        private System.Windows.Forms.Button BtnHelp;
        private System.Windows.Forms.Button BtnZProfile;
        private System.Windows.Forms.Label LblZProfileRampLength;
        private System.Windows.Forms.Label LblZProfileStep;
        private System.Windows.Forms.Label LblZProfileEnable;
        private System.Windows.Forms.Label LblZProfileInfo;
        private System.Windows.Forms.Label LblZProfileHeadline;
        private System.Windows.Forms.Label LblSetupPenChangePenInGripper;
        private System.Windows.Forms.Label LblSetupPenChangeCmdGripperClose;
        private System.Windows.Forms.Label LblSetupPenChangeCmdGripperOpen;
        private System.Windows.Forms.Label LblSetupPenChangeSkipM30;
        private System.Windows.Forms.Label LblSetupPenChangeScriptProbe;
        private System.Windows.Forms.Label LblSetupPenChangeScriptGet;
        private System.Windows.Forms.Label LblSetupPenChangeScriptSelect;
        private System.Windows.Forms.Label LblSetupPenChangeScriptPut;
        private System.Windows.Forms.Button BtnBrush;
        private System.Windows.Forms.Label LblBrushAngle;
        private System.Windows.Forms.Label LblBrushOffset;
        private System.Windows.Forms.Label LblBrushEnable;
        private System.Windows.Forms.Label LblBrushInfo;
        private System.Windows.Forms.Label LblBrushHeadline;
    }
}
