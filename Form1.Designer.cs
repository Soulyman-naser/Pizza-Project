namespace RepeatPizzaProject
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
            this.Rd_Small = new System.Windows.Forms.RadioButton();
            this.Chk_ExtraChees = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Grp_Size = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Rd_Large = new System.Windows.Forms.RadioButton();
            this.Rd_Medium = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.Grp_Crust = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.Rd_Thick = new System.Windows.Forms.RadioButton();
            this.Rd_Thin = new System.Windows.Forms.RadioButton();
            this.Grp_WhereToEat = new System.Windows.Forms.GroupBox();
            this.Rd_EatIn = new System.Windows.Forms.RadioButton();
            this.Rd_TakeOut = new System.Windows.Forms.RadioButton();
            this.Grp_Topping = new System.Windows.Forms.GroupBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.Chk_GreenPeppers = new System.Windows.Forms.CheckBox();
            this.Chk_Tomatoes = new System.Windows.Forms.CheckBox();
            this.Chk_Olives = new System.Windows.Forms.CheckBox();
            this.Chk_Mushrooms = new System.Windows.Forms.CheckBox();
            this.Chk_Onions = new System.Windows.Forms.CheckBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.label18 = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.Lb_WhereToEat = new System.Windows.Forms.Label();
            this.Lb_CrustName = new System.Windows.Forms.Label();
            this.Lb_ToppingsName = new System.Windows.Forms.Label();
            this.Lb_SizeName = new System.Windows.Forms.Label();
            this.Lb_Price = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.Btn_ResetForm = new System.Windows.Forms.Button();
            this.Btn_OrderPizza = new System.Windows.Forms.Button();
            this.Grp_Size.SuspendLayout();
            this.Grp_Crust.SuspendLayout();
            this.Grp_WhereToEat.SuspendLayout();
            this.Grp_Topping.SuspendLayout();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.SuspendLayout();
            // 
            // Rd_Small
            // 
            this.Rd_Small.AutoSize = true;
            this.Rd_Small.Font = new System.Drawing.Font("Stencil", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Rd_Small.Location = new System.Drawing.Point(7, 29);
            this.Rd_Small.Name = "Rd_Small";
            this.Rd_Small.Size = new System.Drawing.Size(96, 28);
            this.Rd_Small.TabIndex = 0;
            this.Rd_Small.TabStop = true;
            this.Rd_Small.Tag = "20";
            this.Rd_Small.Text = "Small";
            this.Rd_Small.UseVisualStyleBackColor = true;
            this.Rd_Small.CheckedChanged += new System.EventHandler(this.Rd_Small_CheckedChanged);
            // 
            // Chk_ExtraChees
            // 
            this.Chk_ExtraChees.AutoSize = true;
            this.Chk_ExtraChees.Font = new System.Drawing.Font("Stencil", 10F);
            this.Chk_ExtraChees.Location = new System.Drawing.Point(6, 29);
            this.Chk_ExtraChees.Name = "Chk_ExtraChees";
            this.Chk_ExtraChees.Size = new System.Drawing.Size(165, 28);
            this.Chk_ExtraChees.TabIndex = 1;
            this.Chk_ExtraChees.Tag = "5";
            this.Chk_ExtraChees.Text = "Extra Chees";
            this.Chk_ExtraChees.UseVisualStyleBackColor = true;
            this.Chk_ExtraChees.CheckedChanged += new System.EventHandler(this.Chk_ExtraChees_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Stencil", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(17, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 24);
            this.label1.TabIndex = 2;
            this.label1.Text = "Size : ";
            // 
            // Grp_Size
            // 
            this.Grp_Size.BackColor = System.Drawing.Color.BurlyWood;
            this.Grp_Size.Controls.Add(this.label5);
            this.Grp_Size.Controls.Add(this.label4);
            this.Grp_Size.Controls.Add(this.label3);
            this.Grp_Size.Controls.Add(this.Rd_Large);
            this.Grp_Size.Controls.Add(this.Rd_Medium);
            this.Grp_Size.Controls.Add(this.Rd_Small);
            this.Grp_Size.Font = new System.Drawing.Font("Showcard Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Grp_Size.Location = new System.Drawing.Point(12, 85);
            this.Grp_Size.Name = "Grp_Size";
            this.Grp_Size.Size = new System.Drawing.Size(222, 151);
            this.Grp_Size.TabIndex = 3;
            this.Grp_Size.TabStop = false;
            this.Grp_Size.Text = "Size :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Stencil", 9F);
            this.label5.Location = new System.Drawing.Point(156, 109);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 21);
            this.label5.TabIndex = 6;
            this.label5.Text = "...40$";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Stencil", 9F);
            this.label4.Location = new System.Drawing.Point(156, 70);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 21);
            this.label4.TabIndex = 6;
            this.label4.Text = "...30$";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Stencil", 9F);
            this.label3.Location = new System.Drawing.Point(156, 38);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 21);
            this.label3.TabIndex = 5;
            this.label3.Text = "...20$";
            // 
            // Rd_Large
            // 
            this.Rd_Large.AutoSize = true;
            this.Rd_Large.Font = new System.Drawing.Font("Stencil", 10F);
            this.Rd_Large.Location = new System.Drawing.Point(7, 107);
            this.Rd_Large.Name = "Rd_Large";
            this.Rd_Large.Size = new System.Drawing.Size(96, 28);
            this.Rd_Large.TabIndex = 2;
            this.Rd_Large.TabStop = true;
            this.Rd_Large.Tag = "40";
            this.Rd_Large.Text = "large";
            this.Rd_Large.UseVisualStyleBackColor = true;
            this.Rd_Large.CheckedChanged += new System.EventHandler(this.Rd_Large_CheckedChanged);
            // 
            // Rd_Medium
            // 
            this.Rd_Medium.AutoSize = true;
            this.Rd_Medium.Font = new System.Drawing.Font("Stencil", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Rd_Medium.Location = new System.Drawing.Point(7, 68);
            this.Rd_Medium.Name = "Rd_Medium";
            this.Rd_Medium.Size = new System.Drawing.Size(114, 28);
            this.Rd_Medium.TabIndex = 1;
            this.Rd_Medium.Tag = "30";
            this.Rd_Medium.Text = "Medium";
            this.Rd_Medium.UseVisualStyleBackColor = true;
            this.Rd_Medium.CheckedChanged += new System.EventHandler(this.Rd_Medium_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Showcard Gothic", 28F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(244, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(523, 68);
            this.label2.TabIndex = 4;
            this.label2.Text = "MAKE YOUR PIZZA";
            // 
            // Grp_Crust
            // 
            this.Grp_Crust.BackColor = System.Drawing.Color.BurlyWood;
            this.Grp_Crust.Controls.Add(this.label7);
            this.Grp_Crust.Controls.Add(this.label8);
            this.Grp_Crust.Controls.Add(this.Rd_Thick);
            this.Grp_Crust.Controls.Add(this.Rd_Thin);
            this.Grp_Crust.Font = new System.Drawing.Font("Showcard Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Grp_Crust.Location = new System.Drawing.Point(13, 275);
            this.Grp_Crust.Name = "Grp_Crust";
            this.Grp_Crust.Size = new System.Drawing.Size(222, 121);
            this.Grp_Crust.TabIndex = 5;
            this.Grp_Crust.TabStop = false;
            this.Grp_Crust.Text = "Crust Type : ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Stencil", 9F);
            this.label7.Location = new System.Drawing.Point(156, 70);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(58, 21);
            this.label7.TabIndex = 6;
            this.label7.Text = "...10$";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Stencil", 9F);
            this.label8.Location = new System.Drawing.Point(165, 33);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(48, 21);
            this.label8.TabIndex = 5;
            this.label8.Text = "...0$";
            // 
            // Rd_Thick
            // 
            this.Rd_Thick.AutoSize = true;
            this.Rd_Thick.Font = new System.Drawing.Font("Stencil", 10F);
            this.Rd_Thick.Location = new System.Drawing.Point(7, 68);
            this.Rd_Thick.Name = "Rd_Thick";
            this.Rd_Thick.Size = new System.Drawing.Size(151, 28);
            this.Rd_Thick.TabIndex = 1;
            this.Rd_Thick.TabStop = true;
            this.Rd_Thick.Tag = "10";
            this.Rd_Thick.Text = "Thick Type";
            this.Rd_Thick.UseVisualStyleBackColor = true;
            this.Rd_Thick.CheckedChanged += new System.EventHandler(this.Rd_Thick_CheckedChanged);
            // 
            // Rd_Thin
            // 
            this.Rd_Thin.AutoSize = true;
            this.Rd_Thin.Checked = true;
            this.Rd_Thin.Font = new System.Drawing.Font("Stencil", 10F);
            this.Rd_Thin.Location = new System.Drawing.Point(7, 29);
            this.Rd_Thin.Name = "Rd_Thin";
            this.Rd_Thin.Size = new System.Drawing.Size(137, 28);
            this.Rd_Thin.TabIndex = 0;
            this.Rd_Thin.TabStop = true;
            this.Rd_Thin.Tag = "0";
            this.Rd_Thin.Text = "Thin Type";
            this.Rd_Thin.UseVisualStyleBackColor = true;
            this.Rd_Thin.CheckedChanged += new System.EventHandler(this.Rd_Thin_CheckedChanged);
            // 
            // Grp_WhereToEat
            // 
            this.Grp_WhereToEat.BackColor = System.Drawing.Color.BurlyWood;
            this.Grp_WhereToEat.Controls.Add(this.Rd_EatIn);
            this.Grp_WhereToEat.Controls.Add(this.Rd_TakeOut);
            this.Grp_WhereToEat.Font = new System.Drawing.Font("Showcard Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Grp_WhereToEat.Location = new System.Drawing.Point(320, 275);
            this.Grp_WhereToEat.Name = "Grp_WhereToEat";
            this.Grp_WhereToEat.Size = new System.Drawing.Size(301, 101);
            this.Grp_WhereToEat.TabIndex = 6;
            this.Grp_WhereToEat.TabStop = false;
            this.Grp_WhereToEat.Text = "Where To Eat : ";
            // 
            // Rd_EatIn
            // 
            this.Rd_EatIn.AutoSize = true;
            this.Rd_EatIn.Font = new System.Drawing.Font("Stencil", 10F);
            this.Rd_EatIn.Location = new System.Drawing.Point(6, 52);
            this.Rd_EatIn.Name = "Rd_EatIn";
            this.Rd_EatIn.Size = new System.Drawing.Size(97, 28);
            this.Rd_EatIn.TabIndex = 0;
            this.Rd_EatIn.TabStop = true;
            this.Rd_EatIn.Tag = "0";
            this.Rd_EatIn.Text = "Eat In";
            this.Rd_EatIn.UseVisualStyleBackColor = true;
            this.Rd_EatIn.CheckedChanged += new System.EventHandler(this.Rd_EatIn_CheckedChanged);
            // 
            // Rd_TakeOut
            // 
            this.Rd_TakeOut.AutoSize = true;
            this.Rd_TakeOut.Font = new System.Drawing.Font("Stencil", 10F);
            this.Rd_TakeOut.Location = new System.Drawing.Point(158, 52);
            this.Rd_TakeOut.Name = "Rd_TakeOut";
            this.Rd_TakeOut.Size = new System.Drawing.Size(130, 28);
            this.Rd_TakeOut.TabIndex = 1;
            this.Rd_TakeOut.TabStop = true;
            this.Rd_TakeOut.Tag = "0";
            this.Rd_TakeOut.Text = "Take Out";
            this.Rd_TakeOut.UseVisualStyleBackColor = true;
            this.Rd_TakeOut.CheckedChanged += new System.EventHandler(this.Rd_TakeOut_CheckedChanged);
            // 
            // Grp_Topping
            // 
            this.Grp_Topping.BackColor = System.Drawing.Color.BurlyWood;
            this.Grp_Topping.Controls.Add(this.label13);
            this.Grp_Topping.Controls.Add(this.label12);
            this.Grp_Topping.Controls.Add(this.label11);
            this.Grp_Topping.Controls.Add(this.label10);
            this.Grp_Topping.Controls.Add(this.label9);
            this.Grp_Topping.Controls.Add(this.label6);
            this.Grp_Topping.Controls.Add(this.Chk_GreenPeppers);
            this.Grp_Topping.Controls.Add(this.Chk_Tomatoes);
            this.Grp_Topping.Controls.Add(this.Chk_Olives);
            this.Grp_Topping.Controls.Add(this.Chk_Mushrooms);
            this.Grp_Topping.Controls.Add(this.Chk_Onions);
            this.Grp_Topping.Controls.Add(this.Chk_ExtraChees);
            this.Grp_Topping.Font = new System.Drawing.Font("Showcard Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Grp_Topping.Location = new System.Drawing.Point(282, 85);
            this.Grp_Topping.Name = "Grp_Topping";
            this.Grp_Topping.Size = new System.Drawing.Size(401, 151);
            this.Grp_Topping.TabIndex = 7;
            this.Grp_Topping.TabStop = false;
            this.Grp_Topping.Text = "Topping : ";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Stencil", 9F);
            this.label13.Location = new System.Drawing.Point(358, 70);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(42, 21);
            this.label13.TabIndex = 18;
            this.label13.Text = "..5$";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Stencil", 9F);
            this.label12.Location = new System.Drawing.Point(358, 109);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(42, 21);
            this.label12.TabIndex = 17;
            this.label12.Text = "..5$";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Stencil", 9F);
            this.label11.Location = new System.Drawing.Point(358, 26);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(42, 21);
            this.label11.TabIndex = 16;
            this.label11.Text = "..5$";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Stencil", 9F);
            this.label10.Location = new System.Drawing.Point(150, 107);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(42, 21);
            this.label10.TabIndex = 15;
            this.label10.Text = "..5$";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Stencil", 9F);
            this.label9.Location = new System.Drawing.Point(150, 69);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(42, 21);
            this.label9.TabIndex = 14;
            this.label9.Text = "..5$";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Stencil", 9F);
            this.label6.Location = new System.Drawing.Point(150, 31);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(42, 21);
            this.label6.TabIndex = 13;
            this.label6.Text = "..5$";
            // 
            // Chk_GreenPeppers
            // 
            this.Chk_GreenPeppers.AutoSize = true;
            this.Chk_GreenPeppers.Font = new System.Drawing.Font("Stencil", 10F);
            this.Chk_GreenPeppers.Location = new System.Drawing.Point(198, 107);
            this.Chk_GreenPeppers.Name = "Chk_GreenPeppers";
            this.Chk_GreenPeppers.Size = new System.Drawing.Size(192, 28);
            this.Chk_GreenPeppers.TabIndex = 12;
            this.Chk_GreenPeppers.Tag = "5";
            this.Chk_GreenPeppers.Text = "Green Peppers";
            this.Chk_GreenPeppers.UseVisualStyleBackColor = true;
            this.Chk_GreenPeppers.CheckedChanged += new System.EventHandler(this.Chk_GreenPeppers_CheckedChanged);
            // 
            // Chk_Tomatoes
            // 
            this.Chk_Tomatoes.AutoSize = true;
            this.Chk_Tomatoes.Font = new System.Drawing.Font("Stencil", 10F);
            this.Chk_Tomatoes.Location = new System.Drawing.Point(198, 70);
            this.Chk_Tomatoes.Name = "Chk_Tomatoes";
            this.Chk_Tomatoes.Size = new System.Drawing.Size(137, 28);
            this.Chk_Tomatoes.TabIndex = 11;
            this.Chk_Tomatoes.Tag = "5";
            this.Chk_Tomatoes.Text = "Tomatoes";
            this.Chk_Tomatoes.UseVisualStyleBackColor = true;
            this.Chk_Tomatoes.CheckedChanged += new System.EventHandler(this.Chk_Tomatoes_CheckedChanged);
            // 
            // Chk_Olives
            // 
            this.Chk_Olives.AutoSize = true;
            this.Chk_Olives.Font = new System.Drawing.Font("Stencil", 10F);
            this.Chk_Olives.Location = new System.Drawing.Point(198, 29);
            this.Chk_Olives.Name = "Chk_Olives";
            this.Chk_Olives.Size = new System.Drawing.Size(103, 28);
            this.Chk_Olives.TabIndex = 10;
            this.Chk_Olives.Tag = "5";
            this.Chk_Olives.Text = "Olives";
            this.Chk_Olives.UseVisualStyleBackColor = true;
            this.Chk_Olives.CheckedChanged += new System.EventHandler(this.Chk_Olives_CheckedChanged);
            // 
            // Chk_Mushrooms
            // 
            this.Chk_Mushrooms.AutoSize = true;
            this.Chk_Mushrooms.Font = new System.Drawing.Font("Stencil", 10F);
            this.Chk_Mushrooms.Location = new System.Drawing.Point(6, 107);
            this.Chk_Mushrooms.Name = "Chk_Mushrooms";
            this.Chk_Mushrooms.Size = new System.Drawing.Size(159, 28);
            this.Chk_Mushrooms.TabIndex = 9;
            this.Chk_Mushrooms.Tag = "5";
            this.Chk_Mushrooms.Text = "Mushrooms";
            this.Chk_Mushrooms.UseVisualStyleBackColor = true;
            this.Chk_Mushrooms.CheckedChanged += new System.EventHandler(this.Chk_Mushrooms_CheckedChanged);
            // 
            // Chk_Onions
            // 
            this.Chk_Onions.AutoSize = true;
            this.Chk_Onions.Font = new System.Drawing.Font("Stencil", 10F);
            this.Chk_Onions.Location = new System.Drawing.Point(6, 68);
            this.Chk_Onions.Name = "Chk_Onions";
            this.Chk_Onions.Size = new System.Drawing.Size(107, 28);
            this.Chk_Onions.TabIndex = 8;
            this.Chk_Onions.Tag = "5";
            this.Chk_Onions.Text = "Onions";
            this.Chk_Onions.UseVisualStyleBackColor = true;
            this.Chk_Onions.CheckedChanged += new System.EventHandler(this.Chk_Onions_CheckedChanged);
            // 
            // groupBox5
            // 
            this.groupBox5.BackColor = System.Drawing.Color.BurlyWood;
            this.groupBox5.Controls.Add(this.label18);
            this.groupBox5.Controls.Add(this.numericUpDown1);
            this.groupBox5.Controls.Add(this.Lb_WhereToEat);
            this.groupBox5.Controls.Add(this.Lb_CrustName);
            this.groupBox5.Controls.Add(this.Lb_ToppingsName);
            this.groupBox5.Controls.Add(this.Lb_SizeName);
            this.groupBox5.Controls.Add(this.Lb_Price);
            this.groupBox5.Controls.Add(this.label17);
            this.groupBox5.Controls.Add(this.label16);
            this.groupBox5.Controls.Add(this.label15);
            this.groupBox5.Controls.Add(this.label14);
            this.groupBox5.Controls.Add(this.label1);
            this.groupBox5.Font = new System.Drawing.Font("Showcard Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(689, 85);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(275, 355);
            this.groupBox5.TabIndex = 8;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Order Summary";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Stencil", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.Color.Black;
            this.label18.Location = new System.Drawing.Point(17, 290);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(166, 24);
            this.label18.TabIndex = 12;
            this.label18.Text = "Count Of Pizza ";
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(21, 317);
            this.numericUpDown1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(120, 32);
            this.numericUpDown1.TabIndex = 12;
            this.numericUpDown1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // Lb_WhereToEat
            // 
            this.Lb_WhereToEat.AutoSize = true;
            this.Lb_WhereToEat.Font = new System.Drawing.Font("Stencil", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lb_WhereToEat.Location = new System.Drawing.Point(156, 224);
            this.Lb_WhereToEat.Name = "Lb_WhereToEat";
            this.Lb_WhereToEat.Size = new System.Drawing.Size(13, 19);
            this.Lb_WhereToEat.TabIndex = 11;
            this.Lb_WhereToEat.Text = " ";
            // 
            // Lb_CrustName
            // 
            this.Lb_CrustName.AutoSize = true;
            this.Lb_CrustName.Font = new System.Drawing.Font("Stencil", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lb_CrustName.Location = new System.Drawing.Point(138, 190);
            this.Lb_CrustName.Name = "Lb_CrustName";
            this.Lb_CrustName.Size = new System.Drawing.Size(0, 19);
            this.Lb_CrustName.TabIndex = 10;
            // 
            // Lb_ToppingsName
            // 
            this.Lb_ToppingsName.Font = new System.Drawing.Font("Stencil", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lb_ToppingsName.Location = new System.Drawing.Point(32, 93);
            this.Lb_ToppingsName.Name = "Lb_ToppingsName";
            this.Lb_ToppingsName.Size = new System.Drawing.Size(228, 81);
            this.Lb_ToppingsName.TabIndex = 9;
            // 
            // Lb_SizeName
            // 
            this.Lb_SizeName.AutoSize = true;
            this.Lb_SizeName.Font = new System.Drawing.Font("Stencil", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lb_SizeName.Location = new System.Drawing.Point(96, 44);
            this.Lb_SizeName.Name = "Lb_SizeName";
            this.Lb_SizeName.Size = new System.Drawing.Size(0, 19);
            this.Lb_SizeName.TabIndex = 8;
            // 
            // Lb_Price
            // 
            this.Lb_Price.Font = new System.Drawing.Font("Stencil", 28F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lb_Price.ForeColor = System.Drawing.Color.Red;
            this.Lb_Price.Location = new System.Drawing.Point(179, 281);
            this.Lb_Price.Name = "Lb_Price";
            this.Lb_Price.Size = new System.Drawing.Size(96, 74);
            this.Lb_Price.TabIndex = 7;
            this.Lb_Price.Text = "0$";
            this.Lb_Price.Click += new System.EventHandler(this.Lb_Price_Click);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Stencil", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.Color.Black;
            this.label17.Location = new System.Drawing.Point(17, 258);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(150, 24);
            this.label17.TabIndex = 6;
            this.label17.Text = "Total Price : ";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Stencil", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.Black;
            this.label16.Location = new System.Drawing.Point(17, 224);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(166, 24);
            this.label16.TabIndex = 5;
            this.label16.Text = "Where to Eat : ";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Stencil", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.Black;
            this.label15.Location = new System.Drawing.Point(17, 187);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(143, 24);
            this.label15.TabIndex = 4;
            this.label15.Text = "Crust Type : ";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Stencil", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.Black;
            this.label14.Location = new System.Drawing.Point(17, 74);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(110, 24);
            this.label14.TabIndex = 3;
            this.label14.Text = "Topping : ";
            // 
            // Btn_ResetForm
            // 
            this.Btn_ResetForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_ResetForm.Location = new System.Drawing.Point(478, 393);
            this.Btn_ResetForm.Name = "Btn_ResetForm";
            this.Btn_ResetForm.Size = new System.Drawing.Size(118, 47);
            this.Btn_ResetForm.TabIndex = 10;
            this.Btn_ResetForm.Text = "Reset Form";
            this.Btn_ResetForm.UseVisualStyleBackColor = true;
            this.Btn_ResetForm.Click += new System.EventHandler(this.Btn_ResetForm_Click);
            // 
            // Btn_OrderPizza
            // 
            this.Btn_OrderPizza.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_OrderPizza.Location = new System.Drawing.Point(326, 393);
            this.Btn_OrderPizza.Name = "Btn_OrderPizza";
            this.Btn_OrderPizza.Size = new System.Drawing.Size(123, 47);
            this.Btn_OrderPizza.TabIndex = 11;
            this.Btn_OrderPizza.Text = "Order Pizza";
            this.Btn_OrderPizza.UseVisualStyleBackColor = true;
            this.Btn_OrderPizza.Click += new System.EventHandler(this.Btn_OrderPizza_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HighlightText;
            this.BackgroundImage = global::RepeatPizzaProject.Properties.Resources._1779095557905;
            this.ClientSize = new System.Drawing.Size(976, 460);
            this.Controls.Add(this.Btn_OrderPizza);
            this.Controls.Add(this.Btn_ResetForm);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.Grp_Topping);
            this.Controls.Add(this.Grp_WhereToEat);
            this.Controls.Add(this.Grp_Crust);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Grp_Size);
            this.Font = new System.Drawing.Font("Stencil", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Form1";
            this.Text = "Order Pizza";
            this.Grp_Size.ResumeLayout(false);
            this.Grp_Size.PerformLayout();
            this.Grp_Crust.ResumeLayout(false);
            this.Grp_Crust.PerformLayout();
            this.Grp_WhereToEat.ResumeLayout(false);
            this.Grp_WhereToEat.PerformLayout();
            this.Grp_Topping.ResumeLayout(false);
            this.Grp_Topping.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton Rd_Small;
        private System.Windows.Forms.CheckBox Chk_ExtraChees;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox Grp_Size;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton Rd_Medium;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RadioButton Rd_Large;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox Grp_Crust;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.RadioButton Rd_Thick;
        private System.Windows.Forms.RadioButton Rd_Thin;
        private System.Windows.Forms.GroupBox Grp_WhereToEat;
        private System.Windows.Forms.RadioButton Rd_EatIn;
        private System.Windows.Forms.RadioButton Rd_TakeOut;
        private System.Windows.Forms.GroupBox Grp_Topping;
        private System.Windows.Forms.CheckBox Chk_Mushrooms;
        private System.Windows.Forms.CheckBox Chk_Onions;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.CheckBox Chk_GreenPeppers;
        private System.Windows.Forms.CheckBox Chk_Tomatoes;
        private System.Windows.Forms.CheckBox Chk_Olives;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label Lb_Price;
        private System.Windows.Forms.Button Btn_ResetForm;
        private System.Windows.Forms.Label Lb_WhereToEat;
        private System.Windows.Forms.Label Lb_CrustName;
        private System.Windows.Forms.Label Lb_ToppingsName;
        private System.Windows.Forms.Label Lb_SizeName;
        private System.Windows.Forms.Button Btn_OrderPizza;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
    }
}

