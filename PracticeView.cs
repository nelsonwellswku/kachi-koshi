using System.Numerics;
using Raylib_cs;

namespace KachiKoshi;

static class PracticeView
{
    static readonly Color Clay = new(162, 115, 81, 255), Straw = new(232, 201, 144, 255),
        Ink = new(39, 46, 48, 255), Belt = new(45, 75, 94, 255), Skin = new(220, 163, 125, 255),
        Pad = new(136, 66, 51, 255), Binding = new(96, 51, 43, 255);

    public static void Run(bool practicePost)
    {
        Raylib.SetConfigFlags(ConfigFlags.Msaa4xHint);
        Raylib.InitWindow(1000, 650, practicePost ? "Kachi-koshi | Practice" : "Kachi-koshi | Face-off");
        try
        {
            Raylib.SetTargetFPS(60);
            var camera = new Camera3D(new(3.0f, 3.7f, 10.4f), new(.12f, 1.18f, .26f),
                Vector3.UnitY, 34, CameraProjection.Perspective);
            using var referee = new RingsideReferee();
            using var crowd = practicePost ? null : new CrowdAudio();
            while (RunAttempt(camera, practicePost, referee, crowd))
                crowd?.ResetBout();
        }
        finally { Raylib.CloseWindow(); }
    }

    // A reset creates the same initial rig, including its solver and contact history.
    static bool RunAttempt(Camera3D camera, bool practicePost, RingsideReferee referee, CrowdAudio? crowd)
    {
        using var scene = new PracticeScene(practicePost);
        using var blueMesh = new WrestlerMesh(scene.Player, Belt, Skin);
        using var redMesh = scene.Opponent is { } red
            ? new WrestlerMesh(red, Pad, new Color(185, 129, 96, 255)) : null;
        double accumulator = 0;
        while (!Raylib.WindowShouldClose())
        {
            bool reset = Raylib.IsKeyPressed(KeyboardKey.R);
            bool strike = false;
            float frameTime = Raylib.GetFrameTime();
            var input = new LimbInput(Raylib.IsKeyDown(KeyboardKey.Q), Raylib.IsKeyDown(KeyboardKey.P),
                Raylib.IsKeyDown(KeyboardKey.W), Raylib.IsKeyDown(KeyboardKey.O));
            accumulator += Math.Min(frameTime, .1f);
            while (accumulator >= PracticeScene.StepTime)
            {
                scene.Step(input);
                strike |= scene.Player.PalmHit.Any(hit => hit) || scene.Opponent?.PalmHit.Any(hit => hit) == true;
                accumulator -= PracticeScene.StepTime;
            }
            crowd?.Update(scene, frameTime, strike);
            Raylib.BeginDrawing();
            Raylib.ClearBackground(new Color(92, 105, 106, 255));
            Raylib.BeginMode3D(camera);
            DrawRing();
            TournamentRoof.Draw();
            referee.Draw();
            DrawFootShadows(scene, scene.Player);
            if (scene.Opponent is { } rival) DrawFootShadows(scene, rival);
            if (practicePost) DrawPost(scene.HitFlash > 0);
            blueMesh.Draw(scene);
            redMesh?.Draw(scene);
            Raylib.EndMode3D();
            if (scene.Result is { } result)
            {
                MarkContact(camera, result.Player);
                MarkContact(camera, result.Opponent);
            }
            DrawHud(scene, input);
            Raylib.EndDrawing();
            if (reset) return true;
        }
        return false;
    }

    static void DrawHud(PracticeScene scene, LimbInput input)
    {
        // Leave the near gable and its crossed ridge timbers in silhouette.
        int panelX = Raylib.GetScreenWidth() - 465 - 20;
        Raylib.DrawRectangle(panelX, 20, 465, 66, Ink);
        Raylib.DrawRectangle(panelX, 20, 4, 66, Straw);
        if (scene.Result is { } result)
        {
            bool draw = result.Player.HasValue && result.Opponent.HasValue;
            string title = draw ? "DRAW" : result.Player.HasValue ? "RED WINS" : "BLUE WINS";
            var reason = (result.Player ?? result.Opponent)!.Value.Reason;
            string call = reason switch
            {
                LossReason.FootOutside => "foot landed outside the ring",
                LossReason.HandDown => "hand touched the clay",
                _ => "body touched the clay"
            };
            Raylib.DrawText(title, panelX + 16, 30, 24, Color.RayWhite);
            Raylib.DrawText(draw ? "Both lost on the same tick." :
                $"{(result.Player.HasValue ? "Blue" : "Red")}: {call}.", panelX + 17, 59, 16, Straw);
            Raylib.DrawRectangle(0, 584, 1000, 66, Ink);
            Raylib.DrawText("R  Rematch       Esc  Exit", 36, 605, 20, Straw);
            return;
        }
        string stance = scene.RedPhase switch
        {
            OpponentPhase.Plant => "RED: PLANTING",
            OpponentPhase.Shuffle => "RED: STEPPING",
            OpponentPhase.Shove => "RED: SHOVING",
            OpponentPhase.Recover => scene.RedMissed ? "RED MISSED - COUNTER!" : "RED: RECOVERING",
            _ => "KACHI-KOSHI"
        };
        Raylib.DrawText(stance, panelX + 16, 30, 24, scene.RedMissed ? Color.Yellow : Color.RayWhite);
        Raylib.DrawText(scene.RedPhase == OpponentPhase.Recover ? "Feet planted? Hold O to counter with your right palm."
            : "Tap Q, release to plant, then hold O to shove.", panelX + 17, 59, 16, Straw);
        Raylib.DrawRectangle(0, 584, 1000, 66, Ink);
        DrawSide(24, "LEFT", "Q", "W", input.LeftKnee, input.LeftPalm, scene.Player.Planted[0]);
        DrawSide(348, "RIGHT", "P", "O", input.RightKnee, input.RightPalm, scene.Player.Planted[1]);
        bool post = scene.Opponent == null;
        Raylib.DrawText(scene.Player.BodyDown ? "BODY ON CLAY" : scene.HitFlash > 0
            ? (post ? "PAD CONTACT" : "PALM CONTACT") : (post ? "PRACTICE POST" : "FACE-OFF"),
            765, 596, 18, Straw);
        Raylib.DrawText("R  Reset     Esc  Exit", 765, 623, 14, Color.RayWhite);
    }

    static void MarkContact(Camera3D camera, Foul? foul)
    {
        if (foul is { } f)
        {
            // Outline the actual touchdown even when the sole or a bale is in front of it.
            var point = Raylib.GetWorldToScreen(f.Point, camera);
            Raylib.DrawRing(point, 5, 9, 0, 360, 24, Ink);
            Raylib.DrawRing(point, 6, 8, 0, 360, 24, Color.Yellow);
        }
    }

    static void DrawSide(int x, string side, string legKey, string handKey, bool lift, bool reach, bool ground)
    {
        Raylib.DrawText($"{side} FOOT  /  {(ground ? "ON CLAY" : "IN AIR")}", x, 596, 18, ground ? Straw : Color.Orange);
        Raylib.DrawText($"{legKey}  Lift knee", x, 623, 16, lift ? Color.Orange : Color.RayWhite);
        Raylib.DrawText($"{handKey}  Drive palm", x + 135, 623, 16, reach ? Color.Orange : Color.RayWhite);
    }

    static void DrawRing()
    {
        var size = PracticeScene.FloorSize;
        var ground = PracticeScene.GroundSize;
        Raylib.DrawPlane(new(0, -size.Y, 0), new(ground.X, ground.Z), new Color(87, 95, 94, 255));
        Raylib.DrawCubeV(PracticeScene.FloorCenter, size, new Color(119, 78, 56, 255));
        Raylib.DrawPlane(new(0, .001f, 0), new(size.X, size.Z), Clay);

        Raylib.DrawPlane(new(0, .002f, -.14f), new(1.05f, .06f), Color.RayWhite);
        Raylib.DrawPlane(new(0, .002f, .14f), new(1.05f, .06f), Color.RayWhite);

        // Sink short bound bundles into the clay, with their outer edge at the scoring circle.
        const int count = 24;
        const float radius = .065f;
        Vector3 Rim(int i) => new(MathF.Cos(i * MathF.Tau / count) * (PracticeScene.RingRadius - radius),
            -.022f, MathF.Sin(i * MathF.Tau / count) * (PracticeScene.RingRadius - radius));
        var cord = new Color(147, 105, 56, 255);
        for (int i = 0; i < count; i++)
        {
            var a = Rim(i);
            var along = Rim(i + 1) - a;
            Raylib.DrawCylinderEx(a + .025f * along, a + .975f * along, radius, radius, 10,
                i % 2 == 0 ? Straw : new Color(219, 186, 127, 255));
            Raylib.DrawCylinderEx(a + .20f * along, a + .24f * along, radius + .003f, radius + .003f, 10, cord);
            Raylib.DrawCylinderEx(a + .76f * along, a + .80f * along, radius + .003f, radius + .003f, 10, cord);
        }
    }

    static void DrawFootShadows(PracticeScene scene, Wrestler wrestler)
    {
        foreach (var foot in wrestler.Feet)
        {
            var pose = scene.Pose(foot);
            var half = foot.Size / 2;
            var edge = PracticeScene.FloorSize / 2;
            // Project the sole onto the clay; a raised toe separates from its shadow.
            Vector3 Shadow(float x, float z)
            {
                var p = pose.Position + Vector3.Transform(new Vector3(x, -half.Y, z), pose.Orientation);
                return new(Math.Clamp(p.X + .025f + .3f * p.Y, -edge.X, edge.X), .003f,
                    Math.Clamp(p.Z + .015f, -edge.Z, edge.Z));
            }
            var a = Shadow(-half.X, -half.Z);
            var b = Shadow(-half.X, half.Z);
            var c = Shadow(half.X, half.Z);
            var d = Shadow(half.X, -half.Z);
            var shadow = new Color(96, 68, 51, 140);
            Raylib.DrawTriangle3D(a, b, c, shadow);
            Raylib.DrawTriangle3D(a, c, d, shadow);
        }
    }

    static void DrawPost(bool hit)
    {
        var post = PracticeScene.PostCenter;
        var size = PracticeScene.PostSize;
        Raylib.DrawCubeV(post, size, hit ? Straw : Pad);
        foreach (float y in new[] { .12f, size.Y - .12f })
            Raylib.DrawCubeV(new(post.X, y, post.Z), new(size.X + .006f, .055f, size.Z + .006f), Binding);
    }
}
