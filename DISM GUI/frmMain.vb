Imports System.Text
Imports System.ComponentModel
Public Class FrmMain
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property RedirectStandardOutput As Boolean

    Dim blnDISMCommit As Boolean
    Dim blnForceUnsigned As Boolean
    Dim blnIgnoreCheck As Boolean
    Dim OnlineMode As Boolean = False
    Dim strAppendIndex As String
    Dim strCompression As String
    Dim strDelDriverLocation As String
    Dim strDest As String
    Dim strDISMArguments As String
    Dim strDISMExitCode As String
    Dim strDriverLocation As String
    Dim strEdition As String
    Dim strFeatureName As String
    Dim strFolderName As String
    Dim strIndex As String
    Dim strLocation As String
    Dim strMountedImageLocation As String
    Dim strMSPFileName As String
    Dim strName As String
    Dim strOutput As String
    Dim strPackageLocation As String
    Dim strPackageName As String
    Dim strPackagePath As String
    Dim strPatchCode As String
    Dim strProductCode As String
    Dim strProductKey As String
    Dim strSource As String
    Dim strWIM As String
    Dim strXMLFileName As String
    Dim WIMMounted As Boolean = False

    ' Статический конструктор для регистрации провайдера кодировок
    Shared Sub New()
        ' Регистрируем провайдер кодовых страниц
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance)
    End Sub

    Private Sub BtnOpenWIM_Click(sender As Object, e As EventArgs) Handles btnOpenWIM.Click
        dlgOpenFile.InitialDirectory = "c:\"
        dlgOpenFile.Title = "Choose WIM file to Open"
        dlgOpenFile.Filter = ("WIM Files(*.wim)|*.wim|All Files (*.*)|*.*")
        Dim DidWork As Integer = dlgOpenFile.ShowDialog

        If DidWork = DialogResult.Cancel Then
            'Do Nothing
        Else
            Dim strFileName As String = dlgOpenFile.FileName
            txtWIM.Text = strFileName
        End If

    End Sub

    Private Sub BtnOpenMount_Click(sender As Object, e As EventArgs) Handles btnOpenMount.Click
        dlgOpenFolder.ShowNewFolderButton = False
        dlgOpenFolder.RootFolder = Environment.SpecialFolder.MyComputer
        dlgOpenFolder.ShowDialog()
        Dim strFolderName As String = dlgOpenFolder.SelectedPath
        Dim dirs As String() = IO.Directory.GetDirectories(strFolderName)
        Dim files As String() = IO.Directory.GetFiles(strFolderName)
        If dirs.Length = 0 AndAlso files.Length = 0 Then
            txtMount.Text = strFolderName
        Else
            If MessageBox.Show("You must choose an empty folder to mount the WIM") = DialogResult.OK Then
            Else
                'Do Nothing
            End If
        End If
    End Sub

    Private Sub BtnMount_Click(sender As Object, e As EventArgs) Handles btnMount.Click
        txtOutput.Text = ""
        If txtWIM.Text = "" Or txtMount.Text = "" Or cmbIndex.Text = "" Then
            MsgBox("You must select a WIM and folder first")
        Else
            txtMount.Text = Replace(txtMount.Text, """", "")
            strFolderName = txtMount.Text
            strIndex = cmbIndex.Text
            txtWIM.Text = Replace(txtWIM.Text, """", "")
            strWIM = txtWIM.Text
            BackgroundWorkerMount.RunWorkerAsync()
            frmProgress.ShowDialog()
            txtOutput.Text = strOutput
        End If

    End Sub

    Private Sub AboutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AboutToolStripMenuItem.Click
        frmAbout.ShowDialog()

    End Sub

    Private Sub FrmMain_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If MessageBox.Show("Are you sure you want to exit?", "Exit?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            If WIMMounted = True Then
                If MessageBox.Show("You currently have a WIM Mounted.  Do you want to dismount before exiting?", "WIM Mounted", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    'DismountWIM()
                    BackgroundWorkerDisMount.RunWorkerAsync()
                    frmProgress.ShowDialog()


                Else
                    e.Cancel = False
                End If
            Else
                'Do Nothing - Exit form
            End If
        Else
            e.Cancel = True
        End If


    End Sub

    Private Sub BtnDismount_Click(sender As Object, e As EventArgs) Handles btnDismount.Click
        strFolderName = txtMount.Text
        strIndex = cmbIndex.Text
        strWIM = txtWIM.Text
        txtOutput.Text = ""
        BackgroundWorkerDisMount.RunWorkerAsync()
        frmProgress.ShowDialog()
        txtOutput.Text = strOutput


    End Sub

    Private Sub BtnOpenFolder_Click(sender As Object, e As EventArgs) Handles btnOpenFolder.Click
        Dim OpenFolder As New Process
        Process.Start("explorer.exe", txtMount.Text)
    End Sub

    Private Sub BtnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

    Private Sub OpenDISMLogToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles OpenDISMLogToolStripMenuItem.Click
        Dim strWinDir As String = Environment.GetEnvironmentVariable("windir")
        Dim OpenDISMLog As New Process
        Process.Start("Notepad.exe", strWinDir & "\Logs\DISM\dism.log")
    End Sub

    Private Sub BtnGetDrivers_Click(sender As Object, e As EventArgs) Handles btnGetDrivers.Click
        If WIMMounted = False Then
            MessageBox.Show("No WIM is mounted.  You must mount a WIM before running this command.")
        Else
            strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Get-Drivers"
            BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
            'BackgroundGetDrivers.RunWorkerAsync()
            frmProgress.ShowDialog()
            txtOutput.Text = strOutput
        End If

    End Sub

    Private Sub BackgroundWorkerMount_DoWork(sender As Object, e As DoWorkEventArgs) Handles BackgroundWorkerMount.DoWork
        strDISMExitCode = ""
        'Mount WIM file
        Dim DISM As New Process()
        DISM.StartInfo.RedirectStandardOutput = True
        DISM.StartInfo.RedirectStandardError = True
        DISM.StartInfo.UseShellExecute = False
        DISM.StartInfo.CreateNoWindow = True
        DISM.StartInfo.FileName = "cmd.exe"

        Dim cmdPath As String = Environment.GetEnvironmentVariable("ComSpec")
        If String.IsNullOrEmpty(cmdPath) Then cmdPath = "cmd.exe"

        DISM.StartInfo.FileName = cmdPath

        If chkMountReadOnly.Checked = True Then
            DISM.StartInfo.Arguments = "/c ""chcp 65001 >nul & dism.exe /Mount-WIM /ReadOnly /WimFile:""" & strWIM & """" & " /index:" & strIndex & " /MountDir:" & """" & strFolderName & """"""
        Else
            DISM.StartInfo.Arguments = "/c ""chcp 65001 >nul & dism.exe /Mount-WIM /WimFile:""" & strWIM & """" & " /index:" & strIndex & " /MountDir:" & """" & strFolderName & """"""
        End If

        ' Устанавливаем кодировку UTF-8 для чтения вывода
        DISM.StartInfo.StandardOutputEncoding = Encoding.UTF8
        DISM.StartInfo.StandardErrorEncoding = Encoding.UTF8

        ' Читаем вывод с использованием правильной кодировки
        DISM.Start()
        Dim stdout As String = DISM.StandardOutput.ReadToEnd()
        Dim stderr As String = DISM.StandardError.ReadToEnd()

        strOutput = "Command line that ran is: " & DISM.StartInfo.FileName & " " & DISM.StartInfo.Arguments
        strOutput = strOutput & vbCrLf & vbCrLf & "STDOUT:" & vbCrLf & stdout

        If Not String.IsNullOrEmpty(stderr) Then
            strOutput = strOutput & vbCrLf & vbCrLf & "STDERR:" & vbCrLf & stderr
        End If

        DISM.WaitForExit()
        strDISMExitCode = DISM.ExitCode.ToString()
    End Sub

    Private Sub BackgroundWorkerMount_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorkerMount.RunWorkerCompleted
        'Check to see if WIM mounted correctly
        If strDISMExitCode = "0" Then
            btnMount.Enabled = False
            btnDismount.Enabled = True
            WIMMounted = True
            If strMountedImageLocation = "" Then
                strMountedImageLocation = strFolderName
            Else
                'Do Nothing
            End If
            frmProgress.Close()
        Else
            frmProgress.Close()
        End If
    End Sub

    Private Sub BackgroundWorkerDisMount_DoWork(sender As Object, e As DoWorkEventArgs) Handles BackgroundWorkerDisMount.DoWork
        strDISMExitCode = ""

        If MessageBox.Show("Do you want to commit changes?", "WIM Mounted", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            blnDISMCommit = True
        Else
            blnDISMCommit = False
        End If

        Dim DISM As New Process()
        DISM.StartInfo.RedirectStandardOutput = True
        DISM.StartInfo.RedirectStandardError = True
        DISM.StartInfo.UseShellExecute = False
        DISM.StartInfo.CreateNoWindow = True
        DISM.StartInfo.FileName = "cmd.exe"

        ' Устанавливаем кодировку для чтения вывода
        DISM.StartInfo.StandardOutputEncoding = Encoding.UTF8
        DISM.StartInfo.StandardErrorEncoding = Encoding.UTF8

        If blnDISMCommit = True Then
            DISM.StartInfo.Arguments = "/c chcp 65001 >nul && dism.exe /Unmount-wim /mountdir:""" & strFolderName & """ /commit"
            strOutput = "Command line that ran is: " & DISM.StartInfo.Arguments
            DISM.Start()
        Else
            DISM.StartInfo.Arguments = "/c chcp 65001 >nul && dism.exe /Unmount-wim /mountdir:""" & strFolderName & """ /discard"
            strOutput = "Command line that ran is: " & DISM.StartInfo.Arguments
            DISM.Start()
        End If

        strOutput = strOutput & vbCrLf & vbCrLf & DISM.StandardOutput.ReadToEnd()
        DISM.WaitForExit()
        strDISMExitCode = DISM.ExitCode
    End Sub

    Private Sub BackgroundWorkerDisMount_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorkerDisMount.RunWorkerCompleted
        'Verify DIM was dismounted
        If strDISMExitCode = "0" Then
            btnMount.Enabled = True
            btnDismount.Enabled = False
            WIMMounted = False
            strMountedImageLocation = ""
            frmProgress.Close()
        Else
            frmProgress.Close()
        End If
    End Sub

    Private Sub BtnOpnDriverFolder_Click(sender As Object, e As EventArgs) Handles btnOpnDriverFolder.Click
        txtDriverLocation.Text = OpenFolder()
    End Sub

    Private Sub BtnAddDriver_Click(sender As Object, e As EventArgs) Handles btnAddDriver.Click
        If WIMMounted = False Then
            Dim unused = MessageBox.Show("No WIM is mounted.  You must mount a WIM before running this command.")
        Else
            If txtDriverLocation.Text = "" Then
                Dim unused1 = MessageBox.Show("You must specify a folder where your drivers are located.")
            Else
                strDriverLocation = txtDriverLocation.Text
                If chkForceUnsigned.Checked = True Then
                    'blnForceUnsigned = True
                    strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Add-Driver /driver:""" & strDriverLocation & """" & " /ForceUnsigned "
                Else
                    'blnForceUnsigned = False
                    strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Add-Driver /driver:""" & strDriverLocation & """" & " "
                End If
                If chkRecurse.Checked = True Then
                    strDISMArguments &= "/recurse"
                Else
                    'Do Nothing
                End If
                BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
                frmProgress.ShowDialog()
            End If
        End If
        txtOutput.Text = strOutput
    End Sub

    Private Sub GetWIMInfoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GetWIMInfoToolStripMenuItem.Click
        strDISMArguments = "/Get-MountedWIMInfo"
        BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
        frmProgress.ShowDialog()
        txtOutput.Text = strOutput
    End Sub

    Private Sub BackgroundWorkerDISMCommand_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorkerDISMCommand.DoWork
        Dim strInput As String = e.Argument
        strDISMExitCode = ""

        Dim DISM As New Process()
        DISM.StartInfo.FileName = "dism.exe"
        DISM.StartInfo.Arguments = strInput
        DISM.StartInfo.UseShellExecute = False
        DISM.StartInfo.RedirectStandardOutput = True
        DISM.StartInfo.RedirectStandardError = True
        DISM.StartInfo.CreateNoWindow = True

        ' OEM кодировка - работает с консольными приложениями
        DISM.StartInfo.StandardOutputEncoding = Encoding.GetEncoding(866) ' OEM Russian
        DISM.StartInfo.StandardErrorEncoding = Encoding.GetEncoding(866)

        DISM.Start()

        Dim output As String = DISM.StandardOutput.ReadToEnd()
        Dim errors As String = DISM.StandardError.ReadToEnd()

        ' Простая замена: � на пробел
        output = output.Replace("�", " ")

        strOutput = "Command line that ran is: dism.exe " & strInput & vbCrLf & vbCrLf
        strOutput &= output

        If Not String.IsNullOrEmpty(errors) Then
            strOutput = strOutput & vbCrLf & "Errors:" & vbCrLf & errors.Replace("�", " ")
        End If

        DISM.WaitForExit()
        strDISMExitCode = DISM.ExitCode.ToString()
    End Sub

    Private Sub BackgroundWorkerDISMCommand_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorkerDISMCommand.RunWorkerCompleted
        strDISMArguments = ""
        frmProgress.Close()
    End Sub

    Private Sub CleanupWIMToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CleanupWIMToolStripMenuItem.Click
        strDISMArguments = "/Cleanup-WIM"
        BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
        frmProgress.ShowDialog()
        txtOutput.Text = strOutput
    End Sub


    Private Sub BtnDisplayWIMInfo_Click(sender As Object, e As EventArgs) Handles btnDisplayWIMInfo.Click

        If txtWIM.Text = "" Then
            MsgBox("You must select a WIM file first")
        Else

            strWIM = txtWIM.Text
            strDISMArguments = "/Get-WimInfo /wimFile:""" & strWIM & """"
            BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
            frmProgress.ShowDialog()
            txtOutput.Text = strOutput
        End If
    End Sub


    Private Sub BtnGetPackages_Click(sender As Object, e As EventArgs) Handles btnGetPackages.Click
        If WIMMounted = False Then
            MessageBox.Show("No WIM is mounted.  You must mount a WIM before running this command.")
        Else
            strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Get-Packages"
            BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
            frmProgress.ShowDialog()
            txtOutput.Text = strOutput
        End If
    End Sub


    Private Sub BtnOpenPackageFile_Click(sender As Object, e As EventArgs) Handles btnOpenPackageFile.Click
        txtPackageFile.Text = OpenFolder()
    End Sub

    Private Sub BtnAddPackages_Click(sender As Object, e As EventArgs) Handles btnAddPackages.Click
        If WIMMounted = False Then
            MessageBox.Show("No WIM is mounted.  You must mount a WIM before running this command.")
        Else
            If txtPackageFile.Text = "" Then
                MessageBox.Show("You must specify a folder where your package(s) are located.")
            Else
                strPackageLocation = txtPackageFile.Text
                If chkIgnoreCheck.Checked = True Then
                    blnIgnoreCheck = True
                    strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Add-Package /PackagePath:""" & strPackageLocation & """" & " /ignorecheck"
                Else
                    blnIgnoreCheck = False
                    strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Add-Package /PackagePath:""" & strPackageLocation & """"
                End If
                BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
                frmProgress.ShowDialog()
            End If
        End If
        txtOutput.Text = strOutput
    End Sub

    Private Function OpenFolder()
        dlgOpenFolder.ShowNewFolderButton = False
        dlgOpenFolder.RootFolder = Environment.SpecialFolder.MyComputer
        Dim DidWork As Integer = dlgOpenFolder.ShowDialog
        If DidWork = DialogResult.Cancel Then
            strLocation = ""
            Return strLocation
        Else
            strLocation = dlgOpenFolder.SelectedPath
            Return strLocation
        End If
    End Function



    Private Sub BtnGetAllDriverInfo_Click(sender As Object, e As EventArgs) Handles btnGetAllDriverInfo.Click
        If WIMMounted = False Then
            MessageBox.Show("No WIM is mounted.  You must mount a WIM before running this command.")
        Else
            strDelDriverLocation = txtDelDriverLocation.Text
            strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Get-Drivers /All"
            BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
            'BackgroundGetDrivers.RunWorkerAsync()
            frmProgress.ShowDialog()
            txtOutput.Text = strOutput
        End If
    End Sub

    Private Sub BtnDelDriver_Click(sender As Object, e As EventArgs) Handles btnDelDriver.Click
        If WIMMounted = False Then
            MessageBox.Show("No WIM is mounted.  You must mount a WIM before running this command.")
        Else
            If txtDelDriverLocation.Text = "" Then
                'Or Microsoft.VisualBasic.Left(txtDelDriverLocation.Text, 3) <> "inf"
                MessageBox.Show("You must enter in a driver name before continuing.  The Driver name must end with inf")
            Else
                strDelDriverLocation = txtDelDriverLocation.Text
                strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Remove-Driver /driver:" & strDelDriverLocation
                BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
                frmProgress.ShowDialog()
                txtOutput.Text = strOutput
            End If
            'Do Nothing
        End If
    End Sub

    Private Sub BtnRemovePackageName_Click(sender As Object, e As EventArgs) Handles btnRemovePackageName.Click
        If WIMMounted = False Then
            MessageBox.Show("No WIM is mounted.  You must mount a WIM before running this command.")
        Else
            If txtPackageName.Text = "" Then
                MessageBox.Show("You must enter in a package name before continuing.")
            Else
                strPackageName = txtPackageName.Text
                strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Remove-Package /PackageName:" & strPackageName
                BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
                frmProgress.ShowDialog()
                txtOutput.Text = strOutput
            End If
            'Do Nothing
        End If
    End Sub

    Private Sub BtnRemovePackagePath_Click(sender As Object, e As EventArgs) Handles btnRemovePackagePath.Click
        If WIMMounted = False Then
            MessageBox.Show("No WIM is mounted.  You must mount a WIM before running this command.")
        Else
            If txtPackagePath.Text = "" Or Microsoft.VisualBasic.Left(txtPackagePath.Text, 3) <> "cab" Then
                MessageBox.Show("You must enter in a package path before continuing.  The package path must point to a valid cab file.")
            Else
                strPackagePath = txtPackagePath.Text
                strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Remove-Package /PackagePath:""" & strPackagePath & """"
                BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
                frmProgress.ShowDialog()
                txtOutput.Text = strOutput
            End If
            'Do Nothing
        End If
    End Sub

    Private Sub BtnGetFeatures_Click(sender As Object, e As EventArgs) Handles btnGetFeatures.Click
        If WIMMounted = False Then
            MessageBox.Show("No WIM is mounted.  You must mount a WIM before running this command.")
        Else
            strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Get-Features"
            BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
            frmProgress.ShowDialog()
            txtOutput.Text = strOutput
        End If
    End Sub

    Private Sub ChkEnablePkgName_CheckedChanged(sender As Object, e As EventArgs) Handles chkEnablePkgName.CheckedChanged
        If chkEnablePkgName.Checked = True Then
            txtFeatPackageName.Enabled = True
        ElseIf chkEnablePkgName.Checked = False Then
            txtFeatPackageName.Enabled = False
        End If

    End Sub

    Private Sub ChkEnablePkgPath_CheckedChanged(sender As Object, e As EventArgs) Handles chkEnablePkgPath.CheckedChanged
        If chkEnablePkgPath.Checked = True Then
            txtFeatPackagePath.Enabled = True
        ElseIf chkEnablePkgPath.Checked = False Then
            txtFeatPackagePath.Enabled = False
        End If
    End Sub

    Private Sub BtnEnableFeature_Click(sender As Object, e As EventArgs) Handles btnEnableFeature.Click
        If WIMMounted = False Then
            MessageBox.Show("No WIM is mounted.  You must mount a WIM before running this command.")
            Exit Sub
        Else
            'Do Nothing
        End If

        If txtFeatureName.Text = "" Then
            MessageBox.Show("Feature Name is required to continue.")
            Exit Sub
        Else
            'Do Nothing
        End If

        If chkEnablePkgName.Checked = True And txtFeatPackageName.Text = "" Then
            MessageBox.Show("If you enable the Package Name field you must specify a Package Name")
            Exit Sub
        Else
            'Do Nothing
        End If

        If chkEnablePkgPath.Checked = True And txtFeatPackagePath.Text = "" Then
            MessageBox.Show("If you enable the Package Path field you must specify a Package Path")
            Exit Sub
        Else
            'Do Nothing
        End If

        strFeatureName = txtFeatureName.Text
        strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Enable-Feature /FeatureName:""" & strFeatureName & """" & " "

        If chkEnablePkgName.Checked = True Then
            strDISMArguments = strDISMArguments & "/PackageName:" & txtFeatPackageName.Text & " "
        Else
            'Do Nothing
        End If

        If chkEnablePkgPath.Checked = True Then
            strDISMArguments = strDISMArguments & "/PackagePath:" & txtFeatPackagePath.Text & " "
        Else
            'Do Nothing
        End If


        BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
        frmProgress.ShowDialog()


        txtOutput.Text = strOutput
    End Sub

    Private Sub BtnDisableFeature_Click(sender As Object, e As EventArgs) Handles btnDisableFeature.Click
        If WIMMounted = False Then
            MessageBox.Show("No WIM is mounted.  You must mount a WIM before running this command.")
            Exit Sub
        Else
            'do nothing
        End If

        If txtFeatureName.Text = "" Then
            MessageBox.Show("Feature Name is required to continue.")
            Exit Sub
        Else
            'do nothing
        End If

        If chkEnablePkgName.Checked = True And txtFeatPackageName.Text = "" Then
            MessageBox.Show("If you enable the Package Name field you must specify a Package Name")
            Exit Sub
        Else
            'Do Nothing
        End If

        If chkEnablePkgPath.Checked = True Then
            MessageBox.Show("The PackagePath option cannot be used with disabling a feature.  Anything entered into that box will be ignored.")
        Else
            'Do Nothing
        End If

        strFeatureName = txtFeatureName.Text
        strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Disable-Feature /FeatureName:""" & strFeatureName & """" & " "

        If chkEnablePkgName.Checked = True Then
            strDISMArguments = strDISMArguments & "/PackageName:" & txtFeatPackageName.Text & " "
        Else
            'Do Nothing
        End If

        BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
        frmProgress.ShowDialog()
        txtOutput.Text = strOutput
    End Sub

    Private Sub CleanupImageToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CleanupImageToolStripMenuItem.Click
        strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Cleanup-Image /RevertPendingActions"
        BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
        frmProgress.ShowDialog()
        txtOutput.Text = strOutput
    End Sub

    Private Sub FrmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbIndex.Text = "1"
        cmbCompression.Text = "Fast"
        cmbApplyIndex.Text = "1"
    End Sub

    Private Sub UseOnlineModeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UseOnlineModeToolStripMenuItem.Click
        If UseOnlineModeToolStripMenuItem.CheckState = CheckState.Checked Then
            OnlineMode = True
            btnMount.Enabled = False
            btnOpenFolder.Enabled = False
        Else
            OnlineMode = False
            btnMount.Enabled = True
            btnOpenFolder.Enabled = True
        End If
    End Sub

    Private Sub BtGetCurrentEdition_Click(sender As Object, e As EventArgs) Handles btGetCurrentEdition.Click
        If WIMMounted = False Then
            MessageBox.Show("No WIM is mounted.  You must mount a WIM before running this command.")
        Else
            strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Get-CurrentEdition"
            BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
            frmProgress.ShowDialog()
            txtOutput.Text = strOutput
        End If
    End Sub

    Private Sub BtnGetTargetEditions_Click(sender As Object, e As EventArgs) Handles btnGetTargetEditions.Click
        If WIMMounted = False Then
            MessageBox.Show("No WIM is mounted.  You must mount a WIM before running this command.")
        Else
            strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Get-TargetEditions"
            BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
            frmProgress.ShowDialog()
            txtOutput.Text = strOutput
        End If
    End Sub

    Private Sub BtnSetProdKey_Click(sender As Object, e As EventArgs) Handles btnSetProdKey.Click
        If WIMMounted = False Then
            MessageBox.Show("No WIM is mounted.  You must mount a WIM before running this command.")
            Exit Sub
        Else
            'Do Nothing
        End If

        If txtProdKey.Text = "" Then
            MessageBox.Show("Product Key is required to continue.")
            Exit Sub
        Else
            'Do Nothing
        End If

        strProductKey = txtProdKey.Text
        strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Set-ProductKey:" & strProductKey

        BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
        frmProgress.ShowDialog()


        txtOutput.Text = strOutput
    End Sub

    Private Sub BtnSetEdition_Click(sender As Object, e As EventArgs) Handles btnSetEdition.Click
        If WIMMounted = False Then
            MessageBox.Show("No WIM is mounted.  You must mount a WIM before running this command.")
            Exit Sub
        Else

        End If

        If txtEdition.Text = "" Then
            MessageBox.Show("Edition is required to continue.")
            Exit Sub
        Else
            'Do Nothing
        End If

        strEdition = txtEdition.Text
        strProductKey = txtProdKey.Text
        strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Set-Edition:" & strEdition

        BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
        frmProgress.ShowDialog()
        txtOutput.Text = strOutput

    End Sub

    Private Sub BtnChooseUnAttend_Click(sender As Object, e As EventArgs) Handles btnChooseUnAttend.Click
        dlgOpenXML.InitialDirectory = "c:\"
        dlgOpenXML.Title = "Choose Unattend XML file to Open"
        dlgOpenXML.Filter = ("XML Files(*.xml)|*.xml|All Files (*.*)|*.*")
        Dim DidWork As Integer = dlgOpenXML.ShowDialog

        If DidWork = DialogResult.Cancel Then
            'Do Nothing
        Else
            Dim strXMLFileName As String = dlgOpenXML.FileName
            txtUnattend.Text = strXMLFileName
        End If
    End Sub

    Private Sub BtnApplyUnattend_Click(sender As Object, e As EventArgs) Handles btnApplyUnattend.Click
        If WIMMounted = False Then
            MessageBox.Show("No WIM is mounted.  You must mount a WIM before running this command.")
        Else
            'Do Nothing
        End If

        If txtUnattend.Text = "" Then
            MessageBox.Show("You must enter an XML file.")
            Exit Sub
        Else
            'Do Nothing
        End If
        strXMLFileName = txtPatchLocation.Text
        strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Apply-Unattend:" & strXMLFileName
        BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
        frmProgress.ShowDialog()
        txtOutput.Text = strOutput
    End Sub

    Private Sub BtnGetApps_Click(sender As Object, e As EventArgs) Handles btnGetApps.Click
        If WIMMounted = False Then
            MessageBox.Show("No WIM is mounted.  You must mount a WIM before running this command.")
        Else
            strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Get-Apps"
            BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
            frmProgress.ShowDialog()
            txtOutput.Text = strOutput
        End If
    End Sub

    Private Sub BtnGetAppInfo_Click(sender As Object, e As EventArgs) Handles btnGetAppInfo.Click
        If WIMMounted = False Then
            MessageBox.Show("No WIM is mounted.  You must mount a WIM before running this command.")
            Exit Sub
        Else
            'Do Nothing
        End If

        If txtProductCode.Text = "{        -    -    -    -            }" Then
            strProductCode = txtProductCode.Text
            strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Get-AppInfo"
            BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
            frmProgress.ShowDialog()
        Else
            strProductCode = txtProductCode.Text
            strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Get-AppInfo /ProductCode:" & strProductCode
            BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
            frmProgress.ShowDialog()
        End If


        txtOutput.Text = strOutput
    End Sub

    Private Sub BtnGetAppPatches_Click(sender As Object, e As EventArgs) Handles btnGetAppPatches.Click
        If WIMMounted = False Then
            MessageBox.Show("No WIM is mounted.  You must mount a WIM before running this command.")
            Exit Sub
        Else
            'Do Nothing
        End If

        If txtProductCode.Text = "{        -    -    -    -            }" Then
            strProductCode = txtProductCode.Text
            strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Get-AppPatches"
            BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
            frmProgress.ShowDialog()
            txtOutput.Text = strOutput
        Else
            strProductCode = txtProductCode.Text
            strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Get-AppPatches  /ProductCode:" & strProductCode
            BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
            frmProgress.ShowDialog()
            txtOutput.Text = strOutput
        End If


    End Sub

    Private Sub BtnGetAppPatchInfo_Click(sender As Object, e As EventArgs) Handles btnGetAppPatchInfo.Click
        If WIMMounted = False Then
            MessageBox.Show("No WIM is mounted.  You must mount a WIM before running this command.")
            Exit Sub
        Else
            'Do Nothing
        End If

        If txtPatchCode.Text = "{        -    -    -    -            }" And txtProductCode.Text = "{        -    -    -    -            }" Then
            strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Get-AppPatchInfo"
            BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
            frmProgress.ShowDialog()
            txtOutput.Text = strOutput
            Exit Sub
        Else
            'Do Nothing
        End If

        If txtPatchCode.Text <> "{        -    -    -    -            }" And txtProductCode.Text = "{        -    -    -    -            }" Then
            strPatchCode = txtPatchCode.Text
            strProductCode = txtProductCode.Text
            strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Get-AppPatchInfo /PatchCode:" & strPatchCode
            BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
            frmProgress.ShowDialog()
            txtOutput.Text = strOutput
            Exit Sub
        Else
            'Do Nothing
        End If

        If txtPatchCode.Text = "{        -    -    -    -            }" And txtProductCode.Text <> "{        -    -    -    -            }" Then
            strPatchCode = txtPatchCode.Text
            strProductCode = txtProductCode.Text
            strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Get-AppPatchInfo /ProductCode:" & strProductCode
            BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
            frmProgress.ShowDialog()
            txtOutput.Text = strOutput
            Exit Sub
        Else
            'Do Nothing
        End If

        If txtPatchCode.Text <> "{        -    -    -    -            }" And txtProductCode.Text <> "{        -    -    -    -            }" Then
            strPatchCode = txtPatchCode.Text
            strProductCode = txtProductCode.Text
            strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Get-AppPatchInfo /PatchCode:" & strPatchCode & " /ProductCode:" & strProductCode
            BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
            frmProgress.ShowDialog()
            txtOutput.Text = strOutput
            Exit Sub
        Else
            'Do Nothing
        End If

    End Sub

    Private Sub BtnCheckAppPatch_Click(sender As Object, e As EventArgs) Handles btnCheckAppPatch.Click
        If WIMMounted = False Then
            MessageBox.Show("No WIM is mounted.  You must mount a WIM before running this command.")
            Exit Sub
        Else
            'Do Nothing
        End If



        If txtPatchLocation.Text = "" Then
            MessageBox.Show("You must enter an MSP file.")
            Exit Sub
        Else
            'Do Nothing
        End If
        strMSPFileName = txtPatchLocation.Text
        strDISMArguments = "/image:""" & strMountedImageLocation & """" & " /Check-AppPatch /PatchLocation:" & strMSPFileName
        BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
        frmProgress.ShowDialog()
        txtOutput.Text = strOutput


    End Sub

    Private Sub BtnChooseMSP_Click(sender As Object, e As EventArgs) Handles btnChooseMSP.Click
        dlgOpenMSP.InitialDirectory = "c:\"
        dlgOpenMSP.Title = "Choose Unattend XML file to Open"
        dlgOpenMSP.Filter = ("MSP Files(*.msp)|*.msp|All Files (*.*)|*.*")
        Dim DidWork As Integer = dlgOpenMSP.ShowDialog

        If DidWork = DialogResult.Cancel Then
            'Do Nothing
        Else
            Dim strMSPFileName As String = dlgOpenMSP.FileName
            txtPatchLocation.Text = strMSPFileName
        End If
    End Sub

    Private Sub BtnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click
        If txtCaptureSource.Text = "" Then
            MessageBox.Show("You must select a source location.")
            Exit Sub
        Else
            'Do Nothing
        End If

        If txtCaptureDest.Text = "" Then
            MessageBox.Show("You must set a destination file.")
            Exit Sub
        Else
            'Do Nothing
        End If

        If txtName.Text = "" Then
            MessageBox.Show("You must enter a Name for the WIM.")
            Exit Sub
        Else
            'Do Nothing
        End If

        strSource = txtCaptureSource.Text
        strDest = txtCaptureDest.Text
        strName = txtName.Text
        strCompression = cmbCompression.Text

        If chkCaptureVerify.Checked = True Then
            strDISMArguments = "/Capture-Image /ImageFile:""" & strDest & """" & " /CaptureDir:""" & strSource & """" & " /Name:" + Chr(34) + strName + Chr(34) + " /Compress:" + strCompression + " /verify"
        Else
            strDISMArguments = "/Capture-Image /ImageFile:""" & strDest & """" & " /CaptureDir:""" & strSource & """" & " /Name:" + Chr(34) + strName + Chr(34) + " /Compress:" + strCompression
        End If


        BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
        frmProgress.ShowDialog()
        txtOutput.Text = strOutput
    End Sub

    Private Sub BtnCaptureSrc_Click(sender As Object, e As EventArgs) Handles btnCaptureSrc.Click
        dlgOpenFolder.ShowNewFolderButton = False
        dlgOpenFolder.RootFolder = Environment.SpecialFolder.MyComputer
        dlgOpenFolder.ShowDialog()
        Dim strFolderName As String = dlgOpenFolder.SelectedPath
        Dim dirs As String() = IO.Directory.GetDirectories(strFolderName)
        Dim files As String() = IO.Directory.GetFiles(strFolderName)
        If dirs.Length = 0 AndAlso files.Length = 0 Then
            If MessageBox.Show("You must choose a non-empty folder.") = DialogResult.OK Then
            Else
                'Do Nothing
            End If
        Else
            txtCaptureSource.Text = strFolderName
        End If
    End Sub

    Private Sub BtnCaptureDest_Click(sender As Object, e As EventArgs) Handles btnCaptureDest.Click
        dlgOpenFile.InitialDirectory = "c:\"
        dlgOpenFile.Title = "Choose WIM file to Open"
        dlgOpenFile.Filter = ("WIM Files(*.wim)|*.wim|All Files (*.*)|*.*")
        Dim DidWork As Integer = dlgOpenFile.ShowDialog

        If DidWork = DialogResult.Cancel Then
            'Do Nothing
        Else
            Dim strFileName As String = dlgOpenFile.FileName
            txtCaptureDest.Text = strFileName
        End If

    End Sub

    Private Sub BtnAppend_Click(sender As Object, e As EventArgs) Handles btnAppend.Click
        If txtCaptureSource.Text = "" Then
            MessageBox.Show("You must select a source location.")
            Exit Sub
        Else
            'Do Nothing
        End If

        If txtCaptureDest.Text = "" Then
            MessageBox.Show("You must set a destination file.")
            Exit Sub
        Else
            'Do Nothing
        End If

        If txtName.Text = "" Then
            MessageBox.Show("You must enter a Name for the WIM.")
            Exit Sub
        Else
            'Do Nothing
        End If

        strSource = txtCaptureSource.Text
        strDest = txtCaptureDest.Text
        strName = txtName.Text
        strCompression = cmbCompression.Text

        strDISMArguments = "/Append-Image /ImageFile:""" & strDest & """" & " /CaptureDir:""" & strSource & """" & " /Name:" + Chr(34) + strName + Chr(34)
        BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
        frmProgress.ShowDialog()
        txtOutput.Text = strOutput


    End Sub

    Private Sub BtnBrowseSource_Click(sender As Object, e As EventArgs) Handles btnBrowseSource.Click
        dlgOpenFile.InitialDirectory = "c:\"
        dlgOpenFile.Title = "Choose WIM file to Open"
        dlgOpenFile.Filter = ("WIM Files(*.wim)|*.wim|All Files (*.*)|*.*")
        Dim DidWork As Integer = dlgOpenFile.ShowDialog

        If DidWork = DialogResult.Cancel Then
            'Do Nothing
        Else
            Dim strFileName As String = dlgOpenFile.FileName
            txtxApplySource.Text = strFileName
        End If
    End Sub

    Private Sub BtnBrowseDest_Click(sender As Object, e As EventArgs) Handles btnBrowseDest.Click
        dlgOpenFolder.ShowNewFolderButton = False
        dlgOpenFolder.RootFolder = Environment.SpecialFolder.MyComputer
        dlgOpenFolder.ShowDialog()
        Dim strFolderName As String = dlgOpenFolder.SelectedPath
        Dim dirs As String() = IO.Directory.GetDirectories(strFolderName)
        Dim files As String() = IO.Directory.GetFiles(strFolderName)
        If dirs.Length = 0 AndAlso files.Length = 0 Then
            txtApplyDest.Text = strFolderName
        Else
            If MessageBox.Show("You must choose an empty folder to mount the WIM") = DialogResult.OK Then
            Else
                'Do Nothing
            End If
        End If

    End Sub

    Private Sub BtnApply_Click(sender As Object, e As EventArgs) Handles btnApply.Click
        If txtxApplySource.Text = "" Then
            MessageBox.Show("You must select a source WIM.")
            Exit Sub
        Else
            'Do Nothing
        End If

        If txtApplyDest.Text = "" Then
            MessageBox.Show("You must select a destination file.")
            Exit Sub
        Else
            'Do Nothing
        End If

        If cmbApplyIndex.Text = "" Then
            MessageBox.Show("You must select an index number.")
            Exit Sub
        Else

        End If

        strFolderName = txtApplyDest.Text
        If strFolderName.EndsWith("\"c) Then
            'Do Nothing
        Else
            strFolderName &= "\"
            txtApplyDest.Text = strFolderName
        End If

        strSource = txtxApplySource.Text
        strDest = txtApplyDest.Text
        strAppendIndex = cmbApplyIndex.Text


        If chkApplyVerify.Checked = True Then
            strDISMArguments = "/Apply-Image /ImageFile:""" & strSource & """" & " /index:" & strAppendIndex & " /ApplyDir:" & strDest & """" & " /Verify"
        Else
            strDISMArguments = "/Apply-Image /ImageFile:""" & strSource & """" & " /index:" & strAppendIndex & " /ApplyDir:" & strDest & """" & ""
        End If
        BackgroundWorkerDISMCommand.RunWorkerAsync(strDISMArguments)
        frmProgress.ShowDialog()
        txtOutput.Text = strOutput

    End Sub
End Class
