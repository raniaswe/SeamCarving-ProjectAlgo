using System;

namespace SeamCarving
{
    // Do not change the class name or any function signature.
    // You can add helper functions inside this class if needed.
    public class SeamCarvingAlgorithms
    {
        private static int WrapIndex(int index, int max)
        {
            if (index < 0)
                return max - 1;
            if (index >= max)
                return 0;
            return index;//i made this  function for more minimal code in the energy calculation function
                         // it will wrap the index if it goes out of bounds
        }//O(1)
    
        // 1. Calculate Dual-Gradient energy for each pixel in imageMatrix [Height, Width]
        public static double[,] CalculateEnergy(RGBPixel[,] imageMatrix)
        {
            int height = ImageOperations.GetHeight(imageMatrix);
            int width = ImageOperations.GetWidth(imageMatrix);
            double[,] energyMatrix = new double[height, width];
            for (int y = 0; y < height; y++)
            {
                int yUp = WrapIndex(y - 1, height);
                int yDown = WrapIndex(y + 1, height);
                for (int x = 0; x < width; x++)
                {
                    int xLeft = WrapIndex(x - 1, width);
                    int xRight = WrapIndex(x + 1, width);
                    //preparing the neighboring pixels for the energy calculation
                    RGBPixel right = imageMatrix[y, xRight];
                    RGBPixel left = imageMatrix[y, xLeft];
                    RGBPixel down = imageMatrix[yDown, x];
                    RGBPixel up = imageMatrix[yUp, x];
                    //dimensional differences in the x and y directions
                    int rx = right.red - left.red;
                    int gx = right.green - left.green;
                    int bx = right.blue - left.blue;
                    double dx2 = (rx * rx) + (gx * gx) + (bx * bx);

                    int ry = down.red - up.red;
                    int gy = down.green - up.green;
                    int by = down.blue - up.blue;
                    double dy2 = (ry * ry) + (gy * gy) + (by * by);
                    //square and fill matrix
                    energyMatrix[y, x] = Math.Sqrt(dx2 + dy2);

                }
                
          }
         return energyMatrix;   
        }

        // 2. Find minimum vertical seam using Dynamic Programming (returns column index per row, length = Height)
        public static int[] FindVerticalSeam_DP(double[,] energyMatrix)
        {
            int H = energyMatrix.GetLength(0);
            int W = energyMatrix.GetLength(1);
            double[,] M = new double[H, W];
            int[,] parent = new int[H, W];

            // First row
            for (int x = 0; x < W; x++)
                M[0, x] = energyMatrix[0, x];

            // Remaining rows
            for (int y = 1; y < H; y++)
            {
                for (int x = 0; x < W; x++)
                {
                    int best = (x > 0) ? x - 1 : x;

                    // TODO 1: pick the smallest of the cells above
                    if (M[y - 1, x] < M[y - 1, best])
                        best = x;
                    if (x + 1 < W && M[y - 1, x + 1] < M[y - 1, best])
                        best = x + 1;

                    // TODO 2: store cost and parent
                    M[y, x] = energyMatrix[y, x] + M[y - 1, best];
                    parent[y, x] = best;
                }
            }

            int[] seam = new int[H];

            // TODO 3: minimum of the last row
            int minX = 0;
            for (int x = 1; x < W; x++)
            {
                if (M[H - 1, x] < M[H - 1, minX])
                    minX = x;
            }
            seam[H - 1] = minX;

            // TODO 4: backtrack
            for (int y = H - 2; y >= 0; y--)
                seam[y] = parent[y + 1, seam[y + 1]];

            return seam;
        }

        // 3. Find minimum vertical seam using DAG Shortest Path (returns column index per row, length = Height)
                // 3. Find minimum vertical seam using DAG Shortest Path (returns column index per row, length = Height)
        public static int[] FindVerticalSeam_DAG(double[,] energyMatrix)
        {
            int height = energyMatrix.GetLength(0);
            int width = energyMatrix.GetLength(1);

            double[,] distTo = new double[height, width]; // cheapest cost to reach each pixel
            int[,] edgeTo = new int[height, width];       // parent column in the row above

            // Row 0 costs its own energy; every other pixel starts at infinity
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    distTo[y, x] = (y == 0) ? energyMatrix[0, x] : double.PositiveInfinity;

            // Row by row is already a topological order
            for (int y = 0; y < height - 1; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    // Relax the edges to the (up to 3) pixels below
                    for (int nextX = x - 1; nextX <= x + 1; nextX++)
                    {
                        if (nextX < 0 || nextX >= width)
                            continue; // seams do NOT wrap around

                        double newDist = distTo[y, x] + energyMatrix[y + 1, nextX];
                        if (newDist < distTo[y + 1, nextX])
                        {
                            distTo[y + 1, nextX] = newDist;
                            edgeTo[y + 1, nextX] = x;
                        }
                    }
                }
            }

