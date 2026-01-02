namespace GuessGameSingle.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblUser = new Label();
        grpDifficulty = new GroupBox();
        radio5 = new RadioButton();
        radio4 = new RadioButton();
        radio3 = new RadioButton();
        lblSecret = new Label();
        txtGuess = new TextBox();
        btnSubmit = new Button();
        panelKeypad = new FlowLayoutPanel();
        btnBack = new Button();
        btnClear = new Button();
        panelFeedback = new FlowLayoutPanel();
        listScores = new ListView();
        colUser = new ColumnHeader();
        colScore = new ColumnHeader();
        colTime = new ColumnHeader();
        lblTop = new Label();
        lblLegend = new Label();
        button1 = new Button();
        button2 = new Button();
        button3 = new Button();
        button4 = new Button();
        button5 = new Button();
        button6 = new Button();
        button7 = new Button();
        button8 = new Button();
        button9 = new Button();
        button10 = new Button();
        grpDifficulty.SuspendLayout();
        panelKeypad.SuspendLayout();
        SuspendLayout();
        // 
        // lblUser
        // 
        lblUser.AutoSize = true;
        lblUser.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblUser.Location = new Point(14, 12);
        lblUser.Name = "lblUser";
        lblUser.Size = new Size(75, 23);
        lblUser.TabIndex = 0;
        lblUser.Text = "Oyuncu:";
        // 
        // grpDifficulty
        // 
        grpDifficulty.Controls.Add(radio5);
        grpDifficulty.Controls.Add(radio4);
        grpDifficulty.Controls.Add(radio3);
        grpDifficulty.Location = new Point(14, 53);
        grpDifficulty.Margin = new Padding(3, 4, 3, 4);
        grpDifficulty.Name = "grpDifficulty";
        grpDifficulty.Padding = new Padding(3, 4, 3, 4);
        grpDifficulty.Size = new Size(229, 73);
        grpDifficulty.TabIndex = 1;
        grpDifficulty.TabStop = false;
        grpDifficulty.Text = "Zorluk";
        // 
        // radio5
        // 
        radio5.AutoSize = true;
        radio5.Location = new Point(158, 29);
        radio5.Margin = new Padding(3, 4, 3, 4);
        radio5.Name = "radio5";
        radio5.Size = new Size(74, 24);
        radio5.TabIndex = 2;
        radio5.TabStop = true;
        radio5.Text = "5 hane";
        radio5.UseVisualStyleBackColor = true;
        radio5.CheckedChanged += DifficultyChanged;
        // 
        // radio4
        // 
        radio4.AutoSize = true;
        radio4.Location = new Point(85, 29);
        radio4.Margin = new Padding(3, 4, 3, 4);
        radio4.Name = "radio4";
        radio4.Size = new Size(74, 24);
        radio4.TabIndex = 1;
        radio4.TabStop = true;
        radio4.Text = "4 hane";
        radio4.UseVisualStyleBackColor = true;
        radio4.CheckedChanged += DifficultyChanged;
        // 
        // radio3
        // 
        radio3.AutoSize = true;
        radio3.Location = new Point(11, 29);
        radio3.Margin = new Padding(3, 4, 3, 4);
        radio3.Name = "radio3";
        radio3.Size = new Size(74, 24);
        radio3.TabIndex = 0;
        radio3.TabStop = true;
        radio3.Text = "3 hane";
        radio3.UseVisualStyleBackColor = true;
        radio3.CheckedChanged += DifficultyChanged;
        // 
        // lblSecret
        // 
        lblSecret.AutoSize = true;
        lblSecret.Font = new Font("Segoe UI", 10F);
        lblSecret.Location = new Point(14, 144);
        lblSecret.Name = "lblSecret";
        lblSecret.Size = new Size(85, 23);
        lblSecret.TabIndex = 2;
        lblSecret.Text = "Hedef: ---";
        // 
        // txtGuess
        // 
        txtGuess.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        txtGuess.Location = new Point(14, 180);
        txtGuess.Margin = new Padding(3, 4, 3, 4);
        txtGuess.MaxLength = 5;
        txtGuess.Name = "txtGuess";
        txtGuess.PlaceholderText = "Tahmin";
        txtGuess.Size = new Size(228, 47);
        txtGuess.TabIndex = 3;
        txtGuess.TextAlign = HorizontalAlignment.Center;
        txtGuess.KeyPress += txtGuess_KeyPress;
        // 
        // btnSubmit
        // 
        btnSubmit.BackColor = Color.MediumSeaGreen;
        btnSubmit.FlatStyle = FlatStyle.Flat;
        btnSubmit.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        btnSubmit.ForeColor = Color.White;
        btnSubmit.Location = new Point(14, 240);
        btnSubmit.Margin = new Padding(3, 4, 3, 4);
        btnSubmit.Name = "btnSubmit";
        btnSubmit.Size = new Size(229, 47);
        btnSubmit.TabIndex = 4;
        btnSubmit.Text = "Tahmin Et";
        btnSubmit.UseVisualStyleBackColor = false;
        btnSubmit.Click += btnSubmit_Click;
        // 
        // panelKeypad
        // 
        panelKeypad.Controls.Add(button1);
        panelKeypad.Controls.Add(button2);
        panelKeypad.Controls.Add(button3);
        panelKeypad.Controls.Add(button4);
        panelKeypad.Controls.Add(button5);
        panelKeypad.Controls.Add(button6);
        panelKeypad.Controls.Add(button7);
        panelKeypad.Controls.Add(button8);
        panelKeypad.Controls.Add(button9);
        panelKeypad.Controls.Add(button10);
        panelKeypad.Location = new Point(12, 295);
        panelKeypad.Margin = new Padding(3, 4, 3, 4);
        panelKeypad.Name = "panelKeypad";
        panelKeypad.Size = new Size(229, 240);
        panelKeypad.TabIndex = 5;
        // 
        // btnBack
        // 
        btnBack.Location = new Point(14, 553);
        btnBack.Margin = new Padding(3, 4, 3, 4);
        btnBack.Name = "btnBack";
        btnBack.Size = new Size(109, 40);
        btnBack.TabIndex = 6;
        btnBack.Text = "Sil";
        btnBack.UseVisualStyleBackColor = true;
        btnBack.Click += btnBack_Click;
        // 
        // btnClear
        // 
        btnClear.Location = new Point(134, 553);
        btnClear.Margin = new Padding(3, 4, 3, 4);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(109, 40);
        btnClear.TabIndex = 7;
        btnClear.Text = "Temizle";
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += btnClear_Click;
        // 
        // panelFeedback
        // 
        panelFeedback.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        panelFeedback.AutoSize = true;
        panelFeedback.Location = new Point(263, 47);
        panelFeedback.Margin = new Padding(3, 4, 3, 4);
        panelFeedback.Name = "panelFeedback";
        panelFeedback.Size = new Size(286, 67);
        panelFeedback.TabIndex = 8;
        // 
        // listScores
        // 
        listScores.Columns.AddRange(new ColumnHeader[] { colUser, colScore, colTime });
        listScores.FullRowSelect = true;
        listScores.GridLines = true;
        listScores.HeaderStyle = ColumnHeaderStyle.Nonclickable;
        listScores.Location = new Point(263, 160);
        listScores.Margin = new Padding(3, 4, 3, 4);
        listScores.Name = "listScores";
        listScores.Size = new Size(319, 432);
        listScores.TabIndex = 9;
        listScores.UseCompatibleStateImageBehavior = false;
        listScores.View = View.Details;
        // 
        // colUser
        // 
        colUser.Text = "Kullanıcı";
        colUser.Width = 110;
        // 
        // colScore
        // 
        colScore.Text = "Puan";
        colScore.Width = 70;
        // 
        // colTime
        // 
        colTime.Text = "Süre";
        colTime.Width = 80;
        // 
        // lblTop
        // 
        lblTop.AutoSize = true;
        lblTop.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTop.Location = new Point(263, 131);
        lblTop.Name = "lblTop";
        lblTop.Size = new Size(107, 23);
        lblTop.TabIndex = 10;
        lblTop.Text = "En iyi 5 skor";
        // 
        // lblLegend
        // 
        lblLegend.AutoSize = true;
        lblLegend.Font = new Font("Segoe UI", 9F);
        lblLegend.Location = new Point(263, 13);
        lblLegend.Name = "lblLegend";
        lblLegend.Size = new Size(584, 20);
        lblLegend.TabIndex = 11;
        lblLegend.Text = "Renkler: Yeşil=doğru yer | Mavi=doğru rakam yanlış yer | Sarı=fazla tekrar | Kırmızı=yok";
        // 
        // button1
        // 
        button1.Location = new Point(3, 3);
        button1.Name = "button1";
        button1.Size = new Size(96, 43);
        button1.TabIndex = 0;
        button1.Text = "1";
        button1.UseVisualStyleBackColor = true;
        button1.Click += DigitClick;
        // 
        // button2
        // 
        button2.Location = new Point(105, 3);
        button2.Name = "button2";
        button2.Size = new Size(56, 43);
        button2.TabIndex = 1;
        button2.Text = "2";
        button2.UseVisualStyleBackColor = true;
        button2.Click += DigitClick;
        // 
        // button3
        // 
        button3.Location = new Point(167, 3);
        button3.Name = "button3";
        button3.Size = new Size(45, 43);
        button3.TabIndex = 2;
        button3.Text = "3";
        button3.UseVisualStyleBackColor = true;
        button3.Click += DigitClick;
        // 
        // button4
        // 
        button4.Location = new Point(3, 52);
        button4.Name = "button4";
        button4.Size = new Size(45, 47);
        button4.TabIndex = 3;
        button4.Text = "4";
        button4.UseVisualStyleBackColor = true;
        button4.Click += DigitClick;
        // 
        // button5
        // 
        button5.Location = new Point(54, 52);
        button5.Name = "button5";
        button5.Size = new Size(45, 43);
        button5.TabIndex = 4;
        button5.Text = "5";
        button5.UseVisualStyleBackColor = true;
        button5.Click += DigitClick;
        // 
        // button6
        // 
        button6.Location = new Point(105, 52);
        button6.Name = "button6";
        button6.Size = new Size(107, 43);
        button6.TabIndex = 5;
        button6.Text = "6";
        button6.UseVisualStyleBackColor = true;
        button6.Click += DigitClick;
        // 
        // button7
        // 
        button7.Location = new Point(3, 105);
        button7.Name = "button7";
        button7.Size = new Size(45, 43);
        button7.TabIndex = 6;
        button7.Text = "7";
        button7.UseVisualStyleBackColor = true;
        button7.Click += DigitClick;
        // 
        // button8
        // 
        button8.Location = new Point(54, 105);
        button8.Name = "button8";
        button8.Size = new Size(57, 43);
        button8.TabIndex = 7;
        button8.Text = "8";
        button8.UseVisualStyleBackColor = true;
        button8.Click += DigitClick;
        // 
        // button9
        // 
        button9.Location = new Point(117, 105);
        button9.Name = "button9";
        button9.Size = new Size(95, 43);
        button9.TabIndex = 8;
        button9.Text = "9";
        button9.UseVisualStyleBackColor = true;
        button9.Click += DigitClick;
        // 
        // button10
        // 
        button10.Location = new Point(3, 154);
        button10.Name = "button10";
        button10.Size = new Size(220, 43);
        button10.TabIndex = 9;
        button10.Text = "0";
        button10.UseVisualStyleBackColor = true;
        button10.Click += DigitClick;
        // 
        // MainForm
        // 
        AcceptButton = btnSubmit;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(599, 615);
        Controls.Add(lblLegend);
        Controls.Add(lblTop);
        Controls.Add(listScores);
        Controls.Add(panelFeedback);
        Controls.Add(btnClear);
        Controls.Add(btnBack);
        Controls.Add(panelKeypad);
        Controls.Add(btnSubmit);
        Controls.Add(txtGuess);
        Controls.Add(lblSecret);
        Controls.Add(grpDifficulty);
        Controls.Add(lblUser);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        Margin = new Padding(3, 4, 3, 4);
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Sayı Tahmin Oyunu";
        Load += MainForm_Load;
        grpDifficulty.ResumeLayout(false);
        grpDifficulty.PerformLayout();
        panelKeypad.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();





    }

    #endregion

    private System.Windows.Forms.Label lblUser;
    private System.Windows.Forms.GroupBox grpDifficulty;
    private System.Windows.Forms.RadioButton radio5;
    private System.Windows.Forms.RadioButton radio4;
    private System.Windows.Forms.RadioButton radio3;
    private System.Windows.Forms.Label lblSecret;
    private System.Windows.Forms.TextBox txtGuess;
    private System.Windows.Forms.Button btnSubmit;
    private System.Windows.Forms.FlowLayoutPanel panelKeypad;
    private System.Windows.Forms.Button btnBack;
    private System.Windows.Forms.Button btnClear;
    private System.Windows.Forms.FlowLayoutPanel panelFeedback;
    private System.Windows.Forms.ListView listScores;
    private System.Windows.Forms.ColumnHeader colUser;
    private System.Windows.Forms.ColumnHeader colScore;
    private System.Windows.Forms.ColumnHeader colTime;
    private System.Windows.Forms.Label lblTop;
    private System.Windows.Forms.Label lblLegend;
    private Button button1;
    private Button button2;
    private Button button3;
    private Button button4;
    private Button button5;
    private Button button6;
    private Button button7;
    private Button button8;
    private Button button9;
    private Button button10;
}

