using System.Security.Cryptography.X509Certificates;
using ArcherTools_0._0._1.methods.powerhouse;

namespace ArcherTools_0._0._1.forms
{
    public partial class ReceivingRulesGUI : Form
    {
        public static ReceivingRulesGUI MainInstance { get; } = new ReceivingRulesGUI();

        public ReceivingRulesManager? Manager { get; private set; }

        public ReceivingRulesGUI(ReceivingRulesManager rulesManagerInstance) : this()
        {
            Manager = rulesManagerInstance;
            Manager.ReceivingRules.CollectionChanged += (sender, e) =>
            {
                RefreshRules();
            };
            RefreshRules();
        }
        public ReceivingRulesGUI()
        {
            InitializeComponent();
            title_Label.Text = "Receiving Rules Manager";
            description_Label.Text = "Manage the rules that determine how incoming items are processed based on their properties.";
        }

        public void LoadRule(ReceivingRule rule)
        {
            static Label CreateGenericLabel(string text)
            {
                return new Label()
                {
                    Text = text,
                    AutoSize = true,
                };
            }

            var mainPanel = new Panel()
            {
                Name = $"panel_rule_{rule.Id}",
                Width = 480,
                Height = 250,
                BorderStyle = BorderStyle.FixedSingle,
                AutoScroll = true,
            };
            var upperPanel = new Panel()
            {
                Name = $"panel_rule_upper_{rule.Id}",
                Dock = DockStyle.Top,
            };

            mainPanel.Controls.Add(upperPanel);

            var ruleTitle = new TextBox()
            {
                Name = $"textbox_rule_title_{rule.Id}",
                Text = $"{rule.Name}",
                BorderStyle = BorderStyle.None,
                ForeColor = Color.WhiteSmoke,
                BackColor = this.FindForm()?.BackColor ?? Color.Black,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                DataBindings = { new Binding("Text", rule, "Name", false, DataSourceUpdateMode.OnPropertyChanged) },
                Dock = DockStyle.Top,
            };

            upperPanel.Controls.Add(ruleTitle);

            var ruleActiveCheckbox = new CheckBox()
            {
                Name = $"checkbox_rule_active_{rule.Id}",
                Text = "Active",
                Checked = rule.Active,
                Dock = DockStyle.Top,
            };

            ruleActiveCheckbox.CheckedChanged += (sender, e) =>
            {
                rule.Active = ruleActiveCheckbox.Checked;
                rule.Serialize();
            };

            upperPanel.Controls.Add(ruleActiveCheckbox);

            var removeRuleButton = new Button()
            {
                Name = $"button_remove_rule_{rule.Id}",
                Text = "Remove Rule",
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = {BorderColor = Color.Red, BorderSize = 1},
                Dock = DockStyle.Bottom,
            };

            removeRuleButton.Click += (sender, e) =>
            {
                var confirmResult = MessageBox.Show($"Are you sure to delete the rule '{rule.Name}'?", "Confirm Delete", MessageBoxButtons.YesNo);
                if (confirmResult == DialogResult.Yes)
                {
                    ReceivingRulesManager.MainInstance.RemoveReceivingRule(rule);
                    mainPanel.Dispose();
                }
            };

            // FlowLayoutPanel for the rule details

            var rulesFlowPanel = new FlowLayoutPanel()
            {
                Dock = DockStyle.Bottom,
                FlowDirection = FlowDirection.TopDown,
                AutoScroll = false,
                Height = 180
            };

            mainPanel.Controls.Add(rulesFlowPanel);
            mainPanel.Controls.Add(removeRuleButton);

            var ownerLabel = CreateGenericLabel($"Owner:");
            var ownerTxtBox = new TextBox()
            {
                Name = $"textbox_rule_owner_{rule.Id}",
                Text = rule.Owner,
                BackColor = Color.FromArgb(32, 32, 32),
                ForeColor = Color.WhiteSmoke,
                Width = 200,
                DataBindings = { new Binding("Text", rule, "Owner", false, DataSourceUpdateMode.OnPropertyChanged) },
            };

            rulesFlowPanel.Controls.Add(ownerLabel);
            rulesFlowPanel.Controls.Add(ownerTxtBox);

            var filterTypeLabel = CreateGenericLabel($"Filter Type:");
            var filterTypeComboBox = new ComboBox()
            {
                Name = $"combobox_rule_filtertype_{rule.Id}",
                Width = 200,
                BackColor = Color.FromArgb(32, 32, 32),
                ForeColor = Color.WhiteSmoke,
                DropDownStyle = ComboBoxStyle.DropDownList,
                DataSource = Enum.GetValues(typeof(PropertyFilterType)),
                SelectedItem = rule.FilterType,
                FlatStyle = FlatStyle.Flat
            };
            filterTypeComboBox.SelectedIndexChanged += (sender, e) =>
            {
                rule.FilterType = (PropertyFilterType)filterTypeComboBox.SelectedItem;
                rule.Serialize();
            };
            rulesFlowPanel.Controls.Add(filterTypeLabel);
            rulesFlowPanel.Controls.Add(filterTypeComboBox);

            var filterConditionLabel = CreateGenericLabel($"Filter Condition:");
            var filterConditionComboBox = new ComboBox()
            {
                Name = $"combobox_rule_filtercondition_{rule.Id}",
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(32, 32, 32),
                ForeColor = Color.WhiteSmoke,
                DataSource = Enum.GetValues(typeof(FilterCondition)),
                SelectedItem = rule.PropertyFilterCondition,
                FlatStyle = FlatStyle.Flat
            };
            filterConditionComboBox.SelectedIndexChanged += (sender, e) =>
            {
                rule.PropertyFilterCondition = (FilterCondition)filterConditionComboBox.SelectedItem;
                rule.Serialize();
            };
            rulesFlowPanel.Controls.Add(filterConditionLabel);
            rulesFlowPanel.Controls.Add(filterConditionComboBox);

            var filterValueLabel = CreateGenericLabel($"Filter Value:");
            var filterValueTxtBox = new TextBox()
            {
                Name = $"textbox_rule_filtervalue_{rule.Id}",
                Text = rule.PropertyFilterValue,
                BackColor = Color.FromArgb(32, 32, 32),
                ForeColor = Color.WhiteSmoke,
                Width = 200,
                DataBindings = { new Binding("Text", rule, "PropertyFilterValue", false, DataSourceUpdateMode.OnPropertyChanged) },
            };
            rulesFlowPanel.Controls.Add(filterValueLabel);
            rulesFlowPanel.Controls.Add(filterValueTxtBox);

            RulesFlowLayoutPanel.Controls.Add(mainPanel);

        }

        public void RefreshRules()
        {
            RulesFlowLayoutPanel.Controls.Clear();

            if (Manager == null)
                return;

            foreach (var rule in Manager.ReceivingRules)
            {
                LoadRule(rule);
            }
        }

        private void AddRule_Click(object sender, EventArgs e)
        {
            Manager?.NewReceivingRule();
        }
    }
}
