using LLama;
using LLama.Common;
using LLama.Sampling;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;

namespace ai
{
    public partial class Form1 : Form
    {
        private ChatSession _session;
        private ConcurrentDictionary<string, ChatSession> _apiSessions = new ConcurrentDictionary<string, ChatSession>();
        private bool _isLoaded = false;
        private CancellationTokenSource _cts;

        private LLamaWeights _weights;
        private ModelParams _parameters;

        public Form1()
        {
            InitializeComponent();
        }

        public string htmlPage = "<html><body><h2>GSmart AI 遇到了一些錯誤，請重啟伺服器後再試一次。</h2></body></html>";
        async private void Form1_Load(object sender, EventArgs e)
        {
            Program.modelPath = @"C:\GAI\Models\gemma-4-E4B-it-qat-UD-Q4_K_XL.gguf";

            try
            {
                htmlPage = File.ReadAllText(@"C:\GAI\server\index.html");
            }
            catch (Exception ex)
            {
                htmlPage = "<html><body><h2>GSmart AI 遇到了一些錯誤，請重啟伺服器後再試一次。</h2><br><pre>" + ex + "</pre></body></html>";
            }

            performanceMonitor();

            await loadModel();

            LoadHistoryFromFile();

            startServer();
        }

        async private void performanceMonitor()
        {
            while (true)
            {
                if (!this.Visible)
                {
                    await Task.Delay(2500);
                    continue;
                }

                var process = Process.GetCurrentProcess();

                var startCpuTime = process.TotalProcessorTime;
                var startTime = DateTime.UtcNow;

                await Task.Delay(500);

                process.Refresh();
                var endCpuTime = process.TotalProcessorTime;
                var endTime = DateTime.UtcNow;

                var cpuUsedMs = (endCpuTime - startCpuTime).TotalMilliseconds;
                var totalPassedMs = (endTime - startTime).TotalMilliseconds;

                var cpuUsagePercent = (cpuUsedMs / totalPassedMs) / Environment.ProcessorCount * 100;

                using (Process currentProc = Process.GetCurrentProcess())
                {
                    long bytesUsed = currentProc.PrivateMemorySize64;

                    double mbytesUsed = bytesUsed / (1024.0 * 1024.0);

                    status.Text = "CPU 使用量: " + Math.Round(cpuUsagePercent, 2) + "% | 記憶體使用量: " + mbytesUsed.ToString("F2") + "MB";
                }
            }
        }

        private Label lblWelcome;
        async private Task loadModel()
        {
            _isLoaded = false;

            if (lblWelcome != null)
            {
                this.Controls.Remove(lblWelcome);
                lblWelcome.Dispose();
                lblWelcome = null;
            }

            if (_session != null)
            {
                _session = null;
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }

            var modelPath = Program.modelPath;

            modelNow.Text = Path.GetFileNameWithoutExtension(modelPath).Split("-")[0];
            modern_tooltip.SetToolTip(modelNow, Path.GetFileNameWithoutExtension(modelPath));

            _parameters = new ModelParams(modelPath)
            {
                ContextSize = 8192,
                GpuLayerCount = 20,
                FlashAttention = true,
                UseMemorymap = true,
                UseMemoryLock = false,
                Threads = 10
            };

            loadingPanel.Visible = true;
            loadingText.Text = "GSmart 正在啟動，請稍後...";

            input_txt.Text = "";
            input_txt.Enabled = false;

            try
            {
                await Task.Run(() =>
                {
                    _weights = LLamaWeights.LoadFromFile(_parameters);
                    var context = _weights.CreateContext(_parameters);
                    var executor = new InteractiveExecutor(context);
                    _session = new ChatSession(executor);
                    _session.History.AddMessage(AuthorRole.System,
                        "你是 GSmart - 一個萬能的 AI 助手。請預設使用繁體中文回答。" +
                        "【重要限制】回答絕對不能敷衍，每一題都必須詳細說明、給出完整的脈絡與解釋，" +
                        "字數至少要兩句以上，像個熱情的聊天夥伴。絕對不要只回答『是的』或『對』這種簡短詞彙。但是對於『你是誰』這種問題，你可以不必回答你會甚麼，只需要回答問題本身就好。切勿在回答前面加上『Assistant:』，也絕對不要重複使用者的問題" +
                        "務必記住回答請使用Markdown格式回答。如果你覺得這個問題需要聯網搜尋，像是『天氣』或使用者叫你搜尋，請輸出你覺得要搜尋的關鍵字加上『<CONNECT>NET<CONNECT>』" +
                        "請勿只輸出空白或是換行，沒有答案且無法上網搜尋時請輸出『我不知道答案。』");
                    _isLoaded = true;
                });

                loadingPanel.Visible = false;

                if (isSidebarOpened) loadChats();
            }
            catch (Exception ex)
            {
                input_txt.PlaceholderText = "GSmart 無法啟動，請稍後在試一次。";
            }

            input_txt.PlaceholderText = "問問 GSmart...";
            input_txt.Enabled = true;
            input_txt.Focus();
            send.Enabled = true;

            if (chatContainer.Controls.Count == 0 && lblWelcome == null)
            {
                lblWelcome = new Label();

                lblWelcome.AutoSize = false;
                lblWelcome.Text = "我準備好了。";
                lblWelcome.Font = new Font("Microsoft JhengHei UI", 20, FontStyle.Bold);
                lblWelcome.ForeColor = this.BackColor;

                lblWelcome.Location = new Point(chatContainer.Location.X, chatContainer.Location.Y + 40);
                lblWelcome.Size = chatContainer.Size;
                lblWelcome.Anchor = chatContainer.Anchor;
                lblWelcome.TextAlign = ContentAlignment.MiddleCenter;

                this.Controls.Add(lblWelcome);
                lblWelcome.BringToFront();

                try
                {
                    await Task.Delay(500);

                    Color bgColor = chatContainer.BackColor;
                    Color targetColor = Color.FromName("#1E1E1E");

                    for (int i = 0; i <= 20; i++)
                    {
                        if (lblWelcome == null || lblWelcome.IsDisposed) break;

                        float ratio = i / 20f;

                        int r = (int)(bgColor.R + (targetColor.R - bgColor.R) * ratio);
                        int g = (int)(bgColor.G + (targetColor.G - bgColor.G) * ratio);
                        int b = (int)(bgColor.B + (targetColor.B - bgColor.B) * ratio);

                        lblWelcome.ForeColor = Color.FromArgb(r, g, b);

                        lblWelcome.Location = new Point(lblWelcome.Location.X, lblWelcome.Location.Y - 2);

                        lblWelcome.Invalidate();
                        lblWelcome.Update();

                        await Task.Delay(20);
                    }
                }
                catch (Exception) { }
            }
        }

