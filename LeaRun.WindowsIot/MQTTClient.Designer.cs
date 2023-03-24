namespace LeaRun.WindowsIot
{
    partial class MQTTClient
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txbPort = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txbAddress = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btnSub = new System.Windows.Forms.Button();
            this.txtSubTopic = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.txtLogSub = new System.Windows.Forms.TextBox();
            this.btnDisconnectionSub = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.btnConnectionSub = new System.Windows.Forms.Button();
            this.btnGenerateSub = new System.Windows.Forms.Button();
            this.txbClientIdSub = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtPageSize = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnPublish = new System.Windows.Forms.Button();
            this.txtPublishTopic = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtLogPublish = new System.Windows.Forms.TextBox();
            this.btnDisconnectionPublish = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.btnConnectionPublish = new System.Windows.Forms.Button();
            this.btnGeneratePublishClientId = new System.Windows.Forms.Button();
            this.txbClientIdPublish = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txbPort);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txbAddress);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(13, 13);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(989, 92);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "配置";
            // 
            // txbPort
            // 
            this.txbPort.Location = new System.Drawing.Point(609, 32);
            this.txbPort.Margin = new System.Windows.Forms.Padding(4);
            this.txbPort.Name = "txbPort";
            this.txbPort.Size = new System.Drawing.Size(162, 27);
            this.txbPort.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(489, 36);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Broker Port：";
            // 
            // txbAddress
            // 
            this.txbAddress.Location = new System.Drawing.Point(278, 32);
            this.txbAddress.Margin = new System.Windows.Forms.Padding(4);
            this.txbAddress.Name = "txbAddress";
            this.txbAddress.Size = new System.Drawing.Size(162, 27);
            this.txbAddress.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(128, 36);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(136, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Broker Address：";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.btnSub);
            this.groupBox4.Controls.Add(this.txtSubTopic);
            this.groupBox4.Controls.Add(this.label6);
            this.groupBox4.Controls.Add(this.groupBox5);
            this.groupBox4.Controls.Add(this.btnDisconnectionSub);
            this.groupBox4.Controls.Add(this.label4);
            this.groupBox4.Controls.Add(this.btnConnectionSub);
            this.groupBox4.Controls.Add(this.btnGenerateSub);
            this.groupBox4.Controls.Add(this.txbClientIdSub);
            this.groupBox4.Location = new System.Drawing.Point(523, 120);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox4.Size = new System.Drawing.Size(481, 666);
            this.groupBox4.TabIndex = 4;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "订阅客户端";
            // 
            // btnSub
            // 
            this.btnSub.Location = new System.Drawing.Point(360, 164);
            this.btnSub.Margin = new System.Windows.Forms.Padding(4);
            this.btnSub.Name = "btnSub";
            this.btnSub.Size = new System.Drawing.Size(96, 27);
            this.btnSub.TabIndex = 12;
            this.btnSub.Text = "订阅";
            this.btnSub.UseVisualStyleBackColor = true;
            this.btnSub.Click += new System.EventHandler(this.btnSub_ClickAsync);
            // 
            // txtSubTopic
            // 
            this.txtSubTopic.Location = new System.Drawing.Point(102, 129);
            this.txtSubTopic.Margin = new System.Windows.Forms.Padding(4);
            this.txtSubTopic.Name = "txtSubTopic";
            this.txtSubTopic.Size = new System.Drawing.Size(354, 27);
            this.txtSubTopic.TabIndex = 11;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(31, 134);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(65, 20);
            this.label6.TabIndex = 10;
            this.label6.Text = "Topic：";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.txtLogSub);
            this.groupBox5.Location = new System.Drawing.Point(8, 198);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox5.Size = new System.Drawing.Size(449, 453);
            this.groupBox5.TabIndex = 7;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "日志";
            // 
            // txtLogSub
            // 
            this.txtLogSub.AllowDrop = true;
            this.txtLogSub.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLogSub.Location = new System.Drawing.Point(4, 24);
            this.txtLogSub.Margin = new System.Windows.Forms.Padding(4);
            this.txtLogSub.Multiline = true;
            this.txtLogSub.Name = "txtLogSub";
            this.txtLogSub.Size = new System.Drawing.Size(441, 425);
            this.txtLogSub.TabIndex = 0;
            // 
            // btnDisconnectionSub
            // 
            this.btnDisconnectionSub.Location = new System.Drawing.Point(145, 75);
            this.btnDisconnectionSub.Margin = new System.Windows.Forms.Padding(4);
            this.btnDisconnectionSub.Name = "btnDisconnectionSub";
            this.btnDisconnectionSub.Size = new System.Drawing.Size(96, 27);
            this.btnDisconnectionSub.TabIndex = 1;
            this.btnDisconnectionSub.Text = "断开连接";
            this.btnDisconnectionSub.UseVisualStyleBackColor = true;
            this.btnDisconnectionSub.Click += new System.EventHandler(this.btnDisconnectionSub_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(9, 35);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(85, 20);
            this.label4.TabIndex = 4;
            this.label4.Text = "Client ID：";
            // 
            // btnConnectionSub
            // 
            this.btnConnectionSub.Location = new System.Drawing.Point(41, 75);
            this.btnConnectionSub.Margin = new System.Windows.Forms.Padding(4);
            this.btnConnectionSub.Name = "btnConnectionSub";
            this.btnConnectionSub.Size = new System.Drawing.Size(96, 27);
            this.btnConnectionSub.TabIndex = 0;
            this.btnConnectionSub.Text = "连接";
            this.btnConnectionSub.UseVisualStyleBackColor = true;
            this.btnConnectionSub.Click += new System.EventHandler(this.btnConnectionSub_Click);
            // 
            // btnGenerateSub
            // 
            this.btnGenerateSub.Location = new System.Drawing.Point(356, 75);
            this.btnGenerateSub.Margin = new System.Windows.Forms.Padding(4);
            this.btnGenerateSub.Name = "btnGenerateSub";
            this.btnGenerateSub.Size = new System.Drawing.Size(96, 27);
            this.btnGenerateSub.TabIndex = 6;
            this.btnGenerateSub.Text = "随机生成";
            this.btnGenerateSub.UseVisualStyleBackColor = true;
            this.btnGenerateSub.Click += new System.EventHandler(this.btnGenerateSub_Click);
            // 
            // txbClientIdSub
            // 
            this.txbClientIdSub.Location = new System.Drawing.Point(102, 31);
            this.txbClientIdSub.Margin = new System.Windows.Forms.Padding(4);
            this.txbClientIdSub.Name = "txbClientIdSub";
            this.txbClientIdSub.Size = new System.Drawing.Size(354, 27);
            this.txbClientIdSub.TabIndex = 5;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.txtPageSize);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.btnPublish);
            this.groupBox3.Controls.Add(this.txtPublishTopic);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.groupBox2);
            this.groupBox3.Controls.Add(this.btnDisconnectionPublish);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.btnConnectionPublish);
            this.groupBox3.Controls.Add(this.btnGeneratePublishClientId);
            this.groupBox3.Controls.Add(this.txbClientIdPublish);
            this.groupBox3.Location = new System.Drawing.Point(15, 120);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox3.Size = new System.Drawing.Size(478, 666);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "发布客户端";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(281, 175);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(27, 20);
            this.label8.TabIndex = 13;
            this.label8.Text = "kb";
            // 
            // txtPageSize
            // 
            this.txtPageSize.Location = new System.Drawing.Point(102, 171);
            this.txtPageSize.Margin = new System.Windows.Forms.Padding(4);
            this.txtPageSize.Name = "txtPageSize";
            this.txtPageSize.Size = new System.Drawing.Size(170, 27);
            this.txtPageSize.TabIndex = 12;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(27, 172);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(69, 20);
            this.label7.TabIndex = 11;
            this.label7.Text = "批大小：";
            // 
            // btnPublish
            // 
            this.btnPublish.Location = new System.Drawing.Point(359, 167);
            this.btnPublish.Margin = new System.Windows.Forms.Padding(4);
            this.btnPublish.Name = "btnPublish";
            this.btnPublish.Size = new System.Drawing.Size(96, 27);
            this.btnPublish.TabIndex = 10;
            this.btnPublish.Text = "发布";
            this.btnPublish.UseVisualStyleBackColor = true;
            this.btnPublish.Click += new System.EventHandler(this.btnPublish_ClickAsync);
            // 
            // txtPublishTopic
            // 
            this.txtPublishTopic.Location = new System.Drawing.Point(102, 129);
            this.txtPublishTopic.Margin = new System.Windows.Forms.Padding(4);
            this.txtPublishTopic.Name = "txtPublishTopic";
            this.txtPublishTopic.Size = new System.Drawing.Size(352, 27);
            this.txtPublishTopic.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(31, 134);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 20);
            this.label5.TabIndex = 8;
            this.label5.Text = "Topic：";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtLogPublish);
            this.groupBox2.Location = new System.Drawing.Point(8, 198);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(463, 453);
            this.groupBox2.TabIndex = 7;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "日志";
            // 
            // txtLogPublish
            // 
            this.txtLogPublish.AllowDrop = true;
            this.txtLogPublish.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLogPublish.Location = new System.Drawing.Point(4, 24);
            this.txtLogPublish.Margin = new System.Windows.Forms.Padding(4);
            this.txtLogPublish.Multiline = true;
            this.txtLogPublish.Name = "txtLogPublish";
            this.txtLogPublish.Size = new System.Drawing.Size(455, 425);
            this.txtLogPublish.TabIndex = 0;
            // 
            // btnDisconnectionPublish
            // 
            this.btnDisconnectionPublish.Location = new System.Drawing.Point(145, 75);
            this.btnDisconnectionPublish.Margin = new System.Windows.Forms.Padding(4);
            this.btnDisconnectionPublish.Name = "btnDisconnectionPublish";
            this.btnDisconnectionPublish.Size = new System.Drawing.Size(96, 27);
            this.btnDisconnectionPublish.TabIndex = 1;
            this.btnDisconnectionPublish.Text = "断开连接";
            this.btnDisconnectionPublish.UseVisualStyleBackColor = true;
            this.btnDisconnectionPublish.Click += new System.EventHandler(this.btnDisconnectionPublish_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(9, 35);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "Client ID：";
            // 
            // btnConnectionPublish
            // 
            this.btnConnectionPublish.Location = new System.Drawing.Point(41, 75);
            this.btnConnectionPublish.Margin = new System.Windows.Forms.Padding(4);
            this.btnConnectionPublish.Name = "btnConnectionPublish";
            this.btnConnectionPublish.Size = new System.Drawing.Size(96, 27);
            this.btnConnectionPublish.TabIndex = 0;
            this.btnConnectionPublish.Text = "连接";
            this.btnConnectionPublish.UseVisualStyleBackColor = true;
            this.btnConnectionPublish.Click += new System.EventHandler(this.btnConnectionPublish_Click);
            // 
            // btnGeneratePublishClientId
            // 
            this.btnGeneratePublishClientId.Location = new System.Drawing.Point(359, 75);
            this.btnGeneratePublishClientId.Margin = new System.Windows.Forms.Padding(4);
            this.btnGeneratePublishClientId.Name = "btnGeneratePublishClientId";
            this.btnGeneratePublishClientId.Size = new System.Drawing.Size(96, 27);
            this.btnGeneratePublishClientId.TabIndex = 6;
            this.btnGeneratePublishClientId.Text = "随机生成";
            this.btnGeneratePublishClientId.UseVisualStyleBackColor = true;
            this.btnGeneratePublishClientId.Click += new System.EventHandler(this.btnGeneratePublishClientId_Click);
            // 
            // txbClientIdPublish
            // 
            this.txbClientIdPublish.Location = new System.Drawing.Point(102, 31);
            this.txbClientIdPublish.Margin = new System.Windows.Forms.Padding(4);
            this.txbClientIdPublish.Name = "txbClientIdPublish";
            this.txbClientIdPublish.Size = new System.Drawing.Size(352, 27);
            this.txbClientIdPublish.TabIndex = 5;
            // 
            // MQTTClient
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1039, 804);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox1);
            this.Name = "MQTTClient";
            this.Text = "MQTTClient";
            this.Load += new System.EventHandler(this.MQTTClient_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txbPort;
        private Label label2;
        private TextBox txbAddress;
        private Label label1;
        private GroupBox groupBox4;
        private Button btnSub;
        private TextBox txtSubTopic;
        private Label label6;
        private GroupBox groupBox5;
        private TextBox txtLogSub;
        private Button btnDisconnectionSub;
        private Label label4;
        private Button btnConnectionSub;
        private Button btnGenerateSub;
        private TextBox txbClientIdSub;
        private GroupBox groupBox3;
        private Label label8;
        private TextBox txtPageSize;
        private Label label7;
        private Button btnPublish;
        private TextBox txtPublishTopic;
        private Label label5;
        private GroupBox groupBox2;
        private TextBox txtLogPublish;
        private Button btnDisconnectionPublish;
        private Label label3;
        private Button btnConnectionPublish;
        private Button btnGeneratePublishClientId;
        private TextBox txbClientIdPublish;
    }
}