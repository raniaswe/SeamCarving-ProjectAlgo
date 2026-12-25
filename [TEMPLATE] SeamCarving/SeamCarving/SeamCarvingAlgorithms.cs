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
        public static int[] FindVerticalSeam_DAG(double[,] energyMatrix)
        {
            // Write your code here
            // 3. Find minimum vertical seam using DAG Shortest Path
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
            // up :)
            throw new NotImplementedException();
        }

        // 4. Find minimum horizontal seam using Dynamic Programming (returns row index per column, length = Width)
        public static int[] FindHorizontalSeam_DP(double[,] energyMatrix)
        {
            // Write your code here
            throw new NotImplementedException();
        }

        // 5. Remove vertical seam and return new image of size [Height, Width - 1]
        public static RGBPixel[,] RemoveVerticalSeam(RGBPixel[,] imageMatrix, int[] seam)
        {
            // Write your code here
            throw new NotImplementedException();
        }

        // 6. Remove horizontal seam and return new image of size [Height - 1, Width]
        public static RGBPixel[,] RemoveHorizontalSeam(RGBPixel[,] imageMatrix, int[] seam)
        {
            // Write your code here
            throw new NotImplementedException();
        }
    }
}
