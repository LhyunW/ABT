using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
//using System.Runtime.InteropServices.WindowsRuntime;
//using MinTech.Device.ZIM; //pse


namespace ABT
{
    public partial class ucNyquistPlot : UserControl
    {
        // ---------------------------------------------------
        // Properties
        // ---------------------------------------------------
        #region

        private bool pZoomingEnable = true;
        [Category("MinTech Attributes")]
        public bool mtZoomingEnable
        {
            get { return pZoomingEnable; }
            set
            {
                pZoomingEnable = value;
            }
        }


        private Color pBackcolor = Color.Transparent;
        [Category("MinTech Attributes")]
        public Color mtGraphBackgroundColor
        {
            get { return pBackcolor; }
            set
            {
                pBackcolor = value;
                this.Invalidate();
            }
        }

        private double maxfreq = 4000.0; //pse
        [Category("MinTech Attributes")]
        public double mtMaxFrequency
        {
            get { return maxfreq; }
            set
            {
                maxfreq = value;
            }
        }

        public struct mtCoordValues
        {
           public double minX;
            public double maxX;            

            public mtCoordValues(double pminX, double pmaxX)
            {
                minX = pminX;
                maxX = pmaxX;
            }
        }
        
        private bool m_enableAutoScaling = true;
        [Category("MinTech Attributes")]
        public bool mtEnableAutoScaling
        {
            get { return m_enableAutoScaling; }
            set
            {
                m_enableAutoScaling = value;
                this.Invalidate();
            }
        }

        #endregion

        // ------------------------------------------------
        int wmargin = 10; //30;
        int hmargin = 10; //30;

        float coordx = 30; //80; // 30;
        float coordy = 30;
        float coordw = 100;
        float coordh = 100;

        int xcoordcount = 12;
        int ycoordcount = 12;

        double xtick = 1;
        double ytick = 1;

        float[] xtick_coord; // = new float[12];
        float[] ytick_coord; // = new float[12];
        // --------------------------------------------------

        public mtCoordValues m_coords = new mtCoordValues(0, 0.06);

        // ---------------------------------------------
        // Original
        // ---------------------------------------------
        private double minZimpeX = 0.0;        
        private double maxZimpeX = 0.0;
        private double minZimpeY = 0.0;
        private double maxZimpeY = 0.0;

        private double minCoordX = 0.0;
        private double maxCoordX = 0.0;
        private double minCoordY = 0.0;
        private double maxCoordY = 0.0;

        private double CoordSub = 0.005;

        private double centerx = 0.0;
        private double centery = 0.0;

        // ---------------------------------------------
        // backup
        // ---------------------------------------------
        private double minZimpeX_bak = 0.0;
        private double maxZimpeX_bak = 0.0;
        //private double minZimpeY_bak = 0.0;
        //private double maxZimpeY_bak = 0.0;

        private double minCoordX_bak = 0.0;
        private double maxCoordX_bak = 0.0;
        private double minCoordY_bak = 0.0;
        private double maxCoordY_bak = 0.0;

        private double CoordSub_bak = 0.005;


        public struct StruNyquist
        {
            public double ZimpeX;   // Z'
            public double ZimpeY;   // Z''

            public StruNyquist(double z1, double z2)
            {
                ZimpeX = z1;
                ZimpeY = z2;
            }
        }

        public struct StruPaths
        {
            public GraphicsPath sPath;
            public double xvalue;
            public double yvalue;
            public float xcoord;
            public float ycoord;

            public StruPaths(GraphicsPath psPath, double pxvalue, double pyvalue , float pxcoord, float pycoord)
            {
                sPath = psPath;
                xvalue = pxvalue;
                yvalue = pyvalue;
                xcoord = pxcoord;
                ycoord = pycoord;
            }
            public void Reset()
            {
                sPath = new GraphicsPath();
                xvalue = 0.0;
                yvalue = 0.0;
                xcoord = 0.0f;
                ycoord = 0.0f;
            }
        }

        private const int MAX_Graph = 50;
        public Color[] GraphLineColor = new Color[MAX_Graph];

        private int mtActiveGraphIndex = 0;
        public int MtActiveGraphIndex
        {
            get { return mtActiveGraphIndex; }
            set
            {
                mtActiveGraphIndex = value;
                for (int i = 0; i < MAX_Graph; i++)
                {
                    GraphLineColor[i] = Color.Gray;
                }
                GraphLineColor[mtActiveGraphIndex] = Color.Blue;                
            }
        }
        //pse--------------------------------------start
        private int mtActivePointIndex = 0;
        public int MtActivePointIndex
        {
            get { return mtActivePointIndex; }
            set { mtActivePointIndex = value; }
        }
        //pse----------------------------------------end

        //private BindingList<DisplayZItem> shiftList = new BindingList<DisplayZItem>();
        private List<StruNyquist>[] NyquistList = new List<StruNyquist>[MAX_Graph];
        private List<StruNyquist> ShiftNyquist = new List<StruNyquist>();  //pse
        public List<PointF>[] sPointXY = new List<PointF>[MAX_Graph];
        public List<PointF> shiftPointXY = new List<PointF>(); //pse


        private List<StruPaths> sPathList = new List<StruPaths>();
        public StruPaths sPathXY;

        // --------------------------------------------------
        // Added declaration for Panning, Zoom in, Zoom out
        // --------------------------------------------------
        private float mx_start = 0.0f, mx_end = 0.0f;
        private float my_start = 0.0f, my_end = 0.0f;

        private bool mouse_paning = false;

        private PointF mouse_point = new PointF(0.0f, 0.0f);

        private float pxlX = 1.0f;
        private float pxlY = 1.0f;

        public float ZoomingFactor = 0.03f; // 5% 씩 변화시킴.

        // ----------------------------------------------
        // Point의 X, Y 계측값 저장
        // ----------------------------------------------
        private bool PointVisible = false;
        StruPaths PointedVal = new StruPaths();


        public ucNyquistPlot()
        {
            InitializeComponent();

            // ------------------------------------------------------
            // DoubleBuffer
            // ------------------------------------------------------
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            ResetValues();

            for (int i = 0; i < MAX_Graph; i++)
            {
                NyquistList[i] = new List<StruNyquist>();
                sPointXY[i] = new List<PointF>();   
                sPathList.Clear();
                GraphLineColor[i] = Color.Gray; 
            }
            sPathXY = new StruPaths();
            sPathXY.Reset();
            sPathList.Clear();

            PointedVal.Reset();


            GraphLineColor[mtActiveGraphIndex] = Color.Blue;

        }

        // ----------------------------------------------------------
        // Manage List
        // ----------------------------------------------------------
        public void ClearLists()
        {
            for (int i = 0; i < MAX_Graph; i++)
            {
                if (NyquistList[i] != null) NyquistList[i].Clear();
                if (sPointXY[i] != null) sPointXY[i].Clear();
                if (sPathList != null) sPathList.Clear();

                GraphLineColor[i] = Color.Gray;
            }
            
            if (shiftPointXY != null) shiftPointXY.Clear(); //pse
            if (ShiftNyquist != null) ShiftNyquist.Clear(); //pse
            if (mtActiveGraphIndex < 0 || mtActiveGraphIndex > MAX_Graph) mtActiveGraphIndex = 0;
            GraphLineColor[mtActiveGraphIndex] = Color.Blue;
            this.Invalidate();
        }

