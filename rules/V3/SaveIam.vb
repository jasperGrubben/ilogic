Imports System.Globalization

Public Module SaveIam
    'copieren en opnieuw opslaan
    Public Sub SaveCopy(asm As Inventor.AssemblyDocument, task As PartTask)
        Dim outputFolder = task.OutputFolder
        If String.IsNullOrWhiteSpace(outputFolder) Then
            Throw New ArgumentException("Output folder is required.")
        End If
        If Not System.IO.Directory.Exists(outputFolder) Then
            System.IO.Directory.CreateDirectory(outputFolder)
        End If

        Dim targetPath = TargetPath(task)

        If System.IO.File.Exists(targetPath) Then
            UpdateCopy(targetPath, task.Model)
            Return
        End If

        asm.SaveAs(targetPath, False)
        UpdateCopy(targetPath, task.Model)

        'CheckInCopy(targetPath) ' nog niet actief
    End Sub

    'bestandsnaam van de assembly copie
    Private Function TargetPath(task As PartTask) As String
        Return System.IO.Path.Combine(task.OutputFolder,
            "Samenstelling_" & NumberHelper.FileKey(task.Model) & ".iam")
    End Function

    'de gecopieerde bijwerken
    Private Sub UpdateCopy(targetPath As String, model As Input)
        Dim copiedAsm As Inventor.AssemblyDocument = Nothing
        Try
            copiedAsm = CType(AppLog.ThisApp.Documents.Open(targetPath, False), Inventor.AssemblyDocument)
            ApplyModel(copiedAsm, model)
            copiedAsm.Update()
            copiedAsm.Save()
            AppLog.Info("Saved assembly copy: " & targetPath)
        Catch ex As Exception When ex.HResult = &H80004005
            AppLog.Info("Inventor save failed with E_FAIL; skipping save to avoid corrupt state.")
        Finally
            If copiedAsm IsNot Nothing Then copiedAsm.Close(True)
        End Try
    End Sub

    'aanpassing in de file
    Private Sub ApplyModel(asmDoc As Inventor.AssemblyDocument, model As Input)
        For Each setting As ParameterValue In MapModel(model)
            SetParameter(asmDoc, setting)
        Next
    End Sub

    'Oplossing glitch kan bestaande niet vinden
    Private Sub SetParameter(asmDoc As Inventor.AssemblyDocument, setting As ParameterValue)
        Try
            asmDoc.ComponentDefinition.Parameters.Item(setting.Name).Expression =
                setting.Value.ToString(CultureInfo.CurrentCulture) & " mm"
        Catch
            'ignore if not found
        End Try
    End Sub

    Private Function MapModel(model As Input) As ParameterValue()
        Return New ParameterValue() {
            New ParameterValue("InputLengte", model.InputLength),
            New ParameterValue("InputBreedte", model.InputWidth),
            New ParameterValue("InputFlensHoogte", model.InputFlangeHeight),
            New ParameterValue("InputFlensBreedte", model.InputFlangeWidth),
            New ParameterValue("InputGatDia", model.InputHoleDiameter)
        }
    End Function

    'Uitgebreide check-in, nog niet actief. Activeer door de regels hierboven
    '(in SaveCopy) en hieronder te uncommenten.
    'Public Sub CheckInCopy(targetPath As String)
    '    If Not Files.Exists(targetPath) Then
    '        AppLog.Show("Assembly copy not found: " & targetPath)
    '        Return
    '    End If
    '    If Not Vault.CheckInFile(targetPath) Then
    '        AppLog.Show("Check-in failed: " & targetPath)
    '        Return
    '    End If
    '    AppLog.Info("Checked in: " & targetPath)
    'End Sub
End Module
