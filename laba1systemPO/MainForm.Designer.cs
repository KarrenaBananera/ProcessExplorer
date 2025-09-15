namespace laba1systemPO
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			_displayGrid = new DataGridView();
			_processCountLabel = new Label();
			_updateButton = new Button();
			((System.ComponentModel.ISupportInitialize)_displayGrid).BeginInit();
			SuspendLayout();
			// 
			// _displayGrid
			// 
			_displayGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			_displayGrid.BackgroundColor = SystemColors.ButtonFace;
			_displayGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			_displayGrid.Location = new Point(0, 1);
			_displayGrid.MinimumSize = new Size(200, 200);
			_displayGrid.Name = "_displayGrid";
			_displayGrid.RowHeadersWidth = 51;
			_displayGrid.Size = new Size(800, 411);
			_displayGrid.TabIndex = 0;
			// 
			// _processCountLabel
			// 
			_processCountLabel.Dock = DockStyle.Bottom;
			_processCountLabel.Location = new Point(0, 430);
			_processCountLabel.Name = "_processCountLabel";
			_processCountLabel.Size = new Size(800, 20);
			_processCountLabel.TabIndex = 1;
			_processCountLabel.Text = "Процессов: 0";
			// 
			// _updateButton
			// 
			_updateButton.Dock = DockStyle.Bottom;
			_updateButton.Location = new Point(0, 400);
			_updateButton.Name = "_updateButton";
			_updateButton.Size = new Size(800, 30);
			_updateButton.TabIndex = 2;
			_updateButton.Text = "Обновить";
			_updateButton.UseVisualStyleBackColor = true;
			// 
			// MainForm
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(_updateButton);
			Controls.Add(_processCountLabel);
			Controls.Add(_displayGrid);
			Name = "MainForm";
			Text = "Form1";
			((System.ComponentModel.ISupportInitialize)_displayGrid).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private DataGridView _displayGrid;
		private Label _processCountLabel;
		private Button _updateButton;
	}
}
