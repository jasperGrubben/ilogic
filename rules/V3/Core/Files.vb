'Framework file helpers: existence, Vault read-only handling, template copy.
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
