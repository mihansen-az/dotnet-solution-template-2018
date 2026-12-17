// Since this is a form private names for controls should be upper-camelcase
// ReSharper disable InconsistentNaming

// The IDE will keep adding the redundant qualifier so might as well ignore it
// ReSharper disable RedundantNameQualifier

// Again the IDE keeps adding this back so just ignore it
// ReSharper disable ArrangeThisQualifier

// Again the IDE keeps adding this back so just ignore it
// ReSharper disable RedundantDelegateCreation

// Again the IDE keeps adding this back so just ignore it
// ReSharper disable RedundantCast

// The IDE will eventually make the InitializeComponent complex enough to trigger this warning
// ReSharper disable FunctionComplexityOverflow

// Disable a few more that show due to the IDE
// RCS1032 - Remove redundant parentheses
// RCS1036 - Remove redundant empty line (depends on the R# configuration)
// RCS1037 - Remove trailing white-space
// RCS1114 - Remove redundant delegation creation
#pragma warning disable RCS1032, RCS1036, RCS1037, RCS1114

namespace Strata.SolutionTemplate.Wizard.Root.Form
{
  using System;
  using System.Collections.Generic;
  using System.Linq;
  using System.Text.RegularExpressions;
  using System.Windows.Forms;
  using Utility;
  using Utility.Template.Enum;
  using Utility.Template.Extension;

  public class UserInputForm : Form
  {
    private new Button CancelButton;

    private Label DatabaseConnectionStringLabel;
    private TextBox DatabaseConnectionStringTextBox;
    private Label DefaultClassNameLabel;
    private TextBox DefaultClassNameTextBox;
    private CheckBox IncludeSampleCodeCheckBox;
    private CheckBox IncludeTestProjectCheckBox;
    private RadioButton MvcRadioButton;
    private Label NamespaceLabel;
    private TextBox NamespaceTextBox;
    private Button OkButton;
    private Label ProjectNameLabel;
    private TextBox ProjectNameTextBox;
    private Label SolutionTypeLabel;
    private Panel SolutionTypePanel;
    private RadioButton UtilityLibraryRadioButton;
    private TextBox DestinationFolderTextBox;
    private Label DestinationFolderLabel;
    private ErrorProvider DatabaseConnectionErrorProvider;
    private System.ComponentModel.IContainer components;
    private CheckBox IncludeDatabaseCheckBox;
    private RadioButton WebApiRadioButton;

    private bool _namespaceEditedByUser;

    public UserInputForm()
    {
      InitializeComponent();
    }

    /// <summary>
    /// Root namespace for the generated solution. Pre-filled from the solution type and project name,
    /// but the user can type over it (e.g. "Contoso.Billing").
    /// </summary>
    public string Namespace => NamespaceTextBox.Text.Trim('.', ' ');

    public string DatabaseConnectionString { get; private set; }

    public string DefaultClassName { get; private set; }

    public string DestinationFolder { set => DestinationFolderTextBox.Text = value; }

    public bool IncludeDatabaseProject { get; private set; } = true;

    public bool IncludeSampleCode { get; private set; }

    public bool IncludeTestProject { get; private set; } = true;

    public string ProjectName { get => ProjectNameTextBox.Text; set => ProjectNameTextBox.Text = value; }

    public SolutionType SolutionType { get; private set; }

    private static void AllowAlphanumericOnly(object sender, bool allowDots = false)
    {
      const string AlphaRegEx = "[^a-zA-Z]";
      const string AlphawithDotsRegEx = "[^a-zA-Z.]";

      var textboxSender = (TextBox)sender;
      var cursorPosition = textboxSender.SelectionStart;

      textboxSender.Text = Regex.Replace(textboxSender.Text, allowDots ? AlphawithDotsRegEx : AlphaRegEx, string.Empty);
      textboxSender.SelectionStart = cursorPosition;
    }

    private static IEnumerable<T> GetAll<T>(Control control) where T : Control
    {
      var controls = control.Controls.Cast<Control>().Where(c => c.GetType() == typeof(T)).Cast<T>().ToList();

      return controls.SelectMany(GetAll<T>).Concat(controls);
    }

