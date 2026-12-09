using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;

public class GemMasterAAA
{
    static double Clamp(double v, double lo, double hi) { return v < lo ? lo : (v > hi ? hi : v); }
    static double Lerp(double a, double b, double t) { return a + (b - a) * t; }
    static double Smoothstep(double e0, double e1, double x)
    {
        double t = Clamp((x - e0) / (e1 - e0), 0.0, 1.0);
        return t * t * (3.0 - 2.0 * t);
    }

    static double DistToSeg(double px, double py, double ax, double ay, double bx, double by, out double tOut)
    {
        double vx = bx - ax, vy = by - ay;
        double wx = px - ax, wy = py - ay;
        double len2 = vx * vx + vy * vy;
        double t = len2 > 1e-12 ? Clamp((wx * vx + wy * vy) / len2, 0.0, 1.0) : 0.0;
        tOut = t;
        double dx = px - (ax + t * vx), dy = py - (ay + t * vy);
        return Math.Sqrt(dx * dx + dy * dy);
    }

    static double PolySDF(double px, double py, double[] vx, double[] vy, int n,
                          out int edgeIdx, out double edgeU, out double nearestVertDist, out int nearestVertIdx)
    {
        double minDist = 1e9;
        edgeIdx = 0;
        edgeU = 0.5;
        bool inside = true;
        double cross0 = (vx[1] - vx[0]) * (0.0 - vy[0]) - (vy[1] - vy[0]) * (0.0 - vx[0]);
        double signW = cross0 >= 0 ? 1.0 : -1.0;

        for (int i = 0; i < n; i++)
        {
            int j = (i + 1) % n;
            double ax = vx[i], ay = vy[i];
            double bx = vx[j], by = vy[j];
            double t;
            double d = DistToSeg(px, py, ax, ay, bx, by, out t);
            if (d < minDist)
            {
                minDist = d;
                edgeIdx = i;
                edgeU = t;
            }
            double cr = (bx - ax) * (py - ay) - (by - ay) * (px - ax);
            if (cr * signW < 0.0) inside = false;
        }

        nearestVertDist = 1e9;
        nearestVertIdx = 0;
        for (int i = 0; i < n; i++)
        {
            double d = Math.Sqrt((px - vx[i]) * (px - vx[i]) + (py - vy[i]) * (py - vy[i]));
            if (d < nearestVertDist) { nearestVertDist = d; nearestVertIdx = i; }
        }

        return inside ? -minDist : minDist;
    }

    static double RoundedPolySDF(double px, double py, double[] vx, double[] vy, int n, double cornerR,
                                 out int edgeIdx, out double edgeU, out double vDist, out int vIdx)
    {
        double d = PolySDF(px, py, vx, vy, n, out edgeIdx, out edgeU, out vDist, out vIdx);
        return d - cornerR;
    }

    static void SampleDonor(byte[] data, int stride, int w, int h, double fx, double fy, out double r, out double g, out double b)
    {
        fx = Clamp(fx, 0, w - 1.001);
        fy = Clamp(fy, 0, h - 1.001);
        int x0 = (int)fx, y0 = (int)fy;
        int x1 = Math.Min(x0 + 1, w - 1), y1 = Math.Min(y0 + 1, h - 1);
        double tx = fx - x0, ty = fy - y0;

        int i00 = y0 * stride + x0 * 4;
        int i10 = y0 * stride + x1 * 4;
        int i01 = y1 * stride + x0 * 4;
        int i11 = y1 * stride + x1 * 4;

        double w00 = (1 - tx) * (1 - ty), w10 = tx * (1 - ty), w01 = (1 - tx) * ty, w11 = tx * ty;
        b = (data[i00] * w00 + data[i10] * w10 + data[i01] * w01 + data[i11] * w11) / 255.0;
        g = (data[i00 + 1] * w00 + data[i10 + 1] * w10 + data[i01 + 1] * w01 + data[i11 + 1] * w11) / 255.0;
        r = (data[i00 + 2] * w00 + data[i10 + 2] * w10 + data[i01 + 2] * w01 + data[i11 + 2] * w11) / 255.0;
    }

    struct GemSpec
    {
        public string FileName;
        public int Sides;
        public double RotDeg;
        public double BaseR;
        public double InnerScale;
        public double ScaleX, ScaleY;
        public double OffsetY;
        public double CornerR;
        public double FrameThick;
        public bool HasMidScrollWings;
        public double[] Deep, Body, Fire, Spec;
        public double SparkleX1, SparkleY1, SparkleS1;
        public double SparkleX2, SparkleY2, SparkleS2;
    }

    static double GoldBezelHeight(double px, double py, double[] vx, double[] vy, double[] ivx, double[] ivy,
                                  int n, GemSpec spec, out double outerMask, out double innerMask,
                                  out double scrollDetail, out double rivetDetail, out double clawDetail, out double dUnionOut)
    {
        int ei, vi; double eu, vd;
        double dOuter = RoundedPolySDF(px, py, vx, vy, n, spec.CornerR, out ei, out eu, out vd, out vi);

        int iei, ivi; double ieu, ivd;
        double dInner = RoundedPolySDF(px, py, ivx, ivy, n, spec.CornerR * 0.42, out iei, out ieu, out ivd, out ivi);

        // Sculpted royal corner fleur-de-lis / diamond finials hugging every vertex cleanly
        double cornerClaw = 0.0;
        double cornerDist = 1e9;
        for (int i = 0; i < n; i++)
        {
            double ang = Math.Atan2(vy[i] - spec.OffsetY, vx[i]);
            double dx = px - vx[i], dy = py - vy[i];
            double ca = Math.Cos(-ang), sa = Math.Sin(-ang);
            double lx = dx * ca - dy * sa;
            double ly = dx * sa + dy * ca;

            // Sleek tapered regal corner crown-crest (crisp, not blobby!)
            double tipW = Lerp(0.068, 0.004, Clamp((lx + 0.02) / 0.115, 0.0, 1.0));
            double dFinial = Math.Max(Math.Abs(ly) - tipW, Math.Max(lx - 0.095, -lx - 0.04));
            // Tight shoulder curls hugging the frame corner
            double dCurl = Math.Sqrt((lx - 0.005) * (lx - 0.005) + (Math.Abs(ly) - 0.056) * (Math.Abs(ly) - 0.056)) - 0.028;
            double dC = Math.Min(dFinial, dCurl);
            if (dC < cornerDist) cornerDist = dC;

            // Inner prong clasping the gemstone corner slightly
            double dProng = Math.Sqrt((lx + 0.045) * (lx + 0.045) + ly * ly) - 0.026;
            cornerClaw = Math.Max(cornerClaw, Smoothstep(0.012, -0.010, dProng));
        }

        // Iconic Gates-style ornate curved filigree wings ONLY on the Blue Sapphire Diamond!
        double midScrollDist = 1e9;
        if (spec.HasMidScrollWings)
        {
            for (int i = 0; i < n; i++)
            {
                int j = (i + 1) % n;
                double mx = 0.5 * (vx[i] + vx[j]), my = 0.5 * (vy[i] + vy[j]);
                double ex = vx[j] - vx[i], ey = vy[j] - vy[i];
                double elen = Math.Sqrt(ex * ex + ey * ey);
                double nx = ey / elen, ny = -ex / elen;
                if (nx * mx + ny * (my - spec.OffsetY) < 0) { nx = -nx; ny = -ny; }
                double tx = -ny, ty = nx;
                double dx = px - mx, dy = py - my;
                double u = dx * tx + dy * ty;
                double v = dx * nx + dy * ny;

                double spireW = Lerp(0.072, 0.004, Clamp((v - 0.005) / 0.145, 0.0, 1.0));
                double dSpire = Math.Max(Math.Abs(u) - spireW, Math.Max(v - 0.148, -v));
                double dWing = Math.Sqrt((Math.Abs(u) - 0.088) * (Math.Abs(u) - 0.088) + (v - 0.045) * (v - 0.045)) - 0.046;
                double dM = Math.Min(dSpire, dWing);
                if (dM < midScrollDist) midScrollDist = dM;
            }
        }

        double dUnion = dOuter;
        double k1 = 0.018;
        double h1 = Clamp(0.5 + 0.5 * (cornerDist - dUnion) / k1, 0.0, 1.0);
        dUnion = Lerp(cornerDist, dUnion, h1) - k1 * h1 * (1.0 - h1);

        if (spec.HasMidScrollWings)
        {
            double k2 = 0.016;
            double h2 = Clamp(0.5 + 0.5 * (midScrollDist - dUnion) / k2, 0.0, 1.0);
            dUnion = Lerp(midScrollDist, dUnion, h2) - k2 * h2 * (1.0 - h2);
        }

        dUnionOut = dUnion;
        outerMask = Smoothstep(0.009, -0.009, dUnion);
        innerMask = Smoothstep(-0.007, 0.007, dInner);
        clawDetail = cornerClaw;

        // Crisp 3-tier stepped luxury gold jewelry molding:
        // outer beveled rail -> carved baroque scrollwork recess -> gleaming raised inner lip!
        double rimT = Clamp(-dOuter / Math.Max(0.04, spec.FrameThick), 0.0, 1.0);
        double outerBevel = Math.Exp(-Math.Pow((rimT - 0.19) / 0.14, 2.0)) * 0.68;
        double midRecess  = -Math.Exp(-Math.Pow((rimT - 0.50) / 0.13, 2.0)) * 0.24;
        double innerCrown = Math.Exp(-Math.Pow((rimT - 0.84) / 0.13, 2.0)) * 0.78;
        double baseDome   = Math.Sin(Clamp(-dUnion / (spec.FrameThick * 1.15), 0.0, 1.0) * Math.PI * 0.85) * 0.45;

        // Fine engraved classical scrollwork relief inside the middle gold channel
        double scrollWave = Math.Sin(eu * Math.PI * 14.0) * Math.Cos(rimT * Math.PI * 3.0);
        double fineScroll = 0.5 + 0.5 * Math.Sin(eu * Math.PI * 22.0 + Math.Sin(rimT * 10.0) * 1.4);
        scrollDetail = Clamp(fineScroll * Math.Exp(-Math.Pow((rimT - 0.50) / 0.22, 2.0)), 0.0, 1.0);

        // Polished spherical gold bead rivets at corners and along rails
        double rivet = 0.0;
        for (int i = 0; i < n; i++)
        {
            int j = (i + 1) % n;
            double ang = Math.Atan2(vy[i] - spec.OffsetY, vx[i]);
            double bx = vx[i] * 0.96 + Math.Cos(ang) * 0.012;
            double by = spec.OffsetY + (vy[i] - spec.OffsetY) * 0.96 + Math.Sin(ang) * 0.012;
            double dr = Math.Sqrt((px - bx) * (px - bx) + (py - by) * (py - by));
            rivet = Math.Max(rivet, Smoothstep(0.028, 0.006, dr));

            int numDots = (n == 3) ? 4 : (n == 4 ? 3 : 2);
            for (int r = 1; r <= numDots; r++)
            {
                double ft = r / (double)(numDots + 1);
                double rx = Lerp(vx[i], vx[j], ft);
                double ry = Lerp(vy[i], vy[j], ft);
                // Nudge slightly inward to sit squarely in the bezel rail center
                double cx = rx * 0.915;
                double cy = spec.OffsetY + (ry - spec.OffsetY) * 0.915;
                double dr2 = Math.Sqrt((px - cx) * (px - cx) + (py - cy) * (py - cy));
                rivet = Math.Max(rivet, Smoothstep(0.020, 0.004, dr2) * 0.92);
            }
        }
        rivetDetail = rivet;

        double ornamentH = Smoothstep(0.04, -0.03, Math.Min(cornerDist, midScrollDist)) * 0.48;
        double H = baseDome + outerBevel + midRecess + innerCrown + scrollWave * 0.08 + rivet * 0.50 + ornamentH + cornerClaw * 0.54;
        return H * outerMask;
    }

