using System.Diagnostics;
using ArcherTools_0._0._1.office;

namespace ArcherTools_0._0._1.forms
{
    public partial class EmailProfileUI : Form
    {
        public static EmailProfileUI? Instance { get; private set; } = null;

        private Thread WorkingThread = null!; // Thread for running the email profile commands
        public bool IsBusy { get; set; } = false; // Flag to indicate if the profile is currently in use

        public EmailProfileUI()
        {
            InitializeComponent();
            Load += EmailProfileUI_Load;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.S))
            {
                // Your custom Ctrl+S logic here
                Debug.WriteLine("Ctrl+S pressed!");
                SaveCurrentProfile(); // your method
                return true; // mark as handled
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }



        private void SaveCurrentProfile()
        {
            EmailProfile? selectedProfile = EmailProfile.GetProfileByName(profiles_ComboBox.Text.Trim()); // Get the selected profile by name
            if (selectedProfile != null)
            {
                selectedProfile.Body = body_TextBox.Text;
                selectedProfile.Subject = subj_TextBox.Text;
                selectedProfile.To = to_TextBox.Text;
                selectedProfile.Cc = cc_TextBox.Text;
                selectedProfile.AssociatedTask = task_ComboBox.SelectedItem is string taskString && Enum.TryParse<AssociatedTask>(taskString, out AssociatedTask task) ? task : AssociatedTask.None; // Set the associated task from the ComboBox selection
                EmailProfile.AddProfile(selectedProfile); // Add the profile to the list
                selectedProfile.SaveProfile(); // Call the method to save the profile
                                               // Add logic to save the profile to a file or database if needed
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(profiles_ComboBox.Text))
                {
                    EmailProfile newProfile = new();
                    newProfile.ProfileName = profiles_ComboBox.Text.Trim();
                    newProfile.Body = body_TextBox.Text.Trim();
                    newProfile.Subject = subj_TextBox.Text.Trim();
                    newProfile.To = to_TextBox.Text.Trim();
                    newProfile.Cc = cc_TextBox.Text.Trim();
                    newProfile.AssociatedTask = task_ComboBox.SelectedItem is string taskString && Enum.TryParse<AssociatedTask>(taskString, out AssociatedTask task) ? task : AssociatedTask.None; // Set the associated task from the ComboBox selection
                    EmailProfile.AddProfile(newProfile); // Add the new profile to the list
                    newProfile.SaveProfile(); // Call the method to save the new profile
                }
            }
            Instance?.Refresh(); // Refresh the UI to reflect the changes
        }

        private void EmailProfileUI_Load(object? sender, EventArgs e)
        {
            Instance = this; // Set the static instance to this form
            profiles_ComboBox.DataSource = EmailProfile.Profiles; // Bind the ComboBox to the list of email profiles
            profiles_ComboBox.DisplayMember = "ProfileName"; // Set the display member for the ComboBox            
            profiles_ComboBox.SelectedIndexChanged += (s, args) =>
            {
                LoadProfile(profiles_ComboBox.SelectedIndex);
            };
            task_ComboBox.DataSource = Enum.GetNames(typeof(AssociatedTask)); // Bind the ComboBox to the AssociatedTask enum values
            task_ComboBox.SelectedIndexChanged += (s, args) =>
            {
                EmailProfile? selectedProfile = profiles_ComboBox.SelectedItem as EmailProfile;
                if (selectedProfile != null)
                {
                    if (Enum.TryParse<AssociatedTask>(task_ComboBox.SelectedItem.ToString(), out AssociatedTask task))
                    {
                        selectedProfile.AssociatedTask = task; // Set the associated task for the selected profile
                    }
                }
            };
            LoadProfile(0); // Set the default selected index to the first profile
            Instance?.Refresh();
            FormClosing += EmailProfileUI_FormClosing;


        }

        private void EmailProfileUI_FormClosing(object? sender, FormClosingEventArgs e)
        {
            Instance = null;
        }

        public void LoadProfile(int index)
        {
            try
            {
                profiles_ComboBox.SelectedIndex = index; // Set the selected index of the ComboBox to the specified index
                profiles_ComboBox.SelectedItem = profiles_ComboBox.Items[index]; // Set the selected item to the item at the specified index
                EmailProfile? selectedProfile = profiles_ComboBox.SelectedItem as EmailProfile; // Get the selected profile
                if (selectedProfile != null)
                {
                    body_TextBox.Text = selectedProfile.Body.Replace("\n", Environment.NewLine); // Set the body text box to the body of the selected profile
                    subj_TextBox.Text = selectedProfile.Subject; // Set the subject text box to the subject of the selected profile
                    to_TextBox.Text = selectedProfile.To; // Set the To text box to the To address of the selected profile
                    cc_TextBox.Text = selectedProfile.Cc; // Set the Cc text box to the Cc address of the selected profile
                    task_ComboBox.SelectedIndex = (int)selectedProfile.AssociatedTask!; // Set the selected index of the task ComboBox based on the associated task of the profile
                }
                Instance?.Refresh(); // Refresh the UI to reflect the changes
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading profile at index {index}: {ex.Message}"); // Log any errors that occur while loading the profile                
            }
        }

        private void run_BtnClick(object sender, EventArgs e)
        {
            if (WorkingThread == null | !WorkingThread?.IsAlive ?? false)
                IsBusy = false; // Reset the IsBusy flag if the previous thread is not alive

            if (IsBusy)
            {
                return; // If the profile is already in use, do not proceed
            }

            IsBusy = true; // Set the flag to indicate that the profile is in use

            var SelectedProfile = profiles_ComboBox.SelectedItem as EmailProfile;
            if (SelectedProfile != null)
            {
                Thread staThread = new Thread(() =>
                {
                    var cloneSelectedProfile = SelectedProfile?.Clone() as EmailProfile;
                    cloneSelectedProfile?.RunCommands(); // Call the RunCommands method on the selected profile
                    OutlookHandler.SendEmail(cloneSelectedProfile); // Send the email using the OutlookHandler
                    IsBusy = false; // Reset the flag to indicate that the profile is no longer in use
                });
                WorkingThread = staThread; // Assign the thread to the WorkingThread variable
                staThread.SetApartmentState(ApartmentState.STA); // Set the thread to STA (Single Threaded Apartment) state
                staThread.Start();
            }
        }
    }
}