        public void RemoveList(int listindex)
        {
            if (NyquistList[listindex] != null) NyquistList[listindex].Clear();
            if (sPointXY[listindex] != null) sPointXY[listindex].Clear();

            //if (sPathXY[listindex] != null) sPathXY[listindex].Reset();     //aakk
            if (sPathList != null) sPathList.Clear();
            GraphLineColor[listindex] = Color.Gray;
        }

        //public void SetDefaultList(int itypenumber)
        //{
        //    switch (itypenumber)
        //    {
        //        case 1:
        //            // include Type 1
        //            NyquistList[0].Clear();
        //            NyquistList[0].Add(new StruNyquist(0.005712507, 0.0048488920));
        //            NyquistList[0].Add(new StruNyquist(0.005442268, 0.0037556410));
        //            NyquistList[0].Add(new StruNyquist(0.005224501, 0.0024021270));
        //            NyquistList[0].Add(new StruNyquist(0.005185014, 0.0013960400));
        //            NyquistList[0].Add(new StruNyquist(0.005260145, 0.0006727048));
        //            NyquistList[0].Add(new StruNyquist(0.005430348, 0.0001430815));
        //            NyquistList[0].Add(new StruNyquist(0.005633709, -0.0002352004));
        //            NyquistList[0].Add(new StruNyquist(0.005865530, -0.0004872312));
        //            NyquistList[0].Add(new StruNyquist(0.006139541, -0.0006485803));
        //            NyquistList[0].Add(new StruNyquist(0.006424800, -0.0007320193));
        //            NyquistList[0].Add(new StruNyquist(0.006691851, -0.0007485929));
        //            NyquistList[0].Add(new StruNyquist(0.006934940, -0.0006901038));
        //            NyquistList[0].Add(new StruNyquist(0.007130887, -0.0006010255));
        //            NyquistList[0].Add(new StruNyquist(0.007276617, -0.0004983262));
        //            NyquistList[0].Add(new StruNyquist(0.007375697, -0.0003964852));
        //            NyquistList[0].Add(new StruNyquist(0.007435767, -0.0003139753));
        //            NyquistList[0].Add(new StruNyquist(0.007482765, -0.0002558141));
        //            NyquistList[0].Add(new StruNyquist(0.007510132, -0.0002096924));
        //            NyquistList[0].Add(new StruNyquist(0.007539413, -0.0001864918));
        //            NyquistList[0].Add(new StruNyquist(0.007562658, -0.0001817864));
        //            NyquistList[0].Add(new StruNyquist(0.007580012, -0.0001851059));
        //            NyquistList[0].Add(new StruNyquist(0.007603255, -0.0002063245));
        //            NyquistList[0].Add(new StruNyquist(0.007630645, -0.0002559909));
        //            NyquistList[0].Add(new StruNyquist(0.007661221, -0.0003308176));
        //            NyquistList[0].Add(new StruNyquist(0.007704174, -0.0004187794));
        //            NyquistList[0].Add(new StruNyquist(0.007768185, -0.0005547032));
        //            NyquistList[0].Add(new StruNyquist(0.007855596, -0.0007330023));
        //            NyquistList[0].Add(new StruNyquist(0.007982460, -0.0009516612));
        //            NyquistList[0].Add(new StruNyquist(0.008168359, -0.0012334020));
        //            break;

        //        case 2:
        //            NyquistList[0].Clear();

        //            NyquistList[0].Add(new StruNyquist(0.008014656, 0.002908007));
        //            NyquistList[0].Add(new StruNyquist(0.007904209, 0.0021394790));
        //            NyquistList[0].Add(new StruNyquist(0.007924479, 0.0011560550));
        //            NyquistList[0].Add(new StruNyquist(0.008072426, 0.0004464990));
        //            NyquistList[0].Add(new StruNyquist(0.008267322, -0.000053931));
        //            NyquistList[0].Add(new StruNyquist(0.008545098, -0.000387459));
        //            NyquistList[0].Add(new StruNyquist(0.008832812, -0.000595194));
        //            NyquistList[0].Add(new StruNyquist(0.009116540, -0.000707269));
        //            NyquistList[0].Add(new StruNyquist(0.009396606, -0.000717871));
        //            NyquistList[0].Add(new StruNyquist(0.009637715, -0.000662509));
        //            NyquistList[0].Add(new StruNyquist(0.009827241, -0.000578817));
        //            NyquistList[0].Add(new StruNyquist(0.009971920, -0.000480350));
        //            NyquistList[0].Add(new StruNyquist(0.010061351, -0.000380320));
        //            NyquistList[0].Add(new StruNyquist(0.010127510, -0.000305818));
        //            NyquistList[0].Add(new StruNyquist(0.010167600, -0.000251315));
        //            NyquistList[0].Add(new StruNyquist(0.010196349, -0.000214400));
        //            NyquistList[0].Add(new StruNyquist(0.010228064, -0.000196783));
        //            NyquistList[0].Add(new StruNyquist(0.010247735, -0.000189295));
        //            NyquistList[0].Add(new StruNyquist(0.010270374, -0.000203143));
        //            NyquistList[0].Add(new StruNyquist(0.010294444, -0.000227246));
        //            NyquistList[0].Add(new StruNyquist(0.010325225, -0.000272275));
        //            NyquistList[0].Add(new StruNyquist(0.010359668, -0.000334129));
        //            NyquistList[0].Add(new StruNyquist(0.010405521, -0.000426343));
        //            NyquistList[0].Add(new StruNyquist(0.010462292, -0.000556349));
        //            NyquistList[0].Add(new StruNyquist(0.010536724, -0.000732513));
        //            NyquistList[0].Add(new StruNyquist(0.010645133, -0.000970343));
        //            NyquistList[0].Add(new StruNyquist(0.010798774, -0.001281360));
        //            NyquistList[0].Add(new StruNyquist(0.011005782, -0.001683056));
        //            NyquistList[0].Add(new StruNyquist(0.011297626, -0.002205727));
        //            break;

        //        case 3:
        //            NyquistList[0].Clear();

