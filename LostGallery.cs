using System.Drawing.Imaging;
using System.Text.Json;

// A self-contained companion to Preview.html. Each page is a list of
// [image, left, top, mirror] instructions on a 384 x 208 pixel stage.
// Share the desktop cues and PNGs rather than deriving keyframes in JS.
internal static class LostGallery
{
    internal static void Export()
    {
        var images = new List<string>();
        var indexes = new Dictionary<string, int>();
        var files = new Dictionary<string, int>();
        int Index(byte[] data)
        {
            var png = Convert.ToBase64String(data);
            if (indexes.TryGetValue(png, out var i)) return i;
            i = images.Count;
            indexes.Add(png, i);
            images.Add("data:image/png;base64," + png);
            return i;
        }
        int Image(string path)
        {
            if (!files.TryGetValue(path, out var i)) files[path] = i = Index(File.ReadAllBytes(path));
            return i;
        }
        string Folder(int id, Pose pose) => Path.Combine("Sprites", Roster.Keys[id], pose.ToString());
        int Cel(int id, Pose pose, int frame) => Image(Path.Combine(Folder(id, pose), $"{frame:00}.png"));
        int Prop(string key, int frame)
        {
            using var png = ObjectCels.Frame(key, frame, preview:true);
            using var stream = new MemoryStream();
            png.Save(stream, ImageFormat.Png);
            return Index(stream.ToArray());
        }
        var tracks = new Dictionary<(int, Pose), Stage>();
        Stage Track(int id, Pose pose)
        {
            if (tracks.TryGetValue((id, pose), out var track)) return track;
            var path = Path.Combine(Folder(id, pose), "fx.json");
            track = JsonSerializer.Deserialize<Stage>(File.ReadAllText(path)) ?? throw new InvalidDataException(path);
            track.Validate(id, pose, path);
            return tracks[(id, pose)] = track;
        }

        const int center = 192, floor = 138, send = center - 54, take = center + 46;
        const int opening = 8, wait = 9, approach = 12;
        int leave = Animations.Info(Pose.Depart).Beats.Length;
        int enter = Animations.Info(Pose.Arrive).Beats.Length;
        int meet = opening + leave + wait;
        int recall = meet + approach + LostScore.Discovery;
        int length = recall + enter + LostScore.Reunion;

        object Play(LostItem item, int[] icons, int owner, LostReply reply)
        {
            int finder = reply.Id;
            List<int[][]> frames = [];
            var layers = new List<int[]>();
            void Paint(int id, int x, int y, int flip = 0) => layers.Add([id, x, y, flip]);
            void Actor(int id, int x, int flip, (Pose pose, int age) cue)
            {
                var frame = Animations.CueFrame(cue.pose, cue.age * .1, id);
                Paint(Cel(id, cue.pose, frame), x - 36, floor - 88, flip);
            }
            void Journey(Pose pose, int beat)
            {
                var track = Track(owner, pose);
                var shift = track.Shift(beat, false);
                // Use the same whole-actor clamp as the desktop when a high entrance crosses the frame.
                int x = Math.Clamp(send + shift.X, 36, 384 - 36), y = Math.Clamp(floor + shift.Y, 88, 208);
                if (track.Body[beat] != '-')
                    Paint(Cel(owner, pose, track.Body[beat] - '0'), x - 36, y - 88);
                int light = Stage.Indices.IndexOf(track.Light[beat]);
                if (light >= 0)
                    Paint(Image(Path.Combine(Folder(owner, pose), "fx", $"{light:00}.png")),
                        x - track.AnchorX, y - track.AnchorY);
            }
            void Item(int frame, int dx = 0, int dy = 0)
            {
                if (frame >= 0) Paint(icons[frame], center - 56 + dx, floor - 26 - 72 - dy);
            }
            for (int f = 0; f < length; f++)
            {
                layers.Clear();
                if (f < meet)
                {
                    if (f < opening) Actor(owner, send, 0, (Pose.Idle, f));
                    else if (f < opening + leave) Journey(Pose.Depart, f - opening);
                    Item(LostScore.Rest(f));
                }
                else if (f < meet + approach)
                {
                    var p = LostScore.Between(new(center + 146, floor), new(take, floor), f - meet, approach);
                    Actor(finder, p.X, 1, (Pose.Cruise, f - meet));
                    Item(LostScore.Rest(f));
                }
                else if (f < recall)
                {
                    int t = f - meet - approach;
                    Actor(finder, take, 1, LostScore.React(reply, t));
                    var shift = LostScore.Lift(item.Key, t);
                    Item(LostScore.Prop(t), shift.x, shift.y);
                }
                else if (f < recall + enter)
                {
                    Journey(Pose.Arrive, f - recall);
                    Actor(finder, take, 1, (Pose.Idle, f - recall));
                }
                else
                {
                    int t = f - recall - enter;
                    Actor(owner, send, 0, LostScore.Recall(reply, false, t));
                    Actor(finder, take, 1, LostScore.Recall(reply, true, t));
                }
                frames.Add(layers.ToArray());
            }
            return new
            {
                owner, finder, frames,
                lines = new[] { item.Left, reply.Story, reply.Memory.Replace("{0}", Roster.Names[owner]) }
            };
        }

        var items = LostCatalog.All.Select(item =>
        {
            int[] icons = Enumerable.Range(0, 12).Select(i => Prop(item.Key, i)).ToArray();
            var stories = item.Owners.SelectMany(o => item.Replies.Select(r => Play(item, icons, o, r))).ToArray();
            return new { key = item.Key, name = item.Name, icon = icons[3], owners = item.Owners, stories };
        }).ToArray();
        var people = Roster.Ids.Select(i => new { name = Roster.Names[i], key = Roster.Keys[i], idle = Cel(i, Pose.Idle, 0) }).ToArray();
        var data = JsonSerializer.Serialize(new { cuts = new[] { 0, meet, recall }, people, items, images });
        File.WriteAllText("LostGallery.html", File.ReadAllText("LostGallery.template.html").Replace("__GALLERY__", data));
    }
}
