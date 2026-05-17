using System;
using System.Linq;
using System.Linq.Expressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace LearningProject
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.MouseDown += (s, e) => { if (e.LeftButton == MouseButtonState.Pressed) DragMove(); };
        }

        static float Number1, Number2, Result; 
        static char Operator; 

        enum enAddNumberMode { Add, Replace}
        static enAddNumberMode Mode = enAddNumberMode.Add;

        private void _AddNumber(string number)
        {

            // 1. Add Mode is just Adding the number to the label
            // 2. Replace Mode is replacing the label with the number


            if (lblSub.Content.ToString().EndsWith("="))
            {
                _Clear();
            }

            if (Mode == enAddNumberMode.Add)
            {
                // Prevent adding multiple dots
                if (number == "." && lblMain.Content.ToString().Contains("."))
                    return;

                lblMain.Content += number;

                lblMain.Content = lblMain.Content.ToString().TrimStart('0');
            }
            else
            {
                lblMain.Content = number;
                Mode = enAddNumberMode.Add; 
            }

        }

        private void _AddOperator(string operatorSymbol)
        {
            // Make sure there's a number to operate on
            if (string.IsNullOrEmpty(lblMain.Content?.ToString())) return;

            // if we already have an operator and a number, we should evaluate first before adding a new operator
            if (!string.IsNullOrEmpty(lblSub.Content.ToString()) && !lblSub.Content.ToString().EndsWith("="))
            {
                // Avoid calling if the user is just changing the operator
                if (Mode != enAddNumberMode.Replace)
                {
                    _Evaluate();
                }
            }

            Number1 = _ParseNumber(lblMain.Content.ToString());
            Operator = operatorSymbol[0];
            lblSub.Content = Number1.ToString() + " " + operatorSymbol;
            Mode = enAddNumberMode.Replace;
        }
        private void _Clear()
        {
            lblMain.Content = "0";
            lblSub.Content = "";
            Number1 = Number2 = Result = 0; 
            Operator = '\0'; 
            Mode = enAddNumberMode.Add;
        }

        private float _ParseNumber(string content)
        {
            float number;
            if (float.TryParse(content, out number))
            {
                return number;
            }
            else
            {
                MessageBox.Show("Invalid number format");
                return 0; 
            }
        }

        private float _EvaluateExpression()
        {
            switch (Operator)
            {
                case '+': return Number1 + Number2;
                case '-': return Number1 - Number2;
                case '×':
                case '*': return Number1 * Number2;
                case '÷':
                case '/':
                    if (Number2 == 0)
                    {
                        MessageBox.Show("Cannot divide by zero");
                        return 0;
                    }
                    return Number1 / Number2;
                default: return Number2;
            }
        }

        private void _UpdateUI()
        {
            lblSub.Content = $"{Number1} {Operator} {Number2} =";
            lblMain.Content = Result.ToString();
        }
        private void _Evaluate()
        {
            if (string.IsNullOrEmpty(lblSub.Content.ToString()) || lblSub.Content.ToString().EndsWith("="))
                return;

            Number2 = _ParseNumber(lblMain.Content.ToString());

            Result = _EvaluateExpression();

            _UpdateUI();

            Mode = enAddNumberMode.Replace; 
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;

            
            switch(btn.Name)
            {
                case "btn_c":
                    _Clear(); 
                    return;
                case "btn_eq":
                    _Evaluate(); 
                    return; 
                case "btn_add":
                case "btn_sub":
                case "btn_mul":
                case "btn_div":
                    _AddOperator(btn.Content.ToString());
                    return;

                default: 
                    _AddNumber(btn.Content.ToString());
                    return;
            }
        }


        private void close1_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.Close(); 
        }
    }
}