    private bool AllRequiredFieldsHaveValues()
    {
      return !string.IsNullOrWhiteSpace(NamespaceTextBox.Text)
             && !string.IsNullOrWhiteSpace(DefaultClassName)
             && !string.IsNullOrWhiteSpace(ProjectName)
             && GetAll<RadioButton>(SolutionTypePanel).Any(x => x.Checked);
    }

    private void DatabaseConnectionStringTextBox_TextChanged(object sender, EventArgs e)
    {
      DatabaseConnectionString = DatabaseConnectionStringTextBox.Text;

      if (string.IsNullOrEmpty(DatabaseConnectionString))
      {
        DatabaseConnectionErrorProvider.SetError(this.DatabaseConnectionStringTextBox, string.Empty);
        OkButton.Enabled = AllRequiredFieldsHaveValues();
      }
    }

    private void DefaultClassNameTextBox_TextChanged(object sender, EventArgs e)
    {
      AllowAlphanumericOnly(sender);

      DefaultClassName = DefaultClassNameTextBox.Text;

      OkButton.Enabled = EnableOkButton();
    }

    private void HandleRadioButtonChange(SolutionType solutionType)
    {
      SolutionType = solutionType;

      UpdateNamespace();

      OkButton.Enabled = EnableOkButton();
    }

    private bool EnableOkButton()
    {
      return AllRequiredFieldsHaveValues() && HasValidDatabaseConnectionString();
    }

    private void IncludeSampleCodeCheckBox_CheckedChanged(object sender, EventArgs e)
    {
      IncludeSampleCode = IncludeSampleCodeCheckBox.Checked;

      if (IncludeSampleCodeCheckBox.Checked)
      {
        MessageBox.Show("Not implemented");
      }
    }

    private void IncludeTestProjectCheckBox_CheckedChanged(object sender, EventArgs e)
    {
      IncludeTestProject = IncludeTestProjectCheckBox.Checked;
    }