            // Find the cheapest end point in the last row
            int minX = 0;
            for (int x = 1; x < width; x++)
                if (distTo[height - 1, x] < distTo[height - 1, minX])
                    minX = x;

            // Backtrack from bottom to top
            int[] seam = new int[height];
            seam[height - 1] = minX;
            for (int y = height - 1; y > 0; y--)
                seam[y - 1] = edgeTo[y, seam[y]];

            return seam;
        }

        // 4. Find minimum horizontal seam using Dynamic Programming (returns row index per column, length = Width)
        public static int[] FindHorizontalSeam_DP(double[,] energyMatrix)
        {
            int H = energyMatrix.GetLength(0);
           int W = energyMatrix.GetLength(1);
           double[,] M = new double[H, W];
           int[,] parent = new int[H, W];

    // First column
    for (int y = 0; y < H; y++)
        M[y, 0] = energyMatrix[y, 0];

    // Remaining columns
    for (int x = 1; x < W; x++)
    {
        for (int y = 0; y < H; y++)
        {
            int best = (y > 0) ? y - 1 : y;

            // pick the smallest of the cells on the left
            if (M[y, x - 1] < M[best, x - 1])
                best = y;
            if (y + 1 < H && M[y + 1, x - 1] < M[best, x - 1])
                best = y + 1;

            // store cost and parent
            M[y, x] = energyMatrix[y, x] + M[best, x - 1];
            parent[y, x] = best;
        }
    }

    int[] seam = new int[W];

    // minimum of the last column
    int minY = 0;
    for (int y = 1; y < H; y++)
    {
        if (M[y, W - 1] < M[minY, W - 1])
            minY = y;
    }
    seam[W - 1] = minY;

    // backtrack
    for (int x = W - 2; x >= 0; x--)
        seam[x] = parent[seam[x + 1], x + 1];

    return seam;
        }

        // 5. Remove vertical seam and return new image of size [Height, Width - 1]
        public static RGBPixel[,] RemoveVerticalSeam(RGBPixel[,] imageMatrix, int[] seam)
        {
            if (imageMatrix == null)
                throw new ArgumentNullException(nameof(imageMatrix));

            int height = ImageOperations.GetHeight(imageMatrix);
            int width = ImageOperations.GetWidth(imageMatrix);

            if (seam == null || seam.Length != height)
                throw new ArgumentException("Vertical seam length must match image height.");

            if (width <= 1)
                throw new InvalidOperationException("Cannot remove a vertical seam when width <= 1.");

            RGBPixel[,] result = new RGBPixel[height, width - 1];

            for (int y = 0; y < height; y++)
            {
                int seamX = seam[y];
                if (seamX < 0 || seamX >= width)
                    throw new ArgumentOutOfRangeException(nameof(seam), $"Invalid column index {seamX} at row {y}.");

                int destX = 0;
                for (int x = 0; x < width; x++)
                {
                    if (x == seamX)
                        continue;

                    result[y, destX] = imageMatrix[y, x];
                    destX++;
                }
            }

            return result;
        }
        // 6. Remove horizontal seam and return new image of size [Height - 1, Width]
        public static RGBPixel[,] RemoveHorizontalSeam(RGBPixel[,] imageMatrix, int[] seam)
        {
            if (imageMatrix == null)
                throw new ArgumentNullException(nameof(imageMatrix));

            int height = ImageOperations.GetHeight(imageMatrix);
            int width = ImageOperations.GetWidth(imageMatrix);

            if (seam == null || seam.Length != width)
                throw new ArgumentException("Horizontal seam length must match image width.");

            if (height <= 1)
                throw new InvalidOperationException("Cannot remove a horizontal seam when height <= 1.");

            RGBPixel[,] result = new RGBPixel[height - 1, width];

            for (int x = 0; x < width; x++)
            {
                int seamY = seam[x];
                if (seamY < 0 || seamY >= height)
                    throw new ArgumentOutOfRangeException(nameof(seam), $"Invalid row index {seamY} at column {x}.");

                int destY = 0;
                for (int y = 0; y < height; y++)
                {
                    if (y == seamY)
                        continue;

                    result[destY, x] = imageMatrix[y, x];
                    destY++;
                }
            }

            return result;
        }

