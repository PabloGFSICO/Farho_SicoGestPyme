Module ModDefiniciontickets
    Public Sub CargaTablaTickets()
        Dim Doc As Long
        Dim Grp As Long
        ImpresionTickets.ImpresionTickets.cargarDef_Tickets("01", "01 - Configuración para el ticket")

        '--INICIALIZAR CON LOS CAMPOS PARA LOS TICKETS
        ImpresionTickets.ImpresionTickets.cargarDef_Inicializar()

        Doc = ImpresionTickets.ImpresionTickets.cargarDef_AgregarDocumento("Ticket", "01")
        Grp = ImpresionTickets.ImpresionTickets.cargarDef_AgregarGrupo(Doc, ImpresionTickets.ImpresionTickets.DefinicionImpresos.GrupoImpresion.Cabecera)
        ImpresionTickets.ImpresionTickets.cargarDef_AgregarCampo(Doc, Grp, "Ticket", "Nº Ticket:", 14, False)
        ImpresionTickets.ImpresionTickets.cargarDef_AgregarCampo(Doc, Grp, "Fecha", "Fecha: ", 8, False)
        ImpresionTickets.ImpresionTickets.cargarDef_AgregarCampo(Doc, Grp, "Vendedor", "Le atendio: ", 13, False)

        Grp = ImpresionTickets.ImpresionTickets.cargarDef_AgregarGrupo(Doc, ImpresionTickets.ImpresionTickets.DefinicionImpresos.GrupoImpresion.Detalles, True)
        ImpresionTickets.ImpresionTickets.cargarDef_AgregarCampo(Doc, Grp, "Descripcion", "Descripción", 32, False)
        ImpresionTickets.ImpresionTickets.cargarDef_AgregarCampo(Doc, Grp, "Ct.", "Ct.", 5, True)
        ImpresionTickets.ImpresionTickets.cargarDef_AgregarCampo(Doc, Grp, "Pvp", "Pvp", 8, True)
        ImpresionTickets.ImpresionTickets.cargarDef_AgregarCampo(Doc, Grp, "Imp", "Imp", 8, True)


        Grp = ImpresionTickets.ImpresionTickets.cargarDef_AgregarGrupo(Doc, ImpresionTickets.ImpresionTickets.DefinicionImpresos.GrupoImpresion.Totales)
        ImpresionTickets.ImpresionTickets.cargarDef_AgregarCampo(Doc, Grp, "Base", "", 8, True)
        ImpresionTickets.ImpresionTickets.cargarDef_AgregarCampo(Doc, Grp, "%Iva", "", 6, False)
        ImpresionTickets.ImpresionTickets.cargarDef_AgregarCampo(Doc, Grp, "Imp.IVA", "", 8, True)
        ImpresionTickets.ImpresionTickets.cargarDef_AgregarCampo(Doc, Grp, "%Rec", "", 6, False)
        ImpresionTickets.ImpresionTickets.cargarDef_AgregarCampo(Doc, Grp, "Imp.Rec", "", 8, True)
        ImpresionTickets.ImpresionTickets.cargarDef_AgregarCampo(Doc, Grp, "Total", "", 8, True)

    End Sub

End Module
