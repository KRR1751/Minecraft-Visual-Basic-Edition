Imports System.IO
Imports System.Numerics
Imports System.Security.Policy
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox

Public Class Form1
    Private angle As Double = 0

    ' Původní (nerotované) body čtverce, definované kolem středu (0, 0)
    ' Aby se nám s nimi lépe pracovalo
    Private originalPoints() As Point = {
    New Point(-50, -50), ' Levý horní
    New Point(50, -50),  ' Pravý horní
    New Point(50, 50),   ' Pravý dolní
    New Point(-50, 50)   ' Levý dolní
}

    ' --- POZICE KAMERY / HRÁČE ---
    Private player As PlayerData

    Private ReadOnly Property camX As Double
        Get
            Return player.X
        End Get
    End Property

    Private ReadOnly Property camY As Double
        Get
            Return player.Y - PLAYER_EYE_HEIGHT
        End Get
    End Property

    Private ReadOnly Property camZ As Double
        Get
            Return player.Z
        End Get
    End Property

    Private BlockTextures As New Dictionary(Of String, Bitmap) ' Uloží textury (název bloku -> obrázek)

    ' --- ROTACE KAMERY (Pohled) ---
    Private camPitch As Double = 0.0 ' Vertikální úhel pohledu (nahoru/dolů, rotace kolem X osy)
    Private camYaw As Double = 0.0 ' Horizontální úhel pohledu (doprava/doleva, rotace kolem Y osy)

    ' --- NASTAVENÍ POHYBU ---
    Const MovementSpeed As Double = 10.0 ' Rychlost pohybu vpřed/vzad

    Private MouseLocked As Boolean = False
    Private LastMouseX As Integer
    Private LastMouseY As Integer
    Private Sensitivity As Double = 0.003 ' Citlivost (můžeš si ji doladit)

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Vypočítáme střed PictureBoxu
        CenterX = PictureBox1.Width / 2
        CenterY = PictureBox1.Height / 2

        Me.KeyPreview = True




        Try
            ' Předpokládejme, že máte soubory s texturami 16x16 nebo 32x32 pixelů

            BlockTextures.Add("Dirt", My.Resources.dirt)
            BlockTextures.Add("Stone", My.Resources.stone)

            'BlockTextures.Add("Cobblestone", New Bitmap("textures\cobblestone.png"))
            ' ... pokračujte se všemi typy bloků
        Catch ex As Exception
            MessageBox.Show("Chyba při načítání textur: " & ex.Message & " Ujistěte se, že jsou v podsložce 'textures'.")
        End Try
    End Sub
    Public newX As Integer = 50
    Public newY As Integer = 50
    Public newZ As Integer = 50
    Public randomLoc As Boolean = True
    Public Sub LoadNewWorld()
        player.VelY = 0
        player.IsGrounded = True

        HotBarContents(0) = "Dirt"
        HotBarContents(1) = "Grass"
        HotBarContents(2) = "Stone"
        HotBarContents(3) = "Cobblestone"
        HotBarContents(4) = "Oak_Log"
        HotBarContents(5) = "Oak_Planks"
        HotBarContents(6) = "Oak_Leaves"
        HotBarContents(7) = "Obsidian"
        HotBarContents(8) = "Air"

        Select Case worldType
            Case 0 'Normal
                'Nothing unless you'll add a custom modification.
                isGenerationEnabled = True

                If Directory.Exists(worldPath) AndAlso Not File.Exists(worldPath & "\" & worldName & ".world") Then
                    SaveWorld(worldPath & "\" & worldName & ".world")
                End If

                UpdateChunks()

                If randomLoc = True Then
                    TeleportPlayerToSurface()
                Else
                    player.X = newX
                    player.Y = newY / -1
                    player.Z = newZ
                End If

            Case 1 'Skyblock
                isGenerationEnabled = False

                If Directory.Exists(worldPath) AndAlso Not File.Exists(worldPath & worldName & ".world") Then
                    Dim WorldToSave As String = "12345
367,072991381056;-870,001;394,91210960765994;41,29800000000021;0,003796326794894978
6666
False
-100;-800;600;Air
-100;-500;600;Dirt
-100;-500;500;Dirt
-100;-500;400;Dirt
-100;-600;400;Dirt
-100;-600;500;Dirt
-100;-600;600;Dirt
-100;-700;400;Grass
-100;-700;500;Grass
-100;-700;600;Grass
-100;-1000;300;Oak_Leaves
-100;-1000;400;Oak_Leaves
-200;-1000;300;Oak_Leaves
-200;-1000;400;Oak_Leaves
-100;-1000;500;Oak_Leaves
-200;-1000;500;Oak_Leaves
-100;-1000;600;Oak_Leaves
-200;-1000;600;Oak_Leaves
-100;-1000;700;Oak_Leaves
-200;-1000;700;Oak_Leaves
-100;-1100;700;Oak_Leaves
-200;-1100;700;Oak_Leaves
-200;-1100;600;Oak_Leaves
-100;-1100;600;Oak_Leaves
-100;-1100;500;Oak_Leaves
-200;-1100;500;Oak_Leaves
-200;-1100;400;Oak_Leaves
-200;-1100;300;Oak_Leaves
-100;-1100;300;Oak_Leaves
-100;-1100;400;Oak_Leaves
-100;-1200;600;Oak_Leaves
-100;-1200;500;Oak_Leaves
-100;-1200;400;Oak_Leaves
-100;-1300;500;Oak_Leaves
400;-700;100;Grass
300;-700;100;Grass
200;-700;100;Grass
200;-500;100;Dirt
200;-600;100;Dirt
300;-500;100;Dirt
300;-600;100;Dirt
400;-500;100;Dirt
400;-600;100;Dirt
400;-500;200;Dirt
400;-600;200;Dirt
300;-500;200;Dirt
300;-600;200;Dirt
200;-500;200;Dirt
200;-600;200;Dirt
200;-500;300;Dirt
300;-500;300;Dirt
400;-500;300;Dirt
200;-500;400;Dirt
300;-500;400;Dirt
400;-500;400;Dirt
400;-500;500;Dirt
300;-500;500;Dirt
200;-500;500;Dirt
200;-500;600;Dirt
300;-500;600;Dirt
400;-500;600;Dirt
300;-700;200;Grass
200;-700;200;Grass
400;-700;200;Grass
400;-600;300;Dirt
300;-600;300;Dirt
200;-600;300;Dirt
200;-600;400;Dirt
400;-600;400;Dirt
300;-600;400;Dirt
400;-600;600;Dirt
400;-600;500;Dirt
300;-600;600;Dirt
300;-600;500;Dirt
200;-600;600;Dirt
200;-600;500;Dirt
100;-800;600;Air
0;-800;600;Air
100;-500;600;Dirt
100;-500;400;Dirt
100;-500;500;Dirt
0;-500;400;Dirt
0;-500;500;Dirt
0;-500;600;Dirt
100;-600;400;Dirt
0;-600;400;Dirt
100;-600;600;Dirt
0;-600;600;Dirt
100;-600;500;Dirt
0;-600;500;Dirt
200;-700;300;Grass
300;-700;300;Grass
200;-700;400;Grass
300;-700;400;Grass
400;-700;400;Grass
400;-700;300;Grass
400;-700;600;Grass
400;-700;500;Grass
300;-700;600;Grass
300;-700;500;Grass
200;-700;600;Grass
200;-700;500;Grass
0;-700;400;Grass
100;-700;400;Grass
0;-700;500;Grass
100;-700;500;Grass
0;-700;600;Grass
100;-700;600;Grass
0;-800;500;Oak_Log
0;-900;500;Oak_Log
0;-1000;500;Oak_Log
100;-1000;500;Oak_Leaves
100;-1000;400;Oak_Leaves
200;-1000;500;Oak_Leaves
200;-1000;400;Oak_Leaves
100;-1000;300;Oak_Leaves
200;-1000;300;Oak_Leaves
0;-1000;400;Oak_Leaves
0;-1000;300;Oak_Leaves
0;-1000;600;Oak_Leaves
0;-1000;700;Oak_Leaves
100;-1000;600;Oak_Leaves
100;-1000;700;Oak_Leaves
200;-1000;600;Oak_Leaves
200;-1000;700;Oak_Leaves
200;-1100;700;Oak_Leaves
100;-1100;700;Oak_Leaves
0;-1100;700;Oak_Leaves
0;-1100;600;Oak_Leaves
200;-1100;600;Oak_Leaves
100;-1100;600;Oak_Leaves
200;-1100;500;Oak_Leaves
100;-1100;500;Oak_Leaves
0;-1100;400;Oak_Leaves
0;-1100;300;Oak_Leaves
100;-1100;400;Oak_Leaves
200;-1100;400;Oak_Leaves
200;-1100;300;Oak_Leaves
100;-1100;300;Oak_Leaves
0;-1100;500;Oak_Log
0;-1200;500;Oak_Log
0;-1200;400;Oak_Leaves
100;-1200;500;Oak_Leaves
100;-1200;400;Oak_Leaves
100;-1200;600;Oak_Leaves
0;-1200;600;Oak_Leaves
0;-1300;400;Oak_Leaves
0;-1300;500;Oak_Leaves
0;-1300;600;Oak_Leaves
100;-1300;500;Oak_Leaves
"

                    Using sw As New System.IO.StreamWriter(worldPath & worldName & ".world")
                        sw.Write(WorldToSave)
                    End Using

                    LoadWorld(worldPath & worldName & ".world")
                    'My.Computer.FileSystem.WriteAllText(worldPath & worldName & ".world", WorldToSave, True)
                End If

                UpdateChunks()
            Case 2 'Void
                isGenerationEnabled = False

                If Directory.Exists(worldPath) AndAlso Not File.Exists(worldPath & "\" & worldName & ".world") Then
                    SaveWorld(worldPath & "\" & worldName & ".world")
                End If

                If randomLoc = True Then
                    TeleportPlayerToSurface()
                Else
                    player.X = newX
                    player.Y = newY / -1
                    player.Z = newZ
                End If

                UpdateChunks()
        End Select

        'GenerateWorld()

        GenerateClouds()

        Panel_Main.Visible = False
        Panel_Worlds.Visible = False
        PictureBox1.Visible = True

        GameLoopTimer.Enabled = True
        MouseLocked = True
    End Sub

    Public Sub LoadGame()
        player.VelY = 0
        player.IsGrounded = True

        HotBarContents(0) = "Dirt"
        HotBarContents(1) = "Grass"
        HotBarContents(2) = "Stone"
        HotBarContents(3) = "Cobblestone"
        HotBarContents(4) = "Oak_Log"
        HotBarContents(5) = "Oak_Planks"
        HotBarContents(6) = "Oak_Leaves"
        HotBarContents(7) = "Obsidian"
        HotBarContents(8) = "Air"

        Panel_Main.Visible = False
        Panel_Worlds.Visible = False
        PictureBox1.Visible = True

        GenerateClouds()

        GameLoopTimer.Enabled = True
        MouseLocked = True
    End Sub

    Private MoveSpeed As Double = 5.0

    ''' <summary>
    ''' Vytvoří a umístí blok na dané souřadnice ve světě.
    ''' </summary>
    Public Sub PlaceBlock(blockType As String, x As Double, y As Double, z As Double, wasPlacedByPlayer As Boolean)
        Const DefaultBlockSize As Double = 100.0

        ' 1. Výpočet souřadnic ve světě (pro objekt Block)
        Dim WorldX As Double = x * DefaultBlockSize
        Dim WorldY As Double = y * DefaultBlockSize
        Dim WorldZ As Double = z * DefaultBlockSize

        ' 2. Výpočet klíče chunku (v mřížce 16x16)
        Dim cx As Integer = CInt(Math.Floor(x / 16.0))
        Dim cz As Integer = CInt(Math.Floor(z / 16.0))
        Dim key As String = cx & "," & cz

        If LoadedChunks.ContainsKey(key) Then
            Dim targetChunk As Chunk = LoadedChunks(key)

            ' --- KLÍČOVÁ OPRAVA ---
            ' Musíme odstranit "Air" blok, pokud na jeho místě stavíme, 
            ' jinak budeme mít dva bloky na stejné pozici!
            Dim existingAir As Block = Nothing
            For Each b In targetChunk.Blocks
                ' Porovnáme souřadnice v mřížce
                If CInt(Math.Floor(b.PosX / 100.0)) = CInt(x) AndAlso
               CInt(Math.Floor(b.PosY / 100.0)) = CInt(y) AndAlso
               CInt(Math.Floor(b.PosZ / 100.0)) = CInt(z) Then
                    existingAir = b
                    Exit For
                End If
            Next

            ' Pokud tam něco bylo (třeba ten Air), smažeme to před přidáním nového bloku
            If existingAir IsNot Nothing Then
                targetChunk.Blocks.Remove(existingAir)
            End If

            ' Teď přidáme nový skutečný blok
            Dim newBlock As New Block(x * 100, y * 100, z * 100, 100, blockType, wasPlacedByPlayer)
            targetChunk.Blocks.Add(newBlock)
        End If
    End Sub

    Public Sub RemoveBlockAt(x As Double, y As Double, z As Double)
        Dim cx As Integer = CInt(Math.Floor(x / 16.0))
        Dim cz As Integer = CInt(Math.Floor(z / 16.0))
        Dim key As String = cx & "," & cz

        If LoadedChunks.ContainsKey(key) Then
            Dim targetChunk As Chunk = LoadedChunks(key)
            Dim BlockToRemove As Block = Nothing

            For Each b As Block In targetChunk.Blocks
                Dim bx As Integer = CInt(Math.Floor(b.PosX / 100.0))
                Dim by As Integer = CInt(Math.Floor(b.PosY / 100.0))
                Dim bz As Integer = CInt(Math.Floor(b.PosZ / 100.0))

                If bx = CInt(x) AndAlso by = CInt(y) AndAlso bz = CInt(z) Then
                    BlockToRemove = b
                    Exit For
                End If
            Next

            If BlockToRemove IsNot Nothing Then
                ' OPRAVA: Pokud ničíme PŘÍRODNÍ blok, nahradíme ho "Air", aby se neobnovil
                If Not BlockToRemove.IsPlayerPlaced Then
                    ' Přidáme neviditelný blok vzduchu se značkou "placed by player"
                    Dim airBlock As New Block(BlockToRemove.PosX, BlockToRemove.PosY, BlockToRemove.PosZ, 100, "Air", True)
                    targetChunk.Blocks.Add(airBlock)
                End If

                targetChunk.Blocks.Remove(BlockToRemove)
            End If
        End If
    End Sub
    ' Klávesy W=87, A=65, S=83, D=68, Space=32, Shift=16
    Private Const W_KEY As Integer = Keys.W
    Private Const A_KEY As Integer = Keys.A
    Private Const S_KEY As Integer = Keys.S
    Private Const D_KEY As Integer = Keys.D
    Private IsKeyDown(255) As Boolean

    Private isRightMouseDown As Boolean = False
    Private isLeftMouseDown As Boolean = False

    Private buildTimer As Integer = 0
    Private breakTimer As Integer = 0

    Private miningProgress As Double = 0
    Private isMining As Boolean = False ' Trik: Místo IsNot Nothing budeme hlídat toto
    Private lastMinedBlockPos As Point3D ' Použijeme tvůj typ Point3D

    Private Sub Form1_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown, PictureBox1.KeyDown

        If Me.Focused Then ' Zkontroluj, zda je formulář aktivní
            If e.KeyValue <= 255 Then
                IsKeyDown(e.KeyValue) = True
            End If
        End If

        If e.Control = True Then
            MoveSpeed = 20.0
        Else
            MoveSpeed = 5.0
        End If

        Dim newSlotIndex As Integer = -1

        ' Kontrolujeme číselné klávesy 1 až 9
        Select Case e.KeyCode
            Case Keys.D1, Keys.NumPad1 : newSlotIndex = 0
            Case Keys.D2, Keys.NumPad2 : newSlotIndex = 1
            Case Keys.D3, Keys.NumPad3 : newSlotIndex = 2
            Case Keys.D4, Keys.NumPad4 : newSlotIndex = 3
            Case Keys.D5, Keys.NumPad5 : newSlotIndex = 4
            Case Keys.D6, Keys.NumPad6 : newSlotIndex = 5
            Case Keys.D7, Keys.NumPad7 : newSlotIndex = 6
            Case Keys.D8, Keys.NumPad8 : newSlotIndex = 7
            Case Keys.D9, Keys.NumPad9 : newSlotIndex = 8

            Case Keys.Escape
                If PictureBox1.Visible = True Then
                    Cursor.Show()
                    Dim bmp As New Bitmap(PictureBox1.Width, PictureBox1.Height)

                    PictureBox1.DrawToBitmap(bmp, New Rectangle(0, 0, PictureBox1.Width, PictureBox1.Height))

                    Panel_PauseScreen.BackgroundImage = bmp

                    MouseLocked = False
                    GameLoopTimer.Enabled = False

                    Panel_PauseScreen.Visible = True
                    PictureBox1.Visible = False
                ElseIf Panel_PauseScreen.Visible = True Then
                    MouseLocked = True
                    GameLoopTimer.Enabled = True

                    Cursor.Hide()

                    Panel_PauseScreen.Visible = False
                    PictureBox1.Visible = True
                End If

            Case Keys.F5
                If GameLoopTimer.Enabled = True Then SaveWorld(worldPath & "\" & worldName & ".world")

            Case Keys.F9
                If GameLoopTimer.Enabled = True Then LoadWorld(worldPath & "\" & worldName & ".world")

        End Select

        If newSlotIndex <> -1 Then
            ActiveHotBarSlot = newSlotIndex
            e.Handled = True ' Signalizujeme, že událost byla zpracována
        End If

    End Sub

    Private Sub Form1_KeyUp(sender As Object, e As KeyEventArgs) Handles Me.KeyUp, PictureBox1.KeyUp
        If Me.Focused Then ' Zkontroluj, zda je formulář aktivní
            If e.KeyValue <= 255 Then
                IsKeyDown(e.KeyValue) = False
            End If
        End If

        If e.Control = True Then
            MoveSpeed = 20.0
        Else
            MoveSpeed = 5.0
        End If
    End Sub

    Private Const GRAVITY_ACCEL As Double = 2.5    ' Gravitační zrychlení (záporné = dolů)

    Private Const BLOCK_SIZE As Double = 100.0

    Private Const PLAYER_HEIGHT As Double = 160
    Private Const PLAYER_HALF_HEIGHT As Double = PLAYER_HEIGHT / 2
    Private Const PLAYER_EYE_OFFSET As Double = BLOCK_SIZE * 0.7    ' 2 bloky = 200
    Private Const PLAYER_EYE_HEIGHT As Double = BLOCK_SIZE * 1.7 ' oči cca 1.7 bloku
    Private Const PLAYER_HALF_WIDTH As Double = BLOCK_SIZE * 0.3      ' Velikost bloku

    Private Const COLLISION_TOLERANCE As Double = 1.0
    Private Const JUMP_VELOCITY As Double = -24.7  ' Počáteční rychlost skoku

    ' Stavové proměnné (rychlost a kolize)
    Private currentYVelocity As Double = 0.0 ' Aktuální vertikální rychlost
    Private isGrounded As Boolean = True

    Private Sub PictureBox1_Resize(sender As Object, e As EventArgs) Handles PictureBox1.Resize
        ' Zde je volitelně dobré ověřit, že šířka/výška nejsou nula
        If PictureBox1.Width > 0 AndAlso PictureBox1.Height > 0 Then
            CenterX = PictureBox1.Width / 2
            CenterY = PictureBox1.Height / 2
        End If

        ' Vynutit překreslení, aby se kostka okamžitě posunula na nový střed
        'PictureBox1.Invalidate()
    End Sub

    Public ReadOnly Property ActiveBlockType As String
        Get
            Return HotBarContents(ActiveHotBarSlot)
        End Get
    End Property

    Private Function IsHoldingBlock() As Boolean
        Return ActiveBlockType <> "Air"
    End Function

    ' --- Událost PAINT pro kreslení ---
    Private Structure RenderFace
        Public Points() As Point ' 2D body
        Public Color As Color
        Public AverageZ As Double ' Průměrná hloubka pro řazení
        Public BlockType As String

        Public BlockX As Double
        Public BlockY As Double
        Public BlockZ As Double
    End Structure

    Dim HorizontalFactor As Double
    Private RayDirX As Double
    Private RayDirY As Double
    Private RayDirZ As Double

    Public Structure FaceData
        Public Indices As Integer() ' Pole 4 indexů
        Public Color As Color
        Public AvgZ As Double
    End Structure

    Public Structure BlockZData
        Public Block As Block
        Public DistanceSq As Double ' Vzdálenost na druhou pro vyšší přesnost
    End Structure

    Public RENDER_DISTANCE As Double = 1300.0
    Private RENDER_DISTANCE_SQ As Double = RENDER_DISTANCE * RENDER_DISTANCE

    Const MAX_COORD As Integer = 50000 ' Zvyšte z 20000, abychom dali transformaci více prostoru

    Private Const HOTBAR_SLOT_COUNT As Integer = 9 ' 9 slotů
    Private HotBarContents(HOTBAR_SLOT_COUNT - 1) As String ' Typy bloků (např. "Dirt", "Stone", "Air")

    Private ActiveHotBarSlot As Integer = 0

    Private Const DAY_LENGTH_TICKS As Double = 24000 ' 24000 ticků za plný den/noc cyklus (Minecraft standard)
    Private Const DAY_SPEED_MODIFIER As Double = 1.0
    Private Sub PictureBox1_Paint(sender As Object, e As PaintEventArgs) Handles PictureBox1.Paint

        If PictureBox1.Width <= 0 OrElse PictureBox1.Height <= 0 Then Return
        If GameLoopTimer.Enabled = False Then Return

        CenterX = PictureBox1.Width / 2
        CenterY = PictureBox1.Height / 2
        e.Graphics.Clear(GetSkyColor)

        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None
        e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor ' KLÍČOVÉ!
        e.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half

        e.Graphics.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy
        e.Graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighSpeed

        Dim cosPitch As Double = Math.Cos(camPitch)
        Dim sinPitch As Double = Math.Sin(camPitch)
        Dim cosYaw As Double = Math.Cos(camYaw)
        Dim sinYaw As Double = Math.Sin(camYaw)
        Dim facesToRender As New List(Of RenderFace)

        ' --- KLÍČOVÝ KROK: AKTUALIZACE RAY DIRECTION ---
        Dim HorizontalFactor As Double = cosPitch
        RayDirY = sinPitch
        RayDirX = HorizontalFactor * sinYaw
        RayDirZ = HorizontalFactor * cosYaw

        ' --- PŘÍPRAVA PRO FÁZI 4 (UI a Highlight) ---
        Dim TargetBlockInfo As RayHitInfo = GetTargetBlock(4.5) ' Voláme Raycasting
        Dim HighlightedBlock As Block = Nothing

        If Not TargetBlockInfo.IsEmpty() Then
            ' Najdi skutečný objekt Block pomocí souřadnic
            HighlightedBlock = GetBlockAt(CInt(TargetBlockInfo.HitBlockPos.X), CInt(TargetBlockInfo.HitBlockPos.Y), CInt(TargetBlockInfo.HitBlockPos.Z))
        End If

        Const FOCAL_LENGTH As Double = 600.0
        Const MAX_COORD As Integer = 20000
        Const MIN_Z_CLIP As Double = 0.0001 ' NOVÁ: Extrémně uvolněná Near Plane

        ' --- FÁZE 1: Třídění BARELŮ (Bloků) ---

        Dim blocksWithZ As New List(Of BlockZData)
        Dim playerChunkX As Integer = CInt(Math.Floor(camX / (16 * 100)))
        Dim playerChunkZ As Integer = CInt(Math.Floor(camZ / (16 * 100)))
        Dim renderDist As Integer = 3 ' Vykreslit 3 chunky na každou stranu

        For cx As Integer = playerChunkX - renderDist To playerChunkX + renderDist
            For cz As Integer = playerChunkZ - renderDist To playerChunkZ + renderDist
                Dim key As String = cx & "," & cz

                ' Pokud chunk existuje, projdeme jeho bloky
                If LoadedChunks.ContainsKey(key) Then
                    For Each currentBlock As Block In LoadedChunks(key).Blocks
                        'Tu mám tu změnu která jen udělá ten block "transparentní"
                        If currentBlock.BlockType = "Air" Then Continue For

                        Dim centerX As Double = currentBlock.PosX
                        Dim centerY As Double = currentBlock.PosY
                        Dim centerZ As Double = currentBlock.PosZ

                        Dim relX As Double = centerX - camX
                        Dim relY As Double = centerY - camY
                        Dim relZ As Double = centerZ - camZ

                        Dim distanceSq As Double = relX * relX + relY * relY + relZ * relZ

                        ' 1. DISTANCE CULLING
                        If distanceSq > RENDER_DISTANCE_SQ Then Continue For

                        ' 2. FRUSTUM CULLING (Dot Product)
                        Dim dist As Double = Math.Sqrt(distanceSq)
                        If dist > 0 Then
                            Dim dotProduct As Double = (RayDirX * (relX / dist)) + (RayDirY * (relY / dist)) + (RayDirZ * (relZ / dist))
                            If dotProduct < 0.25 Then Continue For ' Trochu volnější úhel pro chunky
                        End If

                        blocksWithZ.Add(New BlockZData() With {.Block = currentBlock, .DistanceSq = distanceSq})
                    Next
                End If
            Next
        Next

        ' Sortování zůstává stejné
        blocksWithZ.Sort(Function(a, b) b.DistanceSq.CompareTo(a.DistanceSq))

        ' --- FÁZE 2: Iterace a Sběr PLOCH ---

        Const Y_Z_TOLERANCE As Double = 0.0001 ' Malá hodnota pro Y-Z kompenzaci

        Dim SolidOffsets() As Tuple(Of Integer, Integer, Integer) = {
    Tuple.Create(1, 0, 0),   ' +X
    Tuple.Create(-1, 0, 0),  ' -X
    Tuple.Create(0, 1, 0),   ' +Y
    Tuple.Create(0, -1, 0),  ' -Y
    Tuple.Create(0, 0, 1),   ' +Z
    Tuple.Create(0, 0, -1)   ' -Z
}

        For Each item As BlockZData In blocksWithZ
            Dim currentBlock As Block = item.Block

            Const DefaultBlockSize As Double = 100.0
            Dim GridX As Integer = CInt(Math.Floor(currentBlock.PosX / DefaultBlockSize))
            Dim GridY As Integer = CInt(Math.Floor(currentBlock.PosY / DefaultBlockSize))
            Dim GridZ As Integer = CInt(Math.Floor(currentBlock.PosZ / DefaultBlockSize))

            Dim isFullyOccluded As Boolean = True

            For Each offset In SolidOffsets
                Dim Neighbor As Block = GetBlockAt(GridX + offset.Item1, GridY + offset.Item2, GridZ + offset.Item3)

                If Neighbor Is Nothing OrElse (currentBlock.BlockType.ToLower <> "water" AndAlso Neighbor.BlockType.ToLower = "water") OrElse (currentBlock.BlockType.ToLower <> "air" AndAlso Neighbor.BlockType.ToLower = "air") Then
                    isFullyOccluded = False
                    Exit For
                End If
            Next

            If isFullyOccluded Then
                ' Blok je obklopen ze všech 6 stran -> NEVIDITELNÝ
                Continue For
            End If

            Dim projectedPoints(7) As Point
            Dim transformedVertices(7) As Point3D

            Dim y_compensation As Double = currentBlock.PosY * Y_Z_TOLERANCE

            Const HalfBlockSize As Double = 50.0 ' <--- Přidej tuto konstantu

            ' 1. TRANSFORMACE A PROJEKCE VRCHOLŮ
            For i As Integer = 0 To UnitVertices.Length - 1

                Dim unitP As Point3D = UnitVertices(i)
                Dim p As New Point3D(
                    unitP.X * currentBlock.Size + currentBlock.PosX + HalfBlockSize,
                    unitP.Y * currentBlock.Size + currentBlock.PosY + HalfBlockSize,
                    unitP.Z * currentBlock.Size + currentBlock.PosZ + HalfBlockSize
                )
                Dim relX As Double = p.X - camX
                Dim relY As Double = p.Y - camY
                Dim relZ As Double = p.Z - camZ

                Dim tempX_Yaw As Double = relX * cosYaw - relZ * sinYaw
                Dim tempZ_Yaw As Double = relX * sinYaw + relZ * cosYaw

                Dim x_final As Double = tempX_Yaw
                Dim y_final As Double = relY * cosPitch - tempZ_Yaw * sinPitch
                Dim z_final As Double = relY * sinPitch + tempZ_Yaw * cosPitch

                transformedVertices(i) = New Point3D(x_final, y_final, z_final)

                ' A. PROJEKCE S NOVOU, MÉNĚ AGRESIVNÍ OCHRANOU (MIN_Z_CLIP = 0.01)
                Dim safeZ As Double = z_final
                If safeZ < MIN_Z_CLIP Then safeZ = MIN_Z_CLIP

                Dim p_scale As Double = FOCAL_LENGTH / safeZ

                Dim x_calc As Long = CLng(x_final * p_scale + CenterX)
                Dim y_calc As Long = CLng(y_final * p_scale + CenterY)

                If x_calc > MAX_COORD Then x_calc = MAX_COORD
                If x_calc < -MAX_COORD Then x_calc = -MAX_COORD
                If y_calc > MAX_COORD Then y_calc = MAX_COORD
                If y_calc < -MAX_COORD Then y_calc = -MAX_COORD

                projectedPoints(i) = New Point(CInt(x_calc), CInt(y_calc))
            Next

            For faceIndex As Integer = 0 To cubeFaces.Length - 1

                Dim indices() As Integer = cubeFaces(faceIndex)
                Dim p1 As Point3D = transformedVertices(indices(0))
                Dim p2 As Point3D = transformedVertices(indices(1))
                Dim p3 As Point3D = transformedVertices(indices(2))
                Dim p4 As Point3D = transformedVertices(indices(3))

                Dim minZ As Double = Math.Min(p1.Z, p2.Z)
                minZ = Math.Min(minZ, p3.Z)
                minZ = Math.Min(minZ, p4.Z)

                ' KONTROLA NEAR PLANE: Zahoď polygon, pokud je některý bod za novým MIN_Z_CLIP.
                If p1.Z < MIN_Z_CLIP OrElse p2.Z < MIN_Z_CLIP OrElse p3.Z < MIN_Z_CLIP OrElse p4.Z < MIN_Z_CLIP Then
                    Continue For
                End If

                Dim avgZ As Double = (p1.Z + p2.Z + p3.Z + p4.Z) / 4.0

                Const BLOCK_Z_OFFSET As Double = 0.001 ' Malé, ale pevné číslo

                ' Uvnitř Fáze 2, před přidáním do facesToRender:
                ' Zde použijeme POUZE Y-souřadnici bloku, nikoliv relativní pozici Y
                Dim Z_sort_adjustment As Double = currentBlock.PosY * BLOCK_Z_OFFSET
                Dim finalAvgZ As Double = avgZ + Z_sort_adjustment

                Dim faceColor As Color = GetBlockColor(currentBlock.BlockType)

                If currentBlock.BlockType.ToLower() = "grass" Then
                    If faceIndex = 4 Then faceColor = Color.LimeGreen Else faceColor = GetBlockColor("dirt")
                End If

                Dim polyPoints(3) As Point
                polyPoints(0) = projectedPoints(indices(0))
                polyPoints(1) = projectedPoints(indices(1))
                polyPoints(2) = projectedPoints(indices(2))
                polyPoints(3) = projectedPoints(indices(3))

                facesToRender.Add(New RenderFace() With {
                                  .Points = polyPoints,
                                  .Color = faceColor,
                                  .AverageZ = finalAvgZ,
                                  .BlockType = currentBlock.BlockType,
                                  .BlockX = currentBlock.PosX,
                                  .BlockY = currentBlock.PosY,
                                  .BlockZ = currentBlock.PosZ
                                  })
            Next
        Next

        For Each c In GlobalClouds
            For Each relPos In c.Blocks
                ' 1. Absolutní pozice bloku mraku
                Dim absX As Double = c.GlobalPos.X + relPos.X
                Dim absY As Double = c.GlobalPos.Y + relPos.Y
                Dim absZ As Double = c.GlobalPos.Z + relPos.Z

                ' 2. Transformace rohů (UnitVertices)
                Dim cloudProjPoints(7) As Point
                Dim cloudTransVertices(7) As Point3D
                Dim allVerticesBehind As Boolean = True

                For i As Integer = 0 To UnitVertices.Length - 1
                    ' Pozice vrcholu v prostoru
                    Dim pX As Double = UnitVertices(i).X * 100 + absX + 50
                    Dim pY As Double = UnitVertices(i).Y * 100 + absY + 50
                    Dim pZ As Double = UnitVertices(i).Z * 100 + absZ + 50

                    ' Relativní k seřazené kameře
                    Dim rX As Double = pX - camX
                    Dim rY As Double = pY - camY
                    Dim rZ As Double = pZ - camZ

                    ' Rotace (přesně podle tvého funkčního kódu)
                    Dim tX_Yaw As Double = rX * cosYaw - rZ * sinYaw
                    Dim tZ_Yaw As Double = rX * sinYaw + rZ * cosYaw
                    Dim fX As Double = tX_Yaw
                    Dim fY As Double = rY * cosPitch - tZ_Yaw * sinPitch
                    Dim fZ As Double = rY * sinPitch + tZ_Yaw * cosPitch

                    cloudTransVertices(i) = New Point3D(fX, fY, fZ)

                    ' --- OCHRANA PROTI OVERFLOW (Klíčová část) ---
                    Dim safeZ As Double = fZ
                    If safeZ < MIN_Z_CLIP Then safeZ = MIN_Z_CLIP Else allVerticesBehind = False

                    Dim pScale As Double = FOCAL_LENGTH / safeZ

                    ' Výpočet s Long a následný Clamp (omezení) na MAX_COORD
                    Dim x_calc As Long = CLng(fX * pScale + CenterX)
                    Dim y_calc As Long = CLng(fY * pScale + CenterY)

                    If x_calc > MAX_COORD Then x_calc = MAX_COORD
                    If x_calc < -MAX_COORD Then x_calc = -MAX_COORD
                    If y_calc > MAX_COORD Then y_calc = MAX_COORD
                    If y_calc < -MAX_COORD Then y_calc = -MAX_COORD

                    cloudProjPoints(i) = New Point(CInt(x_calc), CInt(y_calc))
                Next

                ' Pokud je celý mrak za námi, neřešíme ho
                If allVerticesBehind Then Continue For

                ' 3. Přidání stěn mraku do facesToRender (Index 3 je spodek)
                ' Můžeš přidat i další, pokud chceš mraky tlustší
                For fIdx As Integer = 0 To 5
                    Dim cloudIndices() As Integer = cubeFaces(fIdx)

                    Dim cp1 = cloudTransVertices(cloudIndices(0))
                    Dim cp2 = cloudTransVertices(cloudIndices(1))
                    Dim cp3 = cloudTransVertices(cloudIndices(2))
                    Dim cp4 = cloudTransVertices(cloudIndices(3))

                    ' Jednoduchý Backface Culling pro mraky:
                    ' Vykreslíme stěnu jen pokud je aspoň jeden její bod před kamerou
                    If cp1.Z > MIN_Z_CLIP Or cp2.Z > MIN_Z_CLIP Or cp3.Z > MIN_Z_CLIP Or cp4.Z > MIN_Z_CLIP Then

                        ' Výpočet průměrného Z pro správné řazení (Painter's algorithm)
                        Dim cloudAvgZ As Double = (cp1.Z + cp2.Z + cp3.Z + cp4.Z) / 4.0

                        Dim cloudPoly(3) As Point
                        cloudPoly(0) = cloudProjPoints(cloudIndices(0))
                        cloudPoly(1) = cloudProjPoints(cloudIndices(1))
                        cloudPoly(2) = cloudProjPoints(cloudIndices(2))
                        cloudPoly(3) = cloudProjPoints(cloudIndices(3))

                        ' Přidáme plochu do seznamu k vykreslení
                        facesToRender.Add(New RenderFace() With {
                    .Points = cloudPoly,
                    .Color = Color.FromArgb(180, 255, 255, 255), ' Poloprůhledná bílá
                    .AverageZ = cloudAvgZ,
                    .BlockType = "cloud"
                })
                    End If
                Next
            Next
        Next

        ' --- FÁZE 3: VYKRESLENÍ ---

        facesToRender.Sort(Function(a, b) b.AverageZ.CompareTo(a.AverageZ))

        For Each rf As RenderFace In facesToRender
            ' A. Nakreslíme základní barvu bloku (stěnu)
            Using brush As New SolidBrush(rf.Color)
                e.Graphics.FillPolygon(brush, rf.Points)
            End Using

            ' B. PŘIDÁME "TEXTURU" PRASKLIN (Overlay)
        Next

        ' --- FÁZE 4: Vykreslení UI (Křížek a Ohraničení) ---

        ' 2. Vykreslení ohraničení (Highlight)
        If HighlightedBlock IsNot Nothing Then

            If HighlightedBlock.BlockType.ToLower = "cloud" Then
                GoTo skipRender
            End If

            Dim BlockGridX As Double = TargetBlockInfo.HitBlockPos.X
            Dim BlockGridY As Double = TargetBlockInfo.HitBlockPos.Y
            Dim BlockGridZ As Double = TargetBlockInfo.HitBlockPos.Z

            ' VELIKOST BLOKU ZDE MUSÍ BÝT KONSTANTNÍ
            Const DefaultBlockSize As Double = 100.0

            Dim HighlightColor As Color = Color.FromArgb(200, 255, 255, 255)
            Using blockPen As New Pen(HighlightColor, 3)

                Dim projectedVertices(7) As Point

                Const HalfBlockSize As Double = 50.0

                For i As Integer = 0 To UnitVertices.Length - 1
                    Dim unitP As Point3D = UnitVertices(i)
                    Dim p As New Point3D(
                    unitP.X * DefaultBlockSize + BlockGridX * DefaultBlockSize + HalfBlockSize,
                unitP.Y * DefaultBlockSize + BlockGridY * DefaultBlockSize + HalfBlockSize,
                unitP.Z * DefaultBlockSize + BlockGridZ * DefaultBlockSize + HalfBlockSize
                )
                    Dim relX As Double = p.X - camX
                    Dim relY As Double = p.Y - camY
                    Dim relZ As Double = p.Z - camZ

                    ' Rotace (přesně stejný kód jako ve Fázi 2)
                    Dim tempX_Yaw As Double = relX * cosYaw - relZ * sinYaw
                    Dim tempZ_Yaw As Double = relX * sinYaw + relZ * cosYaw

                    Dim x_final As Double = tempX_Yaw
                    Dim y_final As Double = relY * cosPitch - tempZ_Yaw * sinPitch
                    Dim z_final As Double = relY * sinPitch + tempZ_Yaw * cosPitch

                    ' Projekce (přesně stejný kód jako ve Fázi 2)
                    Dim safeZ As Double = z_final
                    If safeZ < MIN_Z_CLIP Then safeZ = MIN_Z_CLIP

                    Dim p_scale As Double = FOCAL_LENGTH / safeZ

                    Dim x_calc As Long = CLng(x_final * p_scale + CenterX)
                    Dim y_calc As Long = CLng(y_final * p_scale + CenterY)

                    ' Ochrana proti overflow (přesně stejný kód jako ve Fázi 2)
                    If x_calc > MAX_COORD Then x_calc = MAX_COORD
                    If x_calc < -MAX_COORD Then x_calc = -MAX_COORD
                    If y_calc > MAX_COORD Then y_calc = MAX_COORD
                    If y_calc < -MAX_COORD Then y_calc = -MAX_COORD

                    projectedVertices(i) = New Point(CInt(x_calc), CInt(y_calc))
                Next

                ' B. Vykreslení 12 hran rámečku
                ' Používáme pole Edges(,) deklarované v předchozím kroku
                For i As Integer = 0 To Edges.GetUpperBound(0)
                    Dim startIndex As Integer = Edges(i, 0)
                    Dim endIndex As Integer = Edges(i, 1)

                    e.Graphics.DrawLine(blockPen, projectedVertices(startIndex), projectedVertices(endIndex))
                Next
            End Using
        End If

        If isMining AndAlso miningProgress > 0 Then
            Dim barWidth As Integer = 60  ' Celková šířka lišty
            Dim barHeight As Integer = 6   ' Výška lišty
            Dim barY As Integer = CenterY + 20 ' Pozice 20 pixelů pod křížkem
            Dim barX As Integer = CenterX - (barWidth \ 2) ' Vycentrování

            ' Pozadí progress baru (tmavě poloprůhledné)
            Using backBrush As New SolidBrush(Color.FromArgb(150, 0, 0, 0))
                e.Graphics.FillRectangle(backBrush, barX, barY, barWidth, barHeight)
            End Using

            ' Výpočet zaplnění (přepočítáme na 100% vzhledem k tvé hranici 0.75)
            Dim fillPercentage As Double = Math.Min(1.0, miningProgress)
            Dim currentFillWidth As Integer = CInt(barWidth * fillPercentage)

            ' Barva baru - bude se měnit ze žluté na zelenou podle toho, jak je to blízko zničení
            Dim barColor As Color = Color.Yellow
            If fillPercentage > 0.8 Then barColor = Color.LimeGreen

            ' Vykreslení samotného progresu
            Using progressBrush As New SolidBrush(barColor)
                e.Graphics.FillRectangle(progressBrush, barX, barY, currentFillWidth, barHeight)
            End Using

            ' Volitelné: Bílý rámeček kolem celého baru
            e.Graphics.DrawRectangle(Pens.White, barX, barY, barWidth, barHeight)
        End If

skipRender:

        Using crossPen As New Pen(Color.White, 2)
            Dim crossSize As Integer = 10
            e.Graphics.DrawLine(crossPen, CenterX - crossSize, CenterY, CenterX + crossSize, CenterY)
            e.Graphics.DrawLine(crossPen, CenterX, CenterY - crossSize, CenterX, CenterY + crossSize)
        End Using

        ' --- Vykreslení HOTBARU (Nejprve 2D UI) ---

        DrawHotBar(e.Graphics) ' Vytvořte jednoduchou 2D mřížku se zvýrazněním ActiveHotBarSlot

        ' --- Vykreslení DRŽENÉHO BLOKU / RUKY ---
        If IsHoldingBlock() Then
            ' Vykreslete držený blok (nebo ruku držící blok)
            'DrawHeldItem(e.Graphics, ActiveBlockType)
        Else
            ' Vykreslete prázdnou ruku (mini 3D block / ruka bez bloku)
            'DrawEmptyHand(e.Graphics)
        End If

    End Sub

    Private Const SLOT_SIZE As Integer = 64 ' Velikost čtvercového slotu v pixelech
#Disable Warning
    Private Const PADDING As Integer = 8
#Enable Warning
    Private Sub DrawMiningOverlay(g As Graphics, pts() As Point, progress As Double)
        ' Použijeme pero, které vypadá jako prasklina
        ' Čím větší progress, tím tlustší nebo tmavší čáry
        Dim alpha As Integer = CInt(Math.Min(255, progress * 300))
        Using crackPen As New Pen(Color.FromArgb(alpha, 0, 0, 0), 2)

            ' Spojíme protilehlé rohy stěny - vytvoří to kříž (X)
            ' To je nejjednodušší "textura" praskliny, která se deformuje s blokem
            If pts.Length >= 4 Then
                g.DrawLine(crackPen, pts(0), pts(2))
                g.DrawLine(crackPen, pts(1), pts(3))

                ' Pokud chceš víc detailů (hvězdice):
                Dim midX As Integer = (pts(0).X + pts(2).X) \ 2
                Dim midY As Integer = (pts(0).Y + pts(2).Y) \ 2
                Dim midPoint As New Point(midX, midY)

                For Each p In pts
                    g.DrawLine(crackPen, midPoint, p)
                Next
            End If
        End Using
    End Sub

    Private Sub DrawHotBar(g As Graphics)
        Dim totalWidth As Integer = HOTBAR_SLOT_COUNT * SLOT_SIZE + (HOTBAR_SLOT_COUNT - 1) * PADDING
        Dim startX As Integer = (PictureBox1.Width - totalWidth) / 2
        Dim startY As Integer = PictureBox1.Height - SLOT_SIZE - PADDING * 2 ' U dna obrazovky

        Using penGray As New Pen(Color.Gray, 2)
            Using brushBlack As New SolidBrush(Color.FromArgb(150, 0, 0, 0)) ' Poloprůhledné pozadí
                Using penHighlight As New Pen(Color.White, 4) ' Zvýraznění aktivního slotu

                    For i As Integer = 0 To HOTBAR_SLOT_COUNT - 1
                        Dim x As Integer = startX + i * (SLOT_SIZE + PADDING)
                        Dim rect As New Rectangle(x, startY, SLOT_SIZE, SLOT_SIZE)

                        ' Vykreslení pozadí slotu
                        g.FillRectangle(brushBlack, rect)
                        g.DrawRectangle(penGray, rect)

                        ' Vykreslení zvýraznění aktivního slotu
                        If i = ActiveHotBarSlot Then
                            ' Vykreslí bílý rámeček okolo aktivního slotu
                            g.DrawRectangle(penHighlight, rect.Left - 2, rect.Top - 2, rect.Width + 4, rect.Height + 4)
                        End If

                        ' Zde by měla následovat logika pro vykreslení IKONY bloku uvnitř slotu
                        ' Pro jednoduchost zde jen text (typ bloku)
                        Dim blockInSlot As String = HotBarContents(i)

                        If blockInSlot <> "Air" Then
                            ' Výpočet vnitřního čtverečku pro "ikonu" v hotbaru
                            Dim iconRect As New Rectangle(rect.X + 5, rect.Y + 5, rect.Width - 10, rect.Height - 10)

                            If BlockTextures.ContainsKey(blockInSlot) Then
                                ' 1. POKUS: Vykreslit texturu
                                g.DrawImage(BlockTextures(blockInSlot), iconRect)
                            Else
                                ' 2. POJISTKA: Vykreslit barvu, pokud textura není načtená
                                Dim fallbackColor As Color = GetBlockColor(blockInSlot)
                                Using b As New SolidBrush(fallbackColor)
                                    g.FillRectangle(b, iconRect)
                                End Using
                            End If
                        End If

                    Next
                End Using
            End Using
        End Using
    End Sub

    Private Sub DrawHeldItemOrHand(g As Graphics)
        ' --- Parametry pro pozici drženého bloku na obrazovce ---
        Dim offsetX As Integer = 200 ' Posun zprava
        Dim offsetY As Integer = 150 ' Posun zdola

        ' Pevná pozice na obrazovce, kam se promítne střed bloku
        Dim pivotX As Integer = PictureBox1.Width - offsetX
        Dim pivotY As Integer = PictureBox1.Height - offsetY

        ' Fixní úhly, aby blok vypadal, že je držen (ruka je rotována)
        Dim fixedYaw As Double = Math.PI / 4.0 ' Rotace Y-osy (45°)
        Dim fixedPitch As Double = Math.PI / 6.0 ' Rotace X-osy (30°)

        ' Měřítko (měl by být menší než BLOCK_SIZE)
        Dim heldScale As Double = 0.6

        ' Definujte si souřadnice pro VYKRESLENÍ:
        Dim virtualBlockCoords As New List(Of Point3D)

        If ActiveBlockType <> "Air" Then
            ' --- DRŽÍME BLOK ---
            ' Zde musíte získat 8 rohů bloku, aplikovat na ně Rotaci a Měřítko (fixedYaw, fixedPitch, heldScale)
            ' a poté je posunout o (pivotX, pivotY) v 2D prostoru.

            ' --- PSEUDO-KÓD PRO 3D PROJEKCI A VYKRESLENÍ ---
            ' 1. Generujte 8 bodů bloku o velikosti BLOCK_SIZE * heldScale kolem (0, 0, 0).
            ' 2. Rotujte body kolem X a Y osy pomocí fixedYaw a fixedPitch (klasická matice rotace).
            ' 3. Vygenerujte 2D projekci bodů (jednoduchá izometrická/perspektivní projekce BEZ OHLASU NA camX/Y/Z).
            ' 4. Posuňte 2D body o (pivotX, pivotY).
            ' 5. Vykreslete z-buffer (překrývání stěn) jako u bloků ve světě.

        Else
            ' --- DRŽÍME PRÁZDNOU RUKU / Nic ---
            ' Můžete vykreslit jednoduchou texturu ruky, nebo malý šedý 3D obdélník (pěst)
            ' Stejná logika jako výše, jen s menším modelem/jinou texturou.
        End If

        ' Pro zjednodušení: Můžeme nejprve jen vykreslit testovací čtverec, kde by měl být blok.
        ' g.FillRectangle(Brushes.Red, pivotX, pivotY, 50, 50) 

    End Sub

    Private Function Project(x As Double, y As Double, z As Double) As PointF
        ' 1. TRANSLACE (Posuneme bod tak, jako by kamera byla v bodě [0,0,0])
        Dim dx As Double = x - camX
        Dim dy As Double = y - camY
        Dim dz As Double = z - camZ

        ' 2. ROTACE YAW (Otáčení doleva/doprava kolem osy Y)
        ' camYaw je v radiánech
        Dim cosYaw As Double = Math.Cos(-camYaw)
        Dim sinYaw As Double = Math.Sin(-camYaw)

        Dim tx As Double = dx * cosYaw - dz * sinYaw
        Dim tz As Double = dx * sinYaw + dz * cosYaw
        dx = tx
        dz = tz

        ' 3. ROTACE PITCH (Otáčení nahoru/dolů kolem osy X)
        Dim cosPitch As Double = Math.Cos(-camPitch)
        Dim sinPitch As Double = Math.Sin(-camPitch)

        Dim ty As Double = dy * cosPitch - dz * sinPitch
        Dim tz2 As Double = dy * sinPitch + dz * cosPitch
        dy = ty
        dz = tz2

        ' 4. PROJEKCE (Výpočet perspektivy)
        ' Pokud je bod za kamerou (dz <= 0), vrátíme bod mimo obrazovku
        If dz <= 0.1 Then Return New PointF(-10000, -10000)

        ' Focal length určuje FOV (úhel pohledu). 500-800 je rozumné číslo.
        Dim f As Double = 600
        Dim screenX As Double = (Me.ClientSize.Width / 2) + (dx * f / dz)
        Dim screenY As Double = (Me.ClientSize.Height / 2) + (dy * f / dz)

        Return New PointF(CSng(screenX), CSng(screenY))
    End Function

    Private Function GetBlockSpeed(blockType As String) As Double
        Select Case blockType.ToLower
            Case "oak_leaves"
                Return 0.2    ' Velmi rychlé (zničí se za 5 tiků)
            Case "grass", "dirt"
                Return 0.1    ' Střední (10 tiků)
            Case "oak_log"
                Return 0.04   ' Pomalejší (25 tiků)
            Case "stone", "cobblestone"
                Return 0.02   ' Nejpomalejší (50 tiků)
            Case "bedrock"
                Return 0.0    ' Nezničitelné
            Case "obsidian"
                Return 0.01
            Case Else
                Return 0.1    ' Výchozí rychlost
        End Select
    End Function

    Private Function GetBlockColor(blockType As String) As Color
        If blockType IsNot Nothing Then
            Select Case blockType.ToLower()
                Case "dirt"
                    Return Color.SaddleBrown
                Case "grass"
                    ' Vrchní stěna bude zelená, zbytek hnědý
                    Return Color.LimeGreen ' Použijeme tuto pro default, budeme to řešit v Paint
                Case "stone"
                    Return Color.FromArgb(142, 142, 142)
                Case "cobblestone"
                    Return Color.DarkGray
                Case "oak_log"
                    Return Color.FromArgb(101, 67, 33)
                Case "oak_leaves"
                    Return Color.FromArgb(34, 139, 34)
                Case "oak_planks"
                    Return Color.FromArgb(194, 157, 98)
                Case "obsidian"
                    Return Color.FromArgb(30, 30, 58)

                Case "water"
                    Return Color.FromArgb(150, 20, 100, 255)

                Case "bedrock"
                    Return Color.FromArgb(30, 30, 30)

                Case "cloud"
                    Return Color.FromArgb(255, 255, 255)

                Case Else
                    Return Color.Blue ' Defaultní barva
            End Select
        End If

    End Function

    Function GetTargetBlock(MaxDistance As Double) As RayHitInfo

        Const DefaultBlockSize As Double = 100.0

        ' Normalized camera position v Grid souradnicich (Current Block Position)
        ' Pokud je camX = 50.0, CurrentX musí být 0.5
        Dim CurrentX As Double = camX / DefaultBlockSize
        Dim CurrentY As Double = camY / DefaultBlockSize
        Dim CurrentZ As Double = camZ / DefaultBlockSize

        ' Inicializace aktualni mrizkove pozice
        ' Pokud je camX = 50.0 (CurrentX = 0.5), GridX musí být 0.
        ' Pokud je camX = 150.0 (CurrentX = 1.5), GridX musí být 1.
        Dim GridX As Integer = CInt(Math.Floor(CurrentX)) ' <--- POZOR: POUŽÍVEJ Math.Floor!
        Dim GridY As Integer = CInt(Math.Floor(CurrentY))
        Dim GridZ As Integer = CInt(Math.Floor(CurrentZ))

        ' Inicializace posledni volne pozice (kamera je obvykle volná)
        Dim LastGridX As Integer = CInt(Math.Floor(camX / DefaultBlockSize))
        Dim LastGridY As Integer = CInt(Math.Floor(camY / DefaultBlockSize))
        Dim LastGridZ As Integer = CInt(Math.Floor(camZ / DefaultBlockSize))

        Dim Distance As Double = 0.0

        ' Hlavni smycka pro Raycasting (v Grid jednotkach)
        Do While Distance < MaxDistance

            ' 2. Vypocet vzdalenosti k dalsi hranici mrizky v kazde ose

            ' Smer posunu (+1, -1, nebo 0)
            Dim StepX As Integer = Math.Sign(RayDirX)
            Dim StepY As Integer = Math.Sign(RayDirY)
            Dim StepZ As Integer = Math.Sign(RayDirZ)

            ' Pozice dalsi svisle/vodorovne hranice (napr. z 5.1 na 6.0)
            Dim TargetX As Double = GridX + (If(StepX > 0, 1.0, 0.0))
            Dim TargetY As Double = GridY + (If(StepY > 0, 1.0, 0.0))
            Dim TargetZ As Double = GridZ + (If(StepZ > 0, 1.0, 0.0))

            ' Delta: Cas/Vzdalenost k dalsi hranici (Delta = (Hrana - Akt_pozice) / Smer_paprsku)
            Dim DeltaX As Double = (TargetX - CurrentX) / RayDirX
            Dim DeltaY As Double = (TargetY - CurrentY) / RayDirY
            Dim DeltaZ As Double = (TargetZ - CurrentZ) / RayDirZ

            ' Pokud je RayDir téměř nula, nastav nekonečno, aby se tato osa přeskočila.
            If Math.Abs(RayDirX) < 0.000001 Then DeltaX = Double.MaxValue
            If Math.Abs(RayDirY) < 0.000001 Then DeltaY = Double.MaxValue
            If Math.Abs(RayDirZ) < 0.000001 Then DeltaZ = Double.MaxValue

            ' 3. Najdi nejblizsi hranici
            Dim MinDelta As Double = Math.Min(DeltaX, Math.Min(DeltaY, DeltaZ))

            ' Pohyb k nejblizsi hranici
            If MinDelta = Double.MaxValue Then Exit Do

            Distance += MinDelta

            If Distance >= MaxDistance Then Exit Do ' Presahli jsme maximalni vzdalenost

            ' 4. Posun aktualni pozice na hranici
            CurrentX += RayDirX * MinDelta
            CurrentY += RayDirY * MinDelta
            CurrentZ += RayDirZ * MinDelta

            ' 5. Aktualizuj Grid Position (přejdi do další buňky)
            If MinDelta = DeltaX Then GridX += StepX
            If MinDelta = DeltaY Then GridY += StepY
            If MinDelta = DeltaZ Then GridZ += StepZ

            ' 6. Zkontroluj nový Grid (Zásah!)
            Dim foundBlock As Block = GetBlockAt(GridX, GridY, GridZ)

            If foundBlock IsNot Nothing AndAlso foundBlock.BlockType.ToLower <> "air" Then

                ' Blok nalezen v (GridX, GridY, GridZ)
                Dim HitBlockPos As New Point3D(GridX, GridY, GridZ)

                ' Umisteni bloku: Posledni volná pozice (posledni nezasazena bunka)
                Dim NormalX As Integer = 0
                Dim NormalY As Integer = 0
                Dim NormalZ As Integer = 0

                If MinDelta = DeltaX Then
                    NormalX = -StepX ' Opačný směr kroku = směr zásahu (normála)
                ElseIf MinDelta = DeltaY Then
                    NormalY = -StepY
                ElseIf MinDelta = DeltaZ Then
                    NormalZ = -StepZ
                End If

                ' Pozice pro pokládání = HitBlockPos + Normala
                Dim PlaceBlockPos As New Point3D(HitBlockPos.X + NormalX, HitBlockPos.Y + NormalY, HitBlockPos.Z + NormalZ)

                Return New RayHitInfo() With {.HitBlockPos = HitBlockPos, .PlaceBlockPos = PlaceBlockPos}
            End If

        Loop

        Return RayHitInfo.Empty
    End Function

    Private Sub PictureBox1_MouseDown(sender As Object, e As MouseEventArgs) Handles PictureBox1.MouseDown

        If MouseLocked Then
            Cursor.Show()
            CenterX = PictureBox1.Width / 2
            CenterY = PictureBox1.Height / 2
            LastMouseX = CenterX
            LastMouseY = CenterY

            Cursor.Position = PictureBox1.PointToScreen(New Point(CenterX, CenterY))
            Me.Focus() ' Dáme focus formuláři

        Else
            Cursor.Hide()
            GameLoopTimer.Enabled = True
            MouseLocked = True

            GoTo 0
        End If


        Dim TargetInfo As RayHitInfo = GetTargetBlock(4.5)

        If TargetInfo.IsEmpty() Then
            ' Console.WriteLine("Nic nezaměřeno.")
            Exit Sub
        End If

        If e.Button = MouseButtons.Left Then
            isLeftMouseDown = True
        End If

        If e.Button = MouseButtons.Right Then
            isRightMouseDown = True
        End If
0:
    End Sub

    Private Sub PictureBox1_MouseUp(sender As Object, e As MouseEventArgs) Handles PictureBox1.MouseUp
        If e.Button = MouseButtons.Left Then
            isLeftMouseDown = False
        End If

        If e.Button = MouseButtons.Right Then
            isRightMouseDown = False
        End If
    End Sub

    Function GetBlockAt(gx As Integer, gy As Integer, gz As Integer) As Block
        Dim cx As Integer = CInt(Math.Floor(gx / 16.0))
        Dim cz As Integer = CInt(Math.Floor(gz / 16.0))
        Dim key As String = cx & "," & cz

        If LoadedChunks.ContainsKey(key) Then
            For Each b In LoadedChunks(key).Blocks
                ' Použijeme Floor, protože gx, gy, gz jsou už výsledkem Floor z raycastu
                If CInt(Math.Floor(b.PosX / 100.0)) = gx AndAlso
               CInt(Math.Floor(b.PosY / 100.0)) = gy AndAlso
               CInt(Math.Floor(b.PosZ / 100.0)) = gz Then
                    Return b
                End If
            Next
        End If
        Return Nothing
    End Function

    Function GetBlockAtEx(gx As Integer, gy As Integer, gz As Integer) As Block
        Dim cx As Integer = CInt(Math.Floor(gx / 16.0))
        Dim cz As Integer = CInt(Math.Floor(gz / 16.0))
        Dim key As String = cx & "," & cz

        If LoadedChunks.ContainsKey(key) Then
            For Each b In LoadedChunks(key).Blocks
                ' Použijeme Floor, protože gx, gy, gz jsou už výsledkem Floor z raycastu
                If CInt(Math.Floor(b.PosX / 100.0)) = gx AndAlso
               CInt(Math.Floor(-b.PosY / 100.0)) = gy AndAlso
               CInt(Math.Floor(b.PosZ / 100.0)) = gz Then
                    Return b
                End If
            Next
        End If
        Return Nothing
    End Function

    Private Sub PictureBox1_MouseMove(sender As Object, e As MouseEventArgs) Handles PictureBox1.MouseMove
        If Not MouseLocked Then
            PictureBox1.Capture = False

            Cursor.Show()
            Return
        Else
            PictureBox1.Capture = True

            Cursor.Hide()
        End If

        ' Vynucení focusu na formulář, aby klávesy fungovaly
        If Not Me.Focused Then
            Me.Focus()
            Exit Sub ' Zabráníme zpracování pohybu pro tento tick (často pomáhá)
        End If

        Dim currentX As Integer = e.X
        Dim currentY As Integer = e.Y

        Dim deltaX As Integer = currentX - LastMouseX
        Dim deltaY As Integer = currentY - LastMouseY

        ' OPRAVA INVERZE MYŠI (Předpokládáme, že X byla také špatně)
        camYaw += deltaX * Sensitivity   ' Použij mínus, pokud je X osa invertovaná
        camPitch += deltaY * Sensitivity ' Použij plus, aby pohyb dolů byl pohled dolů

        ' Omezení camPitch (aby se kamera neobrátila)
        Dim MaxPitch As Double = Math.PI / 2.0 - 0.01
        If camPitch > MaxPitch Then camPitch = MaxPitch
        If camPitch < -MaxPitch Then camPitch = -MaxPitch

        ' Uzamčení myši zpět do středu (warping)
        LastMouseX = CenterX
        LastMouseY = CenterY
        Cursor.Position = PictureBox1.PointToScreen(New Point(CenterX, CenterY))
    End Sub

    Public Structure RayHitInfo
        Public HitBlockPos As Point3D ' Pozice zaměřeného bloku (X, Y, Z)
        Public PlaceBlockPos As Point3D ' Pozice, kam se má položit nový blok

        ' Statická prázdná hodnota (používá Point3D.Empty)
        Public Shared ReadOnly Property Empty As RayHitInfo
            Get
                Return New RayHitInfo() With {.HitBlockPos = Point3D.Empty, .PlaceBlockPos = Point3D.Empty}
            End Get
        End Property

        Public Function IsEmpty() As Boolean
            Return HitBlockPos.IsEmpty()
        End Function
    End Structure

    ' --- 2. DEFINICE PLOCH KOSTKY (Místo hran) ---
    ' Každá vnitřní pole je sada 4 indexů vrcholů (UnitVertices) tvořících jednu stěnu
    ' Pořadí vrcholů je klíčové pro Backface Culling!
    Private cubeFaces As Integer()() = {
    New Integer() {0, 3, 2, 1},  ' 0: Přední (Ponecháno CW)
    New Integer() {7, 6, 5, 4},  ' 1: ZADNÍ - OTOČENO Z {4, 5, 6, 7} na {7, 6, 5, 4}
    New Integer() {1, 2, 6, 5},  ' 2: Pravá (Ponecháno CW)
    New Integer() {3, 7, 4, 0},  ' 3: LEVÁ - OTOČENO Z {0, 4, 7, 3} na {3, 7, 4, 0}
    New Integer() {0, 1, 5, 4},  ' 4: Horní (Ponecháno CCW, funguje pro trávu)
    New Integer() {3, 7, 6, 2}   ' 5: Dolní (Ponecháno CW)
}

    ' --- 1. STRUKTURA pro 3D Bod (Vertex) ---
    Public Structure Point3D
        Public X As Double
        Public Y As Double
        Public Z As Double

        ' Vlastnost, která vrací prázdnou/neplatnou Point3D
        Public Shared ReadOnly Property Empty As Point3D
            Get
                Return New Point3D(Double.NaN, Double.NaN, Double.NaN) ' NaN = Not a Number
            End Get
        End Property

        ' Konstruktor (pro doplnění, pokud ho nemáš)
        Public Sub New(x As Double, y As Double, z As Double)
            Me.X = x
            Me.Y = y
            Me.Z = z
        End Sub

        ' Funkce pro kontrolu, zda je bod prázdný
        Public Function IsEmpty() As Boolean
            ' Kontrolujeme pouze jednu souřadnici, protože je nastavena jako NaN u Empty
            Return Double.IsNaN(Me.X)
        End Function
    End Structure

    ' --- 2. GLOBÁLNÍ DATA PRO KOSTKU ---
    Private angleX As Double = 0 ' Uhel rotace kolem X
    Private angleY As Double = 0 ' Uhel rotace kolem Y
    Private CenterX As Integer
    Private CenterY As Integer

    ' Původních 8 vrcholů kostky (střed v bodě 0, 0, 0)
    Private originalVertices() As Point3D = {
        New Point3D(-100, -100, -100), ' 0: Levý-Horní-Přední
        New Point3D(100, -100, -100),  ' 1: Pravý-Horní-Přední
        New Point3D(100, 100, -100),   ' 2: Pravý-Dolní-Přední
        New Point3D(-100, 100, -100),  ' 3: Levý-Dolní-Přední
        New Point3D(-100, -100, 100),  ' 4: Levý-Horní-Zadní
        New Point3D(100, -100, 100),   ' 5: Pravý-Horní-Zadní
        New Point3D(100, 100, 100),    ' 6: Pravý-Dolní-Zadní
        New Point3D(-100, 100, 100)    ' 7: Levý-Dolní-Zadní
    }

    ' Indexy pro spojení 8 vrcholů do 12 hran
    Private Edges(,) As Integer = {
    {0, 1}, {1, 2}, {2, 3}, {3, 0}, ' Spodní stěna
    {4, 5}, {5, 6}, {6, 7}, {7, 4}, ' Horní stěna
    {0, 4}, {1, 5}, {2, 6}, {3, 7}  ' Vertikální hrany
}

    ' --------------BLOCK-RENDER----------------
    Public Class Block
        Public PosX As Double ' Pozice středu bloku ve světě
        Public PosY As Double
        Public PosZ As Double
        Public Size As Double ' Velikost bloku (např. 100 pro klasickou kostku)
        Public BlockType As String ' Volitelné: pro různé textury/barvy (např. "Dirt", "Grass")
        Public IsPlayerPlaced As Boolean = False

        Public Sub New(x As Double, y As Double, z As Double, s As Double, t As String)
            Me.PosX = x
            Me.PosY = y
            Me.PosZ = z
            Me.Size = s
            Me.BlockType = t
        End Sub

        Public Sub New(x As Double, y As Double, z As Double, s As Double, t As String, Optional playerPlaced As Boolean = False)
            PosX = x : PosY = y : PosZ = z : Size = s : BlockType = t
            IsPlayerPlaced = playerPlaced
        End Sub
    End Class

    Private Structure PlayerData
        Public X As Double
        Public Y As Double ' POZICE NOHOU
        Public Z As Double
        Public VelY As Double
        Public IsGrounded As Boolean
    End Structure

    ' --- 2. GLOBÁLNÍ SEZNAM PRO BLOKY ---
    ' Použijeme List(Of T) – je mnohem lepší než pevné pole pro dynamické přidávání
    Private WorldBlocks As New List(Of Block)

    ' Původních 8 vrcholů kostky (Definováno kolem středu 0, 0, 0, velikost 1)
    ' Tyto vrcholy budeme násobit "Size" bloku a posouvat o jeho pozici
    Private Shared ReadOnly UnitVertices() As Point3D = {
        New Point3D(-0.5, -0.5, -0.5), ' 0
        New Point3D(0.5, -0.5, -0.5),  ' 1
        New Point3D(0.5, 0.5, -0.5),   ' 2
        New Point3D(-0.5, 0.5, -0.5),  ' 3
        New Point3D(-0.5, -0.5, 0.5),  ' 4
        New Point3D(0.5, -0.5, 0.5),   ' 5
        New Point3D(0.5, 0.5, 0.5),    ' 6
        New Point3D(-0.5, 0.5, 0.5)    ' 7
    }

    Private Function Lerp(ByVal a As Double, ByVal b As Double, ByVal t As Double) As Double
        ' Lineární interpolace: Vrací hodnotu mezi A a B na pozici T (0.0 až 1.0)
        Return a + (b - a) * t
    End Function

    Private Function GetSkyColor() As Color
        ' Cyklus Ratio: 0.0 až 1.0
        Dim cycleRatio As Double = WorldTime / DAY_LENGTH_TICKS

        ' --- Definice Klíčových Barev ---
        Const NOON As Integer = 6000
        Const SUNSET As Integer = 10000
        Const MIDNIGHT As Integer = 14000
        Const DAWN As Integer = 2000

        Dim SkyColor As Color

        ' Zde musíte definovat barvy pro klíčové body
        Dim ColorNoon As Color = Color.SkyBlue
        Dim ColorSunset As Color = Color.OrangeRed
        Dim ColorMidnight As Color = Color.Black
        Dim ColorDawn As Color = Color.LightGray ' Mírně šedé svítání

        If WorldTime >= DAWN And WorldTime < NOON Then
            ' --- SVÍTÁNÍ (DAWN -> NOON) ---
            Dim timeInPhase As Double = WorldTime - DAWN
            Dim phaseDuration As Double = NOON - DAWN
            Dim t As Double = timeInPhase / phaseDuration ' Lerp faktor 0.0 -> 1.0

            SkyColor = InterpolateColors(ColorDawn, ColorNoon, t)

        ElseIf WorldTime >= NOON And WorldTime < SUNSET Then
            ' --- DEN (NOON -> SUNSET) ---
            Dim timeInPhase As Double = WorldTime - NOON
            Dim phaseDuration As Double = SUNSET - NOON
            Dim t As Double = timeInPhase / phaseDuration

            SkyColor = InterpolateColors(ColorNoon, ColorSunset, t)

        ElseIf WorldTime >= SUNSET And WorldTime < MIDNIGHT Then
            ' --- ZÁPAD SLUNCE A VSTUP DO NOCI (SUNSET -> MIDNIGHT) ---
            Dim timeInPhase As Double = WorldTime - SUNSET
            Dim phaseDuration As Double = MIDNIGHT - SUNSET
            Dim t As Double = timeInPhase / phaseDuration

            SkyColor = InterpolateColors(ColorSunset, ColorMidnight, t)

        Else ' (MIDNIGHT až DAWN) A (0 až DAWN)
            ' --- NOC (MIDNIGHT -> DAWN) ---
            ' Pozor na přetékání cyklu! Musíme to linearizovat:

            ' 1. Fáze od MIDNIGHT do 24000 (END OF DAY_LENGTH_TICKS)
            If WorldTime >= MIDNIGHT Then
                Dim timeInPhase As Double = WorldTime - MIDNIGHT
                Dim phaseDuration As Double = DAY_LENGTH_TICKS - MIDNIGHT
                Dim t As Double = timeInPhase / phaseDuration
                ' Zůstáváme černí, ale t je pro případné ztmavení
                SkyColor = ColorMidnight

                ' 2. Fáze od 0 do DAWN
            Else ' WorldTime < DAWN (tj. 0 - 1999)
                Dim timeInPhase As Double = WorldTime
                Dim phaseDuration As Double = DAWN
                Dim t As Double = timeInPhase / phaseDuration
                ' Zde můžeme mít velmi tmavou noc, která se lehce rozjasňuje směrem k DAWN
                SkyColor = InterpolateColors(ColorMidnight, ColorDawn, t)
            End If

        End If

        Return SkyColor
    End Function

    Private Function InterpolateColors(ByVal colorA As Color, ByVal colorB As Color, ByVal t As Double) As Color
        ' T je Lerp faktor (0.0 až 1.0)
        Dim r As Integer = CInt(Lerp(colorA.R, colorB.R, t))
        Dim g As Integer = CInt(Lerp(colorA.G, colorB.G, t))
        Dim b As Integer = CInt(Lerp(colorA.B, colorB.B, t))

        Return Color.FromArgb(r, g, b)
    End Function

    Private Const MAX_Y_STEP As Double = BLOCK_SIZE / 4
    Private Sub ApplyGravity()

        If player.IsGrounded Then
            ' Nulujeme VelY, abychom se nehoupali.
            player.VelY = 0.0
        Else
            ' Aplikujeme gravitaci, pokud nejsme uzemněni.
            player.VelY += GRAVITY_ACCEL
            player.VelY = Math.Min(player.VelY, MAX_FALL_SPEED)
        End If

    End Sub

    Private Sub ResolveVerticalCollisions()

        Dim feetY As Double = player.Y
        Dim startGridY As Integer = CInt(Math.Floor((feetY + 1.0) / BLOCK_SIZE))

        player.IsGrounded = False

        ' *** OMEZENÍ VYHLEDÁVÁNÍ NA 3 NEJBLIŽŠÍ BLOKY ***
        For gridY As Integer = startGridY To startGridY

            ' --- KONTROLA PÁDU (Pouze pokud se pohybujeme dolů nebo jsme uzemněni) ---
            If player.VelY >= 0.0 Or player.IsGrounded Then

                If IsBoxCollidingAtGridY(player.X, player.Z, gridY) Then
                    ' *** KOLIZE S PODLAHOU DETEKOVÁNA ***

                    Dim floorTopY As Double = gridY * BLOCK_SIZE
                    player.Y = floorTopY - 0.001 ' Extrusion

                    player.VelY = 0.0
                    player.IsGrounded = True
                    Return
                End If
            End If

        Next

        ' --- PŘESUNUTÍ KONTROLY NÁRAZU HLAVOU (MIMO CYKLUS) ---
        ' Náraz do stropu je jen jeden test, nepotřebuje prohledávací cyklus.

        If player.VelY < 0.0 Then ' Pohybujeme se nahoru (Menší Y)

            Const PLAYER_HEIGHT As Double = 180.0 ' OPRAVTE NA VÁŠ SPRÁVNÝ ČÍSLO
            Dim boxTopY As Double = player.Y - PLAYER_HEIGHT
            Dim topGridY As Integer = CInt(Math.Floor((boxTopY + 1.0) / BLOCK_SIZE))

            If IsBoxCollidingAtGridY(player.X, player.Z, topGridY) Then

                Dim ceilingBottomY As Double = topGridY * BLOCK_SIZE + BLOCK_SIZE

                ' Vytlačení noh dolů (k vyšší Y-hodnotě)
                player.Y = ceilingBottomY + PLAYER_HEIGHT + 0.001
                player.VelY = 0.0
                Return
            End If
        End If
    End Sub
    Private Const MAX_FALL_SPEED As Double = BLOCK_SIZE / 2
    Private Function IsBoxCollidingAtGridY(currentCamX As Double, currentCamZ As Double, checkGridY As Integer) As Boolean

        Dim offsets() As Tuple(Of Double, Double) = {
        Tuple.Create(PLAYER_HALF_WIDTH - 1.0, PLAYER_HALF_WIDTH - 1.0),
        Tuple.Create(-PLAYER_HALF_WIDTH + 1.0, PLAYER_HALF_WIDTH - 1.0),
        Tuple.Create(PLAYER_HALF_WIDTH - 1.0, -PLAYER_HALF_WIDTH + 1.0),
        Tuple.Create(-PLAYER_HALF_WIDTH + 1.0, -PLAYER_HALF_WIDTH + 1.0)
    }

        For Each offset In offsets
            Dim pointX As Double = currentCamX + offset.Item1
            Dim pointZ As Double = currentCamZ + offset.Item2

            Dim GridX As Integer = CInt(Math.Floor(pointX / BLOCK_SIZE))
            Dim GridZ As Integer = CInt(Math.Floor(pointZ / BLOCK_SIZE))

            Dim currentBlock As Block = GetBlockAt(GridX, checkGridY, GridZ)
            ' Pokud je na této X, Y, Z pozici blok, kolize existuje
            If currentBlock IsNot Nothing AndAlso currentBlock.BlockType.ToLower IsNot "water" Then
                If currentBlock.BlockType.ToLower <> "air" Then
                    Return True
                End If
            End If
        Next

        Return False
    End Function

    Private Sub ResolveHorizontalCollisions(ByVal deltaX As Double, ByVal deltaZ As Double)

        Dim newX As Double = player.X + deltaX
        Dim newZ As Double = player.Z + deltaZ

        ' --- 1. Zjistíme, kam se chystáme (nová pozice X/Z) ---

        If IsHorizontalCollision(newX, newZ) Then

        Else

            If deltaX <> 0.0 Then
                player.X = newX
            End If

            If deltaZ <> 0.0 Then
                player.Z = newZ
            End If
        End If

    End Sub

    Private Function IsHorizontalCollision(ByVal targetX As Double, ByVal targetZ As Double) As Boolean

        Dim offsets() As Tuple(Of Double, Double) = {
        Tuple.Create(PLAYER_HALF_WIDTH - 1.0, PLAYER_HALF_WIDTH - 1.0),
        Tuple.Create(-PLAYER_HALF_WIDTH + 1.0, PLAYER_HALF_WIDTH - 1.0),
        Tuple.Create(PLAYER_HALF_WIDTH - 1.0, -PLAYER_HALF_WIDTH + 1.0),
        Tuple.Create(-PLAYER_HALF_WIDTH + 1.0, -PLAYER_HALF_WIDTH + 1.0)
    }

        Dim startGridY As Integer = CInt(Math.Floor(player.Y / BLOCK_SIZE))

        Dim endGridY As Integer = CInt(Math.Floor((player.Y - PLAYER_HEIGHT) / BLOCK_SIZE))

        ' Zajištění, že endGridY je menší než startGridY (pokud Y roste dolů)
        If endGridY > startGridY Then
            Dim temp = startGridY
            startGridY = endGridY
            endGridY = temp
        End If

        ' --- 3. Iterace přes všechny body a Y-úrovně ---
        For Each offset In offsets
            Dim pointX As Double = targetX + offset.Item1
            Dim pointZ As Double = targetZ + offset.Item2

            Dim GridX As Integer = CInt(Math.Floor(pointX / BLOCK_SIZE))
            Dim GridZ As Integer = CInt(Math.Floor(pointZ / BLOCK_SIZE))

            For gridY As Integer = endGridY To startGridY

                Dim currentBlock As Block = GetBlockAt(GridX, gridY, GridZ)
                ' Pokud je na této X, Y, Z pozici blok, kolize existuje
                If currentBlock IsNot Nothing AndAlso currentBlock.BlockType.ToLower IsNot "water" Then
                    If currentBlock.BlockType.ToLower <> "air" Then
                        Return True
                    End If
                End If
            Next

        Next

        Return False
    End Function

    Private Function IsBlockSpaceOccupied(ByVal targetGridX As Integer, ByVal targetGridY As Integer, ByVal targetGridZ As Integer) As Boolean

        If Double.IsNaN(targetGridX) OrElse Double.IsInfinity(targetGridX) OrElse
       Double.IsNaN(targetGridY) OrElse Double.IsInfinity(targetGridY) OrElse
       Double.IsNaN(targetGridZ) OrElse Double.IsInfinity(targetGridZ) Then
            Return True ' Raději nenecháme hráče stavět do "nekonečna"
        End If

        ' 2. Kontrola rozumného rozsahu (např. atargetGridY block netargetGridYl dál než 100 000 bloků)
        ' To zabrání overflow při násobení/dělení
        If Math.Abs(targetGridX) > 1000000 OrElse Math.Abs(targetGridY) > 1000000 OrElse Math.Abs(targetGridZ) > 1000000 Then
            Return True
        End If

        ' Zjistíme mřížku Y-nohou a Y-hlavy hráče


        Try
            Dim playerBottomGridY As Integer = CInt(Math.Floor(player.Y / BLOCK_SIZE))
            Dim playerTopGridY As Integer = CInt(Math.Floor((player.Y - PLAYER_HEIGHT) / BLOCK_SIZE))

            ' Pokud Y-osa cílového bloku nespadá do rozsahu [hlava, nohy]
            ' POZOR: Jelikož Y roste DOLŮ (tj. playerBottomGridY > playerTopGridY):
            If targetGridY > playerBottomGridY Or targetGridY < playerTopGridY Then
                Return False ' Blok je mimo vertikální rozsah hráče
            End If

            ' --- 2. KONTROLA HORIZONTÁLNÍHO PŘEKRYVU (X/Z-osa) ---

            ' Budeme kontrolovat rohy hit-boxu hráče (stačí 4 body)
            Dim offsets() As Tuple(Of Double, Double) = {
            Tuple.Create(PLAYER_HALF_WIDTH - 1.0, PLAYER_HALF_WIDTH - 1.0),
            Tuple.Create(-PLAYER_HALF_WIDTH + 1.0, PLAYER_HALF_WIDTH - 1.0),
            Tuple.Create(PLAYER_HALF_WIDTH - 1.0, -PLAYER_HALF_WIDTH + 1.0),
            Tuple.Create(-PLAYER_HALF_WIDTH + 1.0, -PLAYER_HALF_WIDTH + 1.0)
        }

            ' Zjistíme, jestli nějaký X/Z bod hit-boxu spadá do cílového bloku
            For Each offset In offsets
                Dim pointX As Double = player.X + offset.Item1
                Dim pointZ As Double = player.Z + offset.Item2

                Dim GridX As Integer = CInt(Math.Floor(pointX / BLOCK_SIZE))
                Dim GridZ As Integer = CInt(Math.Floor(pointZ / BLOCK_SIZE))

                ' Jestli se X/Z souřadnice mřížky hráče shodují s cílovým blokem
                If GridX = targetGridX And GridZ = targetGridZ Then
                    ' Blok je uvnitř X/Z projekce hráče.
                    Return True
                End If
            Next
        Catch ex As Exception
            Return True
        End Try

        Return False ' Blok není obsazen hráčem
    End Function

    Public worldName As String = "Default"
    Public worldPath As String = Application.StartupPath
    Public worldDefPath As String = Application.StartupPath

    Public worldType As Integer = 0 ' 0 = Default, 1 = Skyblock, 2 = Void

    Public WorldTime As Double = 2000.0 ' Aktuální čas (6000.0 = poledne)
    Private IsNight As Boolean = False
    Private Sub GameLoopTimer_Tick(sender As Object, e As EventArgs) Handles GameLoopTimer.Tick
        If GameLoopTimer.Enabled = False Then Panel_PauseScreen.Visible = True Else Panel_PauseScreen.Visible = False

        If Not Me.Focused Then
            Array.Clear(IsKeyDown, 0, IsKeyDown.Length)
            Panel_PauseScreen.Visible = True
            Return
        End If

        Dim deltaX As Double = 0.0
        Dim deltaZ As Double = 0.0

        If IsKeyDown(W_KEY) Then
            deltaX += MoveSpeed * Math.Sin(camYaw)
            deltaZ += MoveSpeed * Math.Cos(camYaw)
        End If
        If IsKeyDown(S_KEY) Then
            deltaX -= MoveSpeed * Math.Sin(camYaw)
            deltaZ -= MoveSpeed * Math.Cos(camYaw)
        End If

        If IsKeyDown(A_KEY) Then
            deltaX += MoveSpeed * Math.Sin(camYaw - Math.PI / 2)
            deltaZ += MoveSpeed * Math.Cos(camYaw - Math.PI / 2)
        End If

        If IsKeyDown(D_KEY) Then
            deltaX += MoveSpeed * Math.Sin(camYaw + Math.PI / 2)
            deltaZ += MoveSpeed * Math.Cos(camYaw + Math.PI / 2)
        End If

        If deltaX <> 0.0 Then
            ResolveHorizontalCollisions(deltaX, 0.0) ' Testujeme POUZE X
        End If

        If deltaZ <> 0.0 Then
            ResolveHorizontalCollisions(0.0, deltaZ) ' Testujeme POUZE Z
        End If

        If isLeftMouseDown Then
            Dim TargetInfo = GetTargetBlock(4.5)

            If Not TargetInfo.IsEmpty() Then
                ' TargetInfo.HitBlockPos je tvůj Point3D
                Dim currentPos = TargetInfo.HitBlockPos

                ' Kontrolujeme, jestli stále ničíme ten stejný blok
                ' U struktur musíme porovnat jednotlivé souřadnice X, Y, Z
                If isMining AndAlso
           currentPos.X = lastMinedBlockPos.X AndAlso
           currentPos.Y = lastMinedBlockPos.Y AndAlso
           currentPos.Z = lastMinedBlockPos.Z Then

                    ' Najdeme blok
                    Dim b = GetBlockAt(CInt(currentPos.X), CInt(currentPos.Y), CInt(currentPos.Z))

                    If b IsNot Nothing AndAlso b.BlockType <> "bedrock" Then
                        miningProgress += GetBlockSpeed(b.BlockType)

                        If miningProgress >= 1.0 Then
                            Dim wasLog As Boolean = (b.BlockType = "oak_log")
                            RemoveBlockAt(currentPos.X, currentPos.Y, currentPos.Z)

                            If wasLog Then
                                CheckLeafDecay(CInt(currentPos.X), CInt(currentPos.Y), CInt(currentPos.Z))
                            End If

                            miningProgress = 0
                            isMining = False ' Hotovo, už netěžíme
                        End If
                    End If
                Else
                    ' Začínáme těžit nový blok nebo jsme se pohnuli jinam
                    miningProgress = 0
                    lastMinedBlockPos = currentPos
                    isMining = True
                End If
            Else
                miningProgress = 0
                isMining = False
            End If
        Else
            miningProgress = 0
            isMining = False
        End If

        If isRightMouseDown Then
            buildTimer -= 1
            If buildTimer <= 0 Then
                Dim TargetInfo As RayHitInfo = GetTargetBlock(4.5)

                If Not TargetInfo.IsEmpty Then
                    Try
                        Dim PBlockX As Double = TargetInfo.PlaceBlockPos.X
                        Dim PBlockY As Double = TargetInfo.PlaceBlockPos.Y
                        Dim PBlockZ As Double = TargetInfo.PlaceBlockPos.Z

                        If IsBlockSpaceOccupied(PBlockX, PBlockY, PBlockZ) Then
                            ' Bezpečnostní pojistka aktivována!
                            ' Není možné postavit blok do sebe (ať už stojí na jednom nebo čtyřech blocích).
                            ' Můžete přidat nějakou zprávu, nebo jen tichý neúspěch.
                        Else

                            PlaceBlock(ActiveBlockType, PBlockX, PBlockY, PBlockZ, True)
                            buildTimer = 4

                        End If
                    Catch ex As Exception
                        buildTimer = 1
                    End Try
                End If
            End If
        Else
            buildTimer = 0
        End If

        If IsKeyDown(Keys.Space) And player.IsGrounded Then
            Dim boxTopY As Double = player.Y - PLAYER_HEIGHT

            ' Kontrolujeme mřížku TĚSNĚ nad hlavou (-1.0 garantuje, že zkontrolujeme správnou hranici)
            Dim topGridY As Integer = CInt(Math.Floor((boxTopY - 1.0) / BLOCK_SIZE))

            ' 2. Testujeme, zda je místo volné:
            If Not IsBoxCollidingAtGridY(player.X, player.Z, topGridY) Then

                ' Místo je volné, skok je povolen
                player.VelY = JUMP_VELOCITY
                player.IsGrounded = False
            End If
        End If

        WorldTime += DAY_SPEED_MODIFIER ' Zvyšování času

        ' Cyklické přetékání času
        If WorldTime >= DAY_LENGTH_TICKS Then
            WorldTime -= DAY_LENGTH_TICKS
        End If

        Dim previousY As Double = player.Y
        ApplyGravity()

        UpdateChunks()

        ' Fáze 2: Aplikace pohybu
        player.Y += player.VelY ' Toto je pohyb o danou rychlost

        ' Fáze 3: Řešení kolize a oprava player.Y
        ResolveVerticalCollisions()

        angleX += 1 * (Math.PI / 180)
        angleY += 1 * (Math.PI / 180)

        For Each c In GlobalClouds
            c.GlobalPos.X += c.Speed

            ' Teleportace mraku zpět, když uletí moc daleko (nekonečný cyklus)
            If c.GlobalPos.X > 8000 Then
                c.GlobalPos.X = -4000
            End If
        Next

        PictureBox1.Invalidate()
    End Sub

    Private Sub PictureBox1_MouseWheel(sender As Object, e As MouseEventArgs) Handles Me.MouseWheel
        If e.Delta > 0 Then
            ActiveHotBarSlot -= 1 ' Posun vlevo
        Else
            ActiveHotBarSlot += 1 ' Posun vpravo
        End If

        ' Ošetření přetečení (aby se sloty točily dokola 0-8)
        If ActiveHotBarSlot < 0 Then ActiveHotBarSlot = 8
        If ActiveHotBarSlot > 8 Then ActiveHotBarSlot = 0

        'PictureBox1.Invalidate()
    End Sub

    Public Class Cloud
        Public Blocks As New List(Of Vector3) ' Relativní pozice bloků v mraku
        Public GlobalPos As Vector3 ' Aktuální pozice celého mraku ve světě
        Public Speed As Double

        Public Sub New(x As Double, y As Double, z As Double, width As Integer, depth As Integer)
            GlobalPos = New Vector3(x, y, z)
            Speed = 0.5 ' Rychlost větru

            ' Vygenerujeme tvar mraku (podobně jako předtím)
            For mx As Integer = 0 To width - 1
                For mz As Integer = 0 To depth - 1
                    Blocks.Add(New Vector3(mx * 100, 0, mz * 100))
                Next
            Next
        End Sub
    End Class

    Private GlobalClouds As New List(Of Cloud)

    Private Sub GenerateClouds()
        GlobalClouds.Clear()
        Dim cloudRand As New Random(WorldSeed + 99)

        For i As Integer = 0 To 15
            ' Rozprostřeme mraky kolem startovní pozice (0,0)
            ' Aby byly vidět hned po spuštění
            Dim x As Double = cloudRand.Next(-1000, 3000)
            Dim z As Double = cloudRand.Next(-1000, 3000)

            ' VÝŠKA MRAKŮ: Zkusíme -1200 (což je cca 12 bloků nad zemí)
            ' Pokud máš terén kolem y=0 až -800, tak -1200 bude akorát nad hlavou
            Dim y As Double = -1200

            Dim cw As Integer = cloudRand.Next(4, 10)
            Dim cd As Integer = cloudRand.Next(4, 12)

            GlobalClouds.Add(New Cloud(x, y, z, cw, cd))
        Next
    End Sub

    Dim rand As New Random()
    Dim seedX As Double = rand.NextDouble() * 10000 ' Náhodný posun na ose X
    Dim seedZ As Double = rand.NextDouble() * 10000 ' Náhodný posun na ose Z

    Public WorldSeed As Integer = 12345

    Private Sub GenerateWorld()
        WorldBlocks.Clear()

        ' Vytvoříme si generátor pro startovní parametry založený na seedu
        Dim masterRand As New Random(WorldSeed)
        Dim seedOffsetUX As Double = masterRand.NextDouble() * 10000
        Dim seedOffsetUZ As Double = masterRand.NextDouble() * 10000

        Dim sizeX As Integer = 40
        Dim sizeZ As Integer = 40
        Dim maxHeight As Integer = 8
        Dim baseLevel As Integer = 3

        ' 1. GENERACE TERÉNU (Uložíme si výšky pro stromy)
        Dim heightMap(sizeX, sizeZ) As Integer

        For x As Integer = 0 To sizeX - 1
            For z As Integer = 0 To sizeZ - 1
                Dim noise As Double = Math.Sin((x + seedOffsetUX) * 0.2) * Math.Cos((z + seedOffsetUZ) * 0.2)
                Dim h As Integer = CInt(baseLevel + (noise * maxHeight))
                If h < 1 Then h = 1
                heightMap(x, z) = h

                For y As Integer = 0 To h
                    Dim type As String = "stone"
                    If y = 0 Then
                        type = "bedrock"
                    ElseIf y = h Then
                        type = "grass"
                    ElseIf y > h - 3 Then
                        type = "dirt"
                    End If

                    WorldBlocks.Add(New Block(x * 100, -y * 100, z * 100, 100, type))
                Next
            Next
        Next

        ' 2. SEEDOVANÁ GENERACE STROMŮ (Se spacingem)
        ' Rozdělíme svět na čtverce 6x6. V každém čtverci zkusíme jeden strom.
        Dim spacing As Integer = 6

        For gx As Integer = 2 To sizeX - 4 Step spacing
            For gz As Integer = 2 To sizeZ - 4 Step spacing

                ' KLÍČ: Pro každou buňku vytvoříme unikátní, ale předvídatelný Random
                ' Tento vzorec zajistí, že pro stejný WorldSeed a stejné X, Z bude Random vždy stejný
                Dim cellSeed As Integer = WorldSeed + (gx * 73) + (gz * 31)
                Dim cellRand As New Random(cellSeed)

                ' Šance 40 %, že v této buňce 6x6 bude strom
                If cellRand.Next(0, 100) < 40 Then
                    ' Náhodná pozice uvnitř buňky (jitter)
                    Dim offsetX As Integer = cellRand.Next(0, spacing - 1)
                    Dim offsetZ As Integer = cellRand.Next(0, spacing - 1)

                    Dim finalX As Integer = gx + offsetX
                    Dim finalZ As Integer = gz + offsetZ
                    Dim finalY As Integer = heightMap(finalX, finalZ)

                    ' Zavoláme GrowTree, ale předáme mu i ten cellRand, aby i strom byl stejný
                    'GrowTreeDeterministic(finalX, finalY, finalZ, cellRand)
                End If
            Next
        Next

        Dim cloudRand As New Random(WorldSeed + 99) ' Použijeme seed pro mraky
        For i As Integer = 0 To 8 ' Vygenerujeme 8 mraků
            Dim cx As Integer = cloudRand.Next(0, sizeX)
            Dim cz As Integer = cloudRand.Next(0, sizeZ)
            Dim cy As Integer = 18 ' Výška mraků (v mřížce)

            ' Každý mrak bude mít náhodný rozměr (např. 3x4 až 5x6 bloků)
            Dim cw As Integer = cloudRand.Next(3, 6)
            Dim cd As Integer = cloudRand.Next(4, 7)

            For mx As Integer = 0 To cw - 1
                For mz As Integer = 0 To cd - 1
                    ' Přidáme blok s typem "cloud"
                    ' Pozor: používáme tvůj systém se záporným Y
                    WorldBlocks.Add(New Block((cx + mx) * 100, -cy * 100, (cz + mz) * 100, 100, "cloud"))
                Next
            Next
        Next
    End Sub

    Private Sub GrowTreeDeterministic(gridX As Integer, gridY As Integer, gridZ As Integer, rand As Random, targetChunk As Chunk)
        Dim treeHeight As Integer = rand.Next(4, 6)
        Dim topY As Integer = gridY + treeHeight

        ' 1. KMEN - přidáváme do targetChunk.Blocks
        For i As Integer = 1 To treeHeight
            AddBlockSafe(gridX, -(gridY + i), gridZ, "oak_log", targetChunk)
        Next

        ' 2. LISTÍ
        AddLeafPattern(gridX, topY + 1, gridZ, "plus", topY, targetChunk)
        AddLeafPattern(gridX, topY, gridZ, "3x3", topY, targetChunk)
        AddLeafPattern(gridX, topY - 1, gridZ, "5x5_no_corners", topY, targetChunk)
        AddLeafPattern(gridX, topY - 2, gridZ, "5x5_no_corners", topY, targetChunk)
    End Sub

    ' Upravíme AddLeafSafe, aby nehledala v celém světě, ale přidávala do správného chunku
    Private Sub AddLeafSafe(gx As Integer, gy As Integer, gz As Integer, trunkX As Integer, trunkZ As Integer, trunkMaxY As Integer, originChunk As Chunk)
        If gy < 0 Then Exit Sub

        Dim cx As Integer = CInt(Math.Floor(gx / 16.0))
        Dim cz As Integer = CInt(Math.Floor(gz / 16.0))
        Dim key As String = cx & "," & cz

        ' KLÍČOVÁ ZMĚNA: Pokud chunk neexistuje, list se prostě nevygeneruje.
        ' To zajistí, že nevzniknou "duchové" a díry v terénu.
        If Not LoadedChunks.ContainsKey(key) Then Exit Sub

        Dim targetChunk = LoadedChunks(key)

        ' Kontrola duplicity (aby nebyly dva listy na sobě)
        For Each b In targetChunk.Blocks
            If CInt(Math.Floor(b.PosX / 100.0)) = gx AndAlso
           CInt(Math.Floor(b.PosY / 100.0)) = -gy AndAlso
           CInt(Math.Floor(b.PosZ / 100.0)) = gz Then
                Exit Sub
            End If
        Next

        If gx = trunkX And gz = trunkZ And gy <= trunkMaxY Then Exit Sub

        targetChunk.Blocks.Add(New Block(gx * 100, -gy * 100, gz * 100, 100, "oak_leaves", False))
    End Sub

    ' Upravená pomocná metoda s kontrolou kmene
    Private Sub AddLeafPattern(cx As Integer, cy As Integer, cz As Integer, pattern As String, trunkTopY As Integer, targetChunk As Chunk)
        Select Case pattern
            Case "plus"
                ' Tady musíme targetChunk předat i do AddLeafSafe!
                AddLeafSafe(cx, cy, cz, cx, cz, trunkTopY, targetChunk)
                AddLeafSafe(cx + 1, cy, cz, cx, cz, trunkTopY, targetChunk)
                AddLeafSafe(cx - 1, cy, cz, cx, cz, trunkTopY, targetChunk)
                AddLeafSafe(cx, cy, cz + 1, cx, cz, trunkTopY, targetChunk)
                AddLeafSafe(cx, cy, cz - 1, cx, cz, trunkTopY, targetChunk)

            Case "3x3"
                For x As Integer = cx - 1 To cx + 1
                    For z As Integer = cz - 1 To cz + 1
                        AddLeafSafe(x, cy, z, cx, cz, trunkTopY, targetChunk)
                    Next
                Next

            Case "5x5_no_corners"
                For x As Integer = cx - 2 To cx + 2
                    For z As Integer = cz - 2 To cz + 2
                        Dim isCorner As Boolean = (Math.Abs(x - cx) = 2 And Math.Abs(z - cz) = 2)
                        If Not isCorner Then
                            AddLeafSafe(x, cy, z, cx, cz, trunkTopY, targetChunk)
                        End If
                    Next
                Next
        End Select
    End Sub

    Private Sub CheckLeafDecay(destroyedGridX As Integer, destroyedGridY As Integer, destroyedGridZ As Integer)
        ' 1. Definujeme oblast, kde budeme listy kontrolovat (radius 6 kolem zničeného dřeva)
        ' To je mnohem rychlejší než projíždět celý WorldBlocks!
        Dim radius As Integer = 6
        Dim leavesToProcess As New List(Of Block)

        ' Najdeme listy jen v okolí zničeného bloku
        For lx As Integer = destroyedGridX - radius To destroyedGridX + radius
            For ly As Integer = destroyedGridY - radius To destroyedGridY + radius
                For lz As Integer = destroyedGridZ - radius To destroyedGridZ + radius

                    ' Použijeme tvou funkci GetBlockAtEx (nebo GetBlockAtGrid)
                    Dim b = GetBlockAtEx(lx, ly, lz)

                    If b IsNot Nothing AndAlso b.BlockType = "oak_leaves" AndAlso Not b.IsPlayerPlaced Then
                        leavesToProcess.Add(b)
                    End If
                Next
            Next
        Next

        ' 2. Kontrola, zda listy mají v okolí dřevo
        Dim leavesToRemove As New List(Of Block)

        For Each leaf In leavesToProcess
            ' Převod pozice listu na mřížku
            Dim gx As Integer = CInt(Math.Round(leaf.PosX / 100))
            Dim gy As Integer = CInt(Math.Round(leaf.PosY / -100))
            Dim gz As Integer = CInt(Math.Round(leaf.PosZ / 100))

            Dim foundLog As Boolean = False

            ' Stačí menší okruh pro hledání kmene (v MC je to cca 4-5 bloků)
            For lx As Integer = gx - 4 To gx + 4
                For ly As Integer = gy - 4 To gy + 4
                    For lz As Integer = gz - 4 To gz + 4
                        Dim neighbor = GetBlockAtEx(lx, ly, lz)
                        If neighbor IsNot Nothing AndAlso neighbor.BlockType = "oak_log" Then
                            foundLog = True
                            Exit For
                        End If
                    Next
                    If foundLog Then Exit For
                Next
                If foundLog Then Exit For
            Next

            If Not foundLog Then leavesToRemove.Add(leaf)
        Next

        ' 3. Smazání listů (Musíš smazat z WorldBlocks i z konkrétního Chunku!)
        For Each leaf In leavesToRemove
            WorldBlocks.Remove(leaf)

            ' DŮLEŽITÉ: Musíš najít, v jakém chunku list byl, a smazat ho i tam, 
            ' jinak se při příštím překreslení (Paint) znovu objeví!
            Dim cx As Integer = CInt(Math.Floor(leaf.PosX / (16 * 100)))
            Dim cz As Integer = CInt(Math.Floor(leaf.PosZ / (16 * 100)))
            Dim key As String = cx & "," & cz
            If LoadedChunks.ContainsKey(key) Then
                LoadedChunks(key).Blocks.Remove(leaf)
            End If
        Next
    End Sub

    Private Sub Form1_Deactivate(sender As Object, e As EventArgs) Handles Me.Deactivate, Me.LostFocus
        Cursor.Show()

        Panel_PauseScreen.Visible = True
        Dim bmp As New Bitmap(PictureBox1.Width, PictureBox1.Height)

        PictureBox1.DrawToBitmap(bmp, New Rectangle(0, 0, PictureBox1.Width, PictureBox1.Height))

        Panel_PauseScreen.BackgroundImage = bmp

        MouseLocked = False
        GameLoopTimer.Enabled = False

        PictureBox1.Visible = False
    End Sub

    Private Sub TeleportPlayerToSurface()
        Dim spawnX As Integer = 0
        Dim spawnZ As Integer = 0
        Dim highestY As Integer = 0

        ' Najdeme nejvyšší blok v počátečním chunku
        ' Protože používáme záporné Y, hledáme vlastně "nejmenší" záporné číslo (nebo 0)
        Dim startKey As String = "0,0"
        If LoadedChunks.ContainsKey(startKey) Then
            For Each b In LoadedChunks(startKey).Blocks
                ' Převedeme zpět z pixelů na mřížku (Y je záporné, tak dáme mínus)
                Dim gy As Integer = CInt(Math.Round(b.PosY / -100))
                If gy > highestY Then highestY = gy
            Next
        End If

        ' Nastavíme pozici hráče (v pixelech)
        ' Přidáme +2 bloky výšky (200), aby hráč nestál v trávě, ale nad ní
        player.X = spawnX * 100
        player.Z = spawnZ * 100
        player.Y = -(highestY + 2) * 100

        ' Resetujeme vertikální rychlost, aby hráč nezačal padat z obrovské výšky
        player.VelY = 0
    End Sub
    Dim seaLevel As Integer = 4 ' Hladina vody (např. v úrovni baseLevel)
    Public Class Chunk
        Public Property X As Integer ' Pozice chunku (např. 0, 1, 2...)
        Public Property Z As Integer
        Public Property Blocks As New List(Of Block)
        Public Property HasTerrain As Boolean = False

        ' Pomocná vlastnost pro rychlé hledání, jestli je chunk v render distance
        Public ReadOnly Property WorldPos As Point
            Get
                Return New Point(X * 16 * 100, Z * 16 * 100) ' 16 bloků * 100px velikost
            End Get
        End Property

        Public Sub New(chunkX As Integer, chunkZ As Integer)
            Me.X = chunkX
            Me.Z = chunkZ
        End Sub
    End Class

    Dim LoadedChunks As New Dictionary(Of String, Chunk)

    Dim playerGridX As Integer = CInt(Math.Round(camX / 100))
    Dim playerGridY As Integer = CInt(Math.Round(camY / -100))
    Dim playerGridZ As Integer = CInt(Math.Round(camZ / 100))

    Dim currentBlock = GetBlockAtEx(playerGridX, playerGridY, playerGridZ)
    Dim isInWater As Boolean = (currentBlock IsNot Nothing AndAlso currentBlock.BlockType = "water")

    ' Funkce pro vytvoření klíče
    Private Function GetChunkKey(x As Integer, z As Integer) As String
        Return x & "," & z
    End Function

    Private Sub UpdateChunks()
        Dim pCX As Integer = CInt(Math.Floor(player.X / 1600.0))
        Dim pCZ As Integer = CInt(Math.Floor(player.Z / 1600.0))
        Dim radius As Integer = 3 ' Dosah vykreslování

        ' FÁZE 1: Vytvoříme prázdné chunky v širším okolí
        ' Tím zajistíme, že AddLeafSafe bude mít kam zapisovat i za hranici viditelnosti
        For cx As Integer = pCX - radius - 1 To pCX + radius + 1
            For cz As Integer = pCZ - radius - 1 To pCZ + radius + 1
                Dim key As String = cx & "," & cz
                If Not LoadedChunks.ContainsKey(key) Then
                    LoadedChunks.Add(key, New Chunk(cx, cz))
                End If
            Next
        Next

        ' FÁZE 2: Vygenerujeme terén a stromy v chuncích, které hráč vidí
        For cx As Integer = pCX - radius To pCX + radius
            For cz As Integer = pCZ - radius To pCZ + radius
                GenerateChunk(cx, cz)
            Next
        Next
    End Sub

    Private Sub GenerateChunk(cx As Integer, cz As Integer)
        Dim key As String = cx & "," & cz
        Dim newChunk As Chunk = LoadedChunks(key)

        If newChunk.HasTerrain Then Return
        newChunk.HasTerrain = True

        If Not isGenerationEnabled Then
            ' Pokud je generování vypnuto, neprovádíme cykly pro stone, grass atd.
            ' Chunk zůstane prázdný (vzduch), kromě bloků načtených ze save.
            Return
        End If

        Dim seedOffsetUX As Double = 5000
        Dim seedOffsetUZ As Double = 5000
        Dim maxHeight As Integer = 8
        Dim baseLevel As Integer = 3

        For x As Integer = 0 To 15
            For z As Integer = 0 To 15
                Dim gx As Integer = (cx * 16) + x
                Dim gz As Integer = (cz * 16) + z

                Dim noise As Double = Math.Sin((gx + seedOffsetUX) * 0.2) * Math.Cos((gz + seedOffsetUZ) * 0.2)
                Dim h As Integer = CInt(baseLevel + (noise * maxHeight))
                If h < 2 Then h = 2

                For y As Integer = 0 To h
                    Dim type As String = "stone"
                    If y = 0 Then
                        type = "bedrock"
                    ElseIf y = h Then
                        type = "grass"
                    ElseIf y > h - 3 Then
                        type = "dirt"
                    End If

                    ' --- START LOGIKY JESKYNÍ ---
                    Dim isCave As Boolean = False
                    Dim caveNoise As Double = Math.Sin((gx + seedOffsetUX) * 0.2) + Math.Cos(-y * 0.3) + Math.Sin((gz + seedOffsetUZ) * 0.2)

                    ' Jeskyně vrtáme JEN do kamene a hlíny (vynecháme trávu a bedrock úplně)
                    ' Pokud chceš vchody, vrátíme tam podmínku pro trávu později, 
                    ' ale teď to opravíme takto pro stabilitu:
                    If type = "stone" OrElse type = "dirt" Then
                        If y > 1 AndAlso caveNoise > 1.6 Then isCave = True
                    End If

                    ' 3. Rozhodnutí o umístění bloku
                    Dim waterMap As Double = Math.Sin(gx * 0.05) + Math.Cos(gz * 0.05)

                    If type = "grass" OrElse type = "bedrock" Then
                        ' TRÁVA A BEDROCK SE GENERUJÍ VŽDY (Oprava děr)
                        AddBlockSafe(gx, -y, gz, type, newChunk)
                    ElseIf isCave AndAlso y < seaLevel AndAlso type <> "grass" Then
                        ' Voda se vygeneruje jen tam, kde je "waterMap" vysoká (např. > 0.5)
                        ' Tím vzniknou oblasti s jezery a oblasti se suchými jeskyněmi
                        'If waterMap > 0.5 Then
                        newChunk.Blocks.Add(New Block(gx * 100, -y * 100, gz * 100, 100, "water"))
                        'End If
                    Else
                        ' Normální kámen/hlína
                        AddBlockSafe(gx, -y, gz, type, newChunk)
                    End If
                Next

                ' 3. STROMY (Zůstávají stejné)
                If gx Mod 6 = 0 And gz Mod 6 = 0 Then
                    Dim cellSeed As Integer = WorldSeed + (gx * 73) + (gz * 31)
                    Dim cellRand As New Random(cellSeed)

                    If cellRand.Next(0, 100) < 40 Then
                        ' KONTROLA: Podívej se, co je na souřadnici gx, h, gz (vrchol terénu)
                        ' Hledáme blok v aktuálním chunku na nejvyšší pozici
                        Dim groundBlock = GetBlockAtGridInChunk(gx, -h, gz, newChunk)

                        ' Strom vyroste jen pokud je pod ním tráva a není tam jeskyně/voda
                        If groundBlock IsNot Nothing AndAlso groundBlock.BlockType = "grass" Then
                            GrowTreeDeterministic(gx, h, gz, cellRand, newChunk)
                        End If
                    End If
                End If
            Next
        Next
    End Sub

    Private Sub AddBlockSafe(gx As Integer, gy As Integer, gz As Integer, type As String, targetChunk As Chunk)
        ' Podíváme se, jestli na těchto souřadnicích už něco v chunku je
        Dim existingBlock As Block = GetBlockAtGridInChunk(gx, gy, gz, targetChunk)

        If existingBlock IsNot Nothing Then
            ' Pokud je tam AIR (díra od hráče) nebo jiný blok od hráče, nic tam negenerujeme!
            If existingBlock.IsPlayerPlaced Then Return

            ' Původní oprava pro listy (aby listy stromů neucpávaly terén)
            If existingBlock.BlockType = "Oak_Leaves" Then
                targetChunk.Blocks.Remove(existingBlock)
                targetChunk.Blocks.Add(New Block(gx * 100, gy * 100, gz * 100, 100, type, False))
            End If
        Else
            ' Místo je volné, můžeme vygenerovat přírodní terén
            targetChunk.Blocks.Add(New Block(gx * 100, gy * 100, gz * 100, 100, type, False))
        End If
    End Sub

    ' Rychlá pomocná funkce pro hledání v rámci jednoho chunku
    Private Function GetBlockAtGridInChunk(gx As Integer, gy As Integer, gz As Integer, targetChunk As Chunk) As Block
        For Each b In targetChunk.Blocks
            If CInt(Math.Floor(b.PosX / 100.0)) = gx AndAlso
           CInt(Math.Floor(b.PosY / 100.0)) = gy AndAlso
           CInt(Math.Floor(b.PosZ / 100.0)) = gz Then
                Return b
            End If
        Next
        Return Nothing
    End Function

    ' Pomocná metoda pro vyčištění duplicit při generování terénu
    Private Sub RemoveBlockAtGrid(gx As Integer, gy As Integer, gz As Integer, targetChunk As Chunk)
        Dim toRemove As Block = Nothing
        For Each b In targetChunk.Blocks
            If CInt(Math.Floor(b.PosX / 100.0)) = gx AndAlso
           CInt(Math.Floor(b.PosY / 100.0)) = gy AndAlso
           CInt(Math.Floor(b.PosZ / 100.0)) = gz Then
                toRemove = b
                Exit For
            End If
        Next
        If toRemove IsNot Nothing Then targetChunk.Blocks.Remove(toRemove)
    End Sub
    Private isGenerationEnabled As Boolean = True
    Public Sub SaveWorld(fileName As String)
        Try
            Using sw As New System.IO.StreamWriter(fileName)
                ' 1. Základní data
                sw.WriteLine(WorldSeed) '
                sw.WriteLine($"{camX};{camY};{camZ};{camYaw};{camPitch}")
                sw.WriteLine(WorldTime) ' Tvůj čas ve hře
                sw.WriteLine(isGenerationEnabled) ' Tvůj Kill Switch (True/False)

                ' 2. Uložíme JEN bloky, které hráč položil
                ' Procházíme chunky z tvého Dictionary LoadedChunks
                For Each chunk In LoadedChunks.Values
                    For Each b In chunk.Blocks
                        ' Ukládáme jen bloky s příznakem IsPlayerPlaced = True
                        If b.IsPlayerPlaced Then
                            sw.WriteLine($"{b.PosX};{b.PosY};{b.PosZ};{b.BlockType}")
                        End If
                    Next
                Next
            End Using
        Catch ex As Exception
            MsgBox("Chyba při ukládání: " & ex.Message)
        End Try
    End Sub

    Public Sub LoadWorld(fileName As String)
        If Not File.Exists(fileName) Then Return

        Try
            ' Vyčistíme aktuální svět
            LoadedChunks.Clear()
            WorldBlocks.Clear()

            Dim lines = File.ReadAllLines(fileName)

            ' 1. Načteme Seed
            WorldSeed = Integer.Parse(lines(0))

            ' 2. Načteme pozici hráče
            Dim pPos = lines(1).Split(";"c)
            player.X = Double.Parse(pPos(0))
            player.Y = Double.Parse(pPos(1))
            player.Z = Double.Parse(pPos(2))
            camYaw = Double.Parse(pPos(3))
            camPitch = Double.Parse(pPos(4))

            WorldTime = Double.Parse(lines(2))
            isGenerationEnabled = Boolean.Parse(lines(3)) ' Kill Switch
            ' 3. Načteme bloky (začínáme od indexu 2)
            For i As Integer = 4 To lines.Length - 1
                Dim data = lines(i).Split(";"c)
                Dim pX As Double = Double.Parse(data(0))
                Dim pY As Double = Double.Parse(data(1))
                Dim pZ As Double = Double.Parse(data(2))
                Dim bType As String = data(3)

                ' Výpočet klíče chunku
                Dim cx As Integer = CInt(Math.Floor((pX / 100.0) / 16.0))
                Dim cz As Integer = CInt(Math.Floor((pZ / 100.0) / 16.0))
                Dim key As String = cx & "," & cz

                If Not LoadedChunks.ContainsKey(key) Then
                    LoadedChunks.Add(key, New Chunk(cx, cz))
                End If

                ' Přidáme blok se značkou, že ho dal hráč
                LoadedChunks(key).Blocks.Add(New Block(pX, pY, pZ, 100.0, bType, True))
            Next
        Catch ex As Exception
            MsgBox("Chyba načítání!")
        End Try
    End Sub

    'GUI NO AI HERE! PURE KRR's CODE!

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles btnBackWorld.Click
        Panel_Worlds.Visible = False
        Panel_Main.Visible = True
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnPlaySingleplayer.Click
        Panel_Main.Visible = False
        Panel_Worlds.Visible = True
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnQuitGame.Click
        Application.Exit()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnOptions.Click, Button4.Click
        D_Options.ShowDialog()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles btnCreateWorld.Click
        D_NewWorld.ShowDialog(Me)
    End Sub

    Public Sub LoadWorldList()
        ListView1.Items.Clear()

        For Each world As String In Directory.GetFiles(worldDefPath)
            Dim WI As New FileInfo(world)

            If WI.Extension.ToLower = ".world" Then
                Dim LI As New ListViewItem With {
                .Text = Path.GetFileNameWithoutExtension(WI.FullName),
                .ToolTipText = $"Saved in: ""{WI.DirectoryName}""",
                .Tag = WI.FullName
                }

                ListView1.Items.Add(LI)
            End If
        Next
    End Sub

    Private Sub Panel_Worlds_VisibleChanged(sender As Object, e As EventArgs) Handles Panel_Worlds.VisibleChanged
        If Panel_Worlds.Visible = True Then
            LoadWorldList()
        End If
    End Sub

    Private Sub ListViewItemClick(sender As Object, e As EventArgs) Handles ListView1.DoubleClick, btnPlayWorld.Click, ListView1.ItemActivate
        If ListView1.FocusedItem IsNot Nothing Then
            If File.Exists(ListView1.FocusedItem.Tag) Then
                Dim WI As New FileInfo(ListView1.FocusedItem.Tag)

                worldPath = WI.DirectoryName
                worldName = Path.GetFileNameWithoutExtension(WI.FullName)

                LoadGame()
                LoadWorld(WI.FullName)
            End If
        End If
    End Sub

    Private Sub ListView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListView1.SelectedIndexChanged
        If ListView1.FocusedItem IsNot Nothing Then
            btnPlayWorld.Enabled = True
            'Button8.Enabled = True
            btnDeleteWorld.Enabled = True
        Else
            btnPlayWorld.Enabled = False
            'Button8.Enabled = False
            btnDeleteWorld.Enabled = False
        End If
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles btnDeleteWorld.Click
        If ListView1.FocusedItem IsNot Nothing Then
            If File.Exists(ListView1.FocusedItem.Tag) Then
                If MsgBox($"Are you sure do you want to delete ""{ListView1.FocusedItem.Text}"" world?", MsgBoxStyle.YesNo, "Delete World confirm") = MsgBoxResult.Yes Then
                    My.Computer.FileSystem.DeleteFile(ListView1.FocusedItem.Tag)

                    LoadWorldList()
                End If
            End If
        End If
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles btnLoadWorld.Click

        Dim ofd As New OpenFileDialog With {
        .CheckFileExists = True,
        .FileName = "",
        .Title = "Select a custom world in other directory to load",
        .Multiselect = False,
        .Filter = "Worlds (*.world)|*.world"
        }

        If Directory.Exists(worldPath) Then ofd.InitialDirectory = worldPath

        If ofd.ShowDialog(Me) = DialogResult.OK Then
            Dim WI As New FileInfo(ofd.FileName)

            worldPath = WI.DirectoryName
            worldName = Path.GetFileNameWithoutExtension(WI.FullName)

            LoadGame()
            LoadWorld(WI.FullName)
        End If
    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        Panel_PauseScreen.Visible = False
        PictureBox1.Visible = True

        Cursor.Hide()
        MouseLocked = True
        GameLoopTimer.Enabled = True
    End Sub

    Private Sub Button2_Click_1(sender As Object, e As EventArgs) Handles Button2.Click
        Cursor.Show()

        MouseLocked = False
        GameLoopTimer.Enabled = False

        If Directory.Exists(worldPath) Then
            SaveWorld(worldPath & "\" & worldName & ".world")
        End If

        PictureBox1.Visible = False
        Panel_PauseScreen.Visible = False
        Panel_Main.Visible = True
    End Sub

    Private Sub Panel_Main_VisibleChanged(sender As Object, e As EventArgs) Handles Panel_Main.VisibleChanged
        If Panel_Main.Visible = True Then
            Cursor.Show()
        End If
    End Sub
End Class