        // ===== BONUS SHARED CODE =====
        public const double Protect = 1e6;   // mask value: keep this pixel
public const double Erase = -1e6;    // mask value: remove this pixel

public class CarveState
{
    public RGBPixel[,] Image;
    public double[,] Bias;   // the mask, same size as Image (0 = unmarked)
}

private static T[,] Transpose<T>(T[,] a)
{
    T[,] t = new T[a.GetLength(1), a.GetLength(0)];
    for (int y = 0; y < a.GetLength(0); y++)
        for (int x = 0; x < a.GetLength(1); x++)
            t[x, y] = a[y, x];
    return t;
}

private static T[,] RemoveColumn<T>(T[,] a, int[] seam)
{
    int h = a.GetLength(0), w = a.GetLength(1);
    T[,] r = new T[h, w - 1];
    for (int y = 0; y < h; y++)
        for (int x = 0; x < w - 1; x++)
            r[y, x] = a[y, x < seam[y] ? x : x + 1];
    return r;
}

// ===== BONUS 1: FORWARD ENERGY =====
private static double ColorDiff(RGBPixel a, RGBPixel b)
{
    int r = a.red - b.red, g = a.green - b.green, bl = a.blue - b.blue;
    return Math.Sqrt(r * r + g * g + bl * bl);
}

public static int[] FindForwardSeam(RGBPixel[,] img, double[,] bias, out double cost)
{
    int h = img.GetLength(0), w = img.GetLength(1);
    double[,] m = new double[h, w];
    int[,] parent = new int[h, w];

    for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            RGBPixel left = img[y, Math.Max(x - 1, 0)];
            RGBPixel right = img[y, Math.Min(x + 1, w - 1)];
            double cU = ColorDiff(right, left); // new edge: left meets right
            if (y == 0) { m[y, x] = bias[y, x] + cU; continue; }

            RGBPixel up = img[y - 1, x];
            double best = double.PositiveInfinity;
            for (int p = Math.Max(x - 1, 0); p <= Math.Min(x + 1, w - 1); p++)
            {
                double c = m[y - 1, p] + cU;
                if (p < x) c += ColorDiff(up, left);
                if (p > x) c += ColorDiff(up, right);
                if (c < best) { best = c; parent[y, x] = p; }
            }
            m[y, x] = bias[y, x] + best;
        }

    int[] seam = new int[h];
    for (int x = 1; x < w; x++)
        if (m[h - 1, x] < m[h - 1, seam[h - 1]]) seam[h - 1] = x;
    cost = m[h - 1, seam[h - 1]];
    for (int y = h - 1; y > 0; y--)
        seam[y - 1] = parent[y, seam[y]];
    return seam;
}

// Removes one seam, using either energy type and the mask
public static CarveState CarveOne(CarveState s, bool vertical, bool forward, out double cost)
{
    RGBPixel[,] img = vertical ? s.Image : Transpose(s.Image);
    double[,] bias = vertical ? s.Bias : Transpose(s.Bias);
    int[] seam;

    if (forward)
        seam = FindForwardSeam(img, bias, out cost);
    else
    {
        double[,] e = CalculateEnergy(img);
        for (int y = 0; y < e.GetLength(0); y++)
            for (int x = 0; x < e.GetLength(1); x++)
                e[y, x] += bias[y, x];
        seam = FindVerticalSeam_DAG(e);
        cost = 0;
        for (int y = 0; y < seam.Length; y++) cost += e[y, seam[y]];
    }

    img = RemoveColumn(img, seam);
    bias = RemoveColumn(bias, seam);
    return new CarveState
    {
        Image = vertical ? img : Transpose(img),
        Bias = vertical ? bias : Transpose(bias)
    };
}

// ===== BONUS 2: OPTIMAL SEAM ORDER (transport map) =====
public static CarveState OptimalResize(CarveState start, int targetW, int targetH, bool forward)
{
    int kw = start.Image.GetLength(1) - targetW;
    int kh = start.Image.GetLength(0) - targetH;
    double[,] t = new double[kh + 1, kw + 1];
    CarveState[] row = new CarveState[kw + 1]; // only one row of images is kept

    for (int r = 0; r <= kh; r++)
        for (int c = 0; c <= kw; c++)
        {
            if (r == 0 && c == 0) { row[0] = start; continue; }
            CarveState best = null;
            t[r, c] = double.PositiveInfinity;
            double cost;

            if (r > 0) // from above: remove a horizontal seam
            {
                best = CarveOne(row[c], false, forward, out cost);
                t[r, c] = t[r - 1, c] + cost;
            }
            if (c > 0) // from the left: remove a vertical seam
            {
                CarveState v = CarveOne(row[c - 1], true, forward, out cost);
                if (t[r, c - 1] + cost <= t[r, c])
                {
                    best = v;
                    t[r, c] = t[r, c - 1] + cost;
                }
            }
            row[c] = best;
        }
    return row[kw];
}

// ===== BONUS 3: OBJECT REMOVAL =====
// Protection works automatically through CarveOne and the mask
public static CarveState RemoveObject(CarveState s, bool forward)
{
    double cost;
    while (s.Image.GetLength(1) > 1 && HasErase(s.Bias))
        s = CarveOne(s, true, forward, out cost);
    return s;
}

private static bool HasErase(double[,] bias)
{
    foreach (double v in bias)
        if (v < 0) return true;
    return false;
}


    }
    }

   