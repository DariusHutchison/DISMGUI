<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmMain
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        AboutToolStripMenuItem = New ToolStripMenuItem()
        BackgroundWorkerDISMCommand = New ComponentModel.BackgroundWorker()
        BackgroundWorkerDisMount = New ComponentModel.BackgroundWorker()
        BackgroundWorkerMount = New ComponentModel.BackgroundWorker()
        btGetCurrentEdition = New Button()
        btnAddDriver = New Button()
        btnAddPackages = New Button()
        btnAppend = New Button()
        btnApply = New Button()
        btnApplyUnattend = New Button()
        btnBrowseDest = New Button()
        btnBrowseSource = New Button()
        btnCaptureDest = New Button()
        btnCaptureSrc = New Button()
        btnCheckAppPatch = New Button()
        btnChooseMSP = New Button()
        btnChooseUnAttend = New Button()
        btnCreate = New Button()
        btnDelDriver = New Button()
        btnDisableFeature = New Button()
        btnDismount = New Button()
        btnDisplayWIMInfo = New Button()
        btnEnableFeature = New Button()
        btnExit = New Button()
        btnGetAllDriverInfo = New Button()
        btnGetAppInfo = New Button()
        btnGetAppPatches = New Button()
        btnGetAppPatchInfo = New Button()
        btnGetApps = New Button()
        btnGetDrivers = New Button()
        btnGetFeatures = New Button()
        btnGetPackages = New Button()
        btnGetTargetEditions = New Button()
        btnMount = New Button()
        btnOpenFolder = New Button()
        btnOpenMount = New Button()
        btnOpenPackageFile = New Button()
        btnOpenWIM = New Button()
        btnOpnDriverFolder = New Button()
        btnRemovePackageName = New Button()
        btnRemovePackagePath = New Button()
        btnSetEdition = New Button()
        btnSetProdKey = New Button()
        chkApplyVerify = New CheckBox()
        chkCaptureVerify = New CheckBox()
        chkEnablePkgName = New CheckBox()
        chkEnablePkgPath = New CheckBox()
        chkForceUnsigned = New CheckBox()
        chkIgnoreCheck = New CheckBox()
        chkMountReadOnly = New CheckBox()
        chkRecurse = New CheckBox()
        CleanupImageToolStripMenuItem = New ToolStripMenuItem()
        CleanupWIMToolStripMenuItem = New ToolStripMenuItem()
        cmbApplyIndex = New ComboBox()
        cmbCompression = New ComboBox()
        cmbIndex = New ComboBox()
        dlgOpenFile = New OpenFileDialog()
        dlgOpenFolder = New FolderBrowserDialog()
        dlgOpenMSP = New OpenFileDialog()
        dlgOpenXML = New OpenFileDialog()
        GetWIMInfoToolStripMenuItem = New ToolStripMenuItem()
        GroupBox1 = New GroupBox()
        GroupBox1.SuspendLayout()
        GroupBox2 = New GroupBox()
        GroupBox2.SuspendLayout()
        GroupBox3 = New GroupBox()
        GroupBox3.SuspendLayout()
        GroupBox4 = New GroupBox()
        GroupBox4.SuspendLayout()
        Label1 = New Label()
        Label10 = New Label()
        Label11 = New Label()
        Label12 = New Label()
        Label13 = New Label()
        Label14 = New Label()
        Label15 = New Label()
        Label16 = New Label()
        Label17 = New Label()
        Label18 = New Label()
        Label2 = New Label()
        Label20 = New Label()
        Label21 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        lblCompression = New Label()
        lblDest = New Label()
        lblIndex = New Label()
        lblName = New Label()
        lblSource = New Label()
        MenuStrip1 = New MenuStrip()
        MenuStrip1.SuspendLayout()
        OpenDISMLogToolStripMenuItem = New ToolStripMenuItem()
        SuspendLayout()
        TabControl1 = New TabControl()
        TabControl1.SuspendLayout()
        TabPage1 = New TabPage()
        TabPage1.SuspendLayout()
        TabPage2 = New TabPage()
        TabPage2.SuspendLayout()
        TabPage3 = New TabPage()
        TabPage3.SuspendLayout()
        TabPage4 = New TabPage()
        TabPage4.SuspendLayout()
        TabPage5 = New TabPage()
        TabPage5.SuspendLayout()
        TabPage6 = New TabPage()
        TabPage6.SuspendLayout()
        TabPage7 = New TabPage()
        TabPage7.SuspendLayout()
        TabPage8 = New TabPage()
        TabPage8.SuspendLayout()
        TabPage9 = New TabPage()
        TabPage9.SuspendLayout()
        ToolsToolStripMenuItem = New ToolStripMenuItem()
        txtApplyDest = New TextBox()
        txtCaptureDest = New TextBox()
        txtCaptureSource = New TextBox()
        txtDelDriverLocation = New TextBox()
        txtDriverLocation = New TextBox()
        txtEdition = New TextBox()
        txtFeatPackageName = New TextBox()
        txtFeatPackagePath = New TextBox()
        txtFeatureName = New TextBox()
        txtMount = New TextBox()
        txtName = New TextBox()
        txtOutput = New TextBox()
        txtPackageFile = New TextBox()
        txtPackageName = New TextBox()
        txtPackagePath = New TextBox()
        txtPatchCode = New MaskedTextBox()
        txtPatchLocation = New TextBox()
        txtProdKey = New MaskedTextBox()
        txtProductCode = New MaskedTextBox()
        txtUnattend = New TextBox()
        txtWIM = New TextBox()
        txtxApplySource = New TextBox()
        UseOnlineModeToolStripMenuItem = New ToolStripMenuItem()
        ' 
        ' txtWIM
        ' 
        txtWIM.TabIndex = 0
        txtWIM.Size = New Size(395, 23)
        txtWIM.Name = "txtWIM"
        txtWIM.Margin = New Padding(4, 3, 4, 3)
        txtWIM.Location = New Point(6, 29)
        ' 
        ' Label1
        ' 
        Label1.Text = "WIM File"
        Label1.TabIndex = 1
        Label1.Size = New Size(53, 15)
        Label1.Name = "Label1"
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Location = New Point(7, 3)
        Label1.AutoSize = True
        ' 
        ' Label2
        ' 
        Label2.Text = "Mount Location"
        Label2.TabIndex = 2
        Label2.Size = New Size(92, 15)
        Label2.Name = "Label2"
        Label2.Margin = New Padding(4, 0, 4, 0)
        Label2.Location = New Point(7, 105)
        Label2.AutoSize = True
        ' 
        ' txtMount
        ' 
        txtMount.TabIndex = 3
        txtMount.Size = New Size(395, 23)
        txtMount.Name = "txtMount"
        txtMount.Margin = New Padding(4, 3, 4, 3)
        txtMount.Location = New Point(7, 125)
        ' 
        ' dlgOpenFolder
        ' 
        dlgOpenFolder.SelectedPath = "c:\"
        ' 
        ' btnOpenWIM
        ' 
        btnOpenWIM.UseVisualStyleBackColor = True
        btnOpenWIM.Text = "Choose WIM"
        btnOpenWIM.TabIndex = 4
        btnOpenWIM.Size = New Size(120, 30)
        btnOpenWIM.Name = "btnOpenWIM"
        btnOpenWIM.Margin = New Padding(4, 3, 4, 3)
        btnOpenWIM.Location = New Point(281, 58)
        ' 
        ' btnOpenMount
        ' 
        btnOpenMount.UseVisualStyleBackColor = True
        btnOpenMount.Text = "Choose Folder"
        btnOpenMount.TabIndex = 5
        btnOpenMount.Size = New Size(120, 30)
        btnOpenMount.Name = "btnOpenMount"
        btnOpenMount.Margin = New Padding(4, 3, 4, 3)
        btnOpenMount.Location = New Point(410, 120)
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.Text = "MenuStrip1"
        MenuStrip1.TabIndex = 6
        MenuStrip1.Size = New Size(800, 24)
        MenuStrip1.Padding = New Padding(7, 2, 0, 2)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Items.AddRange(New ToolStripItem() {ToolsToolStripMenuItem})
        ' 
        ' ToolsToolStripMenuItem
        ' 
        ToolsToolStripMenuItem.Text = "Tools"
        ToolsToolStripMenuItem.Size = New Size(47, 20)
        ToolsToolStripMenuItem.Name = "ToolsToolStripMenuItem"
        ToolsToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {OpenDISMLogToolStripMenuItem, GetWIMInfoToolStripMenuItem, CleanupWIMToolStripMenuItem, CleanupImageToolStripMenuItem, UseOnlineModeToolStripMenuItem, AboutToolStripMenuItem})
        ' 
        ' OpenDISMLogToolStripMenuItem
        ' 
        OpenDISMLogToolStripMenuItem.Text = "Open DISM Log"
        OpenDISMLogToolStripMenuItem.Size = New Size(196, 22)
        OpenDISMLogToolStripMenuItem.Name = "OpenDISMLogToolStripMenuItem"
        ' 
        ' GetWIMInfoToolStripMenuItem
        ' 
        GetWIMInfoToolStripMenuItem.Text = "Get Mounted WIM Info"
        GetWIMInfoToolStripMenuItem.Size = New Size(196, 22)
        GetWIMInfoToolStripMenuItem.Name = "GetWIMInfoToolStripMenuItem"
        ' 
        ' CleanupWIMToolStripMenuItem
        ' 
        CleanupWIMToolStripMenuItem.Text = "Cleanup WIM"
        CleanupWIMToolStripMenuItem.Size = New Size(196, 22)
        CleanupWIMToolStripMenuItem.Name = "CleanupWIMToolStripMenuItem"
        ' 
        ' CleanupImageToolStripMenuItem
        ' 
        CleanupImageToolStripMenuItem.Text = "Cleanup Image"
        CleanupImageToolStripMenuItem.Size = New Size(196, 22)
        CleanupImageToolStripMenuItem.Name = "CleanupImageToolStripMenuItem"
        ' 
        ' UseOnlineModeToolStripMenuItem
        ' 
        UseOnlineModeToolStripMenuItem.Visible = False
        UseOnlineModeToolStripMenuItem.Text = "Use Online Mode"
        UseOnlineModeToolStripMenuItem.Size = New Size(196, 22)
        UseOnlineModeToolStripMenuItem.Name = "UseOnlineModeToolStripMenuItem"
        UseOnlineModeToolStripMenuItem.CheckOnClick = True
        ' 
        ' AboutToolStripMenuItem
        ' 
        AboutToolStripMenuItem.Text = "About"
        AboutToolStripMenuItem.Size = New Size(196, 22)
        AboutToolStripMenuItem.Name = "AboutToolStripMenuItem"
        ' 
        ' btnMount
        ' 
        btnMount.UseVisualStyleBackColor = True
        btnMount.Text = "Mount WIM"
        btnMount.TabIndex = 7
        btnMount.Size = New Size(120, 30)
        btnMount.Name = "btnMount"
        btnMount.Margin = New Padding(4, 3, 4, 3)
        btnMount.Location = New Point(610, 29)
        ' 
        ' cmbIndex
        ' 
        cmbIndex.TabIndex = 8
        cmbIndex.Size = New Size(34, 23)
        cmbIndex.Name = "cmbIndex"
        cmbIndex.Margin = New Padding(4, 3, 4, 3)
        cmbIndex.Location = New Point(558, 29)
        cmbIndex.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6", "7", "8", "9", "10"})
        cmbIndex.FormattingEnabled = True
        ' 
        ' btnDismount
        ' 
        btnDismount.UseVisualStyleBackColor = True
        btnDismount.Text = "Dismount WIM"
        btnDismount.TabIndex = 10
        btnDismount.Size = New Size(120, 30)
        btnDismount.Name = "btnDismount"
        btnDismount.Margin = New Padding(4, 3, 4, 3)
        btnDismount.Location = New Point(610, 65)
        btnDismount.Enabled = False
        ' 
        ' txtOutput
        ' 
        txtOutput.WordWrap = False
        txtOutput.TabIndex = 13
        txtOutput.Size = New Size(765, 283)
        txtOutput.ScrollBars = ScrollBars.Both
        txtOutput.Name = "txtOutput"
        txtOutput.Multiline = True
        txtOutput.Margin = New Padding(4, 3, 4, 3)
        txtOutput.Location = New Point(13, 503)
        ' 
        ' Label4
        ' 
        Label4.Text = "DISM Output"
        Label4.TabIndex = 14
        Label4.Size = New Size(76, 15)
        Label4.Name = "Label4"
        Label4.Margin = New Padding(4, 0, 4, 0)
        Label4.Location = New Point(9, 485)
        Label4.AutoSize = True
        ' 
        ' btnOpenFolder
        ' 
        btnOpenFolder.UseVisualStyleBackColor = True
        btnOpenFolder.Text = "Open Mounted Folder"
        btnOpenFolder.TabIndex = 15
        btnOpenFolder.Size = New Size(150, 30)
        btnOpenFolder.Name = "btnOpenFolder"
        btnOpenFolder.Margin = New Padding(4, 3, 4, 3)
        btnOpenFolder.Location = New Point(590, 118)
        ' 
        ' btnExit
        ' 
        btnExit.UseVisualStyleBackColor = True
        btnExit.Text = "Exit"
        btnExit.TabIndex = 16
        btnExit.Size = New Size(88, 27)
        btnExit.Name = "btnExit"
        btnExit.Margin = New Padding(4, 3, 4, 3)
        btnExit.Location = New Point(694, 793)
        ' 
        ' Label3
        ' 
        Label3.Text = "Index"
        Label3.TabIndex = 17
        Label3.Size = New Size(35, 15)
        Label3.Name = "Label3"
        Label3.Margin = New Padding(4, 0, 4, 0)
        Label3.Location = New Point(515, 32)
        Label3.AutoSize = True
        ' 
        ' BackgroundWorkerMount
        ' 
        BackgroundWorkerMount.WorkerSupportsCancellation = True
        BackgroundWorkerMount.WorkerReportsProgress = True
        ' 
        ' BackgroundWorkerDisMount
        ' 
        BackgroundWorkerDisMount.WorkerSupportsCancellation = True
        BackgroundWorkerDisMount.WorkerReportsProgress = True
        ' 
        ' TabControl1
        ' 
        TabControl1.TabIndex = 18
        TabControl1.Size = New Size(774, 450)
        TabControl1.SelectedIndex = 0
        TabControl1.Name = "TabControl1"
        TabControl1.Margin = New Padding(4, 3, 4, 3)
        TabControl1.Location = New Point(13, 31)
        TabControl1.Controls.Add(TabPage9)
        TabControl1.Controls.Add(TabPage8)
        TabControl1.Controls.Add(TabPage7)
        TabControl1.Controls.Add(TabPage6)
        TabControl1.Controls.Add(TabPage5)
        TabControl1.Controls.Add(TabPage4)
        TabControl1.Controls.Add(TabPage3)
        TabControl1.Controls.Add(TabPage2)
        TabControl1.Controls.Add(TabPage1)
        ' 
        ' TabPage1
        ' 
        TabPage1.BackColor = Color.WhiteSmoke
        TabPage1.Controls.Add(btnDismount)
        TabPage1.Controls.Add(btnDisplayWIMInfo)
        TabPage1.Controls.Add(btnMount)
        TabPage1.Controls.Add(btnOpenFolder)
        TabPage1.Controls.Add(btnOpenMount)
        TabPage1.Controls.Add(btnOpenWIM)
        TabPage1.Controls.Add(chkMountReadOnly)
        TabPage1.Controls.Add(cmbIndex)
        TabPage1.Controls.Add(Label1)
        TabPage1.Controls.Add(Label2)
        TabPage1.Controls.Add(Label3)
        TabPage1.Controls.Add(txtMount)
        TabPage1.Controls.Add(txtWIM)
        TabPage1.Location = New Point(4, 24)
        TabPage1.Margin = New Padding(4, 3, 4, 3)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(4, 3, 4, 3)
        TabPage1.Size = New Size(766, 422)
        TabPage1.TabIndex = 0
        TabPage1.Text = "Mount"
        ' 
        ' chkMountReadOnly
        ' 
        chkMountReadOnly.UseVisualStyleBackColor = True
        chkMountReadOnly.Text = "Read Only"
        chkMountReadOnly.TabIndex = 19
        chkMountReadOnly.Size = New Size(80, 19)
        chkMountReadOnly.Name = "chkMountReadOnly"
        chkMountReadOnly.Margin = New Padding(4, 3, 4, 3)
        chkMountReadOnly.Location = New Point(10, 158)
        chkMountReadOnly.AutoSize = True
        ' 
        ' btnDisplayWIMInfo
        ' 
        btnDisplayWIMInfo.UseVisualStyleBackColor = True
        btnDisplayWIMInfo.Text = "Display WIM Info"
        btnDisplayWIMInfo.TabIndex = 18
        btnDisplayWIMInfo.Size = New Size(120, 30)
        btnDisplayWIMInfo.Name = "btnDisplayWIMInfo"
        btnDisplayWIMInfo.Margin = New Padding(4, 3, 4, 3)
        btnDisplayWIMInfo.Location = New Point(6, 57)
        ' 
        ' TabPage2
        ' 
        TabPage2.BackColor = Color.WhiteSmoke
        TabPage2.Controls.Add(btnGetAllDriverInfo)
        TabPage2.Controls.Add(btnGetDrivers)
        TabPage2.Controls.Add(chkForceUnsigned)
        TabPage2.Controls.Add(GroupBox1)
        TabPage2.Controls.Add(GroupBox2)
        TabPage2.Controls.Add(Label5)
        TabPage2.Controls.Add(txtDriverLocation)
        TabPage2.Location = New Point(4, 24)
        TabPage2.Margin = New Padding(4, 3, 4, 3)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(4, 3, 4, 3)
        TabPage2.Size = New Size(766, 422)
        TabPage2.TabIndex = 1
        TabPage2.Text = "Driver Mgmt"
        ' 
        ' btnGetAllDriverInfo
        ' 
        btnGetAllDriverInfo.UseVisualStyleBackColor = True
        btnGetAllDriverInfo.Text = "Get All Drivers information from WIM"
        btnGetAllDriverInfo.TabIndex = 14
        btnGetAllDriverInfo.Size = New Size(207, 46)
        btnGetAllDriverInfo.Name = "btnGetAllDriverInfo"
        btnGetAllDriverInfo.Margin = New Padding(4, 3, 4, 3)
        btnGetAllDriverInfo.Location = New Point(553, 69)
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(btnDelDriver)
        GroupBox2.Controls.Add(Label7)
        GroupBox2.Controls.Add(txtDelDriverLocation)
        GroupBox2.Location = New Point(7, 226)
        GroupBox2.Margin = New Padding(4, 3, 4, 3)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Padding = New Padding(4, 3, 4, 3)
        GroupBox2.Size = New Size(538, 76)
        GroupBox2.TabIndex = 13
        GroupBox2.TabStop = False
        GroupBox2.Text = "Delete Drivers"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Text = "Driver Name"
        Label7.TabIndex = 2
        Label7.Size = New Size(73, 15)
        Label7.Name = "Label7"
        Label7.Margin = New Padding(4, 0, 4, 0)
        Label7.Location = New Point(8, 23)
        ' 
        ' btnDelDriver
        ' 
        btnDelDriver.UseVisualStyleBackColor = True
        btnDelDriver.Text = "Delete Driver"
        btnDelDriver.TabIndex = 1
        btnDelDriver.Size = New Size(120, 25)
        btnDelDriver.Name = "btnDelDriver"
        btnDelDriver.Margin = New Padding(4, 3, 4, 3)
        btnDelDriver.Location = New Point(369, 45)
        ' 
        ' txtDelDriverLocation
        ' 
        txtDelDriverLocation.TabIndex = 0
        txtDelDriverLocation.Size = New Size(355, 23)
        txtDelDriverLocation.Name = "txtDelDriverLocation"
        txtDelDriverLocation.Margin = New Padding(4, 3, 4, 3)
        txtDelDriverLocation.Location = New Point(5, 45)
        ' 
        ' chkForceUnsigned
        ' 
        chkForceUnsigned.UseVisualStyleBackColor = True
        chkForceUnsigned.Text = "Force Unsigned"
        chkForceUnsigned.TabIndex = 10
        chkForceUnsigned.Size = New Size(108, 19)
        chkForceUnsigned.Name = "chkForceUnsigned"
        chkForceUnsigned.Margin = New Padding(4, 3, 4, 3)
        chkForceUnsigned.Location = New Point(12, 78)
        chkForceUnsigned.AutoSize = True
        ' 
        ' btnOpnDriverFolder
        ' 
        btnOpnDriverFolder.UseVisualStyleBackColor = True
        btnOpnDriverFolder.Text = "Choose Driver Folder"
        btnOpnDriverFolder.TabIndex = 3
        btnOpnDriverFolder.Size = New Size(146, 27)
        btnOpnDriverFolder.Name = "btnOpnDriverFolder"
        btnOpnDriverFolder.Margin = New Padding(4, 3, 4, 3)
        btnOpnDriverFolder.Location = New Point(369, 32)
        ' 
        ' txtDriverLocation
        ' 
        txtDriverLocation.TabIndex = 2
        txtDriverLocation.Size = New Size(358, 23)
        txtDriverLocation.Name = "txtDriverLocation"
        txtDriverLocation.Margin = New Padding(4, 3, 4, 3)
        txtDriverLocation.Location = New Point(13, 39)
        ' 
        ' btnGetDrivers
        ' 
        btnGetDrivers.UseVisualStyleBackColor = True
        btnGetDrivers.Text = "Get 3rd Party Driver information from WIM"
        btnGetDrivers.TabIndex = 1
        btnGetDrivers.Size = New Size(205, 54)
        btnGetDrivers.Name = "btnGetDrivers"
        btnGetDrivers.Margin = New Padding(4, 3, 4, 3)
        btnGetDrivers.Location = New Point(553, 8)
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(8, 24)
        Label5.Margin = New Padding(4, 0, 4, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(128, 15)
        Label5.TabIndex = 0
        Label5.Text = "Drivers Folder Location"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(btnAddDriver)
        GroupBox1.Controls.Add(btnOpnDriverFolder)
        GroupBox1.Controls.Add(chkRecurse)
        GroupBox1.Location = New Point(7, 7)
        GroupBox1.Margin = New Padding(4, 3, 4, 3)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(4, 3, 4, 3)
        GroupBox1.Size = New Size(538, 213)
        GroupBox1.TabIndex = 11
        GroupBox1.TabStop = False
        GroupBox1.Text = "Add Drivers"
        ' 
        ' chkRecurse
        ' 
        chkRecurse.AutoSize = True
        chkRecurse.Checked = True
        chkRecurse.CheckState = CheckState.Checked
        chkRecurse.Location = New Point(131, 72)
        chkRecurse.Margin = New Padding(4, 3, 4, 3)
        chkRecurse.Name = "chkRecurse"
        chkRecurse.Size = New Size(67, 19)
        chkRecurse.TabIndex = 9
        chkRecurse.Text = "Recurse"
        chkRecurse.UseVisualStyleBackColor = True
        ' 
        ' btnAddDriver
        ' 
        btnAddDriver.Location = New Point(240, 68)
        btnAddDriver.Margin = New Padding(4, 3, 4, 3)
        btnAddDriver.Name = "btnAddDriver"
        btnAddDriver.Size = New Size(120, 30)
        btnAddDriver.TabIndex = 8
        btnAddDriver.Text = "Add Drivers"
        btnAddDriver.UseVisualStyleBackColor = True
        ' 
        ' TabPage3
        ' 
        TabPage3.BackColor = Color.WhiteSmoke
        TabPage3.Controls.Add(GroupBox4)
        TabPage3.Controls.Add(btnGetPackages)
        TabPage3.Controls.Add(GroupBox3)
        TabPage3.ForeColor = SystemColors.ControlText
        TabPage3.Location = New Point(4, 24)
        TabPage3.Margin = New Padding(4, 3, 4, 3)
        TabPage3.Name = "TabPage3"
        TabPage3.Size = New Size(766, 422)
        TabPage3.TabIndex = 2
        TabPage3.Text = "Package Mgmt"
        ' 
        ' GroupBox4
        ' 
        GroupBox4.Controls.Add(Label9)
        GroupBox4.Controls.Add(Label8)
        GroupBox4.Controls.Add(btnRemovePackagePath)
        GroupBox4.Controls.Add(btnRemovePackageName)
        GroupBox4.Controls.Add(txtPackagePath)
        GroupBox4.Controls.Add(txtPackageName)
        GroupBox4.Location = New Point(5, 182)
        GroupBox4.Margin = New Padding(4, 3, 4, 3)
        GroupBox4.Name = "GroupBox4"
        GroupBox4.Padding = New Padding(4, 3, 4, 3)
        GroupBox4.Size = New Size(601, 183)
        GroupBox4.TabIndex = 16
        GroupBox4.TabStop = False
        GroupBox4.Text = "Remove Packages"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(4, 28)
        Label9.Margin = New Padding(4, 0, 4, 0)
        Label9.Name = "Label9"
        Label9.Size = New Size(86, 15)
        Label9.TabIndex = 5
        Label9.Text = "Package Name"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(7, 76)
        Label8.Margin = New Padding(4, 0, 4, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(78, 15)
        Label8.TabIndex = 4
        Label8.Text = "Package Path"
        ' 
        ' btnRemovePackagePath
        ' 
        btnRemovePackagePath.Location = New Point(370, 97)
        btnRemovePackagePath.Margin = New Padding(4, 3, 4, 3)
        btnRemovePackagePath.Name = "btnRemovePackagePath"
        btnRemovePackagePath.Size = New Size(120, 30)
        btnRemovePackagePath.TabIndex = 3
        btnRemovePackagePath.Text = "Remove Package"
        btnRemovePackagePath.UseVisualStyleBackColor = True
        ' 
        ' btnRemovePackageName
        ' 
        btnRemovePackageName.Location = New Point(370, 45)
        btnRemovePackageName.Margin = New Padding(4, 3, 4, 3)
        btnRemovePackageName.Name = "btnRemovePackageName"
        btnRemovePackageName.Size = New Size(120, 30)
        btnRemovePackageName.TabIndex = 2
        btnRemovePackageName.Text = "Remove Package"
        btnRemovePackageName.UseVisualStyleBackColor = True
        ' 
        ' txtPackagePath
        ' 
        txtPackagePath.Location = New Point(4, 102)
        txtPackagePath.Margin = New Padding(4, 3, 4, 3)
        txtPackagePath.Name = "txtPackagePath"
        txtPackagePath.Size = New Size(358, 23)
        txtPackagePath.TabIndex = 1
        ' 
        ' txtPackageName
        ' 
        txtPackageName.Location = New Point(4, 50)
        txtPackageName.Margin = New Padding(4, 3, 4, 3)
        txtPackageName.Name = "txtPackageName"
        txtPackageName.Size = New Size(358, 23)
        txtPackageName.TabIndex = 0
        ' 
        ' btnGetPackages
        ' 
        btnGetPackages.Location = New Point(611, 13)
        btnGetPackages.Margin = New Padding(4, 3, 4, 3)
        btnGetPackages.Name = "btnGetPackages"
        btnGetPackages.Size = New Size(150, 30)
        btnGetPackages.TabIndex = 9
        btnGetPackages.Text = "Get Packages from WIM"
        btnGetPackages.UseVisualStyleBackColor = True
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(btnAddPackages)
        GroupBox3.Controls.Add(Label6)
        GroupBox3.Controls.Add(chkIgnoreCheck)
        GroupBox3.Controls.Add(txtPackageFile)
        GroupBox3.Controls.Add(btnOpenPackageFile)
        GroupBox3.Location = New Point(4, 3)
        GroupBox3.Margin = New Padding(4, 3, 4, 3)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Padding = New Padding(4, 3, 4, 3)
        GroupBox3.Size = New Size(602, 171)
        GroupBox3.TabIndex = 15
        GroupBox3.TabStop = False
        GroupBox3.Text = "Add Packages"
        ' 
        ' btnAddPackages
        ' 
        btnAddPackages.Location = New Point(7, 90)
        btnAddPackages.Margin = New Padding(4, 3, 4, 3)
        btnAddPackages.Name = "btnAddPackages"
        btnAddPackages.Size = New Size(120, 30)
        btnAddPackages.TabIndex = 14
        btnAddPackages.Text = "Add Packages"
        btnAddPackages.UseVisualStyleBackColor = True
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(7, 18)
        Label6.Margin = New Padding(4, 0, 4, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(87, 15)
        Label6.TabIndex = 11
        Label6.Text = "Package Folder"
        ' 
        ' chkIgnoreCheck
        ' 
        chkIgnoreCheck.AutoSize = True
        chkIgnoreCheck.Location = New Point(10, 63)
        chkIgnoreCheck.Margin = New Padding(4, 3, 4, 3)
        chkIgnoreCheck.Name = "chkIgnoreCheck"
        chkIgnoreCheck.Size = New Size(96, 19)
        chkIgnoreCheck.TabIndex = 13
        chkIgnoreCheck.Text = "Ignore Check"
        chkIgnoreCheck.UseVisualStyleBackColor = True
        ' 
        ' txtPackageFile
        ' 
        txtPackageFile.Location = New Point(7, 33)
        txtPackageFile.Margin = New Padding(4, 3, 4, 3)
        txtPackageFile.Name = "txtPackageFile"
        txtPackageFile.Size = New Size(358, 23)
        txtPackageFile.TabIndex = 10
        ' 
        ' btnOpenPackageFile
        ' 
        btnOpenPackageFile.Location = New Point(371, 29)
        btnOpenPackageFile.Margin = New Padding(4, 3, 4, 3)
        btnOpenPackageFile.Name = "btnOpenPackageFile"
        btnOpenPackageFile.Size = New Size(150, 30)
        btnOpenPackageFile.TabIndex = 12
        btnOpenPackageFile.Text = "Choose Package Folder"
        btnOpenPackageFile.UseVisualStyleBackColor = True
        ' 
        ' TabPage4
        ' 
        TabPage4.BackColor = Color.WhiteSmoke
        TabPage4.Controls.Add(btnDisableFeature)
        TabPage4.Controls.Add(chkEnablePkgPath)
        TabPage4.Controls.Add(chkEnablePkgName)
        TabPage4.Controls.Add(btnEnableFeature)
        TabPage4.Controls.Add(Label12)
        TabPage4.Controls.Add(Label11)
        TabPage4.Controls.Add(Label10)
        TabPage4.Controls.Add(txtFeatPackagePath)
        TabPage4.Controls.Add(txtFeatPackageName)
        TabPage4.Controls.Add(txtFeatureName)
        TabPage4.Controls.Add(btnGetFeatures)
        TabPage4.Location = New Point(4, 24)
        TabPage4.Margin = New Padding(4, 3, 4, 3)
        TabPage4.Name = "TabPage4"
        TabPage4.Padding = New Padding(4, 3, 4, 3)
        TabPage4.Size = New Size(766, 422)
        TabPage4.TabIndex = 3
        TabPage4.Text = "Feature Mgmt"
        ' 
        ' btnDisableFeature
        ' 
        btnDisableFeature.Location = New Point(532, 123)
        btnDisableFeature.Margin = New Padding(4, 3, 4, 3)
        btnDisableFeature.Name = "btnDisableFeature"
        btnDisableFeature.Size = New Size(150, 30)
        btnDisableFeature.TabIndex = 22
        btnDisableFeature.Text = "Disable Feature"
        btnDisableFeature.UseVisualStyleBackColor = True
        ' 
        ' chkEnablePkgPath
        ' 
        chkEnablePkgPath.AutoSize = True
        chkEnablePkgPath.Location = New Point(6, 135)
        chkEnablePkgPath.Margin = New Padding(4, 3, 4, 3)
        chkEnablePkgPath.Name = "chkEnablePkgPath"
        chkEnablePkgPath.Size = New Size(15, 14)
        chkEnablePkgPath.TabIndex = 21
        chkEnablePkgPath.UseVisualStyleBackColor = True
        ' 
        ' chkEnablePkgName
        ' 
        chkEnablePkgName.AutoSize = True
        chkEnablePkgName.Location = New Point(6, 81)
        chkEnablePkgName.Margin = New Padding(4, 3, 4, 3)
        chkEnablePkgName.Name = "chkEnablePkgName"
        chkEnablePkgName.Size = New Size(15, 14)
        chkEnablePkgName.TabIndex = 20
        chkEnablePkgName.UseVisualStyleBackColor = True
        ' 
        ' btnEnableFeature
        ' 
        btnEnableFeature.Location = New Point(532, 69)
        btnEnableFeature.Margin = New Padding(4, 3, 4, 3)
        btnEnableFeature.Name = "btnEnableFeature"
        btnEnableFeature.Size = New Size(150, 30)
        btnEnableFeature.TabIndex = 19
        btnEnableFeature.Text = "Enable Feature"
        btnEnableFeature.UseVisualStyleBackColor = True
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New Point(31, 110)
        Label12.Margin = New Padding(4, 0, 4, 0)
        Label12.Name = "Label12"
        Label12.Size = New Size(78, 15)
        Label12.TabIndex = 18
        Label12.Text = "Package Path"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New Point(31, 55)
        Label11.Margin = New Padding(4, 0, 4, 0)
        Label11.Name = "Label11"
        Label11.Size = New Size(86, 15)
        Label11.TabIndex = 17
        Label11.Text = "Package Name"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(31, 3)
        Label10.Margin = New Padding(4, 0, 4, 0)
        Label10.Name = "Label10"
        Label10.Size = New Size(81, 15)
        Label10.TabIndex = 16
        Label10.Text = "Feature Name"
        ' 
        ' txtFeatPackagePath
        ' 
        txtFeatPackagePath.Enabled = False
        txtFeatPackagePath.Location = New Point(30, 128)
        txtFeatPackagePath.Margin = New Padding(4, 3, 4, 3)
        txtFeatPackagePath.Name = "txtFeatPackagePath"
        txtFeatPackagePath.Size = New Size(494, 23)
        txtFeatPackagePath.TabIndex = 15
        ' 
        ' txtFeatPackageName
        ' 
        txtFeatPackageName.Enabled = False
        txtFeatPackageName.Location = New Point(30, 74)
        txtFeatPackageName.Margin = New Padding(4, 3, 4, 3)
        txtFeatPackageName.Name = "txtFeatPackageName"
        txtFeatPackageName.Size = New Size(494, 23)
        txtFeatPackageName.TabIndex = 12
        ' 
        ' txtFeatureName
        ' 
        txtFeatureName.Location = New Point(30, 22)
        txtFeatureName.Margin = New Padding(4, 3, 4, 3)
        txtFeatureName.Name = "txtFeatureName"
        txtFeatureName.Size = New Size(494, 23)
        txtFeatureName.TabIndex = 11
        ' 
        ' btnGetFeatures
        ' 
        btnGetFeatures.Location = New Point(532, 17)
        btnGetFeatures.Margin = New Padding(4, 3, 4, 3)
        btnGetFeatures.Name = "btnGetFeatures"
        btnGetFeatures.Size = New Size(150, 30)
        btnGetFeatures.TabIndex = 10
        btnGetFeatures.Text = "Get Features from WIM"
        btnGetFeatures.UseVisualStyleBackColor = True
        ' 
        ' TabPage5
        ' 
        TabPage5.BackColor = Color.WhiteSmoke
        TabPage5.Controls.Add(Label15)
        TabPage5.Controls.Add(btnSetEdition)
        TabPage5.Controls.Add(txtEdition)
        TabPage5.Controls.Add(txtProdKey)
        TabPage5.Controls.Add(btnSetProdKey)
        TabPage5.Controls.Add(Label13)
        TabPage5.Controls.Add(btnGetTargetEditions)
        TabPage5.Controls.Add(btGetCurrentEdition)
        TabPage5.Location = New Point(4, 24)
        TabPage5.Margin = New Padding(4, 3, 4, 3)
        TabPage5.Name = "TabPage5"
        TabPage5.Size = New Size(766, 422)
        TabPage5.TabIndex = 4
        TabPage5.Text = "Edition"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Location = New Point(30, 92)
        Label15.Margin = New Padding(4, 0, 4, 0)
        Label15.Name = "Label15"
        Label15.Size = New Size(44, 15)
        Label15.TabIndex = 28
        Label15.Text = "Edition"
        ' 
        ' btnSetEdition
        ' 
        btnSetEdition.Location = New Point(19, 141)
        btnSetEdition.Margin = New Padding(4, 3, 4, 3)
        btnSetEdition.Name = "btnSetEdition"
        btnSetEdition.Size = New Size(150, 30)
        btnSetEdition.TabIndex = 27
        btnSetEdition.Text = "Set Edition"
        btnSetEdition.UseVisualStyleBackColor = True
        ' 
        ' txtEdition
        ' 
        txtEdition.Location = New Point(19, 111)
        txtEdition.Margin = New Padding(4, 3, 4, 3)
        txtEdition.Name = "txtEdition"
        txtEdition.Size = New Size(353, 23)
        txtEdition.TabIndex = 26
        ' 
        ' txtProdKey
        ' 
        txtProdKey.Location = New Point(19, 22)
        txtProdKey.Margin = New Padding(4, 3, 4, 3)
        txtProdKey.Mask = "&&&&&-&&&&&-&&&&&-&&&&&-&&&&&"
        txtProdKey.Name = "txtProdKey"
        txtProdKey.Size = New Size(353, 23)
        txtProdKey.TabIndex = 25
        ' 
        ' btnSetProdKey
        ' 
        btnSetProdKey.Location = New Point(19, 52)
        btnSetProdKey.Margin = New Padding(4, 3, 4, 3)
        btnSetProdKey.Name = "btnSetProdKey"
        btnSetProdKey.Size = New Size(150, 30)
        btnSetProdKey.TabIndex = 24
        btnSetProdKey.Text = "Set Product Key"
        btnSetProdKey.UseVisualStyleBackColor = True
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Location = New Point(30, 3)
        Label13.Margin = New Padding(4, 0, 4, 0)
        Label13.Name = "Label13"
        Label13.Size = New Size(71, 15)
        Label13.TabIndex = 22
        Label13.Text = "Product Key"
        ' 
        ' btnGetTargetEditions
        ' 
        btnGetTargetEditions.Location = New Point(222, 141)
        btnGetTargetEditions.Margin = New Padding(4, 3, 4, 3)
        btnGetTargetEditions.Name = "btnGetTargetEditions"
        btnGetTargetEditions.Size = New Size(150, 30)
        btnGetTargetEditions.TabIndex = 12
        btnGetTargetEditions.Text = "Get Target Editions"
        btnGetTargetEditions.UseVisualStyleBackColor = True
        ' 
        ' btGetCurrentEdition
        ' 
        btGetCurrentEdition.Location = New Point(222, 51)
        btGetCurrentEdition.Margin = New Padding(4, 3, 4, 3)
        btGetCurrentEdition.Name = "btGetCurrentEdition"
        btGetCurrentEdition.Size = New Size(150, 30)
        btGetCurrentEdition.TabIndex = 11
        btGetCurrentEdition.Text = "Get Current Edition"
        btGetCurrentEdition.UseVisualStyleBackColor = True
        ' 
        ' TabPage6
        ' 
        TabPage6.BackColor = Color.WhiteSmoke
        TabPage6.Controls.Add(btnChooseUnAttend)
        TabPage6.Controls.Add(txtUnattend)
        TabPage6.Controls.Add(Label14)
        TabPage6.Controls.Add(btnApplyUnattend)
        TabPage6.Location = New Point(4, 24)
        TabPage6.Margin = New Padding(4, 3, 4, 3)
        TabPage6.Name = "TabPage6"
        TabPage6.Size = New Size(766, 422)
        TabPage6.TabIndex = 5
        TabPage6.Text = "Unattended"
        ' 
        ' btnChooseUnAttend
        ' 
        btnChooseUnAttend.Location = New Point(4, 58)
        btnChooseUnAttend.Margin = New Padding(4, 3, 4, 3)
        btnChooseUnAttend.Name = "btnChooseUnAttend"
        btnChooseUnAttend.Size = New Size(92, 30)
        btnChooseUnAttend.TabIndex = 23
        btnChooseUnAttend.Text = "Choose XML"
        btnChooseUnAttend.UseVisualStyleBackColor = True
        ' 
        ' txtUnattend
        ' 
        txtUnattend.Location = New Point(2, 29)
        txtUnattend.Margin = New Padding(4, 3, 4, 3)
        txtUnattend.Name = "txtUnattend"
        txtUnattend.Size = New Size(395, 23)
        txtUnattend.TabIndex = 21
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Location = New Point(4, 3)
        Label14.Margin = New Padding(4, 0, 4, 0)
        Label14.Name = "Label14"
        Label14.Size = New Size(104, 15)
        Label14.TabIndex = 22
        Label14.Text = "Unattend XML File"
        ' 
        ' btnApplyUnattend
        ' 
        btnApplyUnattend.Location = New Point(247, 58)
        btnApplyUnattend.Margin = New Padding(4, 3, 4, 3)
        btnApplyUnattend.Name = "btnApplyUnattend"
        btnApplyUnattend.Size = New Size(150, 30)
        btnApplyUnattend.TabIndex = 20
        btnApplyUnattend.Text = "Apply Unattend.xml"
        btnApplyUnattend.UseVisualStyleBackColor = True
        ' 
        ' TabPage7
        ' 
        TabPage7.Controls.Add(btnChooseMSP)
        TabPage7.Controls.Add(txtPatchLocation)
        TabPage7.Controls.Add(Label18)
        TabPage7.Controls.Add(txtPatchCode)
        TabPage7.Controls.Add(txtProductCode)
        TabPage7.Controls.Add(btnCheckAppPatch)
        TabPage7.Controls.Add(btnGetAppPatchInfo)
        TabPage7.Controls.Add(btnGetAppPatches)
        TabPage7.Controls.Add(btnGetAppInfo)
        TabPage7.Controls.Add(Label17)
        TabPage7.Controls.Add(Label16)
        TabPage7.Controls.Add(btnGetApps)
        TabPage7.Location = New Point(4, 24)
        TabPage7.Margin = New Padding(4, 3, 4, 3)
        TabPage7.Name = "TabPage7"
        TabPage7.Size = New Size(766, 422)
        TabPage7.TabIndex = 6
        TabPage7.Text = "Application"
        TabPage7.UseVisualStyleBackColor = True
        ' 
        ' btnChooseMSP
        ' 
        btnChooseMSP.Location = New Point(368, 117)
        btnChooseMSP.Margin = New Padding(4, 3, 4, 3)
        btnChooseMSP.Name = "btnChooseMSP"
        btnChooseMSP.Size = New Size(80, 28)
        btnChooseMSP.TabIndex = 41
        btnChooseMSP.Text = "Choose MSP"
        btnChooseMSP.UseVisualStyleBackColor = True
        ' 
        ' txtPatchLocation
        ' 
        txtPatchLocation.Location = New Point(7, 117)
        txtPatchLocation.Margin = New Padding(4, 3, 4, 3)
        txtPatchLocation.Name = "txtPatchLocation"
        txtPatchLocation.Size = New Size(353, 23)
        txtPatchLocation.TabIndex = 39
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Location = New Point(4, 93)
        Label18.Margin = New Padding(4, 0, 4, 0)
        Label18.Name = "Label18"
        Label18.Size = New Size(52, 15)
        Label18.TabIndex = 40
        Label18.Text = "MSP File"
        ' 
        ' txtPatchCode
        ' 
        txtPatchCode.Location = New Point(7, 67)
        txtPatchCode.Margin = New Padding(4, 3, 4, 3)
        txtPatchCode.Mask = "{&&&&&&&&-&&&&-&&&&-&&&&-&&&&&&&&&&&&}"
        txtPatchCode.Name = "txtPatchCode"
        txtPatchCode.Size = New Size(353, 23)
        txtPatchCode.TabIndex = 38
        ' 
        ' txtProductCode
        ' 
        txtProductCode.Location = New Point(7, 22)
        txtProductCode.Margin = New Padding(4, 3, 4, 3)
        txtProductCode.Mask = "{&&&&&&&&-&&&&-&&&&-&&&&-&&&&&&&&&&&&}"
        txtProductCode.Name = "txtProductCode"
        txtProductCode.Size = New Size(353, 23)
        txtProductCode.TabIndex = 37
        ' 
        ' btnCheckAppPatch
        ' 
        btnCheckAppPatch.Location = New Point(601, 148)
        btnCheckAppPatch.Margin = New Padding(4, 3, 4, 3)
        btnCheckAppPatch.Name = "btnCheckAppPatch"
        btnCheckAppPatch.Size = New Size(160, 30)
        btnCheckAppPatch.TabIndex = 36
        btnCheckAppPatch.Text = "Check App Patch"
        btnCheckAppPatch.UseVisualStyleBackColor = True
        ' 
        ' btnGetAppPatchInfo
        ' 
        btnGetAppPatchInfo.Location = New Point(601, 112)
        btnGetAppPatchInfo.Margin = New Padding(4, 3, 4, 3)
        btnGetAppPatchInfo.Name = "btnGetAppPatchInfo"
        btnGetAppPatchInfo.Size = New Size(160, 30)
        btnGetAppPatchInfo.TabIndex = 35
        btnGetAppPatchInfo.Text = "Get Application Patch Info"
        btnGetAppPatchInfo.UseVisualStyleBackColor = True
        ' 
        ' btnGetAppPatches
        ' 
        btnGetAppPatches.Location = New Point(601, 76)
        btnGetAppPatches.Margin = New Padding(4, 3, 4, 3)
        btnGetAppPatches.Name = "btnGetAppPatches"
        btnGetAppPatches.Size = New Size(160, 30)
        btnGetAppPatches.TabIndex = 34
        btnGetAppPatches.Text = "Get Application Patches"
        btnGetAppPatches.UseVisualStyleBackColor = True
        ' 
        ' btnGetAppInfo
        ' 
        btnGetAppInfo.Location = New Point(601, 40)
        btnGetAppInfo.Margin = New Padding(4, 3, 4, 3)
        btnGetAppInfo.Name = "btnGetAppInfo"
        btnGetAppInfo.Size = New Size(160, 30)
        btnGetAppInfo.TabIndex = 33
        btnGetAppInfo.Text = "Get Application Info"
        btnGetAppInfo.UseVisualStyleBackColor = True
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Location = New Point(4, 48)
        Label17.Margin = New Padding(4, 0, 4, 0)
        Label17.Name = "Label17"
        Label17.Size = New Size(65, 15)
        Label17.TabIndex = 32
        Label17.Text = "PatchCode"
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Location = New Point(0, 3)
        Label16.Margin = New Padding(4, 0, 4, 0)
        Label16.Name = "Label16"
        Label16.Size = New Size(77, 15)
        Label16.TabIndex = 30
        Label16.Text = "ProductCode"
        ' 
        ' btnGetApps
        ' 
        btnGetApps.Location = New Point(601, 4)
        btnGetApps.Margin = New Padding(4, 3, 4, 3)
        btnGetApps.Name = "btnGetApps"
        btnGetApps.Size = New Size(160, 30)
        btnGetApps.TabIndex = 12
        btnGetApps.Text = "Get Applications"
        btnGetApps.UseVisualStyleBackColor = True
        ' 
        ' TabPage8
        ' 
        TabPage8.BackColor = Color.WhiteSmoke
        TabPage8.Controls.Add(chkCaptureVerify)
        TabPage8.Controls.Add(btnAppend)
        TabPage8.Controls.Add(cmbCompression)
        TabPage8.Controls.Add(lblCompression)
        TabPage8.Controls.Add(lblName)
        TabPage8.Controls.Add(txtName)
        TabPage8.Controls.Add(btnCreate)
        TabPage8.Controls.Add(Label20)
        TabPage8.Controls.Add(Label21)
        TabPage8.Controls.Add(btnCaptureDest)
        TabPage8.Controls.Add(txtCaptureDest)
        TabPage8.Controls.Add(txtCaptureSource)
        TabPage8.Controls.Add(btnCaptureSrc)
        TabPage8.Location = New Point(4, 24)
        TabPage8.Margin = New Padding(4, 3, 4, 3)
        TabPage8.Name = "TabPage8"
        TabPage8.Size = New Size(766, 422)
        TabPage8.TabIndex = 7
        TabPage8.Text = "Capture Image"
        ' 
        ' chkCaptureVerify
        ' 
        chkCaptureVerify.AutoSize = True
        chkCaptureVerify.Location = New Point(107, 145)
        chkCaptureVerify.Margin = New Padding(4, 3, 4, 3)
        chkCaptureVerify.Name = "chkCaptureVerify"
        chkCaptureVerify.Size = New Size(55, 19)
        chkCaptureVerify.TabIndex = 46
        chkCaptureVerify.Text = "Verify"
        chkCaptureVerify.UseVisualStyleBackColor = True
        ' 
        ' btnAppend
        ' 
        btnAppend.Location = New Point(367, 121)
        btnAppend.Margin = New Padding(4, 3, 4, 3)
        btnAppend.Name = "btnAppend"
        btnAppend.Size = New Size(80, 30)
        btnAppend.TabIndex = 45
        btnAppend.Text = "&Append"
        btnAppend.UseVisualStyleBackColor = True
        ' 
        ' cmbCompression
        ' 
        cmbCompression.FormattingEnabled = True
        cmbCompression.Items.AddRange(New Object() {"None", "Fast", "Maximum"})
        cmbCompression.Location = New Point(107, 114)
        cmbCompression.Margin = New Padding(4, 3, 4, 3)
        cmbCompression.Name = "cmbCompression"
        cmbCompression.Size = New Size(93, 23)
        cmbCompression.TabIndex = 44
        ' 
        ' lblCompression
        ' 
        lblCompression.AutoSize = True
        lblCompression.Location = New Point(18, 121)
        lblCompression.Margin = New Padding(4, 0, 4, 0)
        lblCompression.Name = "lblCompression"
        lblCompression.Size = New Size(80, 15)
        lblCompression.TabIndex = 43
        lblCompression.Text = "Compression:"
        ' 
        ' lblName
        ' 
        lblName.AutoSize = True
        lblName.Location = New Point(55, 87)
        lblName.Margin = New Padding(4, 0, 4, 0)
        lblName.Name = "lblName"
        lblName.Size = New Size(42, 15)
        lblName.TabIndex = 42
        lblName.Text = "Name:"
        ' 
        ' txtName
        ' 
        txtName.Location = New Point(106, 83)
        txtName.Margin = New Padding(4, 3, 4, 3)
        txtName.Name = "txtName"
        txtName.Size = New Size(344, 23)
        txtName.TabIndex = 34
        ' 
        ' btnCreate
        ' 
        btnCreate.Location = New Point(277, 121)
        btnCreate.Margin = New Padding(4, 3, 4, 3)
        btnCreate.Name = "btnCreate"
        btnCreate.Size = New Size(80, 30)
        btnCreate.TabIndex = 40
        btnCreate.Text = "&Create"
        btnCreate.UseVisualStyleBackColor = True
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Location = New Point(26, 57)
        Label20.Margin = New Padding(4, 0, 4, 0)
        Label20.Name = "Label20"
        Label20.Size = New Size(70, 15)
        Label20.TabIndex = 41
        Label20.Text = "Destination:"
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Location = New Point(48, 27)
        Label21.Margin = New Padding(4, 0, 4, 0)
        Label21.Name = "Label21"
        Label21.Size = New Size(46, 15)
        Label21.TabIndex = 38
        Label21.Text = "Source:"
        ' 
        ' btnCaptureDest
        ' 
        btnCaptureDest.Location = New Point(457, 51)
        btnCaptureDest.Margin = New Padding(4, 3, 4, 3)
        btnCaptureDest.Name = "btnCaptureDest"
        btnCaptureDest.Size = New Size(88, 27)
        btnCaptureDest.TabIndex = 39
        btnCaptureDest.Text = "Browse..."
        btnCaptureDest.UseVisualStyleBackColor = True
        ' 
        ' txtCaptureDest
        ' 
        txtCaptureDest.Location = New Point(106, 53)
        txtCaptureDest.Margin = New Padding(4, 3, 4, 3)
        txtCaptureDest.Name = "txtCaptureDest"
        txtCaptureDest.Size = New Size(344, 23)
        txtCaptureDest.TabIndex = 37
        ' 
        ' txtCaptureSource
        ' 
        txtCaptureSource.Location = New Point(106, 23)
        txtCaptureSource.Margin = New Padding(4, 3, 4, 3)
        txtCaptureSource.Name = "txtCaptureSource"
        txtCaptureSource.Size = New Size(344, 23)
        txtCaptureSource.TabIndex = 35
        ' 
        ' btnCaptureSrc
        ' 
        btnCaptureSrc.Location = New Point(457, 21)
        btnCaptureSrc.Margin = New Padding(4, 3, 4, 3)
        btnCaptureSrc.Name = "btnCaptureSrc"
        btnCaptureSrc.Size = New Size(88, 27)
        btnCaptureSrc.TabIndex = 36
        btnCaptureSrc.Text = "Browse..."
        btnCaptureSrc.UseVisualStyleBackColor = True
        ' 
        ' TabPage9
        ' 
        TabPage9.BackColor = Color.WhiteSmoke
        TabPage9.Controls.Add(chkApplyVerify)
        TabPage9.Controls.Add(cmbApplyIndex)
        TabPage9.Controls.Add(lblIndex)
        TabPage9.Controls.Add(btnApply)
        TabPage9.Controls.Add(lblDest)
        TabPage9.Controls.Add(lblSource)
        TabPage9.Controls.Add(btnBrowseDest)
        TabPage9.Controls.Add(txtApplyDest)
        TabPage9.Controls.Add(txtxApplySource)
        TabPage9.Controls.Add(btnBrowseSource)
        TabPage9.Location = New Point(4, 24)
        TabPage9.Margin = New Padding(4, 3, 4, 3)
        TabPage9.Name = "TabPage9"
        TabPage9.Size = New Size(766, 422)
        TabPage9.TabIndex = 8
        TabPage9.Text = "Apply Image"
        TabPage9.UseVisualStyleBackColor = True
        ' 
        ' chkApplyVerify
        ' 
        chkApplyVerify.AutoSize = True
        chkApplyVerify.Location = New Point(90, 119)
        chkApplyVerify.Margin = New Padding(4, 3, 4, 3)
        chkApplyVerify.Name = "chkApplyVerify"
        chkApplyVerify.Size = New Size(55, 19)
        chkApplyVerify.TabIndex = 41
        chkApplyVerify.Text = "Verify"
        chkApplyVerify.UseVisualStyleBackColor = True
        ' 
        ' cmbApplyIndex
        ' 
        cmbApplyIndex.FormattingEnabled = True
        cmbApplyIndex.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6", "7", "8", "9", "10"})
        cmbApplyIndex.Location = New Point(90, 87)
        cmbApplyIndex.Margin = New Padding(4, 3, 4, 3)
        cmbApplyIndex.Name = "cmbApplyIndex"
        cmbApplyIndex.Size = New Size(34, 23)
        cmbApplyIndex.TabIndex = 40
        ' 
        ' lblIndex
        ' 
        lblIndex.AutoSize = True
        lblIndex.Location = New Point(41, 87)
        lblIndex.Margin = New Padding(4, 0, 4, 0)
        lblIndex.Name = "lblIndex"
        lblIndex.Size = New Size(38, 15)
        lblIndex.TabIndex = 39
        lblIndex.Text = "Index:"
        ' 
        ' btnApply
        ' 
        btnApply.Location = New Point(354, 82)
        btnApply.Margin = New Padding(4, 3, 4, 3)
        btnApply.Name = "btnApply"
        btnApply.Size = New Size(80, 30)
        btnApply.TabIndex = 37
        btnApply.Text = "&Apply"
        btnApply.UseVisualStyleBackColor = True
        ' 
        ' lblDest
        ' 
        lblDest.AutoSize = True
        lblDest.Location = New Point(9, 57)
        lblDest.Margin = New Padding(4, 0, 4, 0)
        lblDest.Name = "lblDest"
        lblDest.Size = New Size(70, 15)
        lblDest.TabIndex = 38
        lblDest.Text = "Destination:"
        ' 
        ' lblSource
        ' 
        lblSource.AutoSize = True
        lblSource.Location = New Point(31, 20)
        lblSource.Margin = New Padding(4, 0, 4, 0)
        lblSource.Name = "lblSource"
        lblSource.Size = New Size(46, 15)
        lblSource.TabIndex = 35
        lblSource.Text = "Source:"
        ' 
        ' btnBrowseDest
        ' 
        btnBrowseDest.Location = New Point(441, 50)
        btnBrowseDest.Margin = New Padding(4, 3, 4, 3)
        btnBrowseDest.Name = "btnBrowseDest"
        btnBrowseDest.Size = New Size(88, 27)
        btnBrowseDest.TabIndex = 36
        btnBrowseDest.Text = "Browse..."
        btnBrowseDest.UseVisualStyleBackColor = True
        ' 
        ' txtApplyDest
        ' 
        txtApplyDest.Location = New Point(90, 53)
        txtApplyDest.Margin = New Padding(4, 3, 4, 3)
        txtApplyDest.Name = "txtApplyDest"
        txtApplyDest.Size = New Size(344, 23)
        txtApplyDest.TabIndex = 34
        ' 
        ' txtxApplySource
        ' 
        txtxApplySource.Location = New Point(90, 16)
        txtxApplySource.Margin = New Padding(4, 3, 4, 3)
        txtxApplySource.Name = "txtxApplySource"
        txtxApplySource.Size = New Size(344, 23)
        txtxApplySource.TabIndex = 32
        ' 
        ' btnBrowseSource
        ' 
        btnBrowseSource.AutoSize = True
        btnBrowseSource.Location = New Point(441, 16)
        btnBrowseSource.Margin = New Padding(4, 3, 4, 3)
        btnBrowseSource.Name = "btnBrowseSource"
        btnBrowseSource.Size = New Size(89, 29)
        btnBrowseSource.TabIndex = 33
        btnBrowseSource.Text = "Browse..."
        btnBrowseSource.UseVisualStyleBackColor = True
        ' 
        ' BackgroundWorkerDISMCommand
        ' 
        ' 
        ' frmMain
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 833)
        Controls.Add(TabControl1)
        Controls.Add(btnExit)
        Controls.Add(Label4)
        Controls.Add(txtOutput)
        Controls.Add(MenuStrip1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MainMenuStrip = MenuStrip1
        Margin = New Padding(4, 3, 4, 3)
        Name = "frmMain"
        Text = "DISM GUI"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        TabControl1.ResumeLayout(False)
        TabPage1.ResumeLayout(False)
        TabPage1.PerformLayout()
        TabPage2.ResumeLayout(False)
        TabPage2.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        TabPage3.ResumeLayout(False)
        GroupBox4.ResumeLayout(False)
        GroupBox4.PerformLayout()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        TabPage4.ResumeLayout(False)
        TabPage4.PerformLayout()
        TabPage5.ResumeLayout(False)
        TabPage5.PerformLayout()
        TabPage6.ResumeLayout(False)
        TabPage6.PerformLayout()
        TabPage7.ResumeLayout(False)
        TabPage7.PerformLayout()
        TabPage8.ResumeLayout(False)
        TabPage8.PerformLayout()
        TabPage9.ResumeLayout(False)
        TabPage9.PerformLayout()
        ResumeLayout(False)
        PerformLayout()

    End Sub
    Friend WithEvents AboutToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents BackgroundWorkerDISMCommand As System.ComponentModel.BackgroundWorker
    Friend WithEvents BackgroundWorkerDisMount As System.ComponentModel.BackgroundWorker
    Friend WithEvents BackgroundWorkerMount As System.ComponentModel.BackgroundWorker
    Friend WithEvents btGetCurrentEdition As System.Windows.Forms.Button
    Friend WithEvents btnAddDriver As System.Windows.Forms.Button
    Friend WithEvents btnAddPackages As System.Windows.Forms.Button
    Friend WithEvents btnAppend As System.Windows.Forms.Button
    Friend WithEvents btnApply As System.Windows.Forms.Button
    Friend WithEvents btnApplyUnattend As System.Windows.Forms.Button
    Friend WithEvents btnBrowseDest As System.Windows.Forms.Button
    Friend WithEvents btnBrowseSource As System.Windows.Forms.Button
    Friend WithEvents btnCaptureDest As System.Windows.Forms.Button
    Friend WithEvents btnCaptureSrc As System.Windows.Forms.Button
    Friend WithEvents btnCheckAppPatch As System.Windows.Forms.Button
    Friend WithEvents btnChooseMSP As System.Windows.Forms.Button
    Friend WithEvents btnChooseUnAttend As System.Windows.Forms.Button
    Friend WithEvents btnCreate As System.Windows.Forms.Button
    Friend WithEvents btnDelDriver As System.Windows.Forms.Button
    Friend WithEvents btnDisableFeature As System.Windows.Forms.Button
    Friend WithEvents btnDismount As System.Windows.Forms.Button
    Friend WithEvents btnDisplayWIMInfo As System.Windows.Forms.Button
    Friend WithEvents btnEnableFeature As System.Windows.Forms.Button
    Friend WithEvents btnExit As System.Windows.Forms.Button
    Friend WithEvents btnGetAllDriverInfo As System.Windows.Forms.Button
    Friend WithEvents btnGetAppInfo As System.Windows.Forms.Button
    Friend WithEvents btnGetAppPatches As System.Windows.Forms.Button
    Friend WithEvents btnGetAppPatchInfo As System.Windows.Forms.Button
    Friend WithEvents btnGetApps As System.Windows.Forms.Button
    Friend WithEvents btnGetDrivers As System.Windows.Forms.Button
    Friend WithEvents btnGetFeatures As System.Windows.Forms.Button
    Friend WithEvents btnGetPackages As System.Windows.Forms.Button
    Friend WithEvents btnGetTargetEditions As System.Windows.Forms.Button
    Friend WithEvents btnMount As System.Windows.Forms.Button
    Friend WithEvents btnOpenFolder As System.Windows.Forms.Button
    Friend WithEvents btnOpenMount As System.Windows.Forms.Button
    Friend WithEvents btnOpenPackageFile As System.Windows.Forms.Button
    Friend WithEvents btnOpenWIM As System.Windows.Forms.Button
    Friend WithEvents btnOpnDriverFolder As System.Windows.Forms.Button
    Friend WithEvents btnRemovePackageName As System.Windows.Forms.Button
    Friend WithEvents btnRemovePackagePath As System.Windows.Forms.Button
    Friend WithEvents btnSetEdition As System.Windows.Forms.Button
    Friend WithEvents btnSetProdKey As System.Windows.Forms.Button
    Friend WithEvents chkApplyVerify As System.Windows.Forms.CheckBox
    Friend WithEvents chkCaptureVerify As System.Windows.Forms.CheckBox
    Friend WithEvents chkEnablePkgName As System.Windows.Forms.CheckBox
    Friend WithEvents chkEnablePkgPath As System.Windows.Forms.CheckBox
    Friend WithEvents chkForceUnsigned As System.Windows.Forms.CheckBox
    Friend WithEvents chkIgnoreCheck As System.Windows.Forms.CheckBox
    Friend WithEvents chkMountReadOnly As System.Windows.Forms.CheckBox
    Friend WithEvents chkRecurse As System.Windows.Forms.CheckBox
    Friend WithEvents CleanupImageToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents CleanupWIMToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents cmbApplyIndex As System.Windows.Forms.ComboBox
    Friend WithEvents cmbCompression As System.Windows.Forms.ComboBox
    Friend WithEvents cmbIndex As System.Windows.Forms.ComboBox
    Friend WithEvents dlgOpenFile As System.Windows.Forms.OpenFileDialog
    Friend WithEvents dlgOpenFolder As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents dlgOpenMSP As System.Windows.Forms.OpenFileDialog
    Friend WithEvents dlgOpenXML As System.Windows.Forms.OpenFileDialog
    Friend WithEvents GetWIMInfoToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents lblCompression As System.Windows.Forms.Label
    Friend WithEvents lblDest As System.Windows.Forms.Label
    Friend WithEvents lblIndex As System.Windows.Forms.Label
    Friend WithEvents lblName As System.Windows.Forms.Label
    Friend WithEvents lblSource As System.Windows.Forms.Label
    Friend WithEvents MenuStrip1 As System.Windows.Forms.MenuStrip
    Friend WithEvents OpenDISMLogToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage2 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage3 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage4 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage5 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage6 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage7 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage8 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage9 As System.Windows.Forms.TabPage
    Friend WithEvents ToolsToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents txtApplyDest As System.Windows.Forms.TextBox
    Friend WithEvents txtCaptureDest As System.Windows.Forms.TextBox
    Friend WithEvents txtCaptureSource As System.Windows.Forms.TextBox
    Friend WithEvents txtDelDriverLocation As System.Windows.Forms.TextBox
    Friend WithEvents txtDriverLocation As System.Windows.Forms.TextBox
    Friend WithEvents txtEdition As System.Windows.Forms.TextBox
    Friend WithEvents txtFeatPackageName As System.Windows.Forms.TextBox
    Friend WithEvents txtFeatPackagePath As System.Windows.Forms.TextBox
    Friend WithEvents txtFeatureName As System.Windows.Forms.TextBox
    Friend WithEvents txtMount As System.Windows.Forms.TextBox
    Friend WithEvents txtName As System.Windows.Forms.TextBox
    Friend WithEvents txtOutput As System.Windows.Forms.TextBox
    Friend WithEvents txtPackageFile As System.Windows.Forms.TextBox
    Friend WithEvents txtPackageName As System.Windows.Forms.TextBox
    Friend WithEvents txtPackagePath As System.Windows.Forms.TextBox
    Friend WithEvents txtPatchCode As System.Windows.Forms.MaskedTextBox
    Friend WithEvents txtPatchLocation As System.Windows.Forms.TextBox
    Friend WithEvents txtProdKey As System.Windows.Forms.MaskedTextBox
    Friend WithEvents txtProductCode As System.Windows.Forms.MaskedTextBox
    Friend WithEvents txtUnattend As System.Windows.Forms.TextBox
    Friend WithEvents txtWIM As System.Windows.Forms.TextBox
    Friend WithEvents txtxApplySource As System.Windows.Forms.TextBox
    Friend WithEvents UseOnlineModeToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem

End Class
