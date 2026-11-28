using System.Numerics;
using Raylib_cs;

namespace KachiKoshi;

// The tsuriyane hangs from above; none of its timbers extend down to the clay.
static class TournamentRoof
{
    static readonly Color Copper = new(65, 100, 93, 255), Lip = new(47, 72, 68, 255),
        Gable = new(203, 183, 151, 255), Timber = new(148, 101, 68, 255),
        Curtain = new(74, 53, 80, 255), Brass = new(183, 153, 97, 255),
        Cable = new(56, 62, 62, 255);
    static readonly int[] Sides = [-1, 1];

    public static void Draw()
    {
        const float eave = 3.04f, ridge = 3.93f, halfLength = 2.45f;
        foreach (int side in Sides)
        {
            // Two pitches on each side flatten into overhanging copper eaves.
            Vector3 At(float x, float y, float z) => new(side * x, y, side * z);
            var peak = At(0, ridge, halfLength);
            var bend = At(1.90f, eave + .15f, halfLength);
            var edge = At(2.70f, eave, halfLength);
            var along = At(0, 0, -2 * halfLength);
            Quad(peak, bend, bend + along, peak + along, Copper);
            Quad(bend, edge, edge + along, bend + along, Lip);

            // Gable facing this end of the ridge, with paired bargeboards and a king post.
            var center = At(0, eave, halfLength);
            var otherBend = At(-1.90f, bend.Y, halfLength);
            var otherEdge = At(-2.70f, eave, halfLength);
            Quad(otherBend, otherEdge, edge, bend, Gable);
            Raylib.DrawTriangle3D(otherBend, bend, peak, Gable);
            Raylib.DrawCylinderEx(center, peak, .062f, .062f, 8, Timber);
            Raylib.DrawCubeV(At(0, eave + .27f, halfLength), new(3.23f, .062f, .066f), Timber);
            foreach (int slope in Sides)
            {
                var foot = At(slope * 1.90f, bend.Y, halfLength);
                Raylib.DrawCylinderEx(foot, peak + .18f * (peak - foot), .052f, .052f, 8, Timber);
                Raylib.DrawCubeV(At(slope * .90f, eave + .25f, halfLength), new(.056f, .50f, .060f), Timber);
            }
        }
        Raylib.DrawCubeV(new(0, ridge, 0), new(.17f, .12f, 5.08f), Lip);
        Raylib.DrawCubeV(new(0, eave - .045f, 0), new(5.40f, .09f, 4.92f), Timber);
        Raylib.DrawCubeV(new(0, eave - .18f, 0), new(4.98f, .20f, 4.60f), Curtain);
        foreach (int end in Sides)
        for (int i = -1; i <= 1; i++)
        {
            var crest = new Vector3(i * 1.64f, eave - .18f, end * 2.30f);
            Raylib.DrawCylinderEx(crest, crest + Vector3.UnitZ * (end * .006f), .071f, .071f, 16, Brass);
        }
        foreach (int x in Sides)
        foreach (int z in Sides)
        {
            var hanger = new Vector3(x * 1.72f, eave + .21f, z * 1.71f);
            Raylib.DrawCylinderEx(hanger, hanger + Vector3.UnitY * 5, .016f, .016f, 6, Cable);
            var corner = new Vector3(x * 2.43f, eave - .26f, z * 2.25f);
            var silk = z > 0
                ? (x > 0 ? new Color(175, 77, 65, 255) : new Color(218, 207, 182, 255))
                : (x > 0 ? new Color(70, 107, 96, 255) : new Color(62, 57, 66, 255));
            DrawTassel(corner, silk);
        }
    }

    static void DrawTassel(Vector3 corner, Color silk)
    {
        var knot = corner - Vector3.UnitY * .14f;
        Raylib.DrawCylinderEx(corner, knot, .022f, .022f, 8, Brass);
        Raylib.DrawSphereEx(knot, .056f, 6, 10, silk);
        Raylib.DrawCylinderEx(knot, knot - Vector3.UnitY * .23f, .033f, .078f, 10, silk);
        Raylib.DrawCylinderEx(knot - Vector3.UnitY * .049f, knot - Vector3.UnitY * .072f, .048f, .050f, 10, Brass);
    }

    static void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color color)
    {
        Raylib.DrawTriangle3D(a, b, c, color);
        Raylib.DrawTriangle3D(a, c, d, color);
    }
}