    static double StarGlint(double dx, double dy, double sz)
    {
        double r = Math.Sqrt(dx * dx + dy * dy);
        if (r > sz * 2.2) return 0.0;
        double core = Math.Exp(-(r * r) / (sz * sz * 0.045));
        double rayH = Math.Exp(-Math.Abs(dy) / (sz * 0.055)) * Math.Exp(-Math.Abs(dx) / (sz * 0.92));
        double rayV = Math.Exp(-Math.Abs(dx) / (sz * 0.055)) * Math.Exp(-Math.Abs(dy) / (sz * 0.92));
        double u = (dx + dy) * 0.7071, v = (dx - dy) * 0.7071;
        double diag = (Math.Exp(-Math.Abs(v) / (sz * 0.04)) * Math.Exp(-Math.Abs(u) / (sz * 0.34)) +
                       Math.Exp(-Math.Abs(u) / (sz * 0.04)) * Math.Exp(-Math.Abs(v) / (sz * 0.34))) * 0.35;
        return Clamp(core * 1.12 + (rayH + rayV) * 0.80 + diag, 0.0, 1.25);
    }

    static void RenderGem(GemSpec spec, byte[] donorData, int donorStride, int donorW, int donorH, string outDir)
    {
        const int S = 512;
        const int SS = 2;
        Bitmap bmp = new Bitmap(S, S, PixelFormat.Format32bppArgb);
        BitmapData bd = bmp.LockBits(new Rectangle(0, 0, S, S), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
        byte[] outBuf = new byte[bd.Stride * S];

        int n = spec.Sides;
        double[] vx = new double[n], vy = new double[n];
        double[] ivx = new double[n], ivy = new double[n];
        double[] tvx = new double[n], tvy = new double[n];

        double tableScale = spec.InnerScale * 0.565;

        for (int i = 0; i < n; i++)
        {
            double a = (spec.RotDeg + i * (360.0 / n)) * Math.PI / 180.0;
            double cx = Math.Cos(a) * spec.BaseR * spec.ScaleX;
            double cy = Math.Sin(a) * spec.BaseR * spec.ScaleY + spec.OffsetY;
            vx[i] = cx;
            vy[i] = cy;

            ivx[i] = cx * spec.InnerScale;
            ivy[i] = spec.OffsetY + (cy - spec.OffsetY) * spec.InnerScale;

            tvx[i] = cx * tableScale;
            tvy[i] = spec.OffsetY + (cy - spec.OffsetY) * tableScale;
        }

        // Studio Key light (top-left) & Warm Rim Fill (bottom-right)
        double l1x = -0.50, l1y = -0.68, l1z = 0.54;
        double l1len = Math.Sqrt(l1x * l1x + l1y * l1y + l1z * l1z);
        l1x /= l1len; l1y /= l1len; l1z /= l1len;

        double l2x = 0.52, l2y = 0.62, l2z = 0.58;
        double l2len = Math.Sqrt(l2x * l2x + l2y * l2y + l2z * l2z);
        l2x /= l2len; l2y /= l2len; l2z /= l2len;

        double h1x = l1x, h1y = l1y, h1z = l1z + 1.0;
        double h1l = Math.Sqrt(h1x * h1x + h1y * h1y + h1z * h1z);
        h1x /= h1l; h1y /= h1l; h1z /= h1l;

        double h2x = l2x, h2y = l2y, h2z = l2z + 1.0;
        double h2l = Math.Sqrt(h2x * h2x + h2y * h2y + h2z * h2z);
        h2x /= h2l; h2y /= h2l; h2z /= h2l;

        Parallel.For(0, S, pyPx =>
        {
            for (int pxPx = 0; pxPx < S; pxPx++)
            {
                double accR = 0, accG = 0, accB = 0, accA = 0;

                for (int sy = 0; sy < SS; sy++)
                {
                    for (int sx = 0; sx < SS; sx++)
                    {
                        double x = ((pxPx + (sx + 0.5) / SS) / S) * 2.0 - 1.0;
                        double y = ((pyPx + (sy + 0.5) / SS) / S) * 2.0 - 1.0;

                        // Soft warm-violet studio drop shadow beneath frame
                        double shOut, shIn, shSc, shRv, shCl, shDu;
                        GoldBezelHeight(x - 0.012, y - 0.032, vx, vy, ivx, ivy, n, spec, out shOut, out shIn, out shSc, out shRv, out shCl, out shDu);
                        double shadowA = Smoothstep(0.055, -0.020, shDu) * 0.44;

                        double outerMask, innerMask, scrollDet, rivetDet, clawDet, dUnion;
                        double h0 = GoldBezelHeight(x, y, vx, vy, ivx, ivy, n, spec, out outerMask, out innerMask, out scrollDet, out rivetDet, out clawDet, out dUnion);

                        double pR = 0, pG = 0, pB = 0, pA = 0;
                        if (shadowA > 0.001)
                        {
                            pR = 0.05 * shadowA;
                            pG = 0.01 * shadowA;
                            pB = 0.08 * shadowA;
                            pA = shadowA;
                        }

                        int gEi, gVi; double gEu, gVd;
                        double dGem = RoundedPolySDF(x, y, ivx, ivy, n, spec.CornerR * 0.42, out gEi, out gEu, out gVd, out gVi);

                        if (outerMask > 0.002)
                        {
                            double eps = 0.0055;
                            double d1, d2, d3, d4, d5, d6;
                            double hx = GoldBezelHeight(x + eps, y, vx, vy, ivx, ivy, n, spec, out d1, out d2, out d3, out d4, out d5, out d6);
                            double hy = GoldBezelHeight(x, y + eps, vx, vy, ivx, ivy, n, spec, out d1, out d2, out d3, out d4, out d5, out d6);
                            double gx = (hx - h0) / eps;
                            double gy = (hy - h0) / eps;
                            double nz = 1.48;
                            double nLen = Math.Sqrt(gx * gx + gy * gy + nz * nz);
                            double nx = -gx / nLen, ny = -gy / nLen; nz /= nLen;

                            // Sample real hand-painted 24K baroque patina from Aegis Shield gold ring!
                            double ang = Math.Atan2(y - spec.OffsetY, x);
                            double rad = Math.Sqrt(x * x + (y - spec.OffsetY) * (y - spec.OffsetY));
                            double sampleR = 278.0 + ((rad * 300.0) % 52.0);
                            double sxD = 512.0 + Math.Cos(ang) * sampleR;
                            double syD = 512.0 + Math.Sin(ang) * sampleR;
                            double dr, dg, db;
                            SampleDonor(donorData, donorStride, donorW, donorH, sxD, syD, out dr, out dg, out db);
                            double donorLum = 0.30 * dr + 0.59 * dg + 0.11 * db;
                            double texMod = Clamp(0.86 + (donorLum - 0.50) * 0.52, 0.72, 1.24);

                            double diff1 = Math.Max(0.0, nx * l1x + ny * l1y + nz * l1z);
                            double diff2 = Math.Max(0.0, nx * l2x + ny * l2y + nz * l2z);
                            double spec1 = Math.Pow(Math.Max(0.0, nx * h1x + ny * h1y + nz * h1z), 26.0);
                            double spec2 = Math.Pow(Math.Max(0.0, nx * h2x + ny * h2y + nz * h2z), 18.0) * 0.38;
                            double specBroad = Math.Pow(Math.Max(0.0, nx * h1x + ny * h1y + nz * h1z), 6.0);
                            // Anisotropic brushed metallic horizon band so gold gleams like real polished bullion!
                            double metalBand = Math.Pow(0.5 + 0.5 * Math.Sin(nx * 3.2 - ny * 2.8 + 0.6), 3.0) * 0.24;

                            double gemCreviceAO = 1.0 - 0.65 * Smoothstep(0.032, 0.0, Math.Abs(dGem));
                            double patAO = (0.78 + 0.22 * scrollDet) * (0.90 + 0.25 * rivetDet) * (0.92 + 0.22 * clawDet);
                            double shade = (0.34 + 0.78 * diff1 + 0.36 * diff2 + metalBand) * texMod * patAO * gemCreviceAO;

                            // Gleaming 24K Luxury Gold ramp (vibrant, luminous champagne-gold — zero muddy brown!)
                            double gR, gG, gB;
                            double st = Clamp(shade, 0.0, 1.50);
                            if (st < 0.48)
                            {
                                double u = st / 0.48;
                                gR = Lerp(0.32, 0.88, u);
                                gG = Lerp(0.13, 0.58, u);
                                gB = Lerp(0.02, 0.07, u);
                            }
                            else if (st < 1.02)
                            {
                                double u = (st - 0.48) / 0.54;
                                gR = Lerp(0.88, 1.00, u);
                                gG = Lerp(0.58, 0.88, u);
                                gB = Lerp(0.07, 0.32, u);
                            }
                            else
                            {
                                double u = Clamp((st - 1.02) / 0.48, 0.0, 1.0);
                                gR = 1.00;
                                gG = Lerp(0.88, 0.98, u);
                                gB = Lerp(0.32, 0.76, u);
                            }

                            gR += specBroad * 0.24 + (spec1 + spec2) * 0.82;
                            gG += specBroad * 0.20 + (spec1 + spec2) * 0.76;
                            gB += specBroad * 0.07 + (spec1 + spec2) * 0.56;

                            // Crisp dark antique-bronze silhouette ink line on very outer contour
                            double silDark = Smoothstep(-0.015, 0.006, dUnion);
                            gR *= Lerp(1.0, 0.42, silDark);
                            gG *= Lerp(1.0, 0.28, silDark);
                            gB *= Lerp(1.0, 0.14, silDark);

                            double frameAlpha = outerMask * Clamp(innerMask + clawDet * 0.95, 0.0, 1.0);
                            gR = Clamp(gR, 0.0, 1.0); gG = Clamp(gG, 0.0, 1.0); gB = Clamp(gB, 0.0, 1.0);
                            pR = gR * frameAlpha + pR * (1.0 - frameAlpha);
                            pG = gG * frameAlpha + pG * (1.0 - frameAlpha);
                            pB = gB * frameAlpha + pB * (1.0 - frameAlpha);
                            pA = frameAlpha + pA * (1.0 - frameAlpha);
                        }

                        // ==================== LUXURY BRILLIANT-CUT GEMSTONE CORE ====================
                        double gemMask = Smoothstep(0.008, -0.008, dGem) * (1.0 - clawDet * 0.92);
                        if (gemMask > 0.002)
                        {
                            int tEi, tVi; double tEu, tVd;
                            double dTable = PolySDF(x, y, tvx, tvy, n, out tEi, out tEu, out tVd, out tVi);

                            double gx = x, gy = y - spec.OffsetY;
                            double gRad = Math.Sqrt(gx * gx + gy * gy);
                            double gAng = Math.Atan2(gy, gx);

                            double fnx = 0, fny = 0, fnz = 1.0;
                            double ridgeLine = 0.0;
                            double facetIdHash = 0.0;
                            bool isTable = (dTable < 0.0);

                            if (isTable)
                            {
                                // Polished Table showing luminous internal pavilion refraction facets underneath!
                                double sectorSize = (2.0 * Math.PI) / (n * 2.0);
                                double rotRad = spec.RotDeg * Math.PI / 180.0;
                                double relAng = gAng - rotRad;
                                while (relAng < 0) relAng += 2.0 * Math.PI;
                                int pavIdx = (int)(relAng / sectorSize) % (n * 2);
                                double subU = (relAng / sectorSize) - Math.Floor(relAng / sectorSize);
                                double pavAng = rotRad + (pavIdx + 0.5) * sectorSize;
                                // Gentle refraction tilt so NO single wedge clips flat white!
                                double tilt = 0.24 + 0.10 * (pavIdx % 2);
                                fnx = Math.Cos(pavAng) * tilt;
                                fny = Math.Sin(pavAng) * tilt;
                                fnz = Math.Sqrt(Math.Max(0.2, 1.0 - fnx * fnx - fny * fny));
                                // Subtle internal chevron ridges
                                double seamD = Math.Min(subU, 1.0 - subU) * gRad;
                                ridgeLine = Smoothstep(0.011, 0.0, seamD) * 0.30;
                                ridgeLine = Math.Max(ridgeLine, Smoothstep(0.016, 0.0, -dTable) * 0.72);
                                facetIdHash = (pavIdx % 2 == 0) ? 0.065 : -0.055;
                            }
                            else
                            {
                                double ax = ivx[gEi], ay = ivy[gEi];
                                double bx = ivx[(gEi + 1) % n], by = ivy[(gEi + 1) % n];
                                double ex = bx - ax, ey = by - ay;
                                double elen = Math.Sqrt(ex * ex + ey * ey);
                                double enx = ey / elen, eny = -ex / elen;
                                double mx = 0.5 * (ax + bx), my = 0.5 * (ay + by) - spec.OffsetY;
                                if (enx * mx + eny * my < 0) { enx = -enx; eny = -eny; }

                                double cornerZone = Math.Min(gEu, 1.0 - gEu);
                                double radialFrac = Clamp(dTable / Math.Max(0.02, dTable - dGem), 0.0, 1.0);
                                bool isCornerKite = cornerZone < (0.24 * (0.35 + 0.65 * radialFrac));

                                if (isCornerKite)
                                {
                                    int vUse = (gEu < 0.5) ? gEi : ((gEi + 1) % n);
                                    double vang = Math.Atan2(ivy[vUse] - spec.OffsetY, ivx[vUse]);
                                    double sideSign = (gEu < 0.5) ? -0.18 : 0.18;
                                    fnx = Math.Cos(vang + sideSign) * 0.60;
                                    fny = Math.Sin(vang + sideSign) * 0.60;
                                    fnz = 0.80;
                                    facetIdHash = (gEu < 0.5) ? 0.10 : -0.10;
                                    double kiteEdge = Math.Abs(cornerZone - 0.24 * (0.35 + 0.65 * radialFrac));
                                    ridgeLine = Smoothstep(0.022, 0.0, kiteEdge) * 0.52;
                                }
                                else
                                {
                                    fnx = enx * 0.58;
                                    fny = eny * 0.58;
                                    fnz = 0.815;
                                    facetIdHash = (gEi % 2 == 0) ? 0.06 : -0.06;
                                    ridgeLine = Smoothstep(0.015, 0.0, dTable) * 0.78;
                                }
                            }

                            double gDiff1 = Math.Max(0.0, fnx * l1x + fny * l1y + fnz * l1z);
                            double gSpecRaw = Math.Pow(Math.Max(0.0, fnx * h1x + fny * h1y + fnz * h1z), 36.0);
                            // Keep specular controlled on table so zero chalky white wedge!
                            double gSpec1 = isTable ? (gSpecRaw * 0.34) : (gSpecRaw * 0.58);

                            // Rich internal fire caustics bouncing brightly on the lower-right & opposite crystal facets
                            double causticDir = Math.Max(0.0, (gx * 0.58 + gy * 0.66) * 1.40 + 0.30);
                            double internalBounce = Math.Max(0.0, -(fnx * l1x + fny * l1y) + 0.50) * 0.58;
                            double causticFire = Clamp(causticDir * 0.62 + internalBounce * 0.48, 0.0, 1.25);

                            double centerGlow = Math.Exp(-gRad * gRad * 4.5) * 0.30;
                            double edgeDepthAO = Smoothstep(0.0, 0.095, -dGem);
                            double energy = Clamp(0.18 + gDiff1 * 0.42 + causticFire * 0.52 + centerGlow + facetIdHash, 0.0, 1.32);
                            energy *= Lerp(0.30, 1.0, edgeDepthAO);

                            double jR, jG, jB;
                            if (energy < 0.48)
                            {
                                double u = energy / 0.48;
                                jR = Lerp(spec.Deep[0], spec.Body[0], u);
                                jG = Lerp(spec.Deep[1], spec.Body[1], u);
                                jB = Lerp(spec.Deep[2], spec.Body[2], u);
                            }
                            else if (energy < 0.96)
                            {
                                double u = (energy - 0.48) / 0.48;
                                jR = Lerp(spec.Body[0], spec.Fire[0], u);
                                jG = Lerp(spec.Body[1], spec.Fire[1], u);
                                jB = Lerp(spec.Body[2], spec.Fire[2], u);
                            }
                            else
                            {
                                double u = Clamp((energy - 0.96) / 0.48, 0.0, 1.0);
                                jR = Lerp(spec.Fire[0], spec.Spec[0], u);
                                jG = Lerp(spec.Fire[1], spec.Spec[1], u);
                                jB = Lerp(spec.Fire[2], spec.Spec[2], u);
                            }

                            // Crisp upper-left wet-glass reflection sheen (jewel-tinted, silky, zero chalky blowout!)
                            double glossDot = Math.Exp(-(Math.Pow((gx + 0.14) / 0.16, 2.0) + Math.Pow((gy + 0.14) / 0.11, 2.0)));
                            double crispSheen = (isTable ? 0.32 : 0.14) * glossDot;

                            double lightSide = Clamp(0.55 - (gx * 0.5 + gy * 0.6), 0.18, 1.0);
                            double ridgeAdd = ridgeLine * lightSide * 0.54;

                            jR += gSpec1 * (0.45 + 0.55 * spec.Spec[0]) + crispSheen * (0.35 + 0.65 * spec.Spec[0]) + ridgeAdd * (0.35 + 0.65 * spec.Spec[0]);
                            jG += gSpec1 * (0.45 + 0.55 * spec.Spec[1]) + crispSheen * (0.35 + 0.65 * spec.Spec[1]) + ridgeAdd * (0.35 + 0.65 * spec.Spec[1]);
                            jB += gSpec1 * (0.45 + 0.55 * spec.Spec[2]) + crispSheen * (0.35 + 0.65 * spec.Spec[2]) + ridgeAdd * (0.35 + 0.65 * spec.Spec[2]);

                            // Crisp refined diamond star glints
                            double sp1 = StarGlint(x - spec.SparkleX1, y - spec.SparkleY1, spec.SparkleS1);
                            double sp2 = StarGlint(x - spec.SparkleX2, y - spec.SparkleY2, spec.SparkleS2);
                            double spTot = Clamp(sp1 + sp2 * 0.70, 0.0, 1.2);
                            jR += spTot * 1.0;
                            jG += spTot * 0.99;
                            jB += spTot * 0.96;

                            // Deep dark gold-channel setting shadow around inner girdle
                            double seamDark = Smoothstep(0.022, 0.0, -dGem);
                            jR *= Lerp(1.0, 0.18, seamDark);
                            jG *= Lerp(1.0, 0.12, seamDark);
                            jB *= Lerp(1.0, 0.09, seamDark);

                            jR = Clamp(jR, 0.0, 1.0); jG = Clamp(jG, 0.0, 1.0); jB = Clamp(jB, 0.0, 1.0);
                            pR = jR * gemMask + pR * (1.0 - gemMask);
                            pG = jG * gemMask + pG * (1.0 - gemMask);
                            pB = jB * gemMask + pB * (1.0 - gemMask);
                            pA = gemMask + pA * (1.0 - gemMask);
                        }

                        // Subtle sparkle halo kissing bezel lip
                        double ovSp = StarGlint(x - spec.SparkleX1, y - spec.SparkleY1, spec.SparkleS1 * 0.85) * 0.58;
                        if (ovSp > 0.02 && pA > 0.25)
                        {
                            pR = Clamp(pR + ovSp * pA, 0.0, 1.0);
                            pG = Clamp(pG + ovSp * 0.98 * pA, 0.0, 1.0);
                            pB = Clamp(pB + ovSp * 0.92 * pA, 0.0, 1.0);
                        }

                        accR += pR; accG += pG; accB += pB; accA += pA;
                    }
                }

                double inv = 1.0 / (SS * SS);
                double fA = Clamp(accA * inv, 0.0, 1.0);
                double fR = fA > 1e-4 ? Clamp((accR * inv) / fA, 0.0, 1.0) : 0.0;
                double fG = fA > 1e-4 ? Clamp((accG * inv) / fA, 0.0, 1.0) : 0.0;
                double fB = fA > 1e-4 ? Clamp((accB * inv) / fA, 0.0, 1.0) : 0.0;

                int idx = pyPx * bd.Stride + pxPx * 4;
                outBuf[idx]     = (byte)(fB * 255.0 + 0.5);
                outBuf[idx + 1] = (byte)(fG * 255.0 + 0.5);
                outBuf[idx + 2] = (byte)(fR * 255.0 + 0.5);
                outBuf[idx + 3] = (byte)(fA * 255.0 + 0.5);
            }
        });

        System.Runtime.InteropServices.Marshal.Copy(outBuf, 0, bd.Scan0, outBuf.Length);
        bmp.UnlockBits(bd);
        string outPath = Path.Combine(outDir, spec.FileName);
        bmp.Save(outPath, ImageFormat.Png);
        bmp.Dispose();
        Console.WriteLine("Rendered " + spec.FileName);
    }

    public static void Main(string[] args)
    {
        string donorPath = args[0];
        string outDir = args[1];

        Bitmap donorBmp = new Bitmap(donorPath);
        BitmapData dd = donorBmp.LockBits(new Rectangle(0, 0, donorBmp.Width, donorBmp.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        byte[] donorBytes = new byte[dd.Stride * donorBmp.Height];
        System.Runtime.InteropServices.Marshal.Copy(dd.Scan0, donorBytes, 0, donorBytes.Length);
        int dW = donorBmp.Width, dH = donorBmp.Height, dStride = dd.Stride;
        donorBmp.UnlockBits(dd);
        donorBmp.Dispose();

        GemSpec[] specs = new GemSpec[]
        {
            // 1. Imperial Blood-Ruby Pentagon
            new GemSpec {
                FileName = "sym-gem-ruby.png",
                Sides = 5, RotDeg = -90.0, BaseR = 0.78, InnerScale = 0.79, ScaleX = 1.04, ScaleY = 1.04, OffsetY = 0.05,
                CornerR = 0.032, FrameThick = 0.140, HasMidScrollWings = false,
                Deep = new double[] { 0.18, 0.005, 0.025 },
                Body = new double[] { 0.74, 0.020, 0.080 },
                Fire = new double[] { 1.00, 0.13,  0.17 },
                Spec = new double[] { 1.00, 0.72,  0.68 },
                SparkleX1 = -0.22, SparkleY1 = -0.20, SparkleS1 = 0.115,
                SparkleX2 =  0.24, SparkleY2 =  0.24, SparkleS2 = 0.075
            },
            // 2. Solar Sunstone Hexagon
            new GemSpec {
                FileName = "sym-gem-amber.png",
                Sides = 6, RotDeg = 0.0, BaseR = 0.78, InnerScale = 0.79, ScaleX = 1.03, ScaleY = 1.03, OffsetY = 0.0,
                CornerR = 0.028, FrameThick = 0.135, HasMidScrollWings = false,
                Deep = new double[] { 0.30, 0.075, 0.004 },
                Body = new double[] { 0.85, 0.38,  0.015 },
                Fire = new double[] { 1.00, 0.76,  0.06 },
                Spec = new double[] { 1.00, 0.96,  0.60 },
                SparkleX1 = -0.21, SparkleY1 = -0.21, SparkleS1 = 0.115,
                SparkleX2 =  0.22, SparkleY2 =  0.22, SparkleS2 = 0.075
            },
            // 3. Celestial Royal Sapphire Star-Diamond
            new GemSpec {
                FileName = "sym-gem-blue.png",
                Sides = 4, RotDeg = -90.0, BaseR = 0.78, InnerScale = 0.76, ScaleX = 1.03, ScaleY = 1.03, OffsetY = 0.0,
                CornerR = 0.024, FrameThick = 0.132, HasMidScrollWings = true,
                Deep = new double[] { 0.01, 0.06, 0.28 },
                Body = new double[] { 0.02, 0.32, 0.86 },
                Fire = new double[] { 0.08, 0.74, 1.00 },
                Spec = new double[] { 0.72, 0.96, 1.00 },
                SparkleX1 = -0.18, SparkleY1 = -0.20, SparkleS1 = 0.115,
                SparkleX2 =  0.20, SparkleY2 =  0.20, SparkleS2 = 0.075
            },
            // 4. Valhalla Imperial Emerald Triangle
            new GemSpec {
                FileName = "sym-gem-green.png",
                Sides = 3, RotDeg = -90.0, BaseR = 0.81, InnerScale = 0.73, ScaleX = 1.07, ScaleY = 1.05, OffsetY = 0.19,
                CornerR = 0.026, FrameThick = 0.138, HasMidScrollWings = false,
                Deep = new double[] { 0.005, 0.16, 0.055 },
                Body = new double[] { 0.02,  0.54, 0.18 },
                Fire = new double[] { 0.12,  0.94, 0.34 },
                Spec = new double[] { 0.74,  1.00, 0.78 },
                SparkleX1 = -0.11, SparkleY1 = -0.02, SparkleS1 = 0.110,
                SparkleX2 =  0.20, SparkleY2 =  0.34, SparkleS2 = 0.072
            },
            // 5. Astral Royal Amethyst Inverted Triangle
            new GemSpec {
                FileName = "sym-gem-purple.png",
                Sides = 3, RotDeg = 90.0, BaseR = 0.81, InnerScale = 0.73, ScaleX = 1.07, ScaleY = 1.05, OffsetY = -0.19,
                CornerR = 0.026, FrameThick = 0.138, HasMidScrollWings = false,
                Deep = new double[] { 0.11, 0.01, 0.24 },
                Body = new double[] { 0.44, 0.05, 0.80 },
                Fire = new double[] { 0.78, 0.22, 1.00 },
                Spec = new double[] { 0.96, 0.74, 1.00 },
                SparkleX1 = -0.20, SparkleY1 = -0.32, SparkleS1 = 0.110,
                SparkleX2 =  0.14, SparkleY2 =  0.04, SparkleS2 = 0.072
            }
        };

        foreach (var sp in specs)
            RenderGem(sp, donorBytes, dStride, dW, dH, outDir);
    }
}
