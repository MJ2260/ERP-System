using System;
using System.Drawing;
using System.Windows.Forms;
using MJERPBusinessLayer.AI;
using MJERPBusinessLayer.AI.Models;
using MJERPBusinessLayer.AI.Routing;
using MJERPBusinessLayer.AI.Services;

namespace MJERP.AI
{
    public partial class UCAI : UserControl
    {
        private readonly
AIAssistantManager
_aiManager =
    new AIAssistantManager();

        private bool
        _isProcessing;

        private Timer
            loadingTimer;

        private Label
            loadingLabel;

        private int
            loadingDots = 0;



        private Panel
        AddLoadingMessage()
        {
            Panel wrapper =
                new Panel();

            wrapper.Width =
                flpMessages.ClientSize.Width
                - 20;

            wrapper.AutoSize =
                true;

            wrapper.Margin =
                new Padding(
                    0,
                    2,
                    0,
                    2
                );

            wrapper.BackColor =
                Color.Transparent;

            Panel bubble =
                new Panel();

            bubble.AutoSize =
                true;

            bubble.Padding =
                new Padding(
                    18
                );

            bubble.BackColor =
                Color.FromArgb(
                    225,
                    232,
                    240
                );

            loadingLabel =
                new Label();

            loadingLabel.AutoSize =
                true;

            loadingLabel.Font =
                new Font(
                    "Cairo",
                    13F,
                    FontStyle.Regular
                );

            loadingLabel.ForeColor =
                Color.FromArgb(
                    25,
                    35,
                    50
                );

            loadingLabel.Text =
                "جارٍ التحليل";

            bubble.Controls
                .Add(
                    loadingLabel
                );

            bubble.Height =
                loadingLabel.Bottom
                + 20;

            bubble.Width =
                loadingLabel.Width
                + 40;

            bubble.Left =
                20;

            wrapper.Controls
                .Add(
                    bubble
                );

            wrapper.Height =
                bubble.Height
                + 5;

            flpMessages.Controls
                .Add(
                    wrapper
                );

            flpMessages
                .ScrollControlIntoView(
                    wrapper
                );

            loadingDots = 0;

            loadingTimer =
                new Timer();

            loadingTimer.Interval =
                400;

            loadingTimer.Tick +=
                (
                    s,
                    e
                ) =>
                {
                    loadingDots++;

                    if (
                        loadingDots > 3
                    )
                    {
                        loadingDots = 0;
                    }

                    loadingLabel.Text =
                        "جارٍ التحليل"
                        +
                        new string(
                            '.',
                            loadingDots
                        );
                };

            loadingTimer.Start();

            return wrapper;
        }

        private void
              AddMessage(
                  string message,
                  bool isUser
              )
        {
            Panel wrapper =
                new Panel();

            wrapper.Width =
                flpMessages.ClientSize.Width
                - 20;

            wrapper.AutoSize =
                true;

            wrapper.Margin =
                new Padding(
                    0,
                    2,
                    0,
                    2
                );

            wrapper.BackColor =
                Color.Transparent;

            Panel bubble =
                new Panel();

            bubble.AutoSize =
                true;

            bubble.Padding =
                new Padding(
                    18
                );

            bubble.MaximumSize =
                new Size(
                    700,
                    0
                );

            bubble.BackColor =
                isUser
                ?
                Color.FromArgb(
                    190,
                    215,
                    250
                )
                :
                Color.FromArgb(
                    225,
                    232,
                    240
                );

            Label lblMessage =
                new Label();

            lblMessage.AutoSize =
                true;

            lblMessage.MaximumSize =
                new Size(
                    580,
                    0
                );

            lblMessage.Font =
                new Font(
                    "Cairo",
                    13F,
                    FontStyle.Regular
                );

            lblMessage.ForeColor =
                Color.FromArgb(
                    25,
                    35,
                    50
                );

            lblMessage.BackColor =
                Color.Transparent;

            lblMessage.Text =
                message;

            bubble.Controls
                .Add(
                    lblMessage
                );

            bubble.Height =
                lblMessage.Bottom
                + 20;

            bubble.Width =
                lblMessage.Width
                + 40;

            if (isUser)
            {
                bubble.Left =
                    wrapper.Width
                    - bubble.Width
                    - 20;
            }
            else
            {
                bubble.Left =
                    20;
            }

            bubble.Top =
                0;

            wrapper.Controls
                .Add(
                    bubble
                );

            wrapper.Height =
                bubble.Height
                + 5;

            flpMessages.Controls
                .Add(
                    wrapper
                );

            flpMessages
                .ScrollControlIntoView(
                    wrapper
                );
        }


        public UCAI()
        {
            InitializeComponent();
            AddMessage(
       "مرحبًا، كيف أستطيع مساعدتك اليوم؟",
       false
   );

           
        }
        
        private async void
btnSend_Click(
    object sender,
    EventArgs e
)
        {
            Panel loadingPanel =
       null;

            if (_isProcessing)
            {
                return;
            }

            try
            {
                _isProcessing =
                    true;

                btnSend.Enabled =
                    false;

                string userMessage =
                    txtMessage.Text
                    .Trim();

                if (
                    string.IsNullOrWhiteSpace(
                        userMessage
                    )
                )
                {
                    return;
                }

                AddMessage(
                    userMessage,
                    true
                );

                txtMessage.Clear();

                loadingPanel =
                    AddLoadingMessage();

                string response =
                    await
                    _aiManager
                    .ProcessAsync(
                        userMessage
                    );

                loadingTimer?.Stop();

                loadingTimer?.Dispose();

                loadingTimer =
                    null;

                if (
                    loadingPanel
                    != null
                )
                {
                    flpMessages.Controls
                        .Remove(
                            loadingPanel
                        );

                    loadingPanel
                        .Dispose();
                }

                AddMessage(
                    response,
                    false
                );
            }
            catch (
                Exception ex
            )
            {
                loadingTimer?.Stop();

                loadingTimer?.Dispose();

                loadingTimer =
                    null;

                if (
                    loadingPanel
                    != null
                )
                {
                    flpMessages.Controls
                        .Remove(
                            loadingPanel
                        );

                    loadingPanel
                        .Dispose();
                }

                AddMessage(
                    "عذرًا، حدث خطأ أثناء تنفيذ الطلب."
                    + Environment.NewLine
                    + ex.Message,
                    false
                );
            }
            finally
            {
                _isProcessing =
                    false;

                btnSend.Enabled =
                    true;

                txtMessage.Focus();
            }

        }
        

   

        private void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (
                e.KeyCode
                ==
                Keys.Enter
            )
            {
                e.SuppressKeyPress =
                    true;

                btnSend.PerformClick();
            }
        }
    }

}




 
      
      

     