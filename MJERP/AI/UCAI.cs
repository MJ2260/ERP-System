using System;
using System.Drawing;
using System.Windows.Forms;
using MJERPBusinessLayer.AI;
using Button = System.Windows.Forms.Button;

namespace MJERP.AI
{
    public partial class UCAI : UserControl
    {
        private readonly AIAssistantManager _aiManager = new AIAssistantManager();
        private bool _isProcessing;

        private Timer _loadingTimer;
        private Label _loadingLabel;
        private int _loadingDots;

        // عناصر الواجهة المبنية برمجياً
        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblStatusBadge;
        private Button btnNewChat;
        private FlowLayoutPanel flpQuickPrompts;
        private FlowLayoutPanel flpChatArea;
        private Panel pnlInputBar;
        private TextBox txtPrompt;
        private Button btnSendMsg;

        public UCAI()
        {
            InitializeComponent();
            BuildModernDarkUI();
            AddWelcomeMessage();
        }

        private void BuildModernDarkUI()
        {
            this.Controls.Clear();
            this.BackColor = Color.FromArgb(11, 17, 32); // Deep Dark Navy
            this.Font = new Font("Cairo", 10.5f, FontStyle.Regular);
            this.RightToLeft = RightToLeft.Yes;

            // 1. الشريط العلوي (Header)
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Color.FromArgb(15, 23, 42),
                Padding = new Padding(20, 10, 20, 10)
            };

            lblTitle = new Label
            {
                Text = "مساعد MJERP الذكي — محلل الأعمال ومساعد الزبائن",
                Font = new Font("Cairo", 13f, FontStyle.Bold),
                ForeColor = Color.FromArgb(56, 189, 248),
                Dock = DockStyle.Right,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleRight
            };

            lblStatusBadge = new Label
            {
                Text = "● جاهز (هجين: أونلاين + أوفلاين)",
                Font = new Font("Cairo", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(74, 222, 128),
                Dock = DockStyle.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 8, 10, 0)
            };

            btnNewChat = new Button
            {
                Text = "🔄 محادثة جديدة",
                Dock = DockStyle.Left,
                Width = 145,
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Cairo", 9.5f, FontStyle.Bold)
            };
            btnNewChat.FlatAppearance.BorderColor = Color.FromArgb(51, 65, 85);
            btnNewChat.Click += (s, e) =>
            {
                _aiManager.ResetConversation();
                flpChatArea.Controls.Clear();
                AddWelcomeMessage();
            };

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblStatusBadge);
            pnlHeader.Controls.Add(btnNewChat);

            // 2. شريط الأوامر السريعة (Quick Chips)
            flpQuickPrompts = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = Color.FromArgb(15, 23, 42),
                Padding = new Padding(15, 6, 15, 6),
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                AutoScroll = true
            };

            AddQuickChip("📊 نبض المحل اليوم", "انطيني نبض المحل الشامل لليوم والشهر مع السيولة والديون");
            AddQuickChip("⚠️ النواقص والمواد الراكدة", "شنو النواقص اللي لازم أطلبها اليوم وشنو المواد الراكدة بالمخزن؟");
            AddQuickChip("🔥 أكثر المواد مبيعاً", "شنو أكثر 5 مواد مبيعاً آخر 30 يوم؟");
            AddQuickChip("💬 رسالة تذكير بالدين", "اكتبلي رسالة واتساب محترمة باللهجة العراقية أذكر بيها زبون بتسديد دينه");

            // 3. شريط الإدخال السفلي (Input Bar)
            pnlInputBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 72,
                BackColor = Color.FromArgb(15, 23, 42),
                Padding = new Padding(20, 14, 20, 14)
            };

            btnSendMsg = new Button
            {
                Text = "إرسال ➤",
                Dock = DockStyle.Left,
                Width = 125,
                BackColor = Color.FromArgb(14, 165, 233),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Cairo", 11f, FontStyle.Bold)
            };
            btnSendMsg.FlatAppearance.BorderSize = 0;
            btnSendMsg.Click += BtnSendMsg_Click;

            Panel txtContainer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 41, 59),
                Padding = new Padding(12, 8, 12, 6)
            };

            txtPrompt = new TextBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                Font = new Font("Cairo", 11.5f, FontStyle.Regular)
            };
            txtPrompt.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter && !e.Shift)
                {
                    e.SuppressKeyPress = true;
                    btnSendMsg.PerformClick();
                }
            };

            txtContainer.Controls.Add(txtPrompt);
            pnlInputBar.Controls.Add(txtContainer);
            pnlInputBar.Controls.Add(btnSendMsg);

            // 4. منطقة عرض الرسائل (Chat Area)
            flpChatArea = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(11, 17, 32),
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(20, 15, 20, 15)
            };
            flpChatArea.Resize += (s, e) => ResizeAllBubbles();

            // إضافة العناصر بالترتيب الصحيح للـ Dock
            this.Controls.Add(flpChatArea);
            this.Controls.Add(flpQuickPrompts);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlInputBar);
        }

        private void AddQuickChip(string title, string promptText)
        {
            Button chip = new Button
            {
                Text = title,
                AutoSize = true,
                Height = 36,
                Margin = new Padding(6, 2, 0, 2),
                Padding = new Padding(10, 0, 10, 0),
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.FromArgb(186, 230, 253),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Cairo", 9.5f, FontStyle.Bold)
            };
            chip.FlatAppearance.BorderColor = Color.FromArgb(56, 189, 248);
            chip.Click += (s, e) =>
            {
                txtPrompt.Text = promptText;
                btnSendMsg.PerformClick();
            };
            flpQuickPrompts.Controls.Add(chip);
        }

        private void AddWelcomeMessage()
        {
            AddMessageBubble(
                "أهلاً بك في مساعد MJERP الذكي 👋\n" +
                "أگدر أساعدك بتحليل أرباح المحل، السيولة، النواقص، المواد الراكدة، أو حتى أساعد الزبائن بوصفات الطبخ وأقترحلهم المكونات والبدائل المتوفرة بمخزنك مباشرة!",
                isUser: false
            );
        }

        private async void BtnSendMsg_Click(object sender, EventArgs e)
        {
            if (_isProcessing) return;

            string userText = txtPrompt.Text.Trim();
            if (string.IsNullOrWhiteSpace(userText)) return;

            Panel loadingWrapper = null;

            try
            {
                _isProcessing = true;
                btnSendMsg.Enabled = false;
                txtPrompt.Clear();

                AddMessageBubble(userText, isUser: true);
                loadingWrapper = AddLoadingBubble();

                string reply = await _aiManager.ProcessAsync(userText);

                StopLoadingTimer();
                if (loadingWrapper != null)
                {
                    flpChatArea.Controls.Remove(loadingWrapper);
                    loadingWrapper.Dispose();
                }

                // تحديث شارة الاتصال (أونلاين OpenAI أو أوفلاين محلي)
                if (_aiManager.IsOnlineMode)
                {
                    lblStatusBadge.Text = "● متصل بـ OpenAI (تحليل حي + مخزون)";
                    lblStatusBadge.ForeColor = Color.FromArgb(74, 222, 128);
                }
                else
                {
                    lblStatusBadge.Text = "● وضع الأوفلاين المحلي (بدون إنترنت)";
                    lblStatusBadge.ForeColor = Color.FromArgb(251, 191, 36);
                }

                AddMessageBubble(reply, isUser: false);
            }
            catch (Exception ex)
            {
                StopLoadingTimer();
                if (loadingWrapper != null)
                {
                    flpChatArea.Controls.Remove(loadingWrapper);
                    loadingWrapper.Dispose();
                }

                AddMessageBubble("حدث خطأ غير متوقع: " + ex.Message, isUser: false);
            }
            finally
            {
                _isProcessing = false;
                btnSendMsg.Enabled = true;
                txtPrompt.Focus();
            }
        }

        private void AddMessageBubble(string text, bool isUser)
        {
            int containerWidth = Math.Max(400, flpChatArea.ClientSize.Width - 45);
            int maxBubbleWidth = (int)(containerWidth * 0.72);

            Panel wrapper = new Panel
            {
                Width = containerWidth,
                AutoSize = true,
                Margin = new Padding(0, 6, 0, 6),
                BackColor = Color.Transparent
            };

            Panel bubble = new Panel
            {
                AutoSize = true,
                MaximumSize = new Size(maxBubbleWidth, 0),
                Padding = new Padding(16, 12, 16, 12),
                BackColor = isUser
                    ? Color.FromArgb(3, 105, 161)   // Sky Blue 700 للمستخدم
                    : Color.FromArgb(30, 41, 59)    // Slate 800 للمساعد
            };

            Label lblMsg = new Label
            {
                AutoSize = true,
                MaximumSize = new Size(maxBubbleWidth - 36, 0),
                Font = new Font("Cairo", 11f, FontStyle.Regular),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Text = text
            };

            bubble.Controls.Add(lblMsg);

            // إضافة زر نسخ صغير لرسائل الذكاء
            if (!isUser)
            {
                Button btnCopy = new Button
                {
                    Text = "📋 نسخ",
                    AutoSize = true,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(51, 65, 85),
                    ForeColor = Color.FromArgb(203, 213, 225),
                    Font = new Font("Cairo", 8.5f, FontStyle.Regular),
                    Cursor = Cursors.Hand,
                    Location = new Point(16, lblMsg.Bottom + 8)
                };
                btnCopy.FlatAppearance.BorderSize = 0;
                btnCopy.Click += (s, e) =>
                {
                    Clipboard.SetText(text);
                    btnCopy.Text = "✔ تم النسخ";
                };
                bubble.Controls.Add(btnCopy);
            }

            wrapper.Controls.Add(bubble);

            // محاذاة الفقاعة يمين للمستخدم ويسار للمساعد
            bubble.PerformLayout();
            wrapper.PerformLayout();
            bubble.Left = isUser ? (containerWidth - bubble.Width) : 0;

            flpChatArea.Controls.Add(wrapper);
            flpChatArea.ScrollControlIntoView(wrapper);
        }

        private Panel AddLoadingBubble()
        {
            int containerWidth = Math.Max(400, flpChatArea.ClientSize.Width - 45);

            Panel wrapper = new Panel
            {
                Width = containerWidth,
                Height = 56,
                Margin = new Padding(0, 6, 0, 6),
                BackColor = Color.Transparent
            };

            Panel bubble = new Panel
            {
                AutoSize = true,
                Padding = new Padding(16, 10, 16, 10),
                BackColor = Color.FromArgb(30, 41, 59),
                Left = 0
            };

            _loadingLabel = new Label
            {
                AutoSize = true,
                Font = new Font("Cairo", 10.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(56, 189, 248),
                Text = "🧠 جارٍ تحليل بيانات المحل والمخزون"
            };

            bubble.Controls.Add(_loadingLabel);
            wrapper.Controls.Add(bubble);
            flpChatArea.Controls.Add(wrapper);
            flpChatArea.ScrollControlIntoView(wrapper);

            _loadingDots = 0;
            _loadingTimer = new Timer { Interval = 350 };
            _loadingTimer.Tick += (s, e) =>
            {
                _loadingDots = (_loadingDots + 1) % 4;
                _loadingLabel.Text = "🧠 جارٍ تحليل بيانات المحل والمخزون" + new string('.', _loadingDots);
            };
            _loadingTimer.Start();

            return wrapper;
        }

        private void StopLoadingTimer()
        {
            _loadingTimer?.Stop();
            _loadingTimer?.Dispose();
            _loadingTimer = null;
        }

        private void ResizeAllBubbles()
        {
            int containerWidth = Math.Max(400, flpChatArea.ClientSize.Width - 45);
            foreach (Control c in flpChatArea.Controls)
            {
                if (c is Panel wrapper && wrapper.Controls.Count > 0)
                {
                    wrapper.Width = containerWidth;
                    Panel bubble = wrapper.Controls[0] as Panel;
                    if (bubble != null && bubble.BackColor == Color.FromArgb(3, 105, 161))
                    {
                        bubble.Left = containerWidth - bubble.Width;
                    }
                }
            }
        }
        private void btnSend_Click(object sender, EventArgs e) { }
        private void txtMessage_KeyDown(object sender, KeyEventArgs e) { }
    }
}