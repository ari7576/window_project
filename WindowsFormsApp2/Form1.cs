using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using Newtonsoft.Json;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public class Subject
        {
            public string Semester { get; set; }  // 학기
            public string Type { get; set; }      // 종별 (전필/전선)
            public string Code { get; set; }      // 학정번호 (SWE2001 등)
            public string Name { get; set; }      // 과목명
            public int Credit { get; set; }       // 학점
        }

        private void button1_Click(object sender, EventArgs e)
        {


            string input = textBox1.Text; // 사용자가 붙여넣은 텍스트
            var subjects = new List<Subject>();
           

            // 한 줄씩 나누기
            string[] lines = input.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string line in lines)
            {
                // 정규표현식 설명: 
                // (전필|전선) -> 종별 추출
                // (SWE\d{4}) -> SWE로 시작하고 숫자 4개인 학정번호 추출
                // (\d{4}) -> 그 뒤의 단위수(2000 등) 추출
                // ([가-힣a-zA-Z0-9]+) -> 과목명 추출 (한글, 영문, 숫자 포함)
                // (\d) -> 학점 추출
                var match = Regex.Match(line, @"(전필|전선)\s+(SWE\d{4})\s+\d{4}\s+([가-힣a-zA-Z0-9\s]+?)\s+(\d)");

                if (match.Success)
                {
                    subjects.Add(new Subject
                    {
                        Type = match.Groups[1].Value,
                        Code = match.Groups[2].Value,
                        Name = match.Groups[3].Value.Trim(),
                        Credit = int.Parse(match.Groups[4].Value)
                    });
                }
            }

            // 결과를 JSON으로 변환
            string jsonResult = JsonConvert.SerializeObject(subjects, Newtonsoft.Json.Formatting.Indented);
            textBox2.Text = jsonResult; // 결과 확인용
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
