namespace FileExplorer_240075
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.TreeNode treeNode31 = new System.Windows.Forms.TreeNode("🏠 Home");
            System.Windows.Forms.TreeNode treeNode32 = new System.Windows.Forms.TreeNode("🖼️ Gallery");
            System.Windows.Forms.TreeNode treeNode33 = new System.Windows.Forms.TreeNode("🖥️ Desktop");
            System.Windows.Forms.TreeNode treeNode34 = new System.Windows.Forms.TreeNode("📥 Downloads");
            System.Windows.Forms.TreeNode treeNode35 = new System.Windows.Forms.TreeNode("📄 Documents");
            System.Windows.Forms.TreeNode treeNode36 = new System.Windows.Forms.TreeNode("🖼️ Pictures");
            System.Windows.Forms.TreeNode treeNode37 = new System.Windows.Forms.TreeNode("🎵 Music");
            System.Windows.Forms.TreeNode treeNode38 = new System.Windows.Forms.TreeNode("🎬 Videos");
            System.Windows.Forms.TreeNode treeNode39 = new System.Windows.Forms.TreeNode("📌 Quick Access", new System.Windows.Forms.TreeNode[] {
            treeNode33,
            treeNode34,
            treeNode35,
            treeNode36,
            treeNode37,
            treeNode38});
            System.Windows.Forms.TreeNode treeNode40 = new System.Windows.Forms.TreeNode("💻 This PC");
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.panelTop = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.txtDirectory = new System.Windows.Forms.TextBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnUp = new System.Windows.Forms.Button();
            this.btnForward = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.imlFileExplorer = new System.Windows.Forms.ImageList(this.components);
            this.panelLeft = new System.Windows.Forms.Panel();
            this.trwFile = new System.Windows.Forms.TreeView();
            this.panelToolBar = new System.Windows.Forms.Panel();
            this.btnPaste = new System.Windows.Forms.Button();
            this.btnDetails = new System.Windows.Forms.Button();
            this.btnPoint = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.btnSort = new System.Windows.Forms.Button();
            this.btnTrash = new System.Windows.Forms.Button();
            this.btnRename = new System.Windows.Forms.Button();
            this.btnCopy = new System.Windows.Forms.Button();
            this.btnCut = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.menuSort = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.nameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sizeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuView = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.extraLargeIconsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.largeIconsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mediumIconsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.smallIconsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.detailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tilesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuNew = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.stripFolder = new System.Windows.Forms.ToolStripMenuItem();
            this.stripTXT = new System.Windows.Forms.ToolStripMenuItem();
            this.lsvExplorer = new System.Windows.Forms.ListView();
            this.menuPoints = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.selecionarTudoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.desmarcarTudoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportarPasteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportarTudoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panelTop.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.panelToolBar.SuspendLayout();
            this.menuSort.SuspendLayout();
            this.menuView.SuspendLayout();
            this.menuNew.SuspendLayout();
            this.menuPoints.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelTop.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelTop.Controls.Add(this.txtSearch);
            this.panelTop.Controls.Add(this.txtDirectory);
            this.panelTop.Controls.Add(this.btnRefresh);
            this.panelTop.Controls.Add(this.btnUp);
            this.panelTop.Controls.Add(this.btnForward);
            this.panelTop.Controls.Add(this.btnBack);
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(799, 42);
            this.panelTop.TabIndex = 0;
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.ForeColor = System.Drawing.Color.Gray;
            this.txtSearch.Location = new System.Drawing.Point(637, 5);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(151, 23);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.Text = "Search This PC";
            this.txtSearch.Enter += new System.EventHandler(this.txtSearch_Enter);
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            this.txtSearch.Leave += new System.EventHandler(this.txtSearch_Leave);
            // 
            // txtDirectory
            // 
            this.txtDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDirectory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDirectory.Font = new System.Drawing.Font("Segoe UI Emoji", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDirectory.Location = new System.Drawing.Point(221, 6);
            this.txtDirectory.Name = "txtDirectory";
            this.txtDirectory.Size = new System.Drawing.Size(410, 23);
            this.txtDirectory.TabIndex = 1;
            this.txtDirectory.Text = "💻  This PC  >";
            this.txtDirectory.Enter += new System.EventHandler(this.txtDirectory_Enter);
            this.txtDirectory.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtDirectory_KeyDown);
            this.txtDirectory.Leave += new System.EventHandler(this.txtDirectory_Leave);
            // 
            // btnRefresh
            // 
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightGray;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.Location = new System.Drawing.Point(170, 3);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(45, 32);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "↻";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnUp
            // 
            this.btnUp.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnUp.FlatAppearance.BorderSize = 0;
            this.btnUp.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightGray;
            this.btnUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUp.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUp.Location = new System.Drawing.Point(117, 3);
            this.btnUp.Name = "btnUp";
            this.btnUp.Size = new System.Drawing.Size(47, 32);
            this.btnUp.TabIndex = 1;
            this.btnUp.Text = "↑";
            this.btnUp.UseVisualStyleBackColor = true;
            this.btnUp.Click += new System.EventHandler(this.btnUp_Click);
            // 
            // btnForward
            // 
            this.btnForward.Enabled = false;
            this.btnForward.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnForward.FlatAppearance.BorderSize = 0;
            this.btnForward.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightGray;
            this.btnForward.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnForward.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnForward.Location = new System.Drawing.Point(60, 3);
            this.btnForward.Name = "btnForward";
            this.btnForward.Size = new System.Drawing.Size(51, 33);
            this.btnForward.TabIndex = 1;
            this.btnForward.Text = "→";
            this.btnForward.UseVisualStyleBackColor = true;
            this.btnForward.Click += new System.EventHandler(this.btnForward_Click);
            // 
            // btnBack
            // 
            this.btnBack.Enabled = false;
            this.btnBack.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightGray;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.Location = new System.Drawing.Point(3, 3);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(51, 33);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "←";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // imlFileExplorer
            // 
            this.imlFileExplorer.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imlFileExplorer.ImageSize = new System.Drawing.Size(16, 16);
            this.imlFileExplorer.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // panelLeft
            // 
            this.panelLeft.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelLeft.Controls.Add(this.trwFile);
            this.panelLeft.Location = new System.Drawing.Point(3, 106);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(246, 454);
            this.panelLeft.TabIndex = 2;
            // 
            // trwFile
            // 
            this.trwFile.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.trwFile.BackColor = System.Drawing.Color.WhiteSmoke;
            this.trwFile.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.trwFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.trwFile.ItemHeight = 30;
            this.trwFile.Location = new System.Drawing.Point(0, -3);
            this.trwFile.Name = "trwFile";
            treeNode31.Name = "nodeHome";
            treeNode31.Text = "🏠 Home";
            treeNode32.Name = "nodeGallery";
            treeNode32.Text = "🖼️ Gallery";
            treeNode33.Name = "nodeDesktop";
            treeNode33.Text = "🖥️ Desktop";
            treeNode34.Name = "nodeDownloads";
            treeNode34.Text = "📥 Downloads";
            treeNode35.Name = "nodeDocuments";
            treeNode35.Text = "📄 Documents";
            treeNode36.Name = "nodePictures";
            treeNode36.Text = "🖼️ Pictures";
            treeNode37.Name = "nodeMusic";
            treeNode37.Text = "🎵 Music";
            treeNode38.Name = "nodeVideos";
            treeNode38.Text = "🎬 Videos";
            treeNode39.Name = "nodeQuickAcess";
            treeNode39.Text = "📌 Quick Access";
            treeNode40.Name = "nodeThisPC";
            treeNode40.Text = "💻 This PC";
            this.trwFile.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode31,
            treeNode32,
            treeNode39,
            treeNode40});
            this.trwFile.ShowLines = false;
            this.trwFile.ShowPlusMinus = false;
            this.trwFile.Size = new System.Drawing.Size(246, 493);
            this.trwFile.TabIndex = 0;
            this.trwFile.BeforeExpand += new System.Windows.Forms.TreeViewCancelEventHandler(this.trwFile_BeforeExpand);
            this.trwFile.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.trwFile_AfterSelect);
            // 
            // panelToolBar
            // 
            this.panelToolBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelToolBar.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelToolBar.Controls.Add(this.btnPaste);
            this.panelToolBar.Controls.Add(this.btnDetails);
            this.panelToolBar.Controls.Add(this.btnPoint);
            this.panelToolBar.Controls.Add(this.btnView);
            this.panelToolBar.Controls.Add(this.btnSort);
            this.panelToolBar.Controls.Add(this.btnTrash);
            this.panelToolBar.Controls.Add(this.btnRename);
            this.panelToolBar.Controls.Add(this.btnCopy);
            this.panelToolBar.Controls.Add(this.btnCut);
            this.panelToolBar.Controls.Add(this.btnNew);
            this.panelToolBar.Location = new System.Drawing.Point(0, 51);
            this.panelToolBar.Name = "panelToolBar";
            this.panelToolBar.Size = new System.Drawing.Size(799, 49);
            this.panelToolBar.TabIndex = 3;
            // 
            // btnPaste
            // 
            this.btnPaste.FlatAppearance.BorderSize = 0;
            this.btnPaste.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPaste.Font = new System.Drawing.Font("Segoe UI Emoji", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPaste.Location = new System.Drawing.Point(200, 6);
            this.btnPaste.Name = "btnPaste";
            this.btnPaste.Size = new System.Drawing.Size(45, 40);
            this.btnPaste.TabIndex = 10;
            this.btnPaste.Text = "📋";
            this.btnPaste.UseVisualStyleBackColor = true;
            this.btnPaste.Click += new System.EventHandler(this.btnPaste_Click);
            // 
            // btnDetails
            // 
            this.btnDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDetails.FlatAppearance.BorderSize = 0;
            this.btnDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetails.Location = new System.Drawing.Point(721, 6);
            this.btnDetails.Name = "btnDetails";
            this.btnDetails.Size = new System.Drawing.Size(75, 40);
            this.btnDetails.TabIndex = 4;
            this.btnDetails.Text = "Details";
            this.btnDetails.UseVisualStyleBackColor = true;
            this.btnDetails.Click += new System.EventHandler(this.btnDetails_Click);
            // 
            // btnPoint
            // 
            this.btnPoint.FlatAppearance.BorderSize = 0;
            this.btnPoint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPoint.Location = new System.Drawing.Point(517, 6);
            this.btnPoint.Name = "btnPoint";
            this.btnPoint.Size = new System.Drawing.Size(75, 40);
            this.btnPoint.TabIndex = 9;
            this.btnPoint.Text = "•••";
            this.btnPoint.UseVisualStyleBackColor = true;
            this.btnPoint.Click += new System.EventHandler(this.btnPoint_Click);
            // 
            // btnView
            // 
            this.btnView.FlatAppearance.BorderSize = 0;
            this.btnView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnView.Location = new System.Drawing.Point(429, 6);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(82, 40);
            this.btnView.TabIndex = 4;
            this.btnView.Text = "⊞ View ˅";
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // btnSort
            // 
            this.btnSort.FlatAppearance.BorderSize = 0;
            this.btnSort.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSort.Location = new System.Drawing.Point(339, 6);
            this.btnSort.Name = "btnSort";
            this.btnSort.Size = new System.Drawing.Size(84, 40);
            this.btnSort.TabIndex = 4;
            this.btnSort.Text = "⇅ Sort ˅";
            this.btnSort.UseVisualStyleBackColor = true;
            this.btnSort.Click += new System.EventHandler(this.btnSort_Click);
            // 
            // btnTrash
            // 
            this.btnTrash.FlatAppearance.BorderSize = 0;
            this.btnTrash.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrash.Font = new System.Drawing.Font("Segoe UI Emoji", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrash.Location = new System.Drawing.Point(296, 6);
            this.btnTrash.Name = "btnTrash";
            this.btnTrash.Size = new System.Drawing.Size(47, 40);
            this.btnTrash.TabIndex = 8;
            this.btnTrash.Text = "🗑️";
            this.btnTrash.UseVisualStyleBackColor = true;
            this.btnTrash.Click += new System.EventHandler(this.btnTrash_Click);
            // 
            // btnRename
            // 
            this.btnRename.FlatAppearance.BorderSize = 0;
            this.btnRename.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRename.Font = new System.Drawing.Font("Segoe UI Emoji", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRename.Location = new System.Drawing.Point(251, 6);
            this.btnRename.Name = "btnRename";
            this.btnRename.Size = new System.Drawing.Size(45, 40);
            this.btnRename.TabIndex = 6;
            this.btnRename.Text = "🏷️";
            this.btnRename.UseVisualStyleBackColor = true;
            this.btnRename.Click += new System.EventHandler(this.btnRename_Click);
            // 
            // btnCopy
            // 
            this.btnCopy.FlatAppearance.BorderSize = 0;
            this.btnCopy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopy.Font = new System.Drawing.Font("Segoe UI Emoji", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCopy.Location = new System.Drawing.Point(151, 6);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(45, 40);
            this.btnCopy.TabIndex = 5;
            this.btnCopy.Text = "📄";
            this.btnCopy.UseVisualStyleBackColor = true;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            // 
            // btnCut
            // 
            this.btnCut.FlatAppearance.BorderSize = 0;
            this.btnCut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCut.Font = new System.Drawing.Font("Segoe UI Emoji", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCut.Location = new System.Drawing.Point(100, 6);
            this.btnCut.Name = "btnCut";
            this.btnCut.Size = new System.Drawing.Size(45, 40);
            this.btnCut.TabIndex = 4;
            this.btnCut.Text = "✂️";
            this.btnCut.UseVisualStyleBackColor = true;
            this.btnCut.Click += new System.EventHandler(this.btnCut_Click);
            // 
            // btnNew
            // 
            this.btnNew.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnNew.FlatAppearance.BorderSize = 0;
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.Font = new System.Drawing.Font("Segoe UI Emoji", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNew.Location = new System.Drawing.Point(10, 6);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(75, 40);
            this.btnNew.TabIndex = 4;
            this.btnNew.Text = "➕ New";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // menuSort
            // 
            this.menuSort.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuSort.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.nameToolStripMenuItem,
            this.dateToolStripMenuItem,
            this.sizeToolStripMenuItem});
            this.menuSort.Name = "menuSort";
            this.menuSort.Size = new System.Drawing.Size(150, 70);
            this.menuSort.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuSort_ItemClicked);
            // 
            // nameToolStripMenuItem
            // 
            this.nameToolStripMenuItem.Name = "nameToolStripMenuItem";
            this.nameToolStripMenuItem.Size = new System.Drawing.Size(149, 22);
            this.nameToolStripMenuItem.Text = "Name";
            // 
            // dateToolStripMenuItem
            // 
            this.dateToolStripMenuItem.Name = "dateToolStripMenuItem";
            this.dateToolStripMenuItem.Size = new System.Drawing.Size(149, 22);
            this.dateToolStripMenuItem.Text = "Date Modified";
            // 
            // sizeToolStripMenuItem
            // 
            this.sizeToolStripMenuItem.Name = "sizeToolStripMenuItem";
            this.sizeToolStripMenuItem.Size = new System.Drawing.Size(149, 22);
            this.sizeToolStripMenuItem.Text = "Size";
            // 
            // menuView
            // 
            this.menuView.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuView.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.extraLargeIconsToolStripMenuItem,
            this.largeIconsToolStripMenuItem,
            this.mediumIconsToolStripMenuItem,
            this.smallIconsToolStripMenuItem,
            this.listToolStripMenuItem,
            this.detailsToolStripMenuItem,
            this.tilesToolStripMenuItem,
            this.contentToolStripMenuItem});
            this.menuView.Name = "menuView";
            this.menuView.Size = new System.Drawing.Size(160, 180);
            this.menuView.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuView_ItemClicked);
            // 
            // extraLargeIconsToolStripMenuItem
            // 
            this.extraLargeIconsToolStripMenuItem.Name = "extraLargeIconsToolStripMenuItem";
            this.extraLargeIconsToolStripMenuItem.Size = new System.Drawing.Size(159, 22);
            this.extraLargeIconsToolStripMenuItem.Text = "Extra large icons";
            // 
            // largeIconsToolStripMenuItem
            // 
            this.largeIconsToolStripMenuItem.Name = "largeIconsToolStripMenuItem";
            this.largeIconsToolStripMenuItem.Size = new System.Drawing.Size(159, 22);
            this.largeIconsToolStripMenuItem.Text = "Large icons";
            // 
            // mediumIconsToolStripMenuItem
            // 
            this.mediumIconsToolStripMenuItem.Name = "mediumIconsToolStripMenuItem";
            this.mediumIconsToolStripMenuItem.Size = new System.Drawing.Size(159, 22);
            this.mediumIconsToolStripMenuItem.Text = "Medium icons";
            // 
            // smallIconsToolStripMenuItem
            // 
            this.smallIconsToolStripMenuItem.Name = "smallIconsToolStripMenuItem";
            this.smallIconsToolStripMenuItem.Size = new System.Drawing.Size(159, 22);
            this.smallIconsToolStripMenuItem.Text = "Small icons";
            // 
            // listToolStripMenuItem
            // 
            this.listToolStripMenuItem.Name = "listToolStripMenuItem";
            this.listToolStripMenuItem.Size = new System.Drawing.Size(159, 22);
            this.listToolStripMenuItem.Text = "List";
            // 
            // detailsToolStripMenuItem
            // 
            this.detailsToolStripMenuItem.Checked = true;
            this.detailsToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.detailsToolStripMenuItem.Name = "detailsToolStripMenuItem";
            this.detailsToolStripMenuItem.Size = new System.Drawing.Size(159, 22);
            this.detailsToolStripMenuItem.Text = "Details";
            // 
            // tilesToolStripMenuItem
            // 
            this.tilesToolStripMenuItem.Name = "tilesToolStripMenuItem";
            this.tilesToolStripMenuItem.Size = new System.Drawing.Size(159, 22);
            this.tilesToolStripMenuItem.Text = "Tiles";
            // 
            // contentToolStripMenuItem
            // 
            this.contentToolStripMenuItem.Name = "contentToolStripMenuItem";
            this.contentToolStripMenuItem.Size = new System.Drawing.Size(159, 22);
            this.contentToolStripMenuItem.Text = "Content";
            // 
            // menuNew
            // 
            this.menuNew.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuNew.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stripFolder,
            this.stripTXT});
            this.menuNew.Name = "menuNew";
            this.menuNew.Size = new System.Drawing.Size(155, 48);
            // 
            // stripFolder
            // 
            this.stripFolder.Name = "stripFolder";
            this.stripFolder.Size = new System.Drawing.Size(154, 22);
            this.stripFolder.Text = "Folder";
            this.stripFolder.Click += new System.EventHandler(this.stripFolder_Click);
            // 
            // stripTXT
            // 
            this.stripTXT.Name = "stripTXT";
            this.stripTXT.Size = new System.Drawing.Size(154, 22);
            this.stripTXT.Text = "Text Document";
            this.stripTXT.Click += new System.EventHandler(this.stripTXT_Click);
            // 
            // lsvExplorer
            // 
            this.lsvExplorer.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lsvExplorer.HideSelection = false;
            this.lsvExplorer.LabelEdit = true;
            this.lsvExplorer.Location = new System.Drawing.Point(253, 106);
            this.lsvExplorer.Name = "lsvExplorer";
            this.lsvExplorer.Size = new System.Drawing.Size(543, 454);
            this.lsvExplorer.TabIndex = 10;
            this.lsvExplorer.UseCompatibleStateImageBehavior = false;
            this.lsvExplorer.View = System.Windows.Forms.View.Details;
            this.lsvExplorer.AfterLabelEdit += new System.Windows.Forms.LabelEditEventHandler(this.lsvExplorer_AfterLabelEdit);
            this.lsvExplorer.BeforeLabelEdit += new System.Windows.Forms.LabelEditEventHandler(this.lsvExplorer_BeforeLabelEdit);
            this.lsvExplorer.DoubleClick += new System.EventHandler(this.lsvExplorer_DoubleClick);
            this.lsvExplorer.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lsvExplorer_KeyDown);
            // 
            // menuPoints
            // 
            this.menuPoints.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuPoints.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.selecionarTudoToolStripMenuItem,
            this.desmarcarTudoToolStripMenuItem,
            this.exportarPasteToolStripMenuItem,
            this.exportarTudoToolStripMenuItem});
            this.menuPoints.Name = "contextMenuStrip1";
            this.menuPoints.Size = new System.Drawing.Size(181, 114);
            this.menuPoints.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuPoint_ItemClicked);
            // 
            // selecionarTudoToolStripMenuItem
            // 
            this.selecionarTudoToolStripMenuItem.Name = "selecionarTudoToolStripMenuItem";
            this.selecionarTudoToolStripMenuItem.Size = new System.Drawing.Size(161, 22);
            this.selecionarTudoToolStripMenuItem.Text = "Selecionar Tudo";
            // 
            // desmarcarTudoToolStripMenuItem
            // 
            this.desmarcarTudoToolStripMenuItem.Name = "desmarcarTudoToolStripMenuItem";
            this.desmarcarTudoToolStripMenuItem.Size = new System.Drawing.Size(161, 22);
            this.desmarcarTudoToolStripMenuItem.Text = "Desmarcar Tudo";
            // 
            // exportarPasteToolStripMenuItem
            // 
            this.exportarPasteToolStripMenuItem.Name = "exportarPasteToolStripMenuItem";
            this.exportarPasteToolStripMenuItem.Size = new System.Drawing.Size(161, 22);
            this.exportarPasteToolStripMenuItem.Text = "Exportar Pasta";
            this.exportarPasteToolStripMenuItem.Click += new System.EventHandler(this.exportarPasteToolStripMenuItem_Click);
            // 
            // exportarTudoToolStripMenuItem
            // 
            this.exportarTudoToolStripMenuItem.Name = "exportarTudoToolStripMenuItem";
            this.exportarTudoToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.exportarTudoToolStripMenuItem.Text = "Exportar Tudo";
            this.exportarTudoToolStripMenuItem.Click += new System.EventHandler(this.exportarTudoToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(800, 562);
            this.Controls.Add(this.lsvExplorer);
            this.Controls.Add(this.panelToolBar);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Form1";
            this.Text = "This PC";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelLeft.ResumeLayout(false);
            this.panelToolBar.ResumeLayout(false);
            this.menuSort.ResumeLayout(false);
            this.menuView.ResumeLayout(false);
            this.menuNew.ResumeLayout(false);
            this.menuPoints.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Button btnForward;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnUp;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.TextBox txtDirectory;
        private System.Windows.Forms.ImageList imlFileExplorer;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.TreeView trwFile;
        private System.Windows.Forms.Panel panelToolBar;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnRename;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Button btnCut;
        private System.Windows.Forms.Button btnTrash;
        private System.Windows.Forms.Button btnSort;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.ContextMenuStrip menuSort;
        private System.Windows.Forms.ToolStripMenuItem nameToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dateToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sizeToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip menuView;
        private System.Windows.Forms.ToolStripMenuItem extraLargeIconsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem largeIconsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mediumIconsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem smallIconsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem detailsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tilesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem contentToolStripMenuItem;
        private System.Windows.Forms.Button btnPoint;
        private System.Windows.Forms.Button btnDetails;
        private System.Windows.Forms.ContextMenuStrip menuNew;
        private System.Windows.Forms.ToolStripMenuItem stripFolder;
        private System.Windows.Forms.ToolStripMenuItem stripTXT;
        private System.Windows.Forms.ListView lsvExplorer;
        private System.Windows.Forms.ContextMenuStrip menuPoints;
        private System.Windows.Forms.ToolStripMenuItem selecionarTudoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem desmarcarTudoToolStripMenuItem;
        private System.Windows.Forms.Button btnPaste;
        private System.Windows.Forms.ToolStripMenuItem exportarPasteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportarTudoToolStripMenuItem;
    }
}

