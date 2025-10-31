using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD.Global_Classes;
using DVLD.Licenses.Detain_License;
using DVLD_BLL;
namespace DVLD
{
    public partial class frmMainForm : Form
    {
        public frmMainForm(frmLoginScreen frm)
        {
            InitializeComponent();
            _frm = frm;
        }
        frmLoginScreen _frm=new frmLoginScreen();
     
        private void renewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRenewLicense frm =new frmRenewLicense();
            frm.ShowDialog();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            frmPeopleManagement frm =new frmPeopleManagement();
            frm.ShowDialog();   
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowUserDetails frm = new frmShowUserDetails(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void changePassordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmConfirmUserPassword frm = new frmConfirmUserPassword(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void singOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsGlobal.CurrentUser = null;

            _frm.Show();
            this.Close();

        }

        private void manageApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmApplicationTypes frm = new frmApplicationTypes();
            frm.ShowDialog();
        }

        private void manageTestTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTestTypes frm = new frmTestTypes();
            frm.ShowDialog();
        }

        private void newLocalDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddNewLocalDrivingLicenseApplication frm =new frmAddNewLocalDrivingLicenseApplication();
            frm.ShowDialog();
        }

        private void frmMainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void localDrivingLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLocalDrivingLisenceApplications frm = new frmLocalDrivingLisenceApplications();
            frm.ShowDialog();
        }

        private void replaceForDamagedOrLostLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
           frmReplacementDamageOrLostLicense frm =new frmReplacementDamageOrLostLicense();
            frm.ShowDialog();
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            frmListDriver frm = new frmListDriver();
            frm.ShowDialog();
        }

        private void detainLicenseToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmDetainedLicense frm = new frmDetainedLicense();
            frm.ShowDialog();
        }

        private void relaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleasDetainedLicense frm =new frmReleasDetainedLicense();
            frm.ShowDialog();   
        }

        private void realesDetainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleasDetainedLicense frm = new frmReleasDetainedLicense();
            frm.ShowDialog();
        }

        private void manageDetainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListDetainedLicenses frm = new frmListDetainedLicenses();
            frm.ShowDialog();
        }

        private void newInternationalDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmIssueInterNamtionalLicenseApplication frm = new frmIssueInterNamtionalLicenseApplication();
            frm.ShowDialog();
        }

        private void internationalLIcenseApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmInternationalDrivingLicense frm = new frmInternationalDrivingLicense();
            frm.ShowDialog();
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            frmManegUsers frm =new frmManegUsers();
            frm.ShowDialog();
        }

        private void frmMainForm_Load(object sender, EventArgs e)
        {

        }
    }
}
