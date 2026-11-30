'App state en logging. Bewust geen Imports Inventor: in de samengevoegde rule
'compilatie schaduwt die de iLogic built-ins (Parameter, Logger, ...).
'De ingebouwde Logger kan niet via AddressOf worden doorgegeven, dus AppLog
'heeft eigen logfuncties.
Public Module AppLog
    Public ThisApp As Inventor.Application

    Public Sub Info(message As String)
        System.Diagnostics.Debug.WriteLine("[INFO] " & message)
    End Sub

    Public Sub [Error](message As String)
        System.Diagnostics.Debug.WriteLine("[ERROR] " & message)
    End Sub

    Public Sub Show(message As String)
        System.Windows.Forms.MessageBox.Show(message)
    End Sub
End Module