    private void InitializeComponent()
    {
      this.components = new System.ComponentModel.Container();
      this.OkButton = new System.Windows.Forms.Button();
      this.CancelButton = new System.Windows.Forms.Button();
      this.NamespaceLabel = new System.Windows.Forms.Label();
      this.NamespaceTextBox = new System.Windows.Forms.TextBox();
      this.SolutionTypeLabel = new System.Windows.Forms.Label();
      this.WebApiRadioButton = new System.Windows.Forms.RadioButton();
      this.MvcRadioButton = new System.Windows.Forms.RadioButton();
      this.SolutionTypePanel = new System.Windows.Forms.Panel();
      this.UtilityLibraryRadioButton = new System.Windows.Forms.RadioButton();
      this.ProjectNameLabel = new System.Windows.Forms.Label();
      this.ProjectNameTextBox = new System.Windows.Forms.TextBox();
      this.DefaultClassNameLabel = new System.Windows.Forms.Label();
      this.DefaultClassNameTextBox = new System.Windows.Forms.TextBox();
      this.DatabaseConnectionStringTextBox = new System.Windows.Forms.TextBox();
      this.DatabaseConnectionStringLabel = new System.Windows.Forms.Label();
      this.IncludeTestProjectCheckBox = new System.Windows.Forms.CheckBox();
      this.IncludeSampleCodeCheckBox = new System.Windows.Forms.CheckBox();
      this.DestinationFolderTextBox = new System.Windows.Forms.TextBox();
      this.DestinationFolderLabel = new System.Windows.Forms.Label();
      this.DatabaseConnectionErrorProvider = new System.Windows.Forms.ErrorProvider(this.components);
      this.IncludeDatabaseCheckBox = new System.Windows.Forms.CheckBox();
      this.SolutionTypePanel.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.DatabaseConnectionErrorProvider)).BeginInit();
      this.SuspendLayout();
      // 
      // OkButton
      // 
      this.OkButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.OkButton.DialogResult = System.Windows.Forms.DialogResult.OK;
      this.OkButton.Enabled = false;
      this.OkButton.Location = new System.Drawing.Point(465, 200);
      this.OkButton.Name = "OkButton";
      this.OkButton.Size = new System.Drawing.Size(75, 23);
      this.OkButton.TabIndex = 0;
      this.OkButton.Text = "&OK";
      this.OkButton.UseVisualStyleBackColor = true;
      // 
      // CancelButton
      // 
      this.CancelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.CancelButton.CausesValidation = false;
      this.CancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.CancelButton.Location = new System.Drawing.Point(556, 200);
      this.CancelButton.Name = "CancelButton";
      this.CancelButton.Size = new System.Drawing.Size(75, 23);
      this.CancelButton.TabIndex = 1;
      this.CancelButton.Text = "Cancel";
      this.CancelButton.UseVisualStyleBackColor = true;
      // 
      // NamespaceLabel
      // 
      this.NamespaceLabel.AutoSize = true;
      this.NamespaceLabel.Location = new System.Drawing.Point(14, 70);
      this.NamespaceLabel.Name = "NamespaceLabel";
      this.NamespaceLabel.Size = new System.Drawing.Size(67, 13);
      this.NamespaceLabel.TabIndex = 2;
      this.NamespaceLabel.Text = "Namespace:";
      // 
      // NamespaceTextBox
      // 
      this.NamespaceTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.NamespaceTextBox.Location = new System.Drawing.Point(137, 66);
      this.NamespaceTextBox.Name = "NamespaceTextBox";
      this.NamespaceTextBox.Size = new System.Drawing.Size(493, 20);
      this.NamespaceTextBox.TabIndex = 3;
      this.NamespaceTextBox.TextChanged += new System.EventHandler(this.NamespaceTextBox_TextChanged);
      // 
      // SolutionTypeLabel
      // 
      this.SolutionTypeLabel.AutoSize = true;
      this.SolutionTypeLabel.Location = new System.Drawing.Point(-3, 4);
      this.SolutionTypeLabel.Name = "SolutionTypeLabel";
      this.SolutionTypeLabel.Size = new System.Drawing.Size(75, 13);
      this.SolutionTypeLabel.TabIndex = 4;
      this.SolutionTypeLabel.Text = "Solution Type:";
      // 
      // WebApiRadioButton
      // 
      this.WebApiRadioButton.AutoSize = true;
      this.WebApiRadioButton.Location = new System.Drawing.Point(217, 4);
      this.WebApiRadioButton.Name = "WebApiRadioButton";
      this.WebApiRadioButton.Size = new System.Drawing.Size(65, 17);
      this.WebApiRadioButton.TabIndex = 1;
      this.WebApiRadioButton.TabStop = true;
      this.WebApiRadioButton.Text = "&WebAPI";
      this.WebApiRadioButton.UseVisualStyleBackColor = true;
      this.WebApiRadioButton.CheckedChanged += new System.EventHandler(this.WebApiRadioButton_CheckedChanged);
      // 
      // MvcRadioButton
      // 
      this.MvcRadioButton.AutoSize = true;
      this.MvcRadioButton.Location = new System.Drawing.Point(121, 4);
      this.MvcRadioButton.Name = "MvcRadioButton";
      this.MvcRadioButton.Size = new System.Drawing.Size(90, 17);
      this.MvcRadioButton.TabIndex = 0;
      this.MvcRadioButton.TabStop = true;
      this.MvcRadioButton.Text = "&MVC Website";
      this.MvcRadioButton.UseVisualStyleBackColor = true;
      this.MvcRadioButton.CheckedChanged += new System.EventHandler(this.MvcRadioButton_CheckedChanged);
      // 
      // SolutionTypePanel
      // 
      this.SolutionTypePanel.Controls.Add(this.UtilityLibraryRadioButton);
      this.SolutionTypePanel.Controls.Add(this.WebApiRadioButton);
      this.SolutionTypePanel.Controls.Add(this.SolutionTypeLabel);
      this.SolutionTypePanel.Controls.Add(this.MvcRadioButton);
      this.SolutionTypePanel.Location = new System.Drawing.Point(17, 12);
      this.SolutionTypePanel.Name = "SolutionTypePanel";
      this.SolutionTypePanel.Size = new System.Drawing.Size(386, 25);
      this.SolutionTypePanel.TabIndex = 6;
      // 
      // UtilityLibraryRadioButton
      // 
      this.UtilityLibraryRadioButton.AutoSize = true;
      this.UtilityLibraryRadioButton.Location = new System.Drawing.Point(299, 4);
      this.UtilityLibraryRadioButton.Name = "UtilityLibraryRadioButton";
      this.UtilityLibraryRadioButton.Size = new System.Drawing.Size(84, 17);
      this.UtilityLibraryRadioButton.TabIndex = 5;
      this.UtilityLibraryRadioButton.TabStop = true;
      this.UtilityLibraryRadioButton.Text = "&Utility Library";
      this.UtilityLibraryRadioButton.UseVisualStyleBackColor = true;
      this.UtilityLibraryRadioButton.CheckedChanged += new System.EventHandler(this.UtilityLibraryRadioButton_CheckedChanged);
      // 
      // ProjectNameLabel
      // 
      this.ProjectNameLabel.AutoSize = true;
      this.ProjectNameLabel.Location = new System.Drawing.Point(14, 121);
      this.ProjectNameLabel.Name = "ProjectNameLabel";
      this.ProjectNameLabel.Size = new System.Drawing.Size(74, 13);
      this.ProjectNameLabel.TabIndex = 7;
      this.ProjectNameLabel.Text = "Project Name:";
      // 
      // ProjectNameTextBox
      // 
      this.ProjectNameTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.ProjectNameTextBox.Location = new System.Drawing.Point(137, 117);
      this.ProjectNameTextBox.Name = "ProjectNameTextBox";
      this.ProjectNameTextBox.ReadOnly = true;
      this.ProjectNameTextBox.Size = new System.Drawing.Size(493, 20);
      this.ProjectNameTextBox.TabIndex = 8;
      // 
      // DefaultClassNameLabel
      // 
      this.DefaultClassNameLabel.AutoSize = true;
      this.DefaultClassNameLabel.Location = new System.Drawing.Point(14, 147);
      this.DefaultClassNameLabel.Name = "DefaultClassNameLabel";
      this.DefaultClassNameLabel.Size = new System.Drawing.Size(103, 13);
      this.DefaultClassNameLabel.TabIndex = 9;
      this.DefaultClassNameLabel.Text = "Default &Class Name:";
      // 
      // DefaultClassNameTextBox
      // 
      this.DefaultClassNameTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.DefaultClassNameTextBox.Location = new System.Drawing.Point(137, 143);
      this.DefaultClassNameTextBox.Name = "DefaultClassNameTextBox";
      this.DefaultClassNameTextBox.Size = new System.Drawing.Size(493, 20);
      this.DefaultClassNameTextBox.TabIndex = 10;
      this.DefaultClassNameTextBox.TextChanged += new System.EventHandler(this.DefaultClassNameTextBox_TextChanged);
      // 
      // DatabaseConnectionStringTextBox
      // 
      this.DatabaseConnectionStringTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.DatabaseConnectionErrorProvider.SetIconPadding(this.DatabaseConnectionStringTextBox, 2);
      this.DatabaseConnectionStringTextBox.Location = new System.Drawing.Point(137, 169);
      this.DatabaseConnectionStringTextBox.Name = "DatabaseConnectionStringTextBox";
      this.DatabaseConnectionStringTextBox.Size = new System.Drawing.Size(493, 20);
      this.DatabaseConnectionStringTextBox.TabIndex = 12;
      this.DatabaseConnectionStringTextBox.TextChanged += new System.EventHandler(this.DatabaseConnectionStringTextBox_TextChanged);
      this.DatabaseConnectionStringTextBox.Validated += new System.EventHandler(this.DatabaseConnectionStringTextBox_Validated);
      // 
      // DatabaseConnectionStringLabel
      // 
      this.DatabaseConnectionStringLabel.AutoSize = true;
      this.DatabaseConnectionStringLabel.Location = new System.Drawing.Point(14, 173);
      this.DatabaseConnectionStringLabel.Name = "DatabaseConnectionStringLabel";
      this.DatabaseConnectionStringLabel.Size = new System.Drawing.Size(112, 13);
      this.DatabaseConnectionStringLabel.TabIndex = 11;
      this.DatabaseConnectionStringLabel.Text = "&DB Connection String:";
      // 
      // IncludeTestProjectCheckBox
      // 
      this.IncludeTestProjectCheckBox.AutoSize = true;
      this.IncludeTestProjectCheckBox.Checked = true;
      this.IncludeTestProjectCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
      this.IncludeTestProjectCheckBox.Location = new System.Drawing.Point(137, 44);
      this.IncludeTestProjectCheckBox.Name = "IncludeTestProjectCheckBox";
      this.IncludeTestProjectCheckBox.Size = new System.Drawing.Size(121, 17);
      this.IncludeTestProjectCheckBox.TabIndex = 13;
      this.IncludeTestProjectCheckBox.Text = "Include &Test Project";
      this.IncludeTestProjectCheckBox.UseVisualStyleBackColor = true;
      this.IncludeTestProjectCheckBox.CheckedChanged += new System.EventHandler(this.IncludeTestProjectCheckBox_CheckedChanged);
      // 
      // IncludeSampleCodeCheckBox
      // 
      this.IncludeSampleCodeCheckBox.AutoSize = true;
      this.IncludeSampleCodeCheckBox.Location = new System.Drawing.Point(286, 44);
      this.IncludeSampleCodeCheckBox.Name = "IncludeSampleCodeCheckBox";
      this.IncludeSampleCodeCheckBox.Size = new System.Drawing.Size(127, 17);
      this.IncludeSampleCodeCheckBox.TabIndex = 14;
      this.IncludeSampleCodeCheckBox.Text = "Include &Sample Code";
      this.IncludeSampleCodeCheckBox.UseVisualStyleBackColor = true;
      this.IncludeSampleCodeCheckBox.CheckedChanged += new System.EventHandler(this.IncludeSampleCodeCheckBox_CheckedChanged);
      // 
      // DestinationFolderTextBox
      // 
      this.DestinationFolderTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.DestinationFolderTextBox.Location = new System.Drawing.Point(137, 91);
      this.DestinationFolderTextBox.Name = "DestinationFolderTextBox";
      this.DestinationFolderTextBox.ReadOnly = true;
      this.DestinationFolderTextBox.Size = new System.Drawing.Size(493, 20);
      this.DestinationFolderTextBox.TabIndex = 16;
      // 
      // DestinationFolderLabel
      // 
      this.DestinationFolderLabel.AutoSize = true;
      this.DestinationFolderLabel.Location = new System.Drawing.Point(14, 95);
      this.DestinationFolderLabel.Name = "DestinationFolderLabel";
      this.DestinationFolderLabel.Size = new System.Drawing.Size(95, 13);
      this.DestinationFolderLabel.TabIndex = 15;
      this.DestinationFolderLabel.Text = "Destination Folder:";
      // 
      // DatabaseConnectionErrorProvider
      // 
      this.DatabaseConnectionErrorProvider.ContainerControl = this;
      // 
      // IncludeDatabaseCheckBox
      // 
      this.IncludeDatabaseCheckBox.AutoSize = true;
      this.IncludeDatabaseCheckBox.Checked = true;
      this.IncludeDatabaseCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
      this.IncludeDatabaseCheckBox.Location = new System.Drawing.Point(438, 44);
      this.IncludeDatabaseCheckBox.Name = "IncludeDatabaseCheckBox";
      this.IncludeDatabaseCheckBox.Size = new System.Drawing.Size(146, 17);
      this.IncludeDatabaseCheckBox.TabIndex = 17;
      this.IncludeDatabaseCheckBox.Text = "Include &Database Project";
      this.IncludeDatabaseCheckBox.UseVisualStyleBackColor = true;
      this.IncludeDatabaseCheckBox.CheckedChanged += new System.EventHandler(this.IncludeDatabaseCheckBox_CheckedChanged);
      // 
      // UserInputForm
      // 
      this.AcceptButton = this.OkButton;
      this.AutoSize = true;
      this.ClientSize = new System.Drawing.Size(654, 232);
      this.Controls.Add(this.IncludeDatabaseCheckBox);
      this.Controls.Add(this.DestinationFolderTextBox);
      this.Controls.Add(this.DestinationFolderLabel);
      this.Controls.Add(this.IncludeSampleCodeCheckBox);
      this.Controls.Add(this.IncludeTestProjectCheckBox);
      this.Controls.Add(this.DatabaseConnectionStringTextBox);
      this.Controls.Add(this.DatabaseConnectionStringLabel);
      this.Controls.Add(this.DefaultClassNameTextBox);
      this.Controls.Add(this.DefaultClassNameLabel);
      this.Controls.Add(this.ProjectNameTextBox);
      this.Controls.Add(this.ProjectNameLabel);
      this.Controls.Add(this.SolutionTypePanel);
      this.Controls.Add(this.NamespaceTextBox);
      this.Controls.Add(this.NamespaceLabel);
      this.Controls.Add(this.CancelButton);
      this.Controls.Add(this.OkButton);
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.MinimumSize = new System.Drawing.Size(670, 270);
      this.Name = "UserInputForm";
      this.ShowIcon = false;
      this.ShowInTaskbar = false;
      this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.UserInputForm_FormClosing);
      this.SolutionTypePanel.ResumeLayout(false);
      this.SolutionTypePanel.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)(this.DatabaseConnectionErrorProvider)).EndInit();
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    private void MvcRadioButton_CheckedChanged(object sender, EventArgs e)
    {
      HandleRadioButtonChange(SolutionType.MvcWebsite);
    }

    private void NamespaceTextBox_TextChanged(object sender, EventArgs e)
    {
      // Only react to typing; programmatic updates from UpdateNamespace() happen while the box isn't focused.
      if (!NamespaceTextBox.Focused) { return; }

      _namespaceEditedByUser = true;

      AllowAlphanumericOnly(sender, allowDots: true);

      OkButton.Enabled = EnableOkButton();
    }

    private void UpdateNamespace()
    {
      // Once the user has typed their own namespace, stop overwriting it.
      if (_namespaceEditedByUser) { return; }

      NamespaceTextBox.Text = SolutionType.GetDefaultRootNamespace() + (string.IsNullOrEmpty(ProjectName) ? string.Empty : $".{ProjectName}");
    }

    private void UserInputForm_FormClosing(object sender, FormClosingEventArgs e)
    {
      if (!EnableOkButton())
      {
        OkButton.Enabled = false;
        e.Cancel = true;
      }

      ProjectName = ProjectNameTextBox.Text;
    }

    private void UtilityLibraryRadioButton_CheckedChanged(object sender, EventArgs e)
    {
      HandleRadioButtonChange(SolutionType.UtilityLibrary);

      if (UtilityLibraryRadioButton.Checked)
      {
        MessageBox.Show("Not implemented");
      }
    }

    private void WebApiRadioButton_CheckedChanged(object sender, EventArgs e)
    {
      HandleRadioButtonChange(SolutionType.WebApi);
    }

    private bool HasValidDatabaseConnectionString() => string.IsNullOrEmpty(DatabaseConnectionStringTextBox.Text) || Database.ValidateSqlConnectionString(DatabaseConnectionStringTextBox.Text);

    private void DatabaseConnectionStringTextBox_Validated(object sender, EventArgs e)
    {
      DatabaseConnectionErrorProvider.SetError(this.DatabaseConnectionStringTextBox, HasValidDatabaseConnectionString() ? string.Empty : "Invalid connection string");

      OkButton.Enabled = EnableOkButton();
    }

    private void IncludeDatabaseCheckBox_CheckedChanged(object sender, EventArgs e)
    {
      IncludeDatabaseProject = IncludeDatabaseCheckBox.Checked;

      DatabaseConnectionStringTextBox.Enabled = IncludeDatabaseCheckBox.Checked;
    }
  }
}
