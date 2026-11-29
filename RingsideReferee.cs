using System.Numerics;
using Raylib_cs;

namespace KachiKoshi;

sealed class RingsideReferee : IDisposable
{
    readonly Mesh mesh;
    readonly Material material = Raylib.LoadMaterialDefault();
    // Watch the center from the back corner, beyond the screen-right arc of bales.
    static readonly Matrix4x4 Placement = Matrix4x4.Transpose(
        Matrix4x4.CreateRotationY(2.38f) * Matrix4x4.CreateTranslation(2.55f, 0, -2.32f));

    public RingsideReferee()
    {
        var sculpt = new Sculptor();
        var silk = new Color(66, 133, 124, 255);
        var ivory = new Color(234, 223, 194, 255);
        var gold = new Color(211, 166, 93, 255);
        var ink = new Color(46, 39, 41, 255);
        var skin = new Color(209, 154, 116, 255);

        // Split hakama, white tabi and a wide-sleeved hitatare tied at the waist.
        foreach (int side in new[] { -1, 1 })
        {
            float x = side * .14f;
            sculpt.RoundBoxLoft(ivory, new(0, .073f, .12f, -.044f, x),
                new(.054f, .074f, .12f, -.044f, x), new(.13f, .058f, .067f, 0, x));
            sculpt.Loft(silk, new(.09f, .089f, .095f, 0, x), new(.22f, .14f, .15f, 0, x),
                new(.67f, .154f, .18f, 0, x * .8f), new(.89f, .115f, .13f, 0, x * .6f));
        }
        sculpt.Loft(silk, new(.76f, .245f, .18f), new(.91f, .17f, .12f),
            new(1.20f, .245f, .16f), new(1.32f, .23f, .13f), new(1.38f, .10f, .09f));
        sculpt.Loft(gold, new(.86f, .204f, .153f), new(.94f, .19f, .14f));
        sculpt.Loft(ivory, new(1.19f, .025f, .02f, -.15f), new(1.34f, .105f, .086f, -.065f),
            new(1.38f, .092f, .087f, -.04f));
        sculpt.RoundBoxLoft(silk, new(.78f, .09f, .10f, 0, -.24f),
            new(1.01f, .12f, .13f, -.02f, -.26f), new(1.29f, .10f, .112f, 0, -.20f));
        sculpt.RoundBoxLoft(gold, new(.80f, .096f, .107f, 0, -.242f),
            new(.83f, .10f, .112f, -.004f, -.245f));
        sculpt.Loft(skin, new(.76f, .045f, .047f, -.05f, -.25f),
            new(.89f, .058f, .058f, -.07f, -.25f));
        sculpt.RoundBoxLoft(silk, new(.89f, .10f, .13f, -.10f, .30f),
            new(1.11f, .13f, .18f, -.13f, .30f), new(1.30f, .10f, .11f, 0, .20f));
        sculpt.Loft(skin, new(1.07f, .046f, .054f, -.31f, .31f),
            new(1.16f, .058f, .08f, -.29f, .31f));

        sculpt.Loft(skin, new(1.34f, .065f, .077f, -.045f), new(1.43f, .105f, .11f, -.045f),
            new(1.56f, .119f, .116f, -.03f), new(1.61f, .097f, .093f));
        sculpt.Loft(skin, new(1.45f, .029f, .031f, -.15f), new(1.50f, .025f, .039f, -.14f));
        foreach (int side in new[] { -1, 1 })
            sculpt.Loft(ink, new(1.508f, .025f, .014f, -.132f, side * .046f),
                new(1.523f, .029f, .016f, -.132f, side * .046f));
        // Black eboshi: a fitted band and a tall crown swept back from the brow.
        sculpt.Loft(ink, new(1.54f, .123f, .124f, -.027f), new(1.60f, .126f, .125f, -.02f),
            new(1.73f, .080f, .089f, .021f), new(1.81f, .046f, .067f, .059f));

        // Gunbai: lacquered double-lobed paddle held upright in the extended hand.
        sculpt.Loft(ink, new(.98f, .021f, .021f, -.31f, .31f),
            new(1.30f, .022f, .022f, -.41f, .35f));
        sculpt.Loft(ink, new(1.25f, .043f, .032f, -.40f, .35f),
            new(1.31f, .16f, .04f, -.424f, .36f), new(1.39f, .095f, .04f, -.45f, .37f),
            new(1.48f, .17f, .04f, -.48f, .38f), new(1.54f, .10f, .033f, -.50f, .39f),
            new(1.55f, .037f, .024f, -.51f, .39f));
        sculpt.Loft(gold, new(1.39f, .027f, .014f, -.49f, .37f),
            new(1.44f, .041f, .018f, -.50f, .37f), new(1.47f, .022f, .015f, -.51f, .38f));
        mesh = sculpt.Upload();
    }

    public void Draw() => Raylib.DrawMesh(mesh, material, Placement);

    public void Dispose()
    {
        Raylib.UnloadMesh(mesh);
        Raylib.UnloadMaterial(material);
    }
}
