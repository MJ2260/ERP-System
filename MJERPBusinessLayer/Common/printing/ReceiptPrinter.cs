using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using QRCoder;
using Shared.DTOs;
using Shared.Settings;

namespace MJERPBusinessLayer.Common.Printing
{
    public class ReceiptPrinter
    {
        private readonly List<ReceiptItemDto> _items;

        private readonly Font _titleFont =
            new Font("Arial", 24, FontStyle.Bold);

        private readonly Font _headerFont =
            new Font("Arial", 10, FontStyle.Bold);

        private readonly Font _normalFont =
            new Font("Arial", 9, FontStyle.Regular);

        private readonly Font _DescribeFont =
            new Font("Arial", 12, FontStyle.Regular);

        private readonly Font _smallFont =
            new Font("Arial", 10, FontStyle.Regular);

        private readonly Font _boldFont =
            new Font("Arial", 10, FontStyle.Bold);

        private PrintDocument _printDocument;

        private readonly string _invoiceNumber;
        private readonly string _cashierName;
        private readonly decimal _finalTotal;
        private readonly string _paymentType;
        private readonly StoreSettings _storeSettings;
        private readonly decimal _invoiceDiscount;
        private readonly int _invoiceDiscountType;
        public ReceiptPrinter(
            List<ReceiptItemDto> items,
            string invoiceNumber,
            string cashierName,
            decimal finalTotal,
            string paymentType,
StoreSettings storeSettings,
decimal invoiceDiscount,
int invoiceDiscountType)
        {
            _items = items;
            _invoiceNumber = invoiceNumber;
            _cashierName = cashierName;
            _finalTotal = finalTotal;
            _storeSettings = storeSettings;
            _printDocument = new PrintDocument();
            _invoiceDiscount = invoiceDiscount;
            _invoiceDiscountType = invoiceDiscountType;

            _printDocument.PrinterSettings.PrinterName =
                "XP-80C";

            _printDocument.DefaultPageSettings.PaperSize =
                new PaperSize("Receipt", 400, 1200);

            _printDocument.PrintPage += PrintPage;
            _paymentType = paymentType;
        }

        public void Print()
        {
            _printDocument.Print();
        }

        private void PrintPage(object sender, PrintPageEventArgs e)
        {
            Pen dashedPen =
    new Pen(Color.Black);

            dashedPen.DashStyle =
                System.Drawing.Drawing2D.DashStyle.Dash;
            Graphics g = e.Graphics;

            float y = 5;

            string logoPath = _storeSettings.LogoPath;

            if (File.Exists(logoPath))
            {
                using (Image logo =
                    Image.FromFile(logoPath))
                {
                    g.DrawImage(
                        logo,
                        0,
                        -15,
                        100,
                        100);
                }

            }

            StringFormat center =
                new StringFormat()
                {
                    Alignment = StringAlignment.Center
                };

            // اسم المحل
            g.DrawString(
                _storeSettings.StoreName,
                _titleFont,
                Brushes.Black,
                180,
                y,
                center);


            // الوصف
            g.DrawString(
               _storeSettings.StoreDescription,
                _DescribeFont,
                Brushes.Black,
                190,
                 45,
                center);

            y += 85;

            // خط فاصل
            g.DrawLine(
                dashedPen,
                6,
                y,
                270,
                y);

            y += 10;

            // العنوان
            g.DrawString(
                _storeSettings.Address,
                _smallFont,
                Brushes.Black,
                150,
                y,
                center);

            y += 20;

            // الهاتف
            g.DrawString(
               _storeSettings.PhoneNumber,
                _smallFont,
                Brushes.Black,
                150,
                y,
                center);

            y += 21;

            g.DrawLine(
               dashedPen,
               6,
               y,
               270,
               y);

            y += 3;
            // عنوان الفاتورة
            g.DrawString(
                "فاتورة مبيعات",
                _DescribeFont,
                Brushes.Black,
                150,
                y,
                center);

            y += 25;

            g.DrawString(
      _invoiceNumber,
      _normalFont,
      Brushes.Black,
      5,
      y);

            g.DrawString(
    ":رقم الفاتورة",
    _normalFont,
    Brushes.Black,
    230,
    y);

            y += 20;

            g.DrawString(
               
                DateTime.Now.ToString("yyyy/MM/dd"),
                _normalFont,
                Brushes.Black,
                5,
                y);
            g.DrawString(
              ":التاريخ"
             ,
              _normalFont,
              Brushes.Black,
              250,
              y);

            y += 20;

            g.DrawString(
                 _cashierName,
                _normalFont,
                Brushes.Black,
                5,
                y);
            g.DrawString(
                ":الكاشير",
                _normalFont,
                Brushes.Black,
                250,
                y);
            
            y += 20; 

            g.DrawString(
                _paymentType,
                _normalFont,
                Brushes.Black,
                5,
                y);

            g.DrawString(
                ":نوع الدفع",
                _normalFont,
                Brushes.Black,
                240,
                y);
            y += 20;

            // خط فاصل
            g.DrawLine(Pens.Black, 5, y, 295, y);
            y += 12;

            // ===== رأس الجدول =====
            g.DrawString("المنتج", _boldFont, Brushes.Black, 220, y);  // تمت إزاحته قليلاً لليمين
            g.DrawString("الوحدة", _boldFont, Brushes.Black, 160, y);
            g.DrawString("الكمية", _boldFont, Brushes.Black, 115, y);
            g.DrawString("السعر", _boldFont, Brushes.Black, 65, y);
            g.DrawString("الإجمالي", _boldFont, Brushes.Black, 5, y);
            y += 20;

            // خط تحت الهيدر
            g.DrawLine(Pens.Black, 0, y, 300, y);
            y += 10;

            foreach (var item in _items)
            {
                // زيادة عرض مستطيل اسم المنتج ليستغل المساحة المتاحة لليمين تماماً
                RectangleF productRect = new RectangleF(210, y, 85, 60);

                // اسم المنتج
                g.DrawString(item.ProductName, _normalFont, Brushes.Black, productRect);

                // الوحدة
                g.DrawString(item.UnitName, _normalFont, Brushes.Black, 165, y);

                // الكمية
                g.DrawString(item.Quantity.ToString(), _normalFont, Brushes.Black, 125, y);

                // السعر
                g.DrawString(item.Price.ToString("N0"), _normalFont, Brushes.Black, 65, y);

                // الإجمالي
                g.DrawString(item.Total.ToString("N0"), _normalFont, Brushes.Black, 5, y);

                // حساب الارتفاع...
                SizeF textSize = g.MeasureString(item.ProductName, _normalFont, 85);
                float rowHeight = Math.Max(textSize.Height, 28);
                y += rowHeight + 5;
            }
            g.DrawLine(Pens.Black, 0, y, 300, y);



            y += 10;

            

            // المجموع الفرعي
            decimal subTotal =
                _items.Sum(x => x.Total);

            g.DrawString(
                subTotal.ToString("N0"),
                _normalFont,
                Brushes.Black,
                5,
                y);

            g.DrawString(
                "المجموع الفرعي",
                _normalFont,
                Brushes.Black,
                215,
                y);

            y += 20;

            // خصم الفاتورة
            string discountText =
                _invoiceDiscountType == 1
                ? _invoiceDiscount + "%"
                : _invoiceDiscount.ToString("N0");

            g.DrawString(
                discountText,
                _normalFont,
                Brushes.Black,
                5,
                y);

            g.DrawString(
                "خصم الفاتورة",
                _normalFont,
                Brushes.Black,
                228,
                y);

            y += 20;
         

            g.DrawLine(
                dashedPen,
                5,
                y,
                295,
                y);

            y += 15;

            // الإجمالي
            g.DrawString(
               
_finalTotal.ToString("N0"),
                _boldFont,
                Brushes.Black,
                5,
                y);

            g.DrawString(
             "الإجمالي النهائي",
             _boldFont,
             Brushes.Black,
             200,
             y);
            y += 28;
            g.DrawLine(
              dashedPen,
              5,
              y,
              295,
              y);
            y += 7;
            QRCodeGenerator qrGenerator =
    new QRCodeGenerator();

            QRCodeData qrCodeData =
                qrGenerator.CreateQrCode(
                    _invoiceNumber,
                    QRCodeGenerator.ECCLevel.Q);

            QRCode qrCode =
                new QRCode(qrCodeData);

            Bitmap qrImage =
                qrCode.GetGraphic(8);

            // طباعة QR
            g.DrawImage(
                qrImage,
                93,
                y,
                110,
                110);

            y += 120;
            g.DrawLine(
             dashedPen,
             5,
             y,
             295,
             y);
            y += 10;
            g.DrawString(
                "شكراً لتسوقكم ❤️",
                _headerFont,
                Brushes.Black,
                150,
                y,
                center);
            y += 20;

            g.DrawLine(
        dashedPen,
        5,
        y,
        295,
        y);

            g.DrawString(
                "Powered by MJ ERP",
                _headerFont,
                Brushes.Black,
                68,
                y+2,
                center);
            g.DrawString(
               "07804719118",
               _headerFont,
               Brushes.Black,
               230,
               y+2,
               center);

        }
    }
}