using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Media;
using System.Runtime.InteropServices;
using System.Speech.Synthesis;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace RuletaDesafiosLocos
{
    [Serializable]
    public class AppSettings
    {
        public List<string> Punishments { get; set; }
        public string SpinKey { get; set; }
        public bool VoiceEnabled { get; set; }
        public string VoiceName { get; set; }
        public int VoiceRate { get; set; }
        public string SpinSound { get; set; }
        public string WinSound { get; set; }
        public double SpinVolume { get; set; }
        public double WinVolume { get; set; }
        public bool ShowInstructions { get; set; }

        public AppSettings() { Punishments = Defaults(); SpinKey = "Space"; VoiceEnabled = true; SpinVolume = 0.65; WinVolume = 0.85; }

        public static List<string> Defaults()
        {
            return new List<string> {
                "Baila como robot durante 15 segundos","Canta una canción como ópera",
                "Haz 5 saltos de alegría","Imita a un gallo al despertar",
                "Camina como pingüino por 10 segundos","Cuenta un chiste familiar",
                "Baila sin mover los pies","Haz una pose de superhéroe",
                "Di tu nombre como locutor de radio","Imita a tu animal favorito",
                "Haz una vuelta y saluda al público","Canta el cumpleaños feliz",
                "Baila como si estuvieras bajo el agua","Di el abecedario muy rápido",
                "Haz una cara graciosa por 5 segundos","Camina como modelo de pasarela",
                "Imita a un robot con poca batería","Aplaude siguiendo un ritmo",
                "Inventa un paso de baile","Di tres cosas que te hagan feliz",
                "Haz una reverencia como artista","Baila salsa por 10 segundos",
                "Imita el sonido de una motocicleta","Di un trabalenguas",
                "Haz 3 sentadillas suaves","Saluda como reina o rey",
                "Baila en cámara lenta","Imita a un presentador de televisión",
                "Haz una estatua divertida por 10 segundos","Canta una canción con voz de bebé",
                "Camina como dinosaurio","Haz una celebración de gol",
                "Di cinco frutas sin equivocarte","Baila moviendo solo los hombros",
                "Imita a un maestro dando clase","Haz una pose para una foto",
                "Di hola con cinco emociones diferentes","Haz una marcha divertida",
                "Inventa un saludo secreto","Baila como estrella de rock",
                "Imita a un elefante","Haz una risa de villano de caricatura",
                "Di los días de la semana al revés","Haz un paso de baile inventado",
                "Camina como astronauta","Canta una frase como rap",
                "Haz una ola con los brazos","Imita a alguien que tiene mucho frío",
                "Di algo bonito a la persona de tu derecha","¡Elige a alguien para bailar contigo!"
            };
        }
    }

    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    public class MainForm : Form
    {
        private AppSettings settings;
        private readonly string settingsFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DesafiosLocos", "ruleta.xml");
        private Panel wheelPanel;
        private Label resultLabel, hintLabel;
        private Button spinButton, menuButton;
        private Timer animationTimer;
        private double angle, targetAngle, startAngle;
        private int animationTick, animationLength = 90;
        private bool spinning;
        private string winner = "";
        private readonly Random random = new Random();
        private SpeechSynthesizer speech;
        private System.Windows.Media.MediaPlayer spinPlayer, winPlayer;

        public MainForm()
        {
            LoadSettings();
            Text = "Ruleta de Castigos | Desafíos Locos";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(850, 650);
            Size = new Size(1100, 780);
            BackColor = Color.FromArgb(17, 24, 49);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10, FontStyle.Regular);
            KeyPreview = true;
            DoubleBuffered = true;

            BuildInterface();
            animationTimer = new Timer { Interval = 16 };
            animationTimer.Tick += Animate;
            KeyDown += HandleKeys;
            FormClosing += (s,e) => { try { if (speech != null) speech.Dispose(); } catch {} };
            try
            {
                speech = new SpeechSynthesizer();
                speech.Volume = 100;
                if (String.IsNullOrWhiteSpace(settings.VoiceName))
                {
                    foreach (var installed in speech.GetInstalledVoices())
                    {
                        if (installed.Enabled && installed.VoiceInfo.Culture.TwoLetterISOLanguageName == "es")
                        {
                            settings.VoiceName = installed.VoiceInfo.Name;
                            break;
                        }
                    }
                }
            }
            catch { speech = null; }
            spinPlayer = new System.Windows.Media.MediaPlayer();
            winPlayer = new System.Windows.Media.MediaPlayer();
        }

        private void LoadSettings()
        {
            try
            {
                if (File.Exists(settingsFile))
                {
                    using (var fs = File.OpenRead(settingsFile))
                        settings = (AppSettings)new XmlSerializer(typeof(AppSettings)).Deserialize(fs);
                }
            }
            catch { settings = null; }
            if (settings == null) settings = new AppSettings();
            if (settings.Punishments == null) settings.Punishments = AppSettings.Defaults();
            settings.Punishments = settings.Punishments.Where(x => !String.IsNullOrWhiteSpace(x)).ToList();
            if (settings.Punishments.Count == 0) settings.Punishments = AppSettings.Defaults();
        }

        private void SaveSettings()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(settingsFile));
                using (var fs = File.Create(settingsFile))
                    new XmlSerializer(typeof(AppSettings)).Serialize(fs, settings);
            }
            catch (Exception ex) { MessageBox.Show("No se pudieron guardar los ajustes:\n" + ex.Message, "Desafíos Locos"); }
        }

        private void BuildInterface()
        {
            var header = new Label {
                Text = "RULETA DE CASTIGOS", Dock = DockStyle.Top, Height = 68,
                TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 25, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 210, 55)
            };
            Controls.Add(header);

            var footer = new Panel { Dock = DockStyle.Bottom, Height = 145, BackColor = Color.FromArgb(17,24,49) };
            Controls.Add(footer);

            resultLabel = new Label {
                Text = "¡GIRA LA RULETA Y DESCUBRE TU DESAFÍO!", Dock = DockStyle.Top, Height = 55,
                TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White, Padding = new Padding(15,0,15,0)
            };
            footer.Controls.Add(resultLabel);

            spinButton = new Button {
                Text = "¡GIRAR!", Width = 220, Height = 58, Left = 0, Top = 65,
                BackColor = Color.FromArgb(255, 190, 35), ForeColor = Color.FromArgb(28,32,55),
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 18, FontStyle.Bold), Cursor = Cursors.Hand
            };
            spinButton.FlatAppearance.BorderSize = 0;
            spinButton.Click += (s,e) => StartSpin();
            footer.Controls.Add(spinButton);
            footer.Resize += (s,e) => spinButton.Left = (footer.ClientSize.Width - spinButton.Width)/2;

            menuButton = new Button {
                Text = "⚙ AJUSTES  (M)", Width = 145, Height = 42, Left = 15, Top = 73,
                BackColor = Color.FromArgb(48,62,99), ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold), Anchor = AnchorStyles.Left | AnchorStyles.Bottom
            };
            menuButton.Click += (s,e) => OpenSettings();
            footer.Controls.Add(menuButton);

            hintLabel = new Label {
                Text = "ESPACIO: GIRAR     •     M: MENÚ     •     F11: PANTALLA COMPLETA",
                Dock = DockStyle.Bottom, Height = 25, TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(160,180,215), Font = new Font("Segoe UI", 8, FontStyle.Bold)
            };
            footer.Controls.Add(hintLabel);

            wheelPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(17,24,49), Padding = new Padding(15) };
            wheelPanel.Paint += DrawWheel;
            Controls.Add(wheelPanel);
            wheelPanel.BringToFront();
            footer.BringToFront();
            header.BringToFront();
        }

        private void DrawWheel(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int count = Math.Max(1, settings.Punishments.Count);
            int diameter = Math.Min(wheelPanel.ClientSize.Width - 70, wheelPanel.ClientSize.Height - 25);
            if (diameter < 100) return;
            float cx = wheelPanel.ClientSize.Width / 2f;
            float cy = wheelPanel.ClientSize.Height / 2f;
            float radius = diameter / 2f;
            RectangleF rect = new RectangleF(cx-radius, cy-radius, diameter, diameter);
            Color[] colors = { Color.FromArgb(239,74,89), Color.FromArgb(35,157,220), Color.FromArgb(255,190,35), Color.FromArgb(115,82,190), Color.FromArgb(40,180,135), Color.FromArgb(244,132,45) };
            for (int i=0;i<count;i++)
            {
                float sweep = 360f/count;
                using (var brush = new SolidBrush(colors[i % colors.Length]))
                    g.FillPie(brush, rect, (float)angle + i*sweep - 90, sweep);
                using (var pen = new Pen(Color.White, 2))
                    g.DrawPie(pen, rect, (float)angle + i*sweep - 90, sweep);
                if (count <= 18)
                {
                    double mid = (angle + (i+0.5)*sweep - 90) * Math.PI / 180.0;
                    float tx = cx + (float)Math.Cos(mid)*radius*0.62f;
                    float ty = cy + (float)Math.Sin(mid)*radius*0.62f;
                    string txt = settings.Punishments[i];
                    if (txt.Length > 19) txt = txt.Substring(0,17) + "…";
                    using (var font = new Font("Segoe UI", Math.Max(7, Math.Min(10, 170/count)), FontStyle.Bold))
                    using (var brush = new SolidBrush(Color.White))
                    using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                        g.DrawString(txt, font, brush, new RectangleF(tx-55,ty-23,110,46), sf);
                }
                else
                {
                    double mid = (angle + (i+0.5)*sweep - 90) * Math.PI / 180.0;
                    float tx = cx + (float)Math.Cos(mid)*radius*0.78f;
                    float ty = cy + (float)Math.Sin(mid)*radius*0.78f;
                    using (var b = new SolidBrush(Color.White))
                        g.FillEllipse(b, tx-3, ty-3, 6, 6);
                }
            }
            using (var b = new SolidBrush(Color.FromArgb(24,31,58)))
                g.FillEllipse(b, cx-42, cy-42, 84, 84);
            using (var p = new Pen(Color.White, 4))
                g.DrawEllipse(p, cx-42, cy-42, 84, 84);
            using (var f = new Font("Segoe UI", 11, FontStyle.Bold))
            using (var b = new SolidBrush(Color.White))
            using (var sf = new StringFormat { Alignment=StringAlignment.Center, LineAlignment=StringAlignment.Center })
                g.DrawString("DL", f, b, new RectangleF(cx-35,cy-30,70,60), sf);
            PointF[] arrow = { new PointF(cx, cy-radius-13), new PointF(cx-19, cy-radius+23), new PointF(cx+19, cy-radius+23) };
            using (var b = new SolidBrush(Color.White)) g.FillPolygon(b, arrow);
            using (var p = new Pen(Color.FromArgb(255,190,35), 3)) g.DrawPolygon(p, arrow);
        }

        private void StartSpin()
        {
            if (spinning || settings.Punishments.Count == 0) return;
            spinning = true;
            winner = "";
            resultLabel.Text = "¡MUCHA SUERTE!";
            int count = settings.Punishments.Count;
            int chosen = random.Next(count);
            double segment = 360.0 / count;
            double desired = 360.0 - (chosen + 0.5) * segment;
            double current = ((angle % 360) + 360) % 360;
            double delta = (desired - current + 360) % 360;
            targetAngle = angle + 360 * (5 + random.Next(3)) + delta;
            startAngle = angle;
            animationTick = 0;
            try { if (!String.IsNullOrWhiteSpace(settings.SpinSound) && File.Exists(settings.SpinSound)) { spinPlayer.Open(new Uri(settings.SpinSound)); spinPlayer.Volume = settings.SpinVolume; spinPlayer.Position = TimeSpan.Zero; spinPlayer.Play(); } } catch {}
            animationTimer.Start();
        }

        private void Animate(object sender, EventArgs e)
        {
            animationTick++;
            double t = Math.Min(1.0, animationTick / (double)animationLength);
            double ease = 1.0 - Math.Pow(1.0-t, 4);
            angle = startAngle + (targetAngle-startAngle)*ease;
            wheelPanel.Invalidate();
            if (t >= 1.0)
            {
                animationTimer.Stop();
                spinning = false;
                int count = settings.Punishments.Count;
                int index = (int)Math.Floor((((360.0 - ((angle % 360)+360)%360) + 360) % 360) / (360.0/count));
                if (index >= count) index = 0;
                winner = settings.Punishments[index];
                resultLabel.Text = "🎉 " + winner.ToUpperInvariant();
                try { spinPlayer.Stop(); } catch {}
                try { if (!String.IsNullOrWhiteSpace(settings.WinSound) && File.Exists(settings.WinSound)) { winPlayer.Open(new Uri(settings.WinSound)); winPlayer.Volume = settings.WinVolume; winPlayer.Position = TimeSpan.Zero; winPlayer.Play(); } } catch {}
                if (settings.VoiceEnabled && speech != null)
                {
                    try
                    {
                        if (!String.IsNullOrWhiteSpace(settings.VoiceName))
                        {
                            try { speech.SelectVoice(settings.VoiceName); } catch {}
                        }
                        speech.SpeakAsyncCancelAll();
                        speech.SpeakAsync("El desafío es: " + winner);
                    } catch {}
                }
            }
        }

        private void HandleKeys(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F11) { ToggleFullScreen(); e.Handled = true; return; }
            if (e.KeyCode == Keys.M) { OpenSettings(); e.Handled = true; return; }
            Keys configured;
            if (Enum.TryParse(settings.SpinKey, out configured) && e.KeyCode == configured && !e.Control && !e.Alt)
            { StartSpin(); e.Handled = true; }
        }

        private FormWindowState oldState;
        private FormBorderStyle oldBorder;
        private void ToggleFullScreen()
        {
            if (FormBorderStyle == FormBorderStyle.None)
            {
                FormBorderStyle = oldBorder; WindowState = oldState; TopMost = false;
            }
            else
            {
                oldBorder = FormBorderStyle; oldState = WindowState;
                FormBorderStyle = FormBorderStyle.None; WindowState = FormWindowState.Maximized; TopMost = true;
            }
        }

        private void OpenSettings()
        {
            if (spinning) return;
            using (var f = new SettingsForm(settings, speech))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    settings = f.Result;
                    SaveSettings();
                    wheelPanel.Invalidate();
                    hintLabel.Text = settings.SpinKey.ToUpperInvariant() + ": GIRAR     •     M: MENÚ     •     F11: PANTALLA COMPLETA";
                }
            }
        }
    }

    public class SettingsForm : Form
    {
        public AppSettings Result { get; private set; }
        private TextBox punishments, spinSound, winSound;
        private CheckBox voice;
        private TrackBar spinVol, winVol, rate;
        private ComboBox voiceSelector;
        private Label keyLabel;
        private string chosenKey;
        private SpeechSynthesizer synthesizer;

        public SettingsForm(AppSettings source, SpeechSynthesizer speech)
        {
            Result = source;
            chosenKey = source.SpinKey;
            synthesizer = speech;
            Text = "Ajustes | Desafíos Locos";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(760, 740);
            MinimumSize = new Size(650, 640);
            BackColor = Color.FromArgb(24,31,58);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10);
            Build();
        }

        private Label MakeLabel(string text, int x, int y, int w=170)
        {
            var l = new Label { Text=text, Left=x, Top=y, Width=w, Height=28, ForeColor=Color.White, TextAlign=ContentAlignment.MiddleLeft };
            Controls.Add(l); return l;
        }

        private void Build()
        {
            MakeLabel("CASTIGOS (uno por línea)", 20, 15, 300);
            punishments = new TextBox { Left=20, Top=45, Width=330, Height=490, Multiline=true, ScrollBars=ScrollBars.Vertical,
                Text=String.Join(Environment.NewLine, Result.Punishments), Font=new Font("Segoe UI",10), AcceptsReturn=true };
            Controls.Add(punishments);

            int x=375;
            MakeLabel("Tecla para girar", x, 18);
            keyLabel = new Label { Left=x, Top=48, Width=260, Height=34, Text=chosenKey + "  (actual)", ForeColor=Color.FromArgb(255,210,55), Font=new Font("Segoe UI",11,FontStyle.Bold) };
            Controls.Add(keyLabel);
            var keyButton = new Button { Text="Elegir tecla...", Left=x, Top=84, Width=150, Height=34 };
            keyButton.Click += (s,e) => CaptureKey();
            Controls.Add(keyButton);

            voice = new CheckBox { Text="Leer el castigo en voz alta", Left=x, Top=135, Width=260, Checked=Result.VoiceEnabled, ForeColor=Color.White };
            Controls.Add(voice);

            MakeLabel("Voz instalada de Windows", x, 270, 250);
            voiceSelector = new ComboBox { Left=x, Top=300, Width=250, DropDownStyle=ComboBoxStyle.DropDownList };
            if (synthesizer != null)
            {
                try
                {
                    foreach (var installed in synthesizer.GetInstalledVoices())
                        if (installed.Enabled) voiceSelector.Items.Add(installed.VoiceInfo.Name);
                }
                catch { }
            }
            if (voiceSelector.Items.Count > 0)
            {
                int selected = 0;
                for (int i = 0; i < voiceSelector.Items.Count; i++)
                    if (String.Equals(voiceSelector.Items[i].ToString(), Result.VoiceName, StringComparison.OrdinalIgnoreCase))
                    { selected = i; break; }
                voiceSelector.SelectedIndex = selected;
            }
            else
            {
                voiceSelector.Items.Add("No hay voces disponibles");
                voiceSelector.SelectedIndex = 0;
                voiceSelector.Enabled = false;
            }
            Controls.Add(voiceSelector);

            MakeLabel("Velocidad de voz", x, 166);
            rate = new TrackBar { Left=x, Top=192, Width=250, Minimum=-5, Maximum=5, Value=Math.Max(-5,Math.Min(5,Result.VoiceRate)), TickFrequency=1 };
            Controls.Add(rate);
            var testVoice = new Button { Text="Probar voz", Left=x, Top=238, Width=110, Height=32 };
            testVoice.Click += (s,e) => { try { if(synthesizer!=null) { synthesizer.Rate=rate.Value; synthesizer.SpeakAsyncCancelAll(); synthesizer.SpeakAsync("Bienvenidos a Desafíos Locos"); } } catch {} };
            Controls.Add(testVoice);

            MakeLabel("Sonido durante el giro", x, 337, 250);
            spinSound = new TextBox { Left=x, Top=367, Width=205, Text=Result.SpinSound };
            Controls.Add(spinSound);
            var b1 = new Button { Text="...", Left=x+212, Top=366, Width=42 };
            b1.Click += (s,e) => Browse(spinSound);
            Controls.Add(b1);
            MakeLabel("Volumen del giro", x, 397);
            spinVol = new TrackBar { Left=x, Top=422, Width=250, Minimum=0, Maximum=100, Value=(int)(Result.SpinVolume*100) };
            Controls.Add(spinVol);

            MakeLabel("Sonido al terminar", x, 472, 250);
            winSound = new TextBox { Left=x, Top=502, Width=205, Text=Result.WinSound };
            Controls.Add(winSound);
            var b2 = new Button { Text="...", Left=x+212, Top=501, Width=42 };
            b2.Click += (s,e) => Browse(winSound);
            Controls.Add(b2);
            MakeLabel("Volumen final", x, 532);
            winVol = new TrackBar { Left=x, Top=557, Width=250, Minimum=0, Maximum=100, Value=(int)(Result.WinVolume*100) };
            Controls.Add(winVol);

            var save = new Button { Text="GUARDAR", Left=470, Top=650, Width=150, Height=42, BackColor=Color.FromArgb(255,190,35), ForeColor=Color.FromArgb(25,30,50), Font=new Font("Segoe UI",11,FontStyle.Bold) };
            save.Click += (s,e) => SaveAndClose();
            Controls.Add(save);
            var cancel = new Button { Text="CANCELAR", Left=630, Top=650, Width=95, Height=42 };
            cancel.Click += (s,e) => { DialogResult=DialogResult.Cancel; Close(); };
            Controls.Add(cancel);

            var reset = new Button { Text="Restaurar 50 castigos", Left=20, Top=550, Width=200, Height=36 };
            reset.Click += (s,e) => { punishments.Text=String.Join(Environment.NewLine,AppSettings.Defaults()); };
            Controls.Add(reset);
            var info = new Label { Text="Puedes agregar, editar o borrar líneas. Los ajustes se guardan en esta computadora.", Left=235, Top=550, Width=500, Height=32, ForeColor=Color.FromArgb(185,200,225) };
            Controls.Add(info);
        }

        private void CaptureKey()
        {
            using (var dlg = new KeyCaptureForm())
                if (dlg.ShowDialog(this)==DialogResult.OK) { chosenKey=dlg.SelectedKey.ToString(); keyLabel.Text=chosenKey+"  (seleccionada)"; }
        }

        private void Browse(TextBox target)
        {
            using (var d = new OpenFileDialog { Filter="Archivos de audio|*.wav;*.mp3;*.wma;*.aac;*.m4a|Todos los archivos|*.*" })
                if (d.ShowDialog(this)==DialogResult.OK) target.Text=d.FileName;
        }

        private void SaveAndClose()
        {
            var lines = punishments.Text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x=>x.Trim()).Where(x=>x.Length>0).Distinct().ToList();
            if (lines.Count==0) { MessageBox.Show("Agrega al menos un castigo."); return; }
            Result.Punishments=lines;
            Result.SpinKey=chosenKey;
            Result.VoiceEnabled=voice.Checked;
            Result.VoiceRate=rate.Value;
            Result.VoiceName=voiceSelector.SelectedItem == null ? "" : voiceSelector.SelectedItem.ToString();
            Result.SpinSound=spinSound.Text.Trim();
            Result.WinSound=winSound.Text.Trim();
            Result.SpinVolume=spinVol.Value/100.0;
            Result.WinVolume=winVol.Value/100.0;
            if(synthesizer!=null) { try { synthesizer.Rate=Result.VoiceRate; } catch {} }
            DialogResult=DialogResult.OK; Close();
        }
    }

    public class KeyCaptureForm : Form
    {
        public Keys SelectedKey { get; private set; }
        public KeyCaptureForm()
        {
            Text="Seleccionar tecla";
            StartPosition=FormStartPosition.CenterParent;
            FormBorderStyle=FormBorderStyle.FixedDialog;
            MaximizeBox=false; MinimizeBox=false;
            ClientSize=new Size(360,110);
            SelectedKey = Keys.Space;
            BackColor=Color.FromArgb(24,31,58); ForeColor=Color.White;
            KeyPreview=true;
            Controls.Add(new Label { Text="Presiona la tecla que deseas usar para girar", Dock=DockStyle.Fill, TextAlign=ContentAlignment.MiddleCenter, Font=new Font("Segoe UI",11,FontStyle.Bold) });
            KeyDown+=(s,e)=>{
                if(e.KeyCode==Keys.Escape) { DialogResult=DialogResult.Cancel; Close(); }
                else if(e.KeyCode!=Keys.M && e.KeyCode!=Keys.F11 && e.KeyCode!=Keys.ControlKey && e.KeyCode!=Keys.Menu && e.KeyCode!=Keys.ShiftKey)
                { SelectedKey=e.KeyCode; DialogResult=DialogResult.OK; Close(); }
            };
        }
    }
}