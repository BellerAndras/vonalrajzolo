using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VonalSzerk
{
    public partial class Form1 : Form
    {
        bool zooming = false;
        bool panning = false;
        bool showDots = true;
        bool showpboxCursor = false;
       
        List<Point> PointList = new List<Point>();
        List<Point> GridPointList = new List<Point>();
        List<Vonal> LineList = new List<Vonal>();
        List <Point> HalfPointList = new List<Point>();
        

        double zoomsum = 1;
        double zoom = 1.1;
        int pullRadius = 16;
        int pointRadius = 2;
        Point chosenPoint = new Point(3, 3);
        public Graphics g;
        public MouseEventArgs d;
        Pen p = new Pen(Color.Black, 4);
        Pen p2 = new Pen(Color.Blue, 10);
        Pen p3 = new Pen(Color.Green, 3);
        Pen p4 = new Pen(Color.Lime, 1);
        Pen p5 = new Pen(Color.Purple, 3);
        Pen p6 = new Pen(Color.DarkCyan, 3);
        Brush b = new SolidBrush(Color.Blue);
        Brush b2 = new SolidBrush(Color.Red);

        public string intro = "left click: set line's first/last point.\nright click: cancel line\nmiddle mouse button: pan\nbackslash: delete newest line.\ndel: delete all lines.\nf1: toggle grid.\nf2: toggle visible points.\nf3: toggle grid latch.\nf4: toggle horizontal/vertical latch.\nf5: toggle latch.\nf6: save picturebox's contents.\nf7:show this messagebox again.\nuse the two textboxes to draw a line with its length(left) and angle in degrees relative to the positive x axis(right). press enter to confirm. warning: no try/catch-entering wrong format will shut the program down.";
        public bool creatingLine = false;
        public bool hvlatching = true;
        public bool latchingbool = true;
        public bool gridlines = false;
        public Point sPoint = new Point();
        public Point ePoint = new Point();
        public Point vLineEnd = new Point();
        public Point latchPoint = new Point();
        public bool gridlatch = false;
        public bool newgridline = true;
        public int gridfreq = 40;
        

        bool hlatching = false;
        bool vlatching = false;

        
        
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
            WindowState = FormWindowState.Maximized;
            pictureBox1.Size = new Size(1200, 600);
            pictureBox1.Location = new Point(100,150);
            textBox1.Font = new Font("Calibri",20,FontStyle.Regular);
            textBox2.Font = new Font("Calibri", 20, FontStyle.Regular);
            MessageBox.Show(intro);
            this.MouseWheel += Zoom;
           

        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            g = e.Graphics;
            if (showpboxCursor)
            {
                g.DrawLine(p5, chosenPoint.X, chosenPoint.Y, chosenPoint.X + 12, chosenPoint.Y);
                g.DrawLine(p5, chosenPoint.X, chosenPoint.Y, chosenPoint.X - 12, chosenPoint.Y);
                g.DrawLine(p5, chosenPoint.X, chosenPoint.Y, chosenPoint.X, chosenPoint.Y + 12);
                g.DrawLine(p5, chosenPoint.X, chosenPoint.Y, chosenPoint.X, chosenPoint.Y - 12);
            }
            drawAll(g, p, p2, p3, this);
            
        }
        private void drawAll(Graphics g, Pen p, Pen p2, Pen p3, object sender)
        {
           
            if (hvlatching)
            {
                if (hlatching)
                {
                    g.FillEllipse(b, 50, 30, 30, 30);
                    g.DrawString("VL", new Font("Calibri", 15, FontStyle.Bold), b2, 52, 32);
                }
                if (vlatching)
                {
                    g.FillEllipse(b2, 10, 30, 30, 30);
                    g.DrawString("HL", new Font("Calibri", 15, FontStyle.Bold), b, 12, 32);
                }
            }
            
            
           if (creatingLine)
           {
           g.DrawLine(p, sPoint, new Point(vLineEnd.X, vLineEnd.Y));
           }
            
           foreach (Vonal l in LineList)
           {
                /*if (zooming)
                {
                    g.DrawLine(p, Convert.ToInt32(l.spoint.X*zoom), Convert.ToInt32(l.spoint.Y*zoom), Convert.ToInt32(l.epoint.X*zoom), Convert.ToInt32(l.epoint.Y*zoom));
                }
                else*/
                {
                    g.DrawLine(p, l.spoint, l.epoint);
                }
           }
            
            if (showDots)
            {
                foreach (Point pont in PointList)
                {
                  
                        g.DrawEllipse(p2, pont.X - pointRadius, pont.Y - pointRadius, pointRadius * 2, pointRadius * 2);
                    
                }
                foreach (Point pont in HalfPointList)
                {

                    g.DrawEllipse(p2, pont.X - pointRadius, pont.Y - pointRadius, pointRadius * 2, pointRadius * 2);

                }
            }
            if (gridlatch == false && latchingbool)
            {
                foreach (Point k in PointList)
                {
                    if (latching(pullRadius, k, latchPoint))
                    {
         
                            g.DrawEllipse(p3, k.X - pullRadius, k.Y - pullRadius, pullRadius * 2, pullRadius * 2);
                        
                    }
                }
                foreach (Point t in HalfPointList)
                {
                    if (latching(pullRadius, t, latchPoint))
                    {

                        g.DrawEllipse(p3, t.X - pullRadius, t.Y - pullRadius, pullRadius * 2, pullRadius * 2);

                    }
                }
            }
            if (gridlines)
            {
                for (int i = 0; i < pictureBox1.Width; i += gridfreq)
                {
                    g.DrawLine(p4, i, 0, i, pictureBox1.Height);
                    g.DrawLine(p4, 0, i, pictureBox1.Width,i);
                    if (gridlatch)
                    {
                        for (int j = 0; j < pictureBox1.Width; j += gridfreq)
                        {
                            GridPointList.Add(new Point(j, i));
                        }
                    }
                }
                if(gridlatch)
                {
                    foreach (Point k in GridPointList)
                    {
                        if (latching(pullRadius, k, latchPoint))
                        {
                            g.DrawEllipse(p6, k.X - pullRadius / 2, k.Y - pullRadius / 2, pullRadius, pullRadius);
                        }
                    }
                }    
                
            }

        }

        

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            
            if (e.KeyCode == Keys.Delete)
            {
                LineList.Clear();
                PointList.Clear();
                HalfPointList.Clear();
                creatingLine = false;
                pictureBox1.Refresh();
            }
            else if (e.KeyCode == Keys.Back)
            {
                if (LineList.Count > 0)
                {
                    LineList.Remove(LineList[LineList.Count - 1]);
                    PointList.RemoveRange(PointList.Count - 2, 2);
                    HalfPointList.Remove(HalfPointList[HalfPointList.Count-1]);
                }
                creatingLine = false;
                pictureBox1.Refresh();
            }
            else if (e.KeyCode == Keys.F1)
            {
                switch (gridlines)
                {
                    case true:
                        gridlines = false;
                        break;
                    case false:
                        gridlines = true;
                        break;
                }
                pictureBox1.Refresh();
            }
            else if (e.KeyCode == Keys.F2)
            {
                switch (showDots)
                {
                    case true:
                        showDots = false;
                        break;
                    case false:
                        showDots = true;
                        break;
                }
                pictureBox1.Refresh();
            }
            else if (e.KeyCode == Keys.F3)
            {
                switch (gridlatch)
                {
                    case true:
                        gridlatch = false;
                        break;
                    case false:
                        gridlatch = true;
                        break;
                }
              pictureBox1.Refresh();
            }
            else if (e.KeyCode == Keys.F4)
            {
                switch (hvlatching)
                {
                    case true:
                        hvlatching = false;
                        hlatching = false;
                        vlatching = false;
                        break;
                    case false:
                        hvlatching = true;
                        hlatching = false;
                        vlatching = false;
                        break;
                }
                pictureBox1.Refresh();
            }
            else if (e.KeyCode == Keys.F5)
            {
                switch (latchingbool)
                {
                    case true:
                        latchingbool = false;
                        break;
                    case false:
                        latchingbool = true;
                        break;
                }
                pictureBox1.Refresh();
            }
            else if (e.KeyCode == Keys.F6)
            {
                Bitmap bitmap1 = new Bitmap(pictureBox1.Width, pictureBox1.Height);
                using (Graphics g = Graphics.FromImage(bitmap1))
                {
                    pictureBox1.DrawToBitmap(bitmap1, new Rectangle(0, 0, pictureBox1.Width, pictureBox1.Height));
                }
                saveFileDialog1.Filter = "PNG file (*.png)|*.png|All files (*.*)|*.*";
                saveFileDialog1.Title = "Save File";
                saveFileDialog1.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

                DialogResult result = saveFileDialog1.ShowDialog();

                if (result == DialogResult.OK)
                {
                    string filename = saveFileDialog1.FileName;
                    try
                    {
                        string fileName = saveFileDialog1.FileName;
                        bitmap1.Save(fileName, System.Drawing.Imaging.ImageFormat.Png);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("An error occurred while saving the bitmap: " + ex.Message);
                    }
                    bitmap1.Dispose();
                }
            }
            else if (e.KeyCode == Keys.F7)
            {
                MessageBox.Show(intro);
            }
            
            else if (e.KeyCode == Keys.Enter && textBox1.Text != "" && textBox2.Text != "")
            {
                int eX = 0;
                int eY = 0;
                int leng = Convert.ToInt32((textBox1.Text));
                int deg = Convert.ToInt32((textBox2.Text));
                double degrad = Convert.ToDouble((deg * Math.PI / 180));
                eX = Convert.ToInt32(sPoint.X + leng * Math.Cos(degrad));
                eY = Convert.ToInt32(sPoint.Y - leng * Math.Sin(degrad));
                lineCreate(new Point(eX, eY));
                textBox1.Text = "";
                textBox2.Text = "";
            }
            
            
            
        }
        
        private bool latching(int radius, Point p1, Point p2)
        {
            return (Math.Sqrt(Math.Pow(p1.X - p2.X, 2) + Math.Pow(p1.Y - p2.Y, 2)) < radius);
        }
        private bool latchhv(int length, int p1p, int p2p)
        {
            return (Math.Abs(p1p - p2p) < length);
        }
        


        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {

            if (e.Button == MouseButtons.Left)
            {

                lineCreate(e.Location);
            }

            else if (e.Button == MouseButtons.Right)
            {
                creatingLine = false;
                newgridline = true;
                pictureBox1.Refresh();

            }
            else if (e.Button == MouseButtons.Middle)
            {
                panning = true;
            }
            

        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if(zooming)
            {
                zooming = false;
            }
            if (panning)
            {
                for (int i = 0; i < PointList.Count; i++)
                {
                    PointList[i] = new Point(PointList[i].X - (chosenPoint.X - e.X), PointList[i].Y);
                }
                for (int i = 0; i < LineList.Count; i++)
                {
                    LineList[i].spoint = new Point(LineList[i].spoint.X + (e.X - chosenPoint.X), LineList[i].spoint.Y);
                    LineList[i].epoint = new Point(LineList[i].epoint.X + (e.X - chosenPoint.X), LineList[i].epoint.Y);
                }
                for(int i = 0;i<HalfPointList.Count; i++)
                {
                    HalfPointList[i] = new Point(HalfPointList[i].X - (chosenPoint.X - e.X), HalfPointList[i].Y);
                }

                for (int i = 0; i < PointList.Count; i++)
                {
                    PointList[i] = new Point(PointList[i].X, PointList[i].Y + (e.Y - chosenPoint.Y));
                }
                for (int i = 0; i < LineList.Count; i++)
                {
                    LineList[i].spoint = new Point(LineList[i].spoint.X, LineList[i].spoint.Y + (e.Y - chosenPoint.Y));
                    LineList[i].epoint = new Point(LineList[i].epoint.X, LineList[i].epoint.Y + (e.Y - chosenPoint.Y));
                }
                for (int i = 0; i < HalfPointList.Count; i++)
                {
                    HalfPointList[i] = new Point(HalfPointList[i].X, HalfPointList[i].Y + (e.Y - chosenPoint.Y));
                }

            }
            pictureBox1.Refresh();
            chosenPoint = new Point(e.X, e.Y);
            vLineEnd = new Point(e.X, e.Y);
            latchPoint = e.Location;
            if (hvlatching)
            {
                if (latchhv(pullRadius, sPoint.X, e.X))
                {
                    hlatching = true;
                }
                if (latchhv(pullRadius, sPoint.Y, e.Y))
                {
                    vlatching = true;
                }
                if (latchhv(pullRadius, sPoint.X, e.X) == false)
                {
                    hlatching = false;
                }
                if (latchhv(pullRadius, sPoint.Y, e.Y) == false)
                {
                    vlatching = false;
                }
            }
            
        }

        private void pictureBox1_MouseEnter(object sender, EventArgs e)
        {
            Cursor.Hide();
            showpboxCursor = true;
            pictureBox1.Refresh();
        }

        private void pictureBox1_MouseLeave(object sender, EventArgs e)
        {
            Cursor.Show();
            showpboxCursor = false;
            pictureBox1.Refresh();
        }
        private void lineCreate(Point k)
        {
            
            if (creatingLine)
            {

                ePoint = new Point(k.X, k.Y);

                if (hvlatching)
                {
                    if (latchhv(pullRadius, sPoint.X, k.X))
                    {
                        ePoint = new Point(sPoint.X, k.Y);
                    }
                    else if (latchhv(pullRadius, sPoint.Y, k.Y))
                    {
                        ePoint = new Point(k.X, sPoint.Y);
                    }
                }
                if(gridlatch)
                {
                    if(newgridline)
                    {
                        newgridline = false;
                    }
                    foreach (Point p in GridPointList)
                    {
                        if (latching(pullRadius/2, p, new Point(k.X, k.Y)))
                        {
                            ePoint = new Point(p.X, p.Y);
                            break;
                        }
                    }

                }
                else if (gridlatch == false && latchingbool)
                {
                    foreach (Point p in PointList)
                    {
                        if (latching(pullRadius, p, new Point(k.X, k.Y)))
                        {
                            ePoint = new Point(p.X, p.Y);
                            break;
                        }
                    }
                    foreach (Point pk in HalfPointList)
                    {
                        if (latching(pullRadius, pk, new Point(k.X, k.Y)))
                        {
                            ePoint = new Point(pk.X, pk.Y);
                            break;
                        }
                    }
                }
                
                
                    Vonal Line = new Vonal(sPoint, ePoint);
                    LineList.Add(Line);
                    PointList.Add(Line.spoint);
                    PointList.Add(Line.epoint);
                    HalfPointList.Add(Line.halfpoint);
                    sPoint = ePoint;
                 
                    pictureBox1.Refresh();
                
            }
            else
            {
                sPoint = new Point(k.X, k.Y);
                if (gridlatch && newgridline)
                {
                        foreach (Point p in GridPointList)
                        {
                            if (latching(pullRadius/2, p, new Point(k.X, k.Y)))
                            {
                            
                            sPoint = new Point(p.X, p.Y);
                            break;
                            }
                        }
                    
                }
                else if (gridlatch == false && latchingbool)
                {
                    foreach (Point p in PointList)
                    {
                        if (latching(pullRadius, p, new Point(k.X, k.Y)))
                        {
                            sPoint = new Point(p.X, p.Y);
                            break;
                        }
                    }
                    foreach (Point pk in HalfPointList)
                    {
                        if (latching(pullRadius, pk, new Point(k.X, k.Y)))
                        {
                            sPoint = new Point(pk.X, pk.Y);
                            break;
                        }
                    }
                }
                creatingLine = true;
            }
        }
        
       
        class Vonal
        {
            public Point spoint;
            public Point epoint;
            public Point halfpoint;
            public Vonal(Point spoint, Point vpont)
            {
                this.spoint = spoint;
                this.epoint = vpont;
                halfpoint = new Point(spoint.X + (epoint.X - spoint.X) / 2, spoint.Y + (epoint.Y - spoint.Y) / 2);
            }
            public Vonal(Point spoint)
            {
                this.spoint = spoint;
            }
            
        }

        private void saveFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                panning = false;
            }
        }
        private void Zoom(object sender, MouseEventArgs e)
        {
            zooming = true;
           
            if (e.Delta > 0) 
            {
                zoomsum *= 1.1;

                for (int i = 0; i < PointList.Count; i++)
                {
                    PointList[i] = new Point(Convert.ToInt32(PointList[i].X * zoom), Convert.ToInt32(PointList[i].Y * zoom));
                }
                for (int i = 0; i < LineList.Count; i++)
                {
                    LineList[i].spoint = new Point(Convert.ToInt32(LineList[i].spoint.X * zoom), Convert.ToInt32(LineList[i].spoint.Y * zoom));
                    LineList[i].epoint = new Point(Convert.ToInt32(LineList[i].epoint.X * zoom), Convert.ToInt32(LineList[i].epoint.Y * zoom));
                    LineList[i].halfpoint = new Point(LineList[i].spoint.X + (LineList[i].epoint.X - LineList[i].spoint.X) / 2, LineList[i].spoint.Y + (LineList[i].epoint.Y - LineList[i].spoint.Y) / 2);

                }
                for(int i = 0; i < HalfPointList.Count;i++)
                {
                    HalfPointList[i] = LineList[i].halfpoint;
                }
            }
            else
            {
                zoomsum /= 1.1;
                
                for (int i = 0; i < PointList.Count; i++)
                {
                    PointList[i] = new Point(Convert.ToInt32(PointList[i].X / zoom), Convert.ToInt32(PointList[i].Y / zoom));
                }
                for (int i = 0; i < LineList.Count; i++)
                {
                    LineList[i].spoint = new Point(Convert.ToInt32(LineList[i].spoint.X / zoom), Convert.ToInt32(LineList[i].spoint.Y / zoom));
                    LineList[i].epoint = new Point(Convert.ToInt32(LineList[i].epoint.X / zoom), Convert.ToInt32(LineList[i].epoint.Y / zoom));
                    LineList[i].halfpoint = new Point(LineList[i].spoint.X + (LineList[i].epoint.X - LineList[i].spoint.X) / 2, LineList[i].spoint.Y + (LineList[i].epoint.Y - LineList[i].spoint.Y) / 2);
                }
                for (int i = 0; i < HalfPointList.Count; i++)
                {
                    HalfPointList[i] = LineList[i].halfpoint;
                }
            }
            
            
            lbl1.Text = $"Zoom = {zoomsum}";
            
        }
    }
}