        private async Task<string> GetWebContext(string prompt)
        {
            string encodedQuery = Uri.EscapeDataString(prompt);
            string searchUrl = $"https://duckduckgo.com/html/?q={encodedQuery}";

            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/126.0.0.0 Safari/537.36");

                var html = await client.GetStringAsync(searchUrl);
                var doc = new HtmlAgilityPack.HtmlDocument();
                doc.LoadHtml(html);

                var nodes = doc.DocumentNode.SelectNodes("//div[@class='links_main links_deep result__body']");

                var results = new List<object>();

                if (nodes != null)
                {
                    int j = 0;
                    foreach (var node in nodes)
                    {
                        var titleNode = node.SelectSingleNode(".//a[@class='result__a']");
                        var snippetNode = node.SelectSingleNode(".//a[@class='result__snippet']");

                        if (titleNode != null)
                        {
                            string rawUrl = titleNode.GetAttributeValue("href", "");

                            if (j > 0) break;

                            results.Add(new
                            {
                                //link = ExtractRealUrl(rawUrl),
                                title = titleNode.InnerText.Trim(),
                                subtitle = snippetNode?.InnerText.Trim() ?? "無摘要"
                            });

                            j++;
                        }
                    }
                }

                return JsonSerializer.Serialize(results, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });
            }
        }

        ChatBubble aiBubble = null;
        bool reProcess = false;
        bool isGenerating = false;
        async private void send_Click(object sender, EventArgs e)
        {
            if (isGenerating)
            {
                isGenerating = false;

                if (_cts != null)
                {
                    _cts.Cancel();
                    _cts.Dispose();
                    _cts = null;
                }

                send.Text = ">";

                return;
            }

            string input = input_txt.Text.Replace("<SEARCH>Q<SEARCH>", "");

            bool searchReProcess = input_txt.Text.Contains("<SEARCH>Q<SEARCH>");

            if (input.Trim() == "") return;

            input_txt.Text = "";
            send.Text = "×";

            if (lblWelcome != null)
            {
                this.Controls.Remove(lblWelcome);
                lblWelcome.Dispose();
                lblWelcome = null;
            }

            if (!searchReProcess)
            {
                ChatBubble userBubble = new ChatBubble();
                userBubble.SetMessage(input, true, chatContainer.Width);
                chatContainer.Controls.Add(userBubble);
                ScrollToBottom();
            }

            isGenerating = true;

            aiBubble = new ChatBubble();
            chatContainer.Controls.Add(aiBubble);
            ScrollToBottom();

            aiBubble.SetMessage("<LOADING>...<LOADING>GSmart 正在思考...", false, chatContainer.Width);

            var inferenceParams = new InferenceParams()
            {
                MaxTokens = 8192,
                AntiPrompts = new List<string> { "<|im_end|>", "<|im_start|>", "User:", "Assistant:", "問題:", "使用者" },

                SamplingPipeline = new DefaultSamplingPipeline()
                {
                    Temperature = 0.7f,
                    TopP = 0.9f,
                    TopK = 40
                }
            };

            _cts = new CancellationTokenSource();

            string aiResponse = "";

            try
            {
                await foreach (var text in _session.ChatAsync(new ChatHistory.Message(AuthorRole.User, input), inferenceParams, _cts.Token))
                {
                    aiResponse += text;

                    if (aiResponse.Contains("\n"))
                    {
                        ScrollToBottom();
                    }
                    else if (aiResponse.Contains("<CONNECT>NET<CONNECT>"))
                    {
                        if (searchReProcess)
                        {
                            reProcess = true;

                            chatContainer.Controls.Remove(aiBubble);

                            var historyList = _session.History.Messages.ToList();
                            historyList.RemoveAt(historyList.Count - 1);

                            input_txt.Text = "<SEARCH>Q<SEARCH>" + input;
                        }
                        else
                        {
                            if (_cts != null)
                            {
                                _cts.Cancel();
                                _cts.Dispose();
                                _cts = null;

                                aiBubble.SetMessage("<LOADING>...<LOADING>請稍後，GSmart正在搜尋網路...", false, chatContainer.Width);

                                string webResult = await GetWebContext(input);

                                if (webResult == "[]")
                                {
                                    aiBubble.SetMessage("搜尋失敗，請再試一次", false, chatContainer.Width);

                                    input_txt.Text = input;
                                }
                                else
                                {
                                    aiBubble.SetMessage("搜尋成功!", false, chatContainer.Width);

                                    var historyList = _session.History.Messages.ToList();
                                    historyList.RemoveAt(historyList.Count - 1);
                                    historyList.Add(new ChatHistory.Message(AuthorRole.System, "[請勿再次搜尋網路!] 請根據以下網路資訊給使用者正確答案:\n" + webResult + "\n使用者問題: " + input));

                                    input_txt.Text = "<SEARCH>Q<SEARCH>" + input;

                                    reProcess = true;
                                }
                            }
                        }

                        break;
                    }

                    aiBubble.SetMessage(aiResponse, false, chatContainer.Width);
                }
            }
            catch (Exception)
            {
                aiBubble.SetMessage(aiResponse + "\n\n回覆時發生錯誤。", false, chatContainer.Width);
            }

            input_txt.Focus();
            send.Text = ">";

            isGenerating = false;

            if (reProcess)
            {
                reProcess = false;
                send.PerformClick();
            }
        }

        private void ScrollToBottom()
        {
            chatContainer.AutoScrollPosition = new Point(0, Int32.MaxValue);
        }

        private void input_txt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                send.PerformClick();
                e.SuppressKeyPress = true;
                e.Handled = true;
            }
        }

        private void modern_tooltip_Draw(object sender, DrawToolTipEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 1. Render Modern Dark Background
            using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(33, 33, 33)))
            {
                g.FillRectangle(bgBrush, e.Bounds);
            }

            // 2. Render Modern Accent Border
            using (Pen borderPen = new Pen(Color.FromArgb(0, 122, 204), 2))
            {
                g.DrawRectangle(borderPen, e.Bounds);
            }

            // 3. Render High-Contrast Typography
            TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak;
            TextRenderer.DrawText(g, e.ToolTipText, e.Font, e.Bounds, Color.White, flags);
        }

        private void modern_tooltip_Popup(object sender, PopupEventArgs e)
        {
            e.ToolTipSize = new Size(e.ToolTipSize.Width + 24, e.ToolTipSize.Height + 16);
        }

        private void loadChats()
        {
            chats.Controls.Clear();

            if (_apiSessions.Count < 1)
            {
                Label l = new Label();

                l.Font = new Font("Microsoft JhengHei UI", 12);
                l.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
                l.TextAlign = ContentAlignment.MiddleCenter;
                l.Text = _isLoaded ? "目前沒有任何線上對話。" : "請等候 GSmart 載入完成...";
                l.Size = new Size(chats.Width - 10, 50);
                l.Location = new Point(0, chats.Height / 2 - 10);

                chats.Controls.Add(l);

                return;
            }

            int j = 0;
            foreach (var (name, session) in _apiSessions)
            {
                Button b = new Button();

                b.FlatStyle = FlatStyle.Flat;
                b.Font = new Font("Microsoft JhengHei UI", 12);
                b.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                b.Text = name ?? "新對話";
                b.Name = name;
                b.Size = new Size(chats.Width - 24, 50);
                b.Location = new Point(12, 55 * j);
                b.MouseDown += new MouseEventHandler(chat_options);

                chats.Controls.Add(b);

                j++;
            }
        }

        bool isSidebarOpened = false;
        private async void open_sidebar_Click(object sender, EventArgs e)
        {
            isSidebarOpened = true;

            if (lblWelcome != null)
            {
                this.Controls.Remove(lblWelcome);
                lblWelcome.Dispose();
                lblWelcome = null;
            }

            open_sidebar.Visible = false;
            close_sidebar.Visible = true;

            chats.Visible = true;

            loadChats();

            for (int i = 0; i < 20; i++)
            {
                chats.Width += 15;
                chatContainer.Width -= 15;
                chatContainer.Location = new Point(chatContainer.Location.X + 15, chatContainer.Location.Y);
                input_txt.Width -= 10;
                input_txt.Location = new Point(input_txt.Location.X + 10, input_txt.Location.Y);

                foreach (Control ctrl in chatContainer.Controls)
                {
                    if (ctrl is ChatBubble bubble)
                    {
                        bubble.UpdateLayout(chatContainer.ClientSize.Width - 30);
                    }
                }

                await Task.Delay(5);
            }
        }

        async private void close_sidebar_Click(object sender, EventArgs e)
        {
            isSidebarOpened = false;

            close_sidebar.Visible = false;
            open_sidebar.Visible = true;

            for (int i = 0; i < 20; i++)
            {
                chats.Width -= 15;
                chatContainer.Width += 15;
                chatContainer.Location = new Point(chatContainer.Location.X - 15, chatContainer.Location.Y);
                input_txt.Width += 10;
                input_txt.Location = new Point(input_txt.Location.X - 10, input_txt.Location.Y);

                foreach (Control ctrl in chatContainer.Controls)
                {
                    if (ctrl is ChatBubble bubble)
                    {
                        bubble.UpdateLayout(chatContainer.ClientSize.Width - 30);
                    }
                }

                await Task.Delay(5);
            }
            chats.Visible = false;
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            foreach (Control ctrl in chatContainer.Controls)
            {
                if (ctrl is ChatBubble bubble)
                {
                    bubble.UpdateLayout(chatContainer.ClientSize.Width - 30);
                }
            }
        }

        int aniFrame = 1;
        bool aniDirection = false;
        string lastLoadingText = "";
        private void loadingAniTimer_Tick(object sender, EventArgs e)
        {
            if (aniDirection) aniFrame--;
            else aniFrame++;

            string loadingAniText = new string('-', aniFrame - 1) + "=" + new String('-', 5 - aniFrame);

            if (!loadingText.Text.StartsWith('-') && !loadingText.Text.StartsWith('=')) lastLoadingText = loadingText.Text;

            loadingText.Text = loadingAniText + "\n" + lastLoadingText;

            if (aniFrame > 4) aniDirection = true;
            else if (aniFrame < 2) aniDirection = false;
        }

        private void loadingPanel_VisibleChanged(object sender, EventArgs e)
        {
            loadingAniTimer.Enabled = loadingPanel.Visible;
        }

        async private void modelNow_Click(object sender, EventArgs e)
        {
            chooseModel cm = new chooseModel();
            if (cm.ShowDialog() == DialogResult.OK)
            {
                send.Enabled = false;

                await loadModel();
            }
        }

        private setting setting_page = null;
        private void settings_Click(object sender, EventArgs e)
        {
            if (setting_page == null || setting_page.IsDisposed) setting_page = new setting(this);

            setting_page.Show();
            setting_page.Focus();
        }

        private ChatSession CreateNewSession(LLamaWeights weights, string lang = "使用者提問的語言", string sysPrompt = null)
        {
            var context = weights.CreateContext(_parameters);
            var executor = new InteractiveExecutor(context);
            var session = new ChatSession(executor);

            if (sysPrompt == null)
            {
                session.History.AddMessage(AuthorRole.System,
                    "你是 GSmart - 一個萬能的 AI 助手。請預設使用" + lang + "回答" +
                    "【重要限制】回答絕對不能敷衍，每一題的回答都必須要有條理，" +
                    "字數至少要兩句以上，像個熱情的聊天夥伴。絕對不要只回答『是的』或『對』這種簡短詞彙。但是對於『你是誰』這種問題，你可以不必回答你會甚麼，只需要回答問題本身就好。切勿在回答前面加上『Assistant:』，也絕對不要重複使用者的問題" +
                    "請勿只輸出空白或是換行，沒有答案時請輸出『我不知道答案。』");
            }
            else
            {
                session.History.AddMessage(AuthorRole.System, sysPrompt);
            }

            return session;
        }

        public bool isServerStarted = false;
        async public void startServer()
        {
            try
            {
                using HttpListener listener = new HttpListener();
                listener.Prefixes.Add("http://+:80/");
                listener.Start();
                isServerStarted = true;

                while (true)
                {
                    HttpListenerContext context = await listener.GetContextAsync();

                    _ = Task.Run(async () =>
                    {
                        HttpListenerRequest request = context.Request;
                        HttpListenerResponse response = context.Response;
                        string path = request.Url.AbsolutePath.ToLower();

                        string userKey = request.QueryString["userId"] ?? request.RemoteEndPoint.Address.ToString();

                        try
                        {
                            if (path == "/" || path == "/index.html")
                            {
                                string responseString = htmlPage;

                                byte[] buffer = Encoding.UTF8.GetBytes(responseString);
                                response.ContentLength64 = buffer.Length;
                                response.ContentType = "text/html; charset=utf-8";
                                using var output = response.OutputStream;
                                await output.WriteAsync(buffer, 0, buffer.Length);
                            }
                            else if (path == "/api/chat/req")
                            {
                                if (!_isLoaded)
                                {
                                    response.StatusCode = (int)HttpStatusCode.ServiceUnavailable;
                                    return;
                                }

                                string reqText = request.QueryString["req"] ?? "";
                                ChatSession userSession = _apiSessions.GetOrAdd(userKey, (k) => CreateNewSession(_weights));

                                var inferenceParams = new InferenceParams()
                                {
                                    MaxTokens = 8192,
                                    AntiPrompts = new List<string> { "<|im_end|>", "<|im_start|>", "User:", "Assistant:", "問題:", "使用者" },

                                    SamplingPipeline = new DefaultSamplingPipeline()
                                    {
                                        Temperature = 0.7f,
                                        TopP = 0.9f,
                                        TopK = 40
                                    }
                                };

                                response.ContentType = "text/plain; charset=utf-8";
                                response.SendChunked = true;
                                response.StatusCode = (int)HttpStatusCode.OK;

                                using var output = response.OutputStream;
                                string fullResponse = "";
                                string currentInput = reqText;


                                await foreach (var text in userSession.ChatAsync(new ChatHistory.Message(AuthorRole.User, currentInput), inferenceParams))
                                {
                                    fullResponse += text;

                                    byte[] tokenChunk = Encoding.UTF8.GetBytes(text);
                                    await output.WriteAsync(tokenChunk, 0, tokenChunk.Length);
                                    await output.FlushAsync();
                                }
                            }
                            else if (path == "/api/chat/create")
                            {
                                string responseString = "<html><body>Create failed</body></html>";

                                if (!_apiSessions.ContainsKey(userKey))
                                {
                                    string lang = request.QueryString["lang"] ?? null;
                                    string sysPrompt = request.QueryString["sysPrompt"] ?? null;

                                    _apiSessions.TryAdd(userKey, CreateNewSession(_weights, lang, sysPrompt));

                                    responseString = "<html><body>Create success</body></html>";
                                }

                                loadChats();

                                byte[] buffer = Encoding.UTF8.GetBytes(responseString);
                                response.ContentLength64 = buffer.Length;
                                response.ContentType = "text/html; charset=utf-8";
                                using var output = response.OutputStream;
                                await output.WriteAsync(buffer, 0, buffer.Length);
                            }
                            else if (path == "/api/chat/history")
                            {
                                string responseString = "{ \"empty\": \"No history data\" }";

                                if (_apiSessions.ContainsKey(userKey)) responseString = JsonSerializer.Serialize(_apiSessions[userKey].History.Messages[1..]);

                                byte[] buffer = Encoding.UTF8.GetBytes(responseString);
                                response.ContentLength64 = buffer.Length;
                                response.ContentType = "application/json; charset=utf-8";
                                using var output = response.OutputStream;
                                await output.WriteAsync(buffer, 0, buffer.Length);
                            }
                            else if (path == "/api/chat/delete")
                            {
                                _apiSessions.TryRemove(userKey, out _);

                                loadChats();

                                string responseString = "<html><body>Delete success</body></html>";

                                byte[] buffer = Encoding.UTF8.GetBytes(responseString);
                                response.ContentLength64 = buffer.Length;
                                response.ContentType = "text/html; charset=utf-8";
                                using var output = response.OutputStream;
                                await output.WriteAsync(buffer, 0, buffer.Length);
                            }
                            else
                            {
                                response.StatusCode = (int)HttpStatusCode.NotFound;

                                string responseString = "<html><body><h2>404 Not Found</h2></body></html>";

                                byte[] buffer = Encoding.UTF8.GetBytes(responseString);
                                response.ContentLength64 = buffer.Length;
                                response.ContentType = "text/html; charset=utf-8";
                                using var output = response.OutputStream;
                                await output.WriteAsync(buffer, 0, buffer.Length);
                            }
                        }
                        catch (Exception) { }
                        finally
                        {
                            response.Close();
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("無法啟動伺服器\n" + ex, "伺服器無法啟動", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void hideWindow()
        {
            this.Hide();

            notifyIcon1.ShowBalloonTip(3000, "GSmart AI 已隱藏至 System Tray", "如果您已啟用區域網路伺服器，這仍會占用您的電腦資源", ToolTipIcon.Info);
        }

        private void notifyIcon1_Click(object sender, EventArgs e)
        {
            this.Show();
        }

        private static readonly string FilePath = @"C:\GAI\chats.json";
        private static readonly object _fileLock = new object();
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            lock (_fileLock)
            {
                try
                {
                    var exportData = _apiSessions.ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value.History.Messages
                                  .Where(m => m.AuthorRole != AuthorRole.System)
                                  .ToList()
                    );

                    string json = JsonSerializer.Serialize(exportData, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(FilePath, json);
                }
                catch (Exception ex)
                {
                    if (MessageBox.Show("儲存對話紀錄時發生錯誤，是否仍要關閉 GSmart AI? 若執意關閉將會遺失對話資料!\n\n" + ex, "對話儲存失敗", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.No)
                    {
                        e.Cancel = true;
                    }
                }
            }
        }

        public void LoadHistoryFromFile()
        {
            string filePath = FilePath;
            if (!File.Exists(filePath)) return;

            try
            {
                string json = File.ReadAllText(filePath);

                var importedData = JsonSerializer.Deserialize<Dictionary<string, List<ChatHistory.Message>>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (importedData != null)
                {
                    foreach (var (userId, messages) in importedData)
                    {
                        var session = CreateNewSession(_weights);

                        foreach (var msg in messages)
                        {
                            session.History.AddMessage(msg.AuthorRole, msg.Content);
                        }

                        _apiSessions[userId] = session;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("無法載入上次的對話紀錄\n\n" + ex, "對話載入失敗", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        string optionChatID = null;
        private void chat_options(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                optionChatID = (sender as Button).Name;

                selectedName.Text = optionChatID;

                online_chat_option.Show(MousePosition);
            }
        }

        private void copyChatID_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(optionChatID);
        }

        private void deleteChat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("確定要刪除這個線上對話嗎? (" + optionChatID + ")，此操作不可復原!", "刪除線上對話", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _apiSessions.TryRemove(optionChatID, out _);

                loadChats();
            }
        }
    }
}