        //            NyquistList[0].Add(new StruNyquist(0.007024268, 0.003306140));
        //            NyquistList[0].Add(new StruNyquist(0.006904636, 0.002442231));
        //            NyquistList[0].Add(new StruNyquist(0.006916430, 0.001329198));
        //            NyquistList[0].Add(new StruNyquist(0.007027144, 0.000538010));
        //            NyquistList[0].Add(new StruNyquist(0.007226548, -0.000024496));
        //            NyquistList[0].Add(new StruNyquist(0.007497138, -0.000448784));
        //            NyquistList[0].Add(new StruNyquist(0.007803394, -0.000751355));
        //            NyquistList[0].Add(new StruNyquist(0.008135031, -0.000969859));
        //            NyquistList[0].Add(new StruNyquist(0.008485048, -0.001089230));
        //            NyquistList[0].Add(new StruNyquist(0.008857322, -0.001158702));
        //            NyquistList[0].Add(new StruNyquist(0.009221748, -0.001171044));
        //            NyquistList[0].Add(new StruNyquist(0.009574663, -0.001121976));
        //            NyquistList[0].Add(new StruNyquist(0.009891193, -0.001015728));
        //            NyquistList[0].Add(new StruNyquist(0.010151843, -0.000874587));
        //            NyquistList[0].Add(new StruNyquist(0.010340780, -0.000723428));
        //            NyquistList[0].Add(new StruNyquist(0.010472283, -0.000592950));
        //            NyquistList[0].Add(new StruNyquist(0.010570695, -0.000492509));
        //            NyquistList[0].Add(new StruNyquist(0.010637952, -0.000426880));
        //            NyquistList[0].Add(new StruNyquist(0.010696055, -0.000394633));
        //            NyquistList[0].Add(new StruNyquist(0.010746514, -0.000387476));
        //            NyquistList[0].Add(new StruNyquist(0.010794102, -0.000413723));
        //            NyquistList[0].Add(new StruNyquist(0.010846412, -0.000474270));
        //            NyquistList[0].Add(new StruNyquist(0.010901434, -0.000576876));
        //            NyquistList[0].Add(new StruNyquist(0.010968972, -0.000733609));
        //            NyquistList[0].Add(new StruNyquist(0.011044895, -0.000962661));
        //            NyquistList[0].Add(new StruNyquist(0.011152490, -0.001288848));
        //            NyquistList[0].Add(new StruNyquist(0.011303489, -0.001747474));
        //            NyquistList[0].Add(new StruNyquist(0.011516349, -0.002372740));
        //            NyquistList[0].Add(new StruNyquist(0.011835865, -0.003234559));
        //            break;
        //    }

        //    //NyquistList[1].Clear();
        //    //NyquistList[1].Add(new StruNyquist(0.01634584, 0.021930190));
        //    //NyquistList[1].Add(new StruNyquist(0.01420244, 0.017489480));
        //    //NyquistList[1].Add(new StruNyquist(0.01234185, 0.011657430));
        //    //NyquistList[1].Add(new StruNyquist(0.01167159, 0.007375093));
        //    //NyquistList[1].Add(new StruNyquist(0.01158801, 0.004286448));
        //    //NyquistList[1].Add(new StruNyquist(0.01182496, 0.002080428));
        //    //NyquistList[1].Add(new StruNyquist(0.01226077, 0.000452312));
        //    //NyquistList[1].Add(new StruNyquist(0.01283171, -0.000756713));
        //    //NyquistList[1].Add(new StruNyquist(0.01353912, -0.001655241));
        //    //NyquistList[1].Add(new StruNyquist(0.01435797, -0.002323266));
        //    //NyquistList[1].Add(new StruNyquist(0.01520216, -0.002778575));
        //    //NyquistList[1].Add(new StruNyquist(0.01600797, -0.003076653));
        //    //NyquistList[1].Add(new StruNyquist(0.01675443, -0.003380247));
        //    //NyquistList[1].Add(new StruNyquist(0.01745680, -0.003792794));
        //    //NyquistList[1].Add(new StruNyquist(0.01821955, -0.004441435));
        //    //NyquistList[1].Add(new StruNyquist(0.01923970, -0.005359699));
        //    //NyquistList[1].Add(new StruNyquist(0.02073892, -0.006443610));
        //    //NyquistList[1].Add(new StruNyquist(0.02289607, -0.007351367));
        //    //NyquistList[1].Add(new StruNyquist(0.02551715, -0.007659128));
        //    //NyquistList[1].Add(new StruNyquist(0.02809066, -0.007150138));
        //    //NyquistList[1].Add(new StruNyquist(0.03015400, -0.006084919));
        //    //NyquistList[1].Add(new StruNyquist(0.03156647, -0.004834582));
        //    //NyquistList[1].Add(new StruNyquist(0.03247343, -0.003766668));
        //    //NyquistList[1].Add(new StruNyquist(0.03303877, -0.002877170));
        //    //NyquistList[1].Add(new StruNyquist(0.03344707, -0.002223649));
        //    //NyquistList[1].Add(new StruNyquist(0.03375022, -0.001715567));
        //    //NyquistList[1].Add(new StruNyquist(0.03395229, -0.001309340));
        //    //NyquistList[1].Add(new StruNyquist(0.03400527, -0.000977223));
        //    //NyquistList[1].Add(new StruNyquist(0.03383030, -0.000800396));


        //    this.Invalidate();
        //}

        // -----------------------------------------------------------
        // Get Min / Max of Z, Theta 
        // -----------------------------------------------------------
        #region MIN MAX
        private void GetMinZImpeX()
        {
            double mv = 100000;
            double sum = 0.0;
            int count = 0;

            for (int mloop = 0; mloop < MAX_Graph; mloop++)
            {
                if (NyquistList[mloop] != null)
                {
                    for (int i = 0; i < NyquistList[mloop].Count; i++)
                    {
                        if (NyquistList[mloop][i].ZimpeX < mv)
                        {
                            mv = NyquistList[mloop][i].ZimpeX;
                        }

                        count++;
                        sum += NyquistList[mloop][i].ZimpeX;
                    }
                }
            }

            minCoordX = 0;
            if (mv < 100000)
            {
                minZimpeX = mv;
            }
            else
            {
                minZimpeX = 0;
            }

            if (count > 0)
            {
                centerx = sum / (double)count;
            }
        }
        private void GetMinZImpeY()
        {
            double mv = 100000;
            double sum = 0.0;
            int count = 0;

            for (int mloop = 0; mloop < MAX_Graph; mloop++)
            {
                if (NyquistList[mloop] != null)
                {
                    for (int i = 0; i < NyquistList[mloop].Count; i++)
                    {
                        if (NyquistList[mloop][i].ZimpeY < mv)
                        {
                            mv = NyquistList[mloop][i].ZimpeY;
                        }

                        count++;
                        sum += NyquistList[mloop][i].ZimpeY;
                    }
                }
            }

            minCoordY = 0;
            if (mv < 100000)
            {
                minZimpeY = mv;
            }
            else
            {
                minZimpeY = 0;
            }

            if (count > 0)
            {
                centery = sum / (double)count;
            }
        }
        private void GetMaxZImpeX()
        {
            double mv1 = -100000.0;
            for (int mloop = 0; mloop < MAX_Graph; mloop++)
            {
                if (NyquistList[mloop] != null)
                {
                    for (int i = 0; i < NyquistList[mloop].Count; i++)
                    {
                        if (NyquistList[mloop][i].ZimpeX > mv1)
                        {
                            mv1 = NyquistList[mloop][i].ZimpeX;
                        }
                    }
                }
            }

            //maxZimpeX = mv1;
            maxZimpeX = mv1 * 1.2;

            //if (mv1 > mv2) 
            //else maxZimpeX = mv2;

            //maxCoordX = maxZimpeX * 1.3;
            //minCoordX = 0.0;

            //// aakk
            //// x축과 y축은 동일한 SCALE을 갖는다.
            //// x축 값이 결정되면 y 축값 역시 계산가능하다.
            //CoordSub = maxCoordX / 12.0;

            //maxCoordY = mv2 * 1.1;
            //minCoordY = maxCoordY - (CoordSub * 12);
        }
        private void GetMaxZImpeY()
        {
            double mv2 = -100000.0;
            for (int mloop = 0; mloop < MAX_Graph; mloop++)
            {
                if (NyquistList[mloop] != null)
                {
                    for (int i = 0; i < NyquistList[mloop].Count; i++)
                    {
                        if (NyquistList[mloop][i].ZimpeY > mv2)
                        {
                            mv2 = NyquistList[mloop][i].ZimpeY;
                        }
                    }
                }
            }
            maxZimpeY = mv2;
        }

