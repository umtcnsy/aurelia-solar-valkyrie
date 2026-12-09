using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

public class CleanValkyrie
{
    static bool IsWhiteBg(byte r, byte g, byte b, byte a)
    {
        if (a < 15) return false;
        int mn = Math.Min(r, Math.Min(g, b));
        int mx = Math.Max(r, Math.Max(g, b));
        // Near-white / very pale cream cutout background remnant (NOT rich gold wings/spear)
        return mx >= 232 && mn >= 205 && (mx - mn) <= 34;
    }

    static bool IsSoftFringe(byte r, byte g, byte b, byte a)
    {
        if (a < 15) return false;
        int mn = Math.Min(r, Math.Min(g, b));
        int mx = Math.Max(r, Math.Max(g, b));
        return mx >= 218 && mn >= 182 && (mx - mn) <= 44;
    }

    public static void Main(string[] args)
    {
        string path = args[0];
        string bakPath = args[1];
        if (!File.Exists(bakPath)) File.Copy(path, bakPath, false);

        Bitmap src = new Bitmap(path);
        int w = src.Width, h = src.Height;
        Bitmap bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        using (Graphics g = Graphics.FromImage(bmp)) { g.DrawImage(src, 0, 0, w, h); }
        src.Dispose();

        BitmapData bd = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
        byte[] buf = new byte[bd.Stride * h];
        System.Runtime.InteropServices.Marshal.Copy(bd.Scan0, buf, 0, buf.Length);

        // Scan and print white pockets inside the 3 known artifact regions:
        // Region 1: Spearhead left & right white halo blobs (x: 492..585, y: 55..175)
        // Region 2: Enclosed white hole between cape, elbow and spear shaft (x: 465..526, y: 315..412)
        // Region 3: Enclosed white smudge along lower spear shaft / right of skirt (x: 392..448, y: 630..715)
        int[,] boxes = new int[,] {
            { 492, 55, 588, 180 },
            { 468, 316, 528, 412 },
            { 392, 628, 452, 718 }
        };

        bool[,] visited = new bool[w, h];
        bool[,] toRemove = new bool[w, h];
        int totalRemoved = 0;

        for (int bi = 0; bi < boxes.GetLength(0); bi++)
        {
            int x0 = boxes[bi, 0], y0 = boxes[bi, 1], x1 = Math.Min(w - 1, boxes[bi, 2]), y1 = Math.Min(h - 1, boxes[bi, 3]);
            int boxCnt = 0;
            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    if (visited[x, y]) continue;
                    int idx = y * bd.Stride + x * 4;
                    byte b = buf[idx], g = buf[idx + 1], r = buf[idx + 2], a = buf[idx + 3];
                    if (!IsWhiteBg(r, g, b, a)) continue;

                    // Flood fill connected near-white region inside the box
                    var q = new Queue<int>();
                    var comp = new List<int>();
                    q.Enqueue(y * w + x);
                    visited[x, y] = true;
                    while (q.Count > 0)
                    {
                        int cur = q.Dequeue();
                        int cx = cur % w, cy = cur / w;
                        comp.Add(cur);
                        int[] dx = { -1, 1, 0, 0 };
                        int[] dy = { 0, 0, -1, 1 };
                        for (int d = 0; d < 4; d++)
                        {
                            int nx = cx + dx[d], ny = cy + dy[d];
                            if (nx < x0 || nx > x1 || ny < y0 || ny > y1 || visited[nx, ny]) continue;
                            int nidx = ny * bd.Stride + nx * 4;
                            if (IsWhiteBg(buf[nidx + 2], buf[nidx + 1], buf[nidx], buf[nidx + 3]))
                            {
                                visited[nx, ny] = true;
                                q.Enqueue(ny * w + nx);
                            }
                        }
                    }
                    // Only remove actual cutout islands (>= 24 connected near-white pixels; keeps tiny 2-6px specular glints on metal!)
                    if (comp.Count >= 24)
                    {
                        foreach (int pt in comp)
                        {
                            toRemove[pt % w, pt / w] = true;
                            boxCnt++;
                        }
                    }
                }
            }
            Console.WriteLine("Box " + bi + " marked pixels: " + boxCnt);
            totalRemoved += boxCnt;
        }

        // Remove marked core pixels cleanly
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (toRemove[x, y])
                {
                    int idx = y * bd.Stride + x * 4;
                    buf[idx + 3] = 0;
                }
            }
        }

        // Soft 2-pixel fringe fade right next to removed white islands (eliminates chalky white rim!)
        for (int pass = 0; pass < 2; pass++)
        {
            byte[] nextA = new byte[w * h];
            for (int y = 1; y < h - 1; y++)
            {
                for (int x = 1; x < w - 1; x++)
                {
                    int idx = y * bd.Stride + x * 4;
                    byte a = buf[idx + 3];
                    nextA[y * w + x] = a;
                    if (a == 0) continue;
                    bool adjRem = toRemove[x - 1, y] || toRemove[x + 1, y] || toRemove[x, y - 1] || toRemove[x, y + 1];
                    if (adjRem && IsSoftFringe(buf[idx + 2], buf[idx + 1], buf[idx], a))
                    {
                        nextA[y * w + x] = (byte)(a * (pass == 0 ? 0.22 : 0.45));
                    }
                }
            }
            for (int y = 1; y < h - 1; y++)
            {
                for (int x = 1; x < w - 1; x++)
                {
                    int idx = y * bd.Stride + x * 4;
                    if (nextA[y * w + x] != buf[idx + 3])
                    {
                        buf[idx + 3] = nextA[y * w + x];
                        if (buf[idx + 3] < 40) toRemove[x, y] = true;
                    }
                }
            }
        }

        System.Runtime.InteropServices.Marshal.Copy(buf, 0, bd.Scan0, buf.Length);
        bmp.UnlockBits(bd);
        bmp.Save(path, ImageFormat.Png);
        bmp.Dispose();
        Console.WriteLine("Cleaned valkyrie.png! Total core pixels removed: " + totalRemoved);
    }
}
