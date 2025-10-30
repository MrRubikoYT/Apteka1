namespace Apteka1
{
    partial class Lekarstva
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Lekarstva));
            System.Windows.Forms.Label id_lekarstvaLabel;
            System.Windows.Forms.Label nameLabel;
            System.Windows.Forms.Label kodLabel;
            System.Windows.Forms.Label formaLabel;
            System.Windows.Forms.Label dozirovkaLabel;
            System.Windows.Forms.Label proizvoditelLabel;
            System.Windows.Forms.Label srok_godnostiLabel;
            System.Windows.Forms.Label uslovia_hraneniaLabel;
            System.Windows.Forms.Label cenaLabel;
            this.lekarstvaBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.lekarstvaBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.lekarstvaDataGridView = new System.Windows.Forms.DataGridView();
            this.lekarstvaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.database1DataSet = new Apteka1.Database1DataSet();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lekarstvaTableAdapter = new Apteka1.Database1DataSetTableAdapters.LekarstvaTableAdapter();
            this.tableAdapterManager = new Apteka1.Database1DataSetTableAdapters.TableAdapterManager();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.id_lekarstvaTextBox = new System.Windows.Forms.TextBox();
            this.nameTextBox = new System.Windows.Forms.TextBox();
            this.kodTextBox = new System.Windows.Forms.TextBox();
            this.formaTextBox = new System.Windows.Forms.TextBox();
            this.dozirovkaTextBox = new System.Windows.Forms.TextBox();
            this.proizvoditelTextBox = new System.Windows.Forms.TextBox();
            this.srok_godnostiTextBox = new System.Windows.Forms.TextBox();
            this.uslovia_hraneniaTextBox = new System.Windows.Forms.TextBox();
            this.cenaTextBox = new System.Windows.Forms.TextBox();
            this.fillBy1ToolStrip = new System.Windows.Forms.ToolStrip();
            this.fillBy1ToolStripButton = new System.Windows.Forms.ToolStripButton();
            id_lekarstvaLabel = new System.Windows.Forms.Label();
            nameLabel = new System.Windows.Forms.Label();
            kodLabel = new System.Windows.Forms.Label();
            formaLabel = new System.Windows.Forms.Label();
            dozirovkaLabel = new System.Windows.Forms.Label();
            proizvoditelLabel = new System.Windows.Forms.Label();
            srok_godnostiLabel = new System.Windows.Forms.Label();
            uslovia_hraneniaLabel = new System.Windows.Forms.Label();
            cenaLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.lekarstvaBindingNavigator)).BeginInit();
            this.lekarstvaBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lekarstvaDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lekarstvaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.database1DataSet)).BeginInit();
            this.fillBy1ToolStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // lekarstvaBindingNavigator
            // 
            this.lekarstvaBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.lekarstvaBindingNavigator.BindingSource = this.lekarstvaBindingSource;
            this.lekarstvaBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.lekarstvaBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.lekarstvaBindingNavigator.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.lekarstvaBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorAddNewItem,
            this.bindingNavigatorDeleteItem,
            this.lekarstvaBindingNavigatorSaveItem});
            this.lekarstvaBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.lekarstvaBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.lekarstvaBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.lekarstvaBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.lekarstvaBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.lekarstvaBindingNavigator.Name = "lekarstvaBindingNavigator";
            this.lekarstvaBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.lekarstvaBindingNavigator.Size = new System.Drawing.Size(962, 25);
            this.lekarstvaBindingNavigator.TabIndex = 0;
            this.lekarstvaBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(63, 22);
            this.bindingNavigatorAddNewItem.Text = "Добавить";
            this.bindingNavigatorAddNewItem.Click += new System.EventHandler(this.bindingNavigatorAddNewItem_Click);
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(43, 22);
            this.bindingNavigatorCountItem.Text = "для {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Общее число элементов";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(55, 22);
            this.bindingNavigatorDeleteItem.Text = "Удалить";
            this.bindingNavigatorDeleteItem.TextDirection = System.Windows.Forms.ToolStripTextDirection.Horizontal;
            this.bindingNavigatorDeleteItem.Click += new System.EventHandler(this.bindingNavigatorDeleteItem_Click);
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveFirstItem.Text = "Переместить в начало";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMovePreviousItem.Text = "Переместить назад";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator1";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveNextItem.Text = "Переместить вперед";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveLastItem.Text = "Переместить в конец";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator2";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // lekarstvaBindingNavigatorSaveItem
            // 
            this.lekarstvaBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.lekarstvaBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("lekarstvaBindingNavigatorSaveItem.Image")));
            this.lekarstvaBindingNavigatorSaveItem.Name = "lekarstvaBindingNavigatorSaveItem";
            this.lekarstvaBindingNavigatorSaveItem.Size = new System.Drawing.Size(65, 22);
            this.lekarstvaBindingNavigatorSaveItem.Text = "Изменить";
            this.lekarstvaBindingNavigatorSaveItem.Click += new System.EventHandler(this.lekarstvaBindingNavigatorSaveItem_Click);
            // 
            // lekarstvaDataGridView
            // 
            this.lekarstvaDataGridView.AutoGenerateColumns = false;
            this.lekarstvaDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.lekarstvaDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn8,
            this.dataGridViewTextBoxColumn9});
            this.lekarstvaDataGridView.DataSource = this.lekarstvaBindingSource;
            this.lekarstvaDataGridView.Location = new System.Drawing.Point(0, 176);
            this.lekarstvaDataGridView.Name = "lekarstvaDataGridView";
            this.lekarstvaDataGridView.Size = new System.Drawing.Size(942, 297);
            this.lekarstvaDataGridView.TabIndex = 1;
            // 
            // lekarstvaBindingSource
            // 
            this.lekarstvaBindingSource.DataMember = "Lekarstva";
            this.lekarstvaBindingSource.DataSource = this.database1DataSet;
            // 
            // database1DataSet
            // 
            this.database1DataSet.DataSetName = "Database1DataSet";
            this.database1DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "Id_lekarstva";
            this.dataGridViewTextBoxColumn1.HeaderText = "Id_lekarstva";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Name";
            this.dataGridViewTextBoxColumn2.HeaderText = "Name";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Kod";
            this.dataGridViewTextBoxColumn3.HeaderText = "Kod";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "Forma";
            this.dataGridViewTextBoxColumn4.HeaderText = "Forma";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "Dozirovka";
            this.dataGridViewTextBoxColumn5.HeaderText = "Dozirovka";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "Proizvoditel";
            this.dataGridViewTextBoxColumn6.HeaderText = "Proizvoditel";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "Srok_godnosti";
            this.dataGridViewTextBoxColumn7.HeaderText = "Srok_godnosti";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.DataPropertyName = "Uslovia_hranenia";
            this.dataGridViewTextBoxColumn8.HeaderText = "Uslovia_hranenia";
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.DataPropertyName = "Cena";
            this.dataGridViewTextBoxColumn9.HeaderText = "Cena";
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            // 
            // lekarstvaTableAdapter
            // 
            this.lekarstvaTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.LekarstvaTableAdapter = this.lekarstvaTableAdapter;
            this.tableAdapterManager.PostavshikTableAdapter = null;
            this.tableAdapterManager.ProdagiTableAdapter = null;
            this.tableAdapterManager.ScladTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = Apteka1.Database1DataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Положение";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 23);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Текущее положение";
            // 
            // id_lekarstvaLabel
            // 
            id_lekarstvaLabel.AutoSize = true;
            id_lekarstvaLabel.Location = new System.Drawing.Point(233, 103);
            id_lekarstvaLabel.Name = "id_lekarstvaLabel";
            id_lekarstvaLabel.Size = new System.Drawing.Size(65, 13);
            id_lekarstvaLabel.TabIndex = 2;
            id_lekarstvaLabel.Text = "Id lekarstva:";
            // 
            // id_lekarstvaTextBox
            // 
            this.id_lekarstvaTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.lekarstvaBindingSource, "Id_lekarstva", true));
            this.id_lekarstvaTextBox.Location = new System.Drawing.Point(328, 100);
            this.id_lekarstvaTextBox.Name = "id_lekarstvaTextBox";
            this.id_lekarstvaTextBox.Size = new System.Drawing.Size(100, 20);
            this.id_lekarstvaTextBox.TabIndex = 3;
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Location = new System.Drawing.Point(233, 129);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new System.Drawing.Size(38, 13);
            nameLabel.TabIndex = 4;
            nameLabel.Text = "Name:";
            // 
            // nameTextBox
            // 
            this.nameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.lekarstvaBindingSource, "Name", true));
            this.nameTextBox.Location = new System.Drawing.Point(328, 126);
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.Size = new System.Drawing.Size(100, 20);
            this.nameTextBox.TabIndex = 5;
            // 
            // kodLabel
            // 
            kodLabel.AutoSize = true;
            kodLabel.Location = new System.Drawing.Point(233, 155);
            kodLabel.Name = "kodLabel";
            kodLabel.Size = new System.Drawing.Size(29, 13);
            kodLabel.TabIndex = 6;
            kodLabel.Text = "Kod:";
            // 
            // kodTextBox
            // 
            this.kodTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.lekarstvaBindingSource, "Kod", true));
            this.kodTextBox.Location = new System.Drawing.Point(328, 152);
            this.kodTextBox.Name = "kodTextBox";
            this.kodTextBox.Size = new System.Drawing.Size(100, 20);
            this.kodTextBox.TabIndex = 7;
            // 
            // formaLabel
            // 
            formaLabel.AutoSize = true;
            formaLabel.Location = new System.Drawing.Point(233, 181);
            formaLabel.Name = "formaLabel";
            formaLabel.Size = new System.Drawing.Size(39, 13);
            formaLabel.TabIndex = 8;
            formaLabel.Text = "Forma:";
            // 
            // formaTextBox
            // 
            this.formaTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.lekarstvaBindingSource, "Forma", true));
            this.formaTextBox.Location = new System.Drawing.Point(328, 178);
            this.formaTextBox.Name = "formaTextBox";
            this.formaTextBox.Size = new System.Drawing.Size(100, 20);
            this.formaTextBox.TabIndex = 9;
            // 
            // dozirovkaLabel
            // 
            dozirovkaLabel.AutoSize = true;
            dozirovkaLabel.Location = new System.Drawing.Point(233, 207);
            dozirovkaLabel.Name = "dozirovkaLabel";
            dozirovkaLabel.Size = new System.Drawing.Size(58, 13);
            dozirovkaLabel.TabIndex = 10;
            dozirovkaLabel.Text = "Dozirovka:";
            // 
            // dozirovkaTextBox
            // 
            this.dozirovkaTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.lekarstvaBindingSource, "Dozirovka", true));
            this.dozirovkaTextBox.Location = new System.Drawing.Point(328, 204);
            this.dozirovkaTextBox.Name = "dozirovkaTextBox";
            this.dozirovkaTextBox.Size = new System.Drawing.Size(100, 20);
            this.dozirovkaTextBox.TabIndex = 11;
            // 
            // proizvoditelLabel
            // 
            proizvoditelLabel.AutoSize = true;
            proizvoditelLabel.Location = new System.Drawing.Point(233, 233);
            proizvoditelLabel.Name = "proizvoditelLabel";
            proizvoditelLabel.Size = new System.Drawing.Size(64, 13);
            proizvoditelLabel.TabIndex = 12;
            proizvoditelLabel.Text = "Proizvoditel:";
            // 
            // proizvoditelTextBox
            // 
            this.proizvoditelTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.lekarstvaBindingSource, "Proizvoditel", true));
            this.proizvoditelTextBox.Location = new System.Drawing.Point(328, 230);
            this.proizvoditelTextBox.Name = "proizvoditelTextBox";
            this.proizvoditelTextBox.Size = new System.Drawing.Size(100, 20);
            this.proizvoditelTextBox.TabIndex = 13;
            // 
            // srok_godnostiLabel
            // 
            srok_godnostiLabel.AutoSize = true;
            srok_godnostiLabel.Location = new System.Drawing.Point(233, 259);
            srok_godnostiLabel.Name = "srok_godnostiLabel";
            srok_godnostiLabel.Size = new System.Drawing.Size(75, 13);
            srok_godnostiLabel.TabIndex = 14;
            srok_godnostiLabel.Text = "Srok godnosti:";
            // 
            // srok_godnostiTextBox
            // 
            this.srok_godnostiTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.lekarstvaBindingSource, "Srok_godnosti", true));
            this.srok_godnostiTextBox.Location = new System.Drawing.Point(328, 256);
            this.srok_godnostiTextBox.Name = "srok_godnostiTextBox";
            this.srok_godnostiTextBox.Size = new System.Drawing.Size(100, 20);
            this.srok_godnostiTextBox.TabIndex = 15;
            // 
            // uslovia_hraneniaLabel
            // 
            uslovia_hraneniaLabel.AutoSize = true;
            uslovia_hraneniaLabel.Location = new System.Drawing.Point(233, 285);
            uslovia_hraneniaLabel.Name = "uslovia_hraneniaLabel";
            uslovia_hraneniaLabel.Size = new System.Drawing.Size(89, 13);
            uslovia_hraneniaLabel.TabIndex = 16;
            uslovia_hraneniaLabel.Text = "Uslovia hranenia:";
            // 
            // uslovia_hraneniaTextBox
            // 
            this.uslovia_hraneniaTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.lekarstvaBindingSource, "Uslovia_hranenia", true));
            this.uslovia_hraneniaTextBox.Location = new System.Drawing.Point(328, 282);
            this.uslovia_hraneniaTextBox.Name = "uslovia_hraneniaTextBox";
            this.uslovia_hraneniaTextBox.Size = new System.Drawing.Size(100, 20);
            this.uslovia_hraneniaTextBox.TabIndex = 17;
            // 
            // cenaLabel
            // 
            cenaLabel.AutoSize = true;
            cenaLabel.Location = new System.Drawing.Point(233, 311);
            cenaLabel.Name = "cenaLabel";
            cenaLabel.Size = new System.Drawing.Size(35, 13);
            cenaLabel.TabIndex = 18;
            cenaLabel.Text = "Cena:";
            // 
            // cenaTextBox
            // 
            this.cenaTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.lekarstvaBindingSource, "Cena", true));
            this.cenaTextBox.Location = new System.Drawing.Point(328, 308);
            this.cenaTextBox.Name = "cenaTextBox";
            this.cenaTextBox.Size = new System.Drawing.Size(100, 20);
            this.cenaTextBox.TabIndex = 19;
            // 
            // fillBy1ToolStrip
            // 
            this.fillBy1ToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fillBy1ToolStripButton});
            this.fillBy1ToolStrip.Location = new System.Drawing.Point(0, 0);
            this.fillBy1ToolStrip.Name = "fillBy1ToolStrip";
            this.fillBy1ToolStrip.Size = new System.Drawing.Size(111, 25);
            this.fillBy1ToolStrip.TabIndex = 20;
            this.fillBy1ToolStrip.Text = "fillBy1ToolStrip";
            // 
            // fillBy1ToolStripButton
            // 
            this.fillBy1ToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.fillBy1ToolStripButton.Name = "fillBy1ToolStripButton";
            this.fillBy1ToolStripButton.Size = new System.Drawing.Size(45, 22);
            this.fillBy1ToolStripButton.Text = "FillBy1";
            this.fillBy1ToolStripButton.Click += new System.EventHandler(this.fillBy1ToolStripButton_Click);
            // 
            // Lekarstva
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(962, 493);
            this.Controls.Add(this.fillBy1ToolStrip);
            this.Controls.Add(id_lekarstvaLabel);
            this.Controls.Add(this.id_lekarstvaTextBox);
            this.Controls.Add(nameLabel);
            this.Controls.Add(this.nameTextBox);
            this.Controls.Add(kodLabel);
            this.Controls.Add(this.kodTextBox);
            this.Controls.Add(formaLabel);
            this.Controls.Add(this.formaTextBox);
            this.Controls.Add(dozirovkaLabel);
            this.Controls.Add(this.dozirovkaTextBox);
            this.Controls.Add(proizvoditelLabel);
            this.Controls.Add(this.proizvoditelTextBox);
            this.Controls.Add(srok_godnostiLabel);
            this.Controls.Add(this.srok_godnostiTextBox);
            this.Controls.Add(uslovia_hraneniaLabel);
            this.Controls.Add(this.uslovia_hraneniaTextBox);
            this.Controls.Add(cenaLabel);
            this.Controls.Add(this.cenaTextBox);
            this.Controls.Add(this.lekarstvaDataGridView);
            this.Controls.Add(this.lekarstvaBindingNavigator);
            this.Name = "Lekarstva";
            this.Text = "Lekarstva";
            this.Load += new System.EventHandler(this.Lekarstva_Load);
            ((System.ComponentModel.ISupportInitialize)(this.lekarstvaBindingNavigator)).EndInit();
            this.lekarstvaBindingNavigator.ResumeLayout(false);
            this.lekarstvaBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lekarstvaDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lekarstvaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.database1DataSet)).EndInit();
            this.fillBy1ToolStrip.ResumeLayout(false);
            this.fillBy1ToolStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Database1DataSet database1DataSet;
        private System.Windows.Forms.BindingSource lekarstvaBindingSource;
        private System.Windows.Forms.BindingNavigator lekarstvaBindingNavigator;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton lekarstvaBindingNavigatorSaveItem;
        private System.Windows.Forms.DataGridView lekarstvaDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private Database1DataSetTableAdapters.LekarstvaTableAdapter lekarstvaTableAdapter;
        private Database1DataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.TextBox id_lekarstvaTextBox;
        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.TextBox kodTextBox;
        private System.Windows.Forms.TextBox formaTextBox;
        private System.Windows.Forms.TextBox dozirovkaTextBox;
        private System.Windows.Forms.TextBox proizvoditelTextBox;
        private System.Windows.Forms.TextBox srok_godnostiTextBox;
        private System.Windows.Forms.TextBox uslovia_hraneniaTextBox;
        private System.Windows.Forms.TextBox cenaTextBox;
        private System.Windows.Forms.ToolStrip fillBy1ToolStrip;
        private System.Windows.Forms.ToolStripButton fillBy1ToolStripButton;
    }
}