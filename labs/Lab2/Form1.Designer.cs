namespace OOP_lab2;

partial class Form1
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
        components = new System.ComponentModel.Container();
        
        btnAdd = new Button();
        btnAdd.Text = "Добавить фигуру";
        btnAdd.Location = new System.Drawing.Point(10, 10);
        btnAdd.Size = new System.Drawing.Size(140, 35);
        btnAdd.Click += BtnAdd_Click;
        
        btnClear = new Button();
        btnClear.Text = "Очистить";
        btnClear.Location = new System.Drawing.Point(160, 10);
        btnClear.Size = new System.Drawing.Size(100, 35);
        btnClear.Click += BtnClear_Click;
        
        drawPanel = new Panel();
        drawPanel.Location = new System.Drawing.Point(0, 55);
        drawPanel.Size = new System.Drawing.Size(800, 395);
        drawPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom 
                                            | AnchorStyles.Left | AnchorStyles.Right;
        drawPanel.BackColor = System.Drawing.Color.White;
        drawPanel.BorderStyle = BorderStyle.FixedSingle;
        drawPanel.Paint += DrawPanel_Paint;
        
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(800, 450);
        Text = "Графический редактор";
        StartPosition = FormStartPosition.CenterScreen;
        
        Controls.Add(btnAdd);
        Controls.Add(btnClear);
        Controls.Add(drawPanel);
    }

    #endregion

    private Button btnAdd;
    private Button btnClear;
    private Panel drawPanel;
}