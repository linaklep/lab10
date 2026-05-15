using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;
using System.Windows.Forms;

namespace lab10
{
    // --- ПАТТЕРН VISITOR (всі класи в одному місці) ---

    public interface IVisitor
    {
        void VisitParagraph(ParagraphElement paragraph);
    }

    public interface IElement
    {
        void Accept(IVisitor visitor);
    }

    public class ParagraphElement : IElement
    {
        public string Content { get; set; }
        public void Accept(IVisitor visitor) => visitor.VisitParagraph(this);
    }

    public class StyleVisitor : IVisitor
    {
        private StringBuilder _result = new StringBuilder();
        private bool _isColumn;

        public StyleVisitor(bool isColumn) => _isColumn = isColumn;

        public void VisitParagraph(ParagraphElement paragraph)
        {
            if (_isColumn)
                _result.AppendLine("• " + paragraph.Content);
            else
                _result.Append("[" + paragraph.Content + "] ");
        }

        public string GetResult() => _result.ToString();
    }

    // --- ГОЛОВНА ФОРМА ---

    public partial class Form1 : Form
    {
        private List<IElement> _elements;

        public Form1()
        {
            InitializeComponent();
            this.Text = "Lab 10: Mykhailyna Klepak KN-31";

            // Створюємо дані
            _elements = new List<IElement>
            {
                new ParagraphElement { Content = "Вступ" },
                new ParagraphElement { Content = "Основна частина" },
                new ParagraphElement { Content = "Висновки" }
            };
        }

        // Припустимо, ви натиснули кнопку "Згенерувати"
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            // Перевіряємо RadioButton (якщо назвали їх rbColumn та rbRow)
            bool isColumn = rbColumn.Checked;

            StyleVisitor visitor = new StyleVisitor(isColumn);

            // Обхід елементів
            foreach (var element in _elements)
            {
                element.Accept(visitor);
            }

            // Вивід у RichTextBox або Label
            rtbOutput.Text = visitor.GetResult();
        }
    }
}

