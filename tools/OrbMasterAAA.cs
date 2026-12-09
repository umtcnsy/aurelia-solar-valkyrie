using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading.Tasks;

public class OrbMasterAAA {
    struct RGBA {
        public float R, G, B, A;
        public RGBA(float r, float g, float b, float a) { R = r; G = g; B = b; A = a; }
    }

    static float Clamp(float v, float lo, float hi) { return v < lo ? lo : (v > hi ? hi : v); }
    static float Smoothstep(float e0, float e1, float x) {
        float t = Clamp((x - e0) / (e1 - e0), 0f, 1f);
        return t * t * (3f - 2f * t);
    }

    static float[,] LoadRgb(string path, out int w, out int h) {
        using (Bitmap bmp = new Bitmap(path)) {
            w = bmp.Width; h = bmp.Height;
            float[,] data = new float[w * h, 3];
            BitmapData bd = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            unsafe {
                byte* ptr = (byte*)bd.Scan0;
                for (int y = 0; y < h; y++) {
                    byte* row = ptr + y * bd.Stride;
                    for (int x = 0; x < w; x++) {
                        int idx = y * w + x;
                        data[idx, 0] = row[x * 4 + 2] / 255f;
                        data[idx, 1] = row[x * 4 + 1] / 255f;
                        data[idx, 2] = row[x * 4 + 0] / 255f;
                    }
                }
            }
            bmp.UnlockBits(bd);
            return data;
        }
    }

    static void SampleBilinear(float[,] img, int w, int h, float fx, float fy, out float r, out float g, out float b) {
        if (fx < 0 || fy < 0 || fx >= w - 1 || fy >= h - 1) { r = g = b = 0; return; }
        int x0 = (int)fx, y0 = (int)fy;
        float tx = fx - x0, ty = fy - y0;
        int i00 = y0 * w + x0, i10 = i00 + 1, i01 = i00 + w, i11 = i01 + 1;
        float w00 = (1 - tx) * (1 - ty), w10 = tx * (1 - ty), w01 = (1 - tx) * ty, w11 = tx * ty;
        r = img[i00, 0] * w00 + img[i10, 0] * w10 + img[i01, 0] * w01 + img[i11, 0] * w11;
        g = img[i00, 1] * w00 + img[i10, 1] * w10 + img[i01, 1] * w01 + img[i11, 1] * w11;
        b = img[i00, 2] * w00 + img[i10, 2] * w10 + img[i01, 2] * w01 + img[i11, 2] * w11;
    }

    // Ultra-Clean Hand-Painted Golden Valkyrie Wing Extraction from 1024px sym_valk_helm (Zero soot halo, Zero shield scraps!)
    static RGBA SampleWing(float[,] helm, int hw, int hh, float nx, float ny, float wingScale, float wingOffsetX, float wingOffsetY, float goldBoost) {
        float ax = Math.Abs(nx);
        float wx = -(ax - wingOffsetX) / wingScale;
        float wy = (ny - wingOffsetY) / wingScale;

        // Curve upward slightly to hug the baroque circular gold bezel gracefully
        float rot = -0.15f;
        float c = (float)Math.Cos(rot), s = (float)Math.Sin(rot);
        float rx = wx * c - wy * s;
        float ry = wx * s + wy * c;

        float hx = (0.305f + rx * 0.34f) * hw;
        float hy = (0.382f + ry * 0.34f) * hh;
        float ux = hx / hw, uy = hy / hh;

        if (ux < 0.105f || ux > 0.345f || uy < 0.115f || uy > 0.525f)
            return new RGBA(0, 0, 0, 0);

        // Clean tight polygon contour strictly around the pure golden Valkyrie wing feathers!
        // 1. Cut off bottom circular Celtic-knot shield scraps below the lowest wing feather curve
        float botCurve = 0.420f + (ux - 0.12f) * 0.56f;
        if (uy > botCurve) return new RGBA(0, 0, 0, 0);
        // 2. Cut off upper-inner shield corner bump (near x=0.25..0.34, y < 0.25)
        float innerTopCut = 0.120f + (ux - 0.145f) * 1.18f;
        if (ux > 0.205f && uy < innerTopCut) return new RGBA(0, 0, 0, 0);
        // 3. Exclude inner helmet edge
        if (ux > 0.322f && uy > 0.28f) return new RGBA(0, 0, 0, 0);

        float r, g, b;
        SampleBilinear(helm, hw, hh, hx, hy, out r, out g, out b);

        // Reject dark soot / lens-glare haze on black background AND reject any crimson shield pixel!
        float maxC = Math.Max(r, Math.Max(g, b));
        if (r > 0.20f && g < r * 0.46f && uy > 0.34f) return new RGBA(0, 0, 0, 0);

        // Crisp hard-edged feather alpha (eliminates dark smoky soot around wingtips!)
        float alpha = Smoothstep(0.20f, 0.31f, maxC) * Smoothstep(0.12f, 0.20f, g);
        // Also soft feather bottom/top mask boundary
        alpha *= Smoothstep(botCurve, botCurve - 0.012f, uy);
        if (alpha <= 0.002f) return new RGBA(0, 0, 0, 0);

        // Un-premultiply dark edge slightly and apply rich 24K studio gold contrast
        float invA = 1f / Math.Max(0.45f, alpha);
        r = Clamp(r * (0.78f + 0.22f * invA) * goldBoost, 0f, 1f);
        g = Clamp(g * (0.78f + 0.22f * invA) * (goldBoost * 0.985f), 0f, 1f);
        b = Clamp(b * (0.78f + 0.22f * invA) * (goldBoost * 0.92f), 0f, 1f);

        float rootFade = Smoothstep(0.345f, 0.295f, ux);
        alpha *= rootFade;
        return new RGBA(r, g, b, alpha);
    }

    // Deep, Saturated, Jewelry-Grade Brilliant-Cut Crystal Sphere (Rich Facet Contrast — High Readability for Gold Numerals!)
    static RGBA RenderLuxuryGem(float nx, float ny, float rNorm,
        float[] shadowCol, float[] deepCol, float[] midCol, float[] brightCol) {
        if (rNorm > 1.02f) return new RGBA(0, 0, 0, 0);

        float ang = (float)Math.Atan2(ny, nx);
        if (ang < 0) ang += (float)(2.0 * Math.PI);

        // 12-fold Brilliant Cut Diamond / Sapphire Geometry
        int N = 12;
        float sector = (float)(2.0 * Math.PI / N);
        float aMod = ang % sector;
        float aHalf = aMod / sector;
        int secIdx = (int)Math.Floor(ang / sector);
        float aTri = Math.Abs(aHalf - 0.5f) * 2f;

        float cosHalf = (float)Math.Cos((aHalf - 0.5f) * sector);
        float rPoly = rNorm * cosHalf;
        float angShift = (ang + sector * 0.5f) % sector;
        float cosShift = (float)Math.Cos((angShift / sector - 0.5f) * sector);
        float rPolyShift = rNorm * cosShift;

        float fnx = 0f, fny = 0f, fnz = 1f;
        float facetEdge = 0f;
        float facetContrast = 0.5f;

        float rTable = 0.45f;
        float rStar  = 0.72f;
        float rCrown = 0.90f;

        // Deterministic rich crystal internal pavilion sparkle pattern (makes flat table look 3D deep like real sapphire/emerald!)
        int pavIdx = (int)Math.Floor(((ang + 0.22f) % (2.0 * Math.PI)) / (sector * 0.5f));
        float pavBright = ((pavIdx % 2 == 0) ? 0.56f : 0.34f) + 0.14f * (float)Math.Sin(pavIdx * 2.3f + 0.7f);

        if (rPoly < rTable) {
            // Deep rich polished table looking down into faceted internal pavilion triangles!
            float innerAng = (pavIdx + 0.5f) * (sector * 0.5f);
            float pavSlope = 0.24f * (rNorm / rTable);
            fnx = (float)Math.Cos(innerAng) * pavSlope + nx * 0.12f;
            fny = (float)Math.Sin(innerAng) * pavSlope + ny * 0.12f;
            fnz = 0.96f;
            // Subtle crisp internal triangular pavilion bounce lines inside the deep crystal
            float internalSeam = Smoothstep(0.86f, 1.0f, Math.Abs(((ang % (sector * 0.5f)) / (sector * 0.5f)) - 0.5f) * 2f) * (rNorm / rTable);
            facetEdge = Math.Max(Smoothstep(rTable - 0.022f, rTable, rPoly) * 0.75f, internalSeam * 0.28f);
            facetContrast = pavBright * (0.85f + 0.15f * (1f - rNorm / rTable));
        } else if (rPolyShift < rStar) {
            // Star & Main Kite Crown Facets — crisp contrasting bright vs deep royal angles!
            float starBoundary = rTable + (rStar - rTable) * (1f - aTri * 0.85f);
            bool isStar = (rPoly < starBoundary);
            float tilt = isStar ? 0.42f : 0.54f;
            float fAng = isStar ? (secIdx * sector + (aHalf > 0.5f ? sector * 0.75f : sector * 0.25f)) : (secIdx + 0.5f) * sector;
            fnx = (float)Math.Cos(fAng) * tilt;
            fny = (float)Math.Sin(fAng) * tilt;
            fnz = (float)Math.Sqrt(Math.Max(0.1f, 1f - tilt * tilt));
            facetContrast = isStar
                ? ((secIdx % 2 == 0) ? 0.78f : 0.34f)
                : ((secIdx % 2 == 0) ? 0.42f : 0.84f);
            float seamDist = Math.Abs(rPoly - starBoundary);
            facetEdge = Math.Max(Smoothstep(0.018f, 0f, seamDist) * 0.65f, Smoothstep(0.94f, 1.0f, aTri) * 0.45f);
        } else if (rPoly < rCrown) {
            // Steep Upper Girdle Facets — dramatic jewel cut reflection!
            float tilt = 0.70f;
            int subIdx = (int)Math.Floor(ang / (sector * 0.5f));
            float fAng = (subIdx + 0.5f) * (sector * 0.5f);
            fnx = (float)Math.Cos(fAng) * tilt;
            fny = (float)Math.Sin(fAng) * tilt;
            fnz = (float)Math.Sqrt(Math.Max(0.1f, 1f - tilt * tilt));
            facetContrast = (subIdx % 2 == 0) ? 0.82f : 0.24f;
            facetEdge = Smoothstep(0.020f, 0f, Math.Abs(rPolyShift - rStar)) * 0.55f;
        } else {
            // Deep dark pavilion bevel tucked cleanly into the carved gold setting
            float tilt = 0.86f;
            fnx = (float)Math.Cos(ang) * tilt;
            fny = (float)Math.Sin(ang) * tilt;
            fnz = 0.48f;
            facetContrast = 0.12f;
            facetEdge = Smoothstep(0.020f, 0f, Math.Abs(rPoly - rCrown)) * 0.4f;
        }

        float nl = (float)Math.Sqrt(fnx * fnx + fny * fny + fnz * fnz);
        fnx /= nl; fny /= nl; fnz /= nl;

        // Crisp Dual Studio Lighting (Top-Left Key + Bottom-Right Refracted Internal Bounce)
        float l1x = -0.54f, l1y = -0.60f, l1z = 0.59f;
        float l2x =  0.56f, l2y =  0.58f, l2z = 0.59f;
        float diff1 = Math.Max(0f, fnx * l1x + fny * l1y + fnz * l1z);
        float diff2 = Math.Max(0f, fnx * l2x + fny * l2y + fnz * l2z);

        float h1x = l1x, h1y = l1y, h1z = l1z + 1f;
        float h1l = (float)Math.Sqrt(h1x * h1x + h1y * h1y + h1z * h1z);
        float spec1 = (float)Math.Pow(Math.Max(0f, (fnx * h1x + fny * h1y + fnz * h1z) / h1l), 48.0);

        float h2x = l2x, h2y = l2y, h2z = l2z + 1f;
        float h2l = (float)Math.Sqrt(h2x * h2x + h2y * h2y + h2z * h2z);
        float spec2 = (float)Math.Pow(Math.Max(0f, (fnx * h2x + fny * h2y + fnz * h2z) / h2l), 28.0);

        // Rich 4-Stop Jewel Color Curve (Never washes out to milky white — deep jewel richness throughout!)
        float radialBounce = (float)Math.Exp(-Math.Pow((rNorm - 0.58f) * 3.0f, 2.0)) * diff2 * 0.30f;
        float shade = Clamp(facetContrast * 0.52f + diff1 * 0.34f + radialBounce - Smoothstep(0.68f, 1.0f, rNorm) * 0.34f, 0f, 1f);

        float r, g, b;
        if (shade < 0.33f) {
            float t = shade / 0.33f;
            r = shadowCol[0] * (1 - t) + deepCol[0] * t;
            g = shadowCol[1] * (1 - t) + deepCol[1] * t;
            b = shadowCol[2] * (1 - t) + deepCol[2] * t;
        } else if (shade < 0.72f) {
            float t = (shade - 0.33f) / 0.39f;
            r = deepCol[0] * (1 - t) + midCol[0] * t;
            g = deepCol[1] * (1 - t) + midCol[1] * t;
            b = deepCol[2] * (1 - t) + midCol[2] * t;
        } else {
            float t = (shade - 0.72f) / 0.28f;
            r = midCol[0] * (1 - t) + brightCol[0] * t;
            g = midCol[1] * (1 - t) + brightCol[1] * t;
            b = midCol[2] * (1 - t) + brightCol[2] * t;
        }

        // Subtle crisp facet edge light catch (colored with brightCol, NOT white wireframe!)
        float edgeGlow = facetEdge * (0.12f + 0.22f * diff1);
        r += brightCol[0] * edgeGlow;
        g += brightCol[1] * edgeGlow;
        b += brightCol[2] * edgeGlow;

        // Tight, wet-glass specular glint on top-left facet & bottom-right caustic reflection
        float gdx = nx + 0.34f, gdy = ny + 0.40f;
        float tightGloss = (float)Math.Exp(-(gdx * gdx * 22.0f + gdy * gdy * 32.0f)) * 0.52f;
        float spec = spec1 * 0.78f + spec2 * 0.26f + tightGloss;
        r += spec; g += spec; b += spec;

        // Rich deep drop-shadow cast by the raised 24K baroque gold bezel onto the gemstone rim
        float bezelAO = 1f - Smoothstep(0.76f, 1.0f, rNorm) * 0.66f;
        r *= bezelAO; g *= bezelAO; b *= bezelAO;

        // 2 small razor-sharp 4-point diamond star glints on upper-left & lower-right crown facets (NOT center so text stays crisp!)
        float[] sx = { -0.45f, 0.52f };
        float[] sy = { -0.46f, 0.42f };
        float[] ss = {  0.20f, 0.13f };
        for (int k = 0; k < 2; k++) {
            float dx = nx - sx[k], dy = ny - sy[k];
            float adx = Math.Abs(dx), ady = Math.Abs(dy);
            float star = (float)Math.Exp(-adx / (ss[k] * 0.52f)) * (float)Math.Exp(-ady / (ss[k] * 0.065f))
                       + (float)Math.Exp(-ady / (ss[k] * 0.52f)) * (float)Math.Exp(-adx / (ss[k] * 0.065f));
            float core = (float)Math.Exp(-(dx * dx + dy * dy) / (ss[k] * ss[k] * 0.045f));
            float gl = (star * 0.58f + core * 0.92f) * (k == 0 ? 1.0f : 0.72f);
            r += gl; g += gl; b += gl;
        }

        return new RGBA(Clamp(r, 0f, 1f), Clamp(g, 0f, 1f), Clamp(b, 0f, 1f), Smoothstep(1.02f, 0.98f, rNorm));
    }

    static RGBA AlphaOver(RGBA dst, RGBA src) {
        float outA = src.A + dst.A * (1f - src.A);
        if (outA <= 0.0001f) return new RGBA(0, 0, 0, 0);
        return new RGBA(
            (src.R * src.A + dst.R * dst.A * (1f - src.A)) / outA,
            (src.G * src.A + dst.G * dst.A * (1f - src.A)) / outA,
            (src.B * src.A + dst.B * dst.A * (1f - src.A)) / outA,
            outA
        );
    }

    public static void RenderAll(string brainDir, string outDir) {
        int aw, ah, hw, hh;
        float[,] aegis = LoadRgb(brainDir + "\\sym_aegis_1796834674127.jpg", out aw, out ah);
        float[,] helm  = LoadRgb(brainDir + "\\sym_valk_helm_1796834640120.jpg", out hw, out hh);

        // 4 Deep, Rich, Luxury Gemstone Palettes (Dark Shadow -> Deep Jewel -> Vibrant Mid -> Luminous Highlight)
        string[] names = { "mult-green.png", "mult-blue.png", "mult-pink.png", "mult-gold.png" };
        float[][] shadows = {
            new float[]{ 0.00f, 0.12f, 0.05f }, // Deep Emerald
            new float[]{ 0.01f, 0.04f, 0.26f }, // Deep Royal Sapphire
            new float[]{ 0.24f, 0.00f, 0.16f }, // Deep Imperial Ruby-Magenta
            new float[]{ 0.28f, 0.02f, 0.00f }  // Deep Imperial Blood-Ruby / Sun-Amber
        };
        float[][] deeps = {
            new float[]{ 0.00f, 0.34f, 0.14f },
            new float[]{ 0.02f, 0.18f, 0.66f },
            new float[]{ 0.56f, 0.02f, 0.36f },
            new float[]{ 0.68f, 0.12f, 0.01f }
        };
        float[][] mids = {
            new float[]{ 0.03f, 0.72f, 0.30f },
            new float[]{ 0.04f, 0.46f, 0.96f },
            new float[]{ 0.90f, 0.08f, 0.56f },
            new float[]{ 0.95f, 0.42f, 0.02f }
        };
        float[][] brights = {
            new float[]{ 0.32f, 0.98f, 0.56f },
            new float[]{ 0.28f, 0.84f, 1.00f },
            new float[]{ 1.00f, 0.46f, 0.84f },
            new float[]{ 1.00f, 0.84f, 0.22f }
        };

        int S = 512;
        for (int ti = 0; ti < 4; ti++) {
            bool isLegend = (ti == 3);
            bool isEpic = (ti == 2);
            float cyOff = 0.05f;
            float rGem = isLegend ? 0.555f : 0.538f;
            float rBezelOut = isLegend ? 0.752f : 0.728f;
            float wingScale = isLegend ? 1.05f : (isEpic ? 1.00f : 0.95f);
            float wingOffX = isLegend ? 0.56f : 0.545f;
            float wingOffY = isLegend ? 0.03f : 0.04f;
            float goldBoost = isLegend ? 1.14f : 1.06f;

            byte[] pixels = new byte[S * S * 4];
            Parallel.For(0, S, y => {
                for (int x = 0; x < S; x++) {
                    float ar = 0, ag = 0, ab = 0, aa = 0;
                    for (int sy = 0; sy < 2; sy++) {
                        for (int sx = 0; sx < 2; sx++) {
                            float nx = ((x + (sx + 0.5f) * 0.5f) / S) * 2f - 1f;
                            float ny = ((y + (sy + 0.5f) * 0.5f) / S) * 2f - 1f;

                            RGBA acc = new RGBA(0, 0, 0, 0);

                            // 1. LAYER 1: Razor-Clean Hand-Painted 24K Sculpted Golden Valkyrie Wings
                            RGBA wing = SampleWing(helm, hw, hh, nx, ny, wingScale, wingOffX, wingOffY, goldBoost);
                            if (wing.A > 0.001f) {
                                float dxm = nx, dym = ny - cyOff;
                                float dm = (float)Math.Sqrt(dxm * dxm + dym * dym);
                                float wingAO = Smoothstep(rBezelOut - 0.04f, rBezelOut + 0.14f, dm);
                                float sh = 0.44f + 0.56f * wingAO;
                                wing.R *= sh; wing.G *= sh; wing.B *= sh;
                                acc = AlphaOver(acc, wing);
                            }

                            float mx = nx, my = ny - cyOff;
                            float mr = (float)Math.Sqrt(mx * mx + my * my);

                            // 2. LAYER 2: Subtle dark jewelry drop shadow under bezel
                            if (mr < rBezelOut + 0.055f && mr > rGem - 0.04f) {
                                float shA = Smoothstep(rBezelOut + 0.055f, rBezelOut - 0.01f, mr) * 0.52f;
                                acc = AlphaOver(acc, new RGBA(0.08f, 0.02f, 0.01f, shA));
                            }

                            // 3. LAYER 3: Deep Luxury Brilliant-Cut Faceted Gemstone Orb!
                            if (mr <= rGem + 0.022f) {
                                RGBA gem = RenderLuxuryGem(mx / rGem, my / rGem, mr / rGem,
                                    shadows[ti], deeps[ti], mids[ti], brights[ti]);
                                acc = AlphaOver(acc, gem);
                            }

                            // 4. LAYER 4: 360° Hand-Painted 24K Baroque Filigree + Studded Gold Bezel
                            if (mr >= rGem - 0.02f && mr <= rBezelOut + 0.014f) {
                                float tRing = Clamp((mr - (rGem - 0.006f)) / (rBezelOut - (rGem - 0.006f)), 0f, 1f);
                                float aegisR = 258f + tRing * (341f - 258f);
                                float ang = (float)Math.Atan2(my, mx);
                                float axp = aw * 0.5f + (float)Math.Cos(ang) * aegisR;
                                float ayp = ah * 0.5f + (float)Math.Sin(ang) * aegisR;
                                float gr, gg, gb;
                                SampleBilinear(aegis, aw, ah, axp, ayp, out gr, out gg, out gb);

                                float rimDarkIn  = Smoothstep(0.0f, 0.06f, tRing);
                                float rimDarkOut = Smoothstep(1.0f, 0.93f, tRing);
                                float bevelShade = 0.50f + 0.50f * rimDarkIn * rimDarkOut;
                                float topLeftSpec = (float)Math.Pow(Math.Max(0f, -(mx * 0.62f + my * 0.78f) / Math.Max(0.001f, mr)), 5.5) * 0.24f;
                                float gMul = isLegend ? 1.15f : (isEpic ? 1.09f : 1.05f);
                                gr = Clamp(gr * bevelShade * gMul + topLeftSpec, 0f, 1f);
                                gg = Clamp(gg * bevelShade * (gMul * 0.985f) + topLeftSpec * 0.92f, 0f, 1f);
                                gb = Clamp(gb * bevelShade * (gMul * 0.93f) + topLeftSpec * 0.65f, 0f, 1f);

                                float ringAlpha = Smoothstep(rGem - 0.016f, rGem + 0.008f, mr)
                                                * Smoothstep(rBezelOut + 0.011f, rBezelOut - 0.008f, mr);
                                acc = AlphaOver(acc, new RGBA(gr, gg, gb, ringAlpha));
                            }

                            // 5. LAYER 5: Crisp Jewelry Sparkle Glints on Gold Bezel
                            if (acc.A > 0.2f) {
                                float[] gsx = isLegend ? new float[]{ -0.46f, 0.48f, 0.0f } : new float[]{ -0.46f, 0.45f };
                                float[] gsy = isLegend ? new float[]{ -0.44f + cyOff, -0.40f + cyOff, -rBezelOut + 0.05f + cyOff } : new float[]{ -0.44f + cyOff, 0.45f + cyOff };
                                for (int k = 0; k < gsx.Length; k++) {
                                    float dx = nx - gsx[k], dy = ny - gsy[k];
                                    float adx = Math.Abs(dx), ady = Math.Abs(dy);
                                    float sp = (float)Math.Exp(-adx / 0.088f) * (float)Math.Exp(-ady / 0.013f)
                                             + (float)Math.Exp(-ady / 0.088f) * (float)Math.Exp(-adx / 0.013f);
                                    float core = (float)Math.Exp(-(dx * dx + dy * dy) / 0.0012f);
                                    float gl = (sp * 0.58f + core * 0.90f) * (isLegend ? 1.0f : 0.78f);
                                    acc.R = Clamp(acc.R + gl, 0f, 1f);
                                    acc.G = Clamp(acc.G + gl * 0.97f, 0f, 1f);
                                    acc.B = Clamp(acc.B + gl * 0.85f, 0f, 1f);
                                }
                            }

                            ar += acc.R * acc.A;
                            ag += acc.G * acc.A;
                            ab += acc.B * acc.A;
                            aa += acc.A;
                        }
                    }
                    aa *= 0.25f;
                    int pIdx = (y * S + x) * 4;
                    if (aa > 0.002f) {
                        pixels[pIdx + 3] = (byte)Clamp(aa * 255f + 0.5f, 0f, 255f);
                        pixels[pIdx + 2] = (byte)Clamp((ar * 0.25f / aa) * 255f + 0.5f, 0f, 255f);
                        pixels[pIdx + 1] = (byte)Clamp((ag * 0.25f / aa) * 255f + 0.5f, 0f, 255f);
                        pixels[pIdx + 0] = (byte)Clamp((ab * 0.25f / aa) * 255f + 0.5f, 0f, 255f);
                    }
                }
            });

            using (Bitmap outBmp = new Bitmap(S, S, PixelFormat.Format32bppArgb)) {
                BitmapData bd = outBmp.LockBits(new Rectangle(0, 0, S, S), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
                System.Runtime.InteropServices.Marshal.Copy(pixels, 0, bd.Scan0, pixels.Length);
                outBmp.UnlockBits(bd);
                outBmp.Save(outDir + "\\" + names[ti], ImageFormat.Png);
            }
        }
    }
}
