'Paths for the templates and output files, plus file helpers
Public Class Data
    'X/Y and output locations
    Public ReadOnly TemplateX As String =
        "C:\Vault workspace\Inventor\CONCEPT\Flenzen\4losse\Kant2.ipt"
    Public ReadOnly TemplateY As String =
        "C:\Vault workspace\Inventor\CONCEPT\Flenzen\4losse\Kant1.ipt"
    Public ReadOnly OutputDir As String =
        "C:\Vault Workspace\Inventor\CONCEPT\Flenzen\tests"

    'Validate the input and pass the templates through
    Public Function Validate(model As Input) As Boolean
        If model.IsSquare Then
            If Not Files.Exists(TemplateX) Then
                AppLog.Show("X-template is missing: " & TemplateX)
                Return False
            End If
        ElseIf Not Files.Exists(TemplateX) OrElse Not Files.Exists(TemplateY) Then
            AppLog.Show("One or both IPT template files are missing.")
            Return False
        End If
        If Not System.IO.Directory.Exists(OutputDir) Then
            AppLog.Show("Output folder does not exist: " & OutputDir)
            Return False
        End If
        Return True
    End Function
End Class

Public Module Files
    Public Function Exists(filePath As String) As Boolean
        Return System.IO.File.Exists(filePath)
    End Function

    'checked in by Vault = read-only on disk
    Public Function IsLocked(filePath As String) As Boolean
        Dim attributes = System.IO.File.GetAttributes(filePath)
        Return (attributes And System.IO.FileAttributes.ReadOnly) <> 0
    End Function

    Public Sub Unlock(filePath As String)
        If Not Exists(filePath) Then Return
        Dim attributes = System.IO.File.GetAttributes(filePath)
        If (attributes And System.IO.FileAttributes.ReadOnly) <> 0 Then
            System.IO.File.SetAttributes(filePath,
                attributes And Not System.IO.FileAttributes.ReadOnly)
        End If
    End Sub

    Public Sub CheckWritable(filePath As String)
        If Not Exists(filePath) Then Return
        If IsLocked(filePath) Then
            Throw New System.IO.IOException("The IPT file is read-only: " & filePath)
        End If
    End Sub

    Public Sub CopyTemplate(template As String, target As String)
        System.IO.File.Copy(template, target, False)
        Unlock(target)
    End Sub
End Module