        private void AdjustMinMax()
        {
            double xg, yg;
            double intv;

            xg = maxZimpeX - minZimpeX;
            yg = maxZimpeY - minZimpeY + 0.1;

            intv = (xg > yg) ? xg : yg;
            intv = intv * 1.2;

            if (xg == 0) xg = 0.0001;
            if (yg == 0) yg = 0.0001;
            if (intv <= 0.0001)
            {
                intv = 0.0001;
            }

            CoordSub = intv / 12.0;

            if (xg > yg)
            {
                maxCoordX = minZimpeX + xg / 2.0 + intv / 2.0;
                minCoordX = minZimpeX + xg / 2.0 - intv / 2.0;

                maxCoordY = centery + (intv / 2.0);
                minCoordY = centery - (intv / 2.0);
            }
            else
            {
                maxCoordX = centerx + (intv / 2.0);
                minCoordX = centerx - (intv / 2.0);

                maxCoordY = minZimpeY + yg / 2.0 + intv / 2.0;
                minCoordY = minZimpeY + yg / 2.0 - intv / 2.0;
            }
            //}
        }

        private void GetCoordPerPixel()
        {
            // value / pixel
            pxlX = (float)(CoordSub / xtick);
            pxlY = (float)(CoordSub / ytick);
        }

        public enum mtCOORDINATE { mtCoord_X, mtCoord_Y };
        private float GetPixelsPerValue(mtCOORDINATE coord, float fval)
        {
            float fvalue = 0.0f;
            if (coord == mtCOORDINATE.mtCoord_X)
            {
                fvalue = coordx + ((fval-(float)minCoordX) / pxlX);
            }
            else
            {
                fvalue = coordy + ((fval-(float)minCoordY) / pxlY);
            }
            return (fvalue);
        }

        public void ResetValues()
        {
            wmargin = 10; // 30;
            hmargin = 10; // 30;

            coordx = wmargin + 50; // 30;
            coordy = hmargin;
            coordw = this.Width - (coordx + wmargin);
            coordh = this.Height - (hmargin * 2) - 30;

            xcoordcount = 12;
            ycoordcount = 12;

            xtick = coordw / xcoordcount;
            ytick = coordh / ycoordcount;

            xtick_coord = new float[xcoordcount];
            ytick_coord = new float[ycoordcount];

            // -----------------------------------------------
            //
            // -----------------------------------------------
            mx_start = coordx;
            mx_end = coordx + coordw;
            my_start = coordy;
            my_end = coordy + coordh;
        }

        private void CalcCoordAuto()
        {
            if (mtActiveGraphIndex < 0 || mtActiveGraphIndex > MAX_Graph) mtActiveGraphIndex = 0;
            if (NyquistList[mtActiveGraphIndex].Count > 0)
            {
                //if (!m_enableAutoScaling)
                if (m_enableAutoScaling)
                {
                    GetMinZImpeX();
                    GetMaxZImpeX();
                    GetMinZImpeY();
                    GetMaxZImpeY();
                    AdjustMinMax();
                }
                else
                {
                    // -------------------------
                    // Not Auto
                    // -------------------------
                    minZimpeX = m_coords.minX;
                    maxZimpeX = m_coords.maxX;

                    maxCoordX = maxZimpeX * 1.2;
                    minCoordX = 0.0;

                    // aakk
                    // x축과 y축은 동일한 SCALE을 갖는다.
                    // x축 값이 결정되면 y 축값 역시 계산가능하다.
                    CoordSub = maxCoordX / 12.0;
                    minCoordY = -(CoordSub * 2.0);
                    maxCoordY = maxCoordX - (CoordSub * 2.0);
                }
            }
            else
            {
                // default values
                maxCoordX = 0.06;
                maxCoordY = 0.05;

                minCoordX = 0.0;
                minCoordY = -0.01;

                CoordSub = 0.005;
            }
        }

        #endregion
        // -----------------------------------------------------------


        // -----------------------------------------------------------
        // pse start

        //public void AddListAll(List<BindingList<DisplayZItem>> fileDataList)
        //{
        //    foreach (BindingList<DisplayZItem> displayZItemsList in fileDataList)
        //    {
        //        foreach (DisplayZItem displayZItem in displayZItemsList)
        //        {
        //            if (double.IsNaN(displayZItem.Zreal) == false && double.IsNaN(displayZItem.Zimag) == false)
        //            {
        //                NyquistList[fileDataList.IndexOf(displayZItemsList)].Add(new StruNyquist(displayZItem.Zreal, displayZItem.Zimag));
        //            }
        //        }
        //    }
        //    if (m_enableAutoScaling)
        //    {
        //        CalcCoordAuto();
        //    }
        //    this.Invalidate();
        //}

        //public void SetShiftList(BindingList<DisplayZItem> shiftListParam)
        //{
        //    this.shiftList = shiftListParam;
        //    foreach (DisplayZItem displayZItem in shiftList)
        //    {
        //        if (double.IsNaN(displayZItem.Zreal) == false && double.IsNaN(displayZItem.Zimag) == false)
        //        {
        //            ShiftNyquist.Add(new StruNyquist(displayZItem.Zreal, displayZItem.Zimag));
        //        }
        //    }
        //}
        // pse end
        //------------------------------------------------------------

        //public async void AddList(double z1, double z2)  //
        public void AddList(double z1, double z2)
        {
            if (mtActiveGraphIndex < 0 || mtActiveGraphIndex > 49) mtActiveGraphIndex = 0;

            if (double.IsNaN(z1) == false && double.IsNaN(z2) == false)
            {
                NyquistList[mtActiveGraphIndex].Add(new StruNyquist(z1, z2));


                // ghbaik
                mtActivePointIndex = NyquistList[mtActiveGraphIndex].Count - 1;

                if (m_enableAutoScaling)
                {
                    CalcCoordAuto();
                }
                //await Task.Run(() => this.Invalidate());
                this.Invalidate();
            }
        }

        // private List<StruNyquist>[] NyquistList = new List<StruNyquist>[MAX_Graph];
        public List<StruNyquist> GetList()
        {
            if (NyquistList[mtActiveGraphIndex].Count > 0)
            {
                return NyquistList[mtActiveGraphIndex];
            }
            else
            {
                return null;
            }
        }
        //public void RemoveList(int array_idx, int ridx)
        //{
        //    NyquistList[array_idx].RemoveAt(ridx);
        //    this.Invalidate();
        //}
        // ----------------------------------------------------------


        // --------------------------------------------
        // Text Display
        // --------------------------------------------

        private static void DisplayText(Graphics eg, string txtmsg, float fontsize, PointF xPos, float xAngle, Color brColor)
        {
            Font sizedFont = new Font("Calibri", fontsize);
            SolidBrush coloredBrush = new SolidBrush(brColor);

            SizeF txt = new SizeF(0, 0);
            try
            {
                txt = eg.MeasureString(txtmsg, sizedFont);
            }
            catch { }
            finally { }

            try
            {
                PointF newpos = new PointF(xPos.X, xPos.Y);
                StringFormat format = new StringFormat();
                format.Alignment = StringAlignment.Center;

                if (xAngle >= 270) xAngle -= 360;
                else if (xAngle >= 180) xAngle = 270 - xAngle;
                else if (xAngle > 90) xAngle = 90 - xAngle;

                using (Matrix matrix = new Matrix())
                {
                    matrix.RotateAt(xAngle, xPos);
                    eg.MultiplyTransform(matrix);

                    eg.DrawString(txtmsg, sizedFont, coloredBrush, new RectangleF(newpos.X, newpos.Y, txt.Width, txt.Width), format);
                    eg.MultiplyTransform(matrix);
                    eg.ResetTransform();
                }
            }
            catch
            {
                ;
            }
            finally
            {
            }

        }

        private void mtNyquistGraph_Paint(object sender, PaintEventArgs e)
        {
            //float tmpCoord = 1.0f;

            float fstartx = coordx;
            float fstarty = coordy;

            Graphics g = e.Graphics;

            // ------------------------------------------------------
            // Smooth Line
            // ------------------------------------------------------
            g.InterpolationMode = InterpolationMode.HighQualityBilinear;
            g.CompositingQuality = CompositingQuality.HighQuality;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (mtActiveGraphIndex < 0 || mtActiveGraphIndex > MAX_Graph) mtActiveGraphIndex = 0;
            GraphLineColor[mtActiveGraphIndex] = Color.Blue;

            #region XY_Coord

            GetCoordPerPixel();

            float canvasw = coordx;
            for (int i = 0; i < xcoordcount; i++)
            {
                canvasw += (float)xtick;
                xtick_coord[i] = canvasw;
            }

            float canvash = coordy;
            for (int i = 0; i < ycoordcount; i++)
            {
                canvash += (float)ytick;
                ytick_coord[i] = canvash;
            }
            #endregion


            using (Pen ctpen = new Pen(new SolidBrush(Color.Black), 1))
            {
                // --------------------------------------------------
                // Draw Graph outline & Fill
                // --------------------------------------------------
                Brush fillbr = new SolidBrush(pBackcolor);
                g.FillRectangle(fillbr, coordx, coordy, coordw, coordh);
                g.DrawRectangle(ctpen, coordx, coordy, coordw, coordh);

                
                Pen guidePen = new Pen(Color.Gray);
                guidePen.DashStyle = DashStyle.Dot;
                // --------------------------------
                // X-axis
                // --------------------------------
                #region X-axis

                for (int i = 0; i < xtick_coord.Length; i++)
                {
                    try
                    {
                        g.DrawLine(guidePen, xtick_coord[i], coordy, xtick_coord[i], coordy + coordh);
                    }
                    catch { }
                }
                #endregion

                // --------------------------------
                // Y-axis
                // --------------------------------
                #region Y-axis
                for (int i = 0; i < ytick_coord.Length; i++)
                {
                    try
                    {
                        g.DrawLine(guidePen, coordx, ytick_coord[i], coordx + coordw, ytick_coord[i]);

                    }
                    catch { }
                }
                #endregion
                guidePen.Dispose();


                // -------------------------------
                // Zero Line 
                // -------------------------------
                #region Zero-Cross Line
                try
                {
                    float zerox = 0.0f, zeroy = 0.0f, ztmp = 0.0f;
                    if (minCoordX < 0.0f && maxCoordX > 0.0f)
                    {
                        ztmp = (float)(Math.Abs(minCoordX));
                        zerox = coordx + (ztmp / pxlX);
                    }
                    if (minCoordY < 0.0f && maxCoordY > 0.0f)
                    {
                        ztmp = (float)(Math.Abs(minCoordY));
                        zeroy = coordy + (ztmp / pxlY);
                    }
                    if (zerox > 0.0f)
                    {
                        g.DrawLine(ctpen, zerox, coordy, zerox, coordy + coordh);
                    }
                    if (zeroy > 0.0f)
                    {
                        g.DrawLine(ctpen, coordx, zeroy, coordx + coordw, zeroy);
                    }
                }
                catch { }
                #endregion


                // --------------------------------
                // Tick Labels
                // --------------------------------
                Font Titlefont = new Font("Noto Sans KR Regular", 8); // 12);
                Font txtfont = new Font("Noto Sans KR Regular", 6);
                Font expfont = new Font("Noto Sans KR Regular", 6);
                SolidBrush coloredBrush; // = new SolidBrush(Color.Black);

                // --------------------------------
                // X-AXIS                
                // --------------------------------
                if (mouse_paning)
                {
                    coloredBrush = new SolidBrush(Color.SlateGray);
                }
                else
                {
                    coloredBrush = new SolidBrush(Color.Black);
                }
                try
                {
                    g.DrawString("Zreal(mΩ)", Titlefont, coloredBrush, coordx + (coordw / 2) - 30, coordy + coordh + 22);
                }
                catch { }

                double m_dispdbl = minCoordX;
                try
                {

                    g.DrawString(m_dispdbl.ToString("F4"), txtfont, coloredBrush, coordx - 14, coordy + coordh + 2);
                    m_dispdbl = minCoordX + CoordSub;

                    // a1a
                    //if (xtick_coord[0] > 80 && (xtick_coord[0] < (coordx + coordw + 30)))
                    //{
                    //    g.DrawString(m_dispdbl.ToString("F6"), txtfont, coloredBrush, xtick_coord[0] - 12, coordy + coordh + 2);
                    //}
                    m_dispdbl += CoordSub;


                    if (xtick_coord[1] > 80 && (xtick_coord[1] < (coordx + coordw + 30)))
                    {
                        g.DrawString(m_dispdbl.ToString("F4"), txtfont, coloredBrush, xtick_coord[1] - 14, coordy + coordh + 2);
                    }
                    m_dispdbl += CoordSub;


                    // a1a
                    //if (xtick_coord[2] > 80 && (xtick_coord[2] < (coordx + coordw + 30)))
                    //{
                    //    g.DrawString(m_dispdbl.ToString("F6"), txtfont, coloredBrush, xtick_coord[2] - 12, coordy + coordh + 2);
                    //}
                    m_dispdbl += CoordSub;


                    if (xtick_coord[3] > 80 && (xtick_coord[3] < (coordx + coordw + 30)))
                    {
                        g.DrawString(m_dispdbl.ToString("F4"), txtfont, coloredBrush, xtick_coord[3] - 14, coordy + coordh + 2);
                    }
                    m_dispdbl += CoordSub;

                    // a1a
                    //if (xtick_coord[4] > 80 && (xtick_coord[4] < (coordx + coordw + 30)))
                    //{
                    //    g.DrawString(m_dispdbl.ToString("F6"), txtfont, coloredBrush, xtick_coord[4] - 12, coordy + coordh + 2);
                    //}
                    m_dispdbl += CoordSub;


                    if (xtick_coord[5] > 80 && (xtick_coord[5] < (coordx + coordw + 30)))
                    {
                        g.DrawString(m_dispdbl.ToString("F4"), txtfont, coloredBrush, xtick_coord[5] - 14, coordy + coordh + 2);
                    }
                    m_dispdbl += CoordSub;

                    // a1a
                    //if (xtick_coord[6] > 80 && (xtick_coord[6] < (coordx + coordw + 30)))
                    //{
                    //    g.DrawString(m_dispdbl.ToString("F7"), txtfont, coloredBrush, xtick_coord[6] - 12, coordy + coordh + 2);
                    //}
                    m_dispdbl += CoordSub;


                    if (xtick_coord[7] > 80 && (xtick_coord[7] < (coordx + coordw + 30)))
                    {
                        g.DrawString(m_dispdbl.ToString("F4"), txtfont, coloredBrush, xtick_coord[7] - 14, coordy + coordh + 2);
                    }
                    m_dispdbl += CoordSub;

                    // a1a
                    //if (xtick_coord[8] > 80 && (xtick_coord[8] < (coordx + coordw + 30)))
                    //{
                    //    g.DrawString(m_dispdbl.ToString("F6"), txtfont, coloredBrush, xtick_coord[8] - 12, coordy + coordh + 2);
                    //}
                    m_dispdbl += CoordSub;


                    if (xtick_coord[9] > 80 && (xtick_coord[9] < (coordx + coordw + 30)))
                    {
                        g.DrawString(m_dispdbl.ToString("F4"), txtfont, coloredBrush, xtick_coord[9] - 14, coordy + coordh + 2);
                    }
                    m_dispdbl += CoordSub;

                    // a1a
                    //if (xtick_coord[10] > 80 && (xtick_coord[10] < (coordx + coordw + 30)))
                    //{
                    //    g.DrawString(m_dispdbl.ToString("F6"), txtfont, coloredBrush, xtick_coord[10] - 12, coordy + coordh + 2);
                    //}
                    m_dispdbl += CoordSub;


                    //if (xtick_coord[11] > 80 && (xtick_coord[11]  < (coordx + coordw + 30)))
                    //{
                    //    //g.DrawString(m_dispdbl.ToString("F4"), txtfont, coloredBrush, xtick_coord[11] - 12, coordy + coordh + 2);
                    //    g.DrawString(m_dispdbl.ToString("F6"), txtfont, coloredBrush, xtick_coord[11] - 12, coordy + coordh + 2);
                    //}
                    //m_dispdbl += (CoordSub * 2.0);
                }
                catch { }

                // --------------------------------
                // Y-AXIS
                // --------------------------------
                try
                {
                    if (mouse_paning)
                    {
                        //DisplayText(g, "Zimag(Ω)", 12, new PointF(coordx - 70, coordy + (coordh / 2) + 28), 270, Color.SlateGray);
                        DisplayText(g, "Z_im(mΩ)", 8, new PointF(coordx - 54, coordy + (coordh / 2) + 28), 270, Color.SlateGray);
                    }
                    else
                    {
                        //DisplayText(g, "Zimag(Ω)", 12, new PointF(coordx - 70, coordy + (coordh / 2) + 28), 270, Color.Black);
                        DisplayText(g, "Z_im(mΩ)", 8, new PointF(coordx - 54, coordy + (coordh / 2) + 28), 270, Color.Black);
                    }
                }
                catch { }


                double m_yaxis = minCoordY;
                string yaxstr = "";

                try
                {
                    yaxstr = m_yaxis.ToString("F4");
                    g.DrawString(yaxstr, txtfont, coloredBrush, coordx - 40, coordy - 2);

                    m_yaxis += CoordSub;
                    // a1a
                    //yaxstr = m_yaxis.ToString("F6");
                    //g.DrawString(yaxstr, txtfont, coloredBrush, coordx - 40, ytick_coord[0] - 5);

                    m_yaxis += CoordSub;
                    yaxstr = m_yaxis.ToString("F4");
                    g.DrawString(yaxstr, txtfont, coloredBrush, coordx - 40, ytick_coord[1] - 3);

                    m_yaxis += CoordSub;
                    // a1a
                    //yaxstr = m_yaxis.ToString("F6");
                    //g.DrawString(yaxstr, txtfont, coloredBrush, coordx - 40, ytick_coord[2] - 5);

                    m_yaxis += CoordSub;
                    yaxstr = m_yaxis.ToString("F4");
                    g.DrawString(yaxstr, txtfont, coloredBrush, coordx - 40, ytick_coord[3] - 3);


                    m_yaxis += CoordSub;
                    // a1a
                    //yaxstr = m_yaxis.ToString("F6");
                    //g.DrawString(yaxstr, txtfont, coloredBrush, coordx - 40, ytick_coord[4] - 5);


                    m_yaxis += CoordSub;
                    yaxstr = m_yaxis.ToString("F4");
                    g.DrawString(yaxstr, txtfont, coloredBrush, coordx - 40, ytick_coord[5] - 3);

                    m_yaxis += CoordSub;
                    // a1a
                    //yaxstr = m_yaxis.ToString("F6");
                    //g.DrawString(yaxstr, txtfont, coloredBrush, coordx - 40, ytick_coord[6] - 5);

                    m_yaxis += CoordSub;
                    yaxstr = m_yaxis.ToString("F4");
                    g.DrawString(yaxstr, txtfont, coloredBrush, coordx - 40, ytick_coord[7] - 3);

                    m_yaxis += CoordSub;
                    // a1a
                    //yaxstr = m_yaxis.ToString("F6");
                    //g.DrawString(yaxstr, txtfont, coloredBrush, coordx - 40, ytick_coord[8] - 5);

                    m_yaxis += CoordSub;
                    yaxstr = m_yaxis.ToString("F4");
                    g.DrawString(yaxstr, txtfont, coloredBrush, coordx - 40, ytick_coord[9] - 3);

                    m_yaxis += CoordSub;
                    // a1a
                    //yaxstr = m_yaxis.ToString("F6");
                    //g.DrawString(yaxstr, txtfont, coloredBrush, coordx - 40, ytick_coord[10] - 5);

                    m_yaxis += CoordSub;
                    yaxstr = m_yaxis.ToString("F4");
                    g.DrawString(yaxstr, txtfont, coloredBrush, coordx - 40, ytick_coord[11] - 8);

                }
                catch { }


                // --------------------------------
                // Graph
                // --------------------------------
                try
                {
                    using (Brush fillcr = new SolidBrush(Color.IndianRed))  // SolidBrush(Color.Black);
                    {
                        PointF xypoint = new Point();
                        PointF shift_xypoint = new Point();
                        RectangleF rpath;

                        sPathList.Clear();
                        for (int mloop = 0; mloop < MAX_Graph; mloop++)
                        {
                            Pen linePen; // = new Pen(GraphLineColor[mloop]);
                            Pen shiftPen; // = new Pen(Color.Blue); //pse
                            Brush inactBr = new SolidBrush(Color.Gray);
                            Brush shiftBr; //= new SolidBrush(Color.Blue);//pse

                            if (mouse_paning)
                            {
                                linePen = new Pen(Color.SlateGray);
                                shiftBr = new SolidBrush(Color.SlateGray);
                                shiftPen = new Pen(Color.SlateGray);
                            }
                            else
                            {
                                linePen = new Pen(GraphLineColor[mloop]);
                                shiftBr = new SolidBrush(Color.SlateGray);
                                shiftPen = new Pen(Color.SlateGray);
                            }


                            if (mloop == mtActiveGraphIndex)
                            {
                                linePen.DashStyle = DashStyle.Solid;
                                linePen.Width = 2.0f;
                            }
                            else
                            {
                                linePen.DashStyle = DashStyle.Solid;
                            }
                            shiftPen.DashStyle = DashStyle.Dot;
                            float[] a = { 3.0f, 3.0f };
                            shiftPen.DashPattern = a;

                            sPointXY[mloop].Clear();
                            for (int i = 0; i < NyquistList[mloop].Count; i++)
                            {
                                xypoint.X = GetPixelsPerValue(mtCOORDINATE.mtCoord_X, (float)NyquistList[mloop][i].ZimpeX);

                                if (xypoint.X <= coordx) xypoint.X = coordx + 1;
                                if (xypoint.X > (coordx + coordw)) xypoint.X = (coordx + coordw) - 2;
                                else if (xypoint.X == (coordx + coordw)) xypoint.X = (coordx + coordw) - 1;

                                xypoint.Y = GetPixelsPerValue(mtCOORDINATE.mtCoord_Y, (float)NyquistList[mloop][i].ZimpeY);
                                if (xypoint.Y <= coordy) xypoint.Y = coordy + 1;
                                if (xypoint.Y > (coordy + coordh)) xypoint.Y = (coordy + coordh) - 2;
                                else if (xypoint.Y == (coordy + coordh)) xypoint.Y = (coordy + coordh) - 1;


                                if (mloop == mtActiveGraphIndex && mtActivePointIndex == i)
                                {
                                    g.FillRectangle(fillcr, xypoint.X - 3.5f, xypoint.Y - 3.5f, 7, 7);
                                    rpath = new RectangleF(xypoint.X - 3.5f, xypoint.Y - 3.5f, 7, 7);
                                }
                                else if (mloop == mtActiveGraphIndex && mtActivePointIndex != i)
                                {
                                    g.FillRectangle(shiftBr, xypoint.X - 2.5f, xypoint.Y - 2.5f, 5, 5);
                                    rpath = new RectangleF(xypoint.X - 2.5f, xypoint.Y - 2.5f, 5, 5);
                                }
                                else
                                {
                                    g.FillRectangle(inactBr, xypoint.X - 1.5f, xypoint.Y - 1.5f, 3, 3);
                                    rpath = new RectangleF(xypoint.X - 1.5f, xypoint.Y - 1.5f, 3, 3);
                                }

                                GraphicsPath mnpath = new GraphicsPath();
                                mnpath.AddRectangle(rpath);
                                sPathXY.sPath = mnpath;
                                sPathXY.xvalue = NyquistList[mloop][i].ZimpeX;
                                sPathXY.yvalue = NyquistList[mloop][i].ZimpeY;
                                sPathXY.xcoord = xypoint.X;
                                sPathXY.ycoord = xypoint.Y;
                                sPathList.Add(sPathXY);

                                sPointXY[mloop].Add(xypoint);
                                if (i > 0)
                                {
                                    g.DrawLine(linePen, sPointXY[mloop][i - 1], sPointXY[mloop][i]);
                                    //sPathXY[mloop].AddLine(sPointXY[mloop][i - 1], sPointXY[mloop][i]);
                                }
                            }

                            //shiftPathXY.Reset();
                            shiftPointXY.Clear();
                            for (int i = 0; i < ShiftNyquist.Count; i++)
                            {
                                shift_xypoint.X = GetPixelsPerValue(mtCOORDINATE.mtCoord_X, (float)ShiftNyquist[i].ZimpeX);
                                if (shift_xypoint.X <= coordx) shift_xypoint.X = coordx + 1;
                                if (shift_xypoint.X > (coordx + coordw)) shift_xypoint.X = (coordx + coordw) - 2;
                                else if (shift_xypoint.X == (coordx + coordw)) shift_xypoint.X = (coordx + coordw) - 1;

                                shift_xypoint.Y = GetPixelsPerValue(mtCOORDINATE.mtCoord_Y, (float)ShiftNyquist[i].ZimpeY);
                                if (shift_xypoint.Y <= coordy) shift_xypoint.Y = coordy + 1;
                                if (shift_xypoint.Y > (coordy + coordh)) shift_xypoint.Y = (coordy + coordh) - 2;
                                else if (shift_xypoint.Y == (coordy + coordh)) shift_xypoint.Y = (coordy + coordh) - 1;

                                g.FillRectangle(shiftBr, shift_xypoint.X - 1.5f, shift_xypoint.Y - 1.5f, 3, 3);
                                rpath = new RectangleF(shift_xypoint.X - 1.5f, shift_xypoint.Y - 1.5f, 3, 3);
                                //shiftPathXY.AddRectangle(rpath);

                                GraphicsPath mnpath = new GraphicsPath();
                                mnpath.AddRectangle(rpath);
                                sPathXY.sPath = mnpath;
                                sPathXY.xvalue = ShiftNyquist[i].ZimpeX;
                                sPathXY.yvalue = ShiftNyquist[i].ZimpeY;
                                sPathXY.xcoord = shift_xypoint.X;
                                sPathXY.ycoord = shift_xypoint.Y;
                                sPathList.Add(sPathXY);

                                shiftPointXY.Add(shift_xypoint);
                                if (i > 0)
                                {
                                    g.DrawLine(shiftPen, shiftPointXY[i - 1], shiftPointXY[i]);
                                    //shiftPathXY.AddLine(shiftPointXY[i - 1], shiftPointXY[i]);
                                }
                            }

                            inactBr.Dispose();
                            shiftBr.Dispose();
                            shiftPen.Dispose();
                            linePen.Dispose();
                        }
                    }
                }
                catch { }
            }

            if (PointVisible)
            {
                string strpoint = "[ " + PointedVal.xvalue.ToString("F4") + "," + PointedVal.yvalue.ToString("F4") + " ]";

                SizeF txtsize = new SizeF(20, 10);
                Font sizedFont = new Font("Calibri", 10.0f, FontStyle.Bold);
                Brush txtBrush = new SolidBrush(Color.OrangeRed);

                try
                {
                    txtsize = g.MeasureString(strpoint, sizedFont);
                }
                catch { }

                try
                {
                    float px = PointedVal.xcoord, py = PointedVal.ycoord;

                    if ((px > (coordx + (txtsize.Width / 2))) && (px < (coordx + coordw - txtsize.Width)))
                    {
                        px = px + 10;
                    }
                    else
                    {
                        if (px <= (coordx + txtsize.Width))
                        {
                            px = coordx + 2;
                        }
                        else
                        {
                            px = coordx + coordw - txtsize.Width - 2;
                        }
                    }
                    py += 10;
                    g.DrawString(strpoint, sizedFont, txtBrush, px, py);
                }
                catch { }


                txtBrush.Dispose();
                sizedFont.Dispose();
            }
        }

        private void mtNyquistGraph_Resize(object sender, EventArgs e)
        {
            if (this.Width < 100 || this.Height < 80) return;

            // -----------------------
            // aakk201907
            // -----------------------
            ResetValues();
            this.Refresh();
        }

        private bool PointValueInPixel(float mx, float my)
        {
            bool boolisin = false;

            try
            {
                for (int ml = 0; ml < sPathList.Count; ml++)
                {
                    if (sPathList[ml].sPath.IsVisible(mx, my))
                    {
                        PointedVal = sPathList[ml];
                        boolisin = true;
                        break;
                    }
                }
            }
            catch { }

            return (boolisin);
        }

        private void mtNyquistGraph_MouseDown(object sender, MouseEventArgs e)
        {
            mouse_paning = false;
            if (pZoomingEnable)
            {
                if (e.Button == MouseButtons.Left)
                {
                    if (e.X > mx_start && e.X < mx_end && e.Y > my_start && e.Y < my_end)
                    {
                        mouse_paning = true;
                        mouse_point.X = e.X;
                        mouse_point.Y = e.Y;

                        minZimpeX_bak = minZimpeX;
                        maxZimpeX_bak = maxZimpeX;
                        minCoordX_bak = minCoordX;
                        maxCoordX_bak = maxCoordX;
                        minCoordY_bak = minCoordY;
                        maxCoordY_bak = maxCoordY;
                        CoordSub_bak = CoordSub;
                    }
                }
            }    
        }

        private void mtNyquistGraph_MouseMove(object sender, MouseEventArgs e)
        {
            float ftmp = 0;

            if (PointValueInPixel(e.X, e.Y))
            {
                PointVisible = true;                
            }
            else
            {
                PointVisible = false;
            }

            if (mouse_paning)
            {
                if (e.X > mouse_point.X)
                {
                    ftmp = (float)((float)e.X - mouse_point.X) * pxlX;
                    minCoordX = minCoordX_bak - ftmp;
                    maxCoordX = maxCoordX_bak - ftmp;
                }
                else if (e.X < mouse_point.X)
                {
                    ftmp = (float)(mouse_point.X - (float)e.X) * pxlX;
                    minCoordX = minCoordX_bak + ftmp;
                    maxCoordX = maxCoordX_bak + ftmp;
                }

                if (e.Y > mouse_point.Y)
                {
                    ftmp = (float)((float)e.Y - mouse_point.Y) * pxlY;
                    minCoordY = minCoordY_bak - ftmp;
                    maxCoordY = maxCoordY_bak - ftmp;
                }
                else if (e.Y < mouse_point.Y)
                {
                    ftmp = (float)(mouse_point.Y - (float)e.Y) * pxlY;
                    minCoordY = minCoordY_bak + ftmp;
                    maxCoordY = maxCoordY_bak + ftmp;
                }                
            }
            this.Invalidate();
        }

        private void mtNyquistGraph_MouseUp(object sender, MouseEventArgs e)
        {
            if (mouse_paning)
            {
                mouse_paning = false;
                this.Invalidate();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ZoomIn();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ZoomOut();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SetGraphToInitShape();
        }


        // -----------------------------------------------------------------
        // 신규 추가된 기능들은
        // 하기 아래 4개 함수 참조하실것.
        // 1) Zoom In (확대 - Scale은 ZoomingFactor 참조:기본값 0.5)
        // 2) Zoom Out (축소 - Scale은 ZoomingFactor 참조:기본값 0.5)
        // 3) 최초 상태로 그리기 (Zoom in, Panning, Zoom out등 하다가 최초상태로 만들고 싶을때)
        // 4) 그래프 이미지 화일로 저장
        // -----------------------------------------------------------------
        // Zoom In 
        // -----------------------------------------------------------------
        public void ZoomIn()
        {
            double hx, hy;

            if (pZoomingEnable)
            {
                hx = (maxCoordX - minCoordX) * ZoomingFactor;
                hy = (maxCoordY - minCoordY) * ZoomingFactor;

                minCoordX += hx;
                minCoordY += hy;
                maxCoordX -= hx;
                maxCoordY -= hy;

                minZimpeX += hx;
                maxZimpeX -= hx;

                CoordSub = (maxCoordX - minCoordX) / xcoordcount;

                this.Invalidate();
            }
        }

        // -----------------------------------------------------------------
        // Zoom Out 
        // -----------------------------------------------------------------
        public void ZoomOut()
        {
            double hx, hy;

            if (pZoomingEnable)
            {
                hx = (maxCoordX - minCoordX) * ZoomingFactor;
                hy = (maxCoordY - minCoordY) * ZoomingFactor;

                minCoordX -= hx;
                minCoordY -= hy;
                maxCoordX += hx;
                maxCoordY += hy;

                minZimpeX -= hx;
                maxZimpeX += hx;

                CoordSub = (maxCoordX - minCoordX) / xcoordcount;

                this.Invalidate();
            }
        }

        // -----------------------------------------------------------------
        // 그래프를 최초 상태로 표시 (Preset)
        // -----------------------------------------------------------------
        public void SetGraphToInitShape()
        {
            ResetValues();
            CalcCoordAuto();
            this.Invalidate();
        }

        // -----------------------------------------------------------------
        // 그래프를 화일로 저장
        // -----------------------------------------------------------------
        public void SaveGraphImageToDisk(string str_path)
        {
            Bitmap sbmp = new Bitmap(this.Width, this.Height);
            try
            {
                this.DrawToBitmap(sbmp, new Rectangle(0, 0, sbmp.Width, sbmp.Height));
                sbmp.Save(str_path, System.Drawing.Imaging.ImageFormat.Jpeg);
            }
            catch
            {

            }
            sbmp.Dispose();
        }

    }
}
