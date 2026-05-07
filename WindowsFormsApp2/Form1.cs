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
            public string No { get; set; } //순번
            public string Grade { get; set; }  // 학년

            public string Semester { get; set; }  // 학기
            public string Type { get; set; }      // 종별 (전필/전선)
            public string UnitCount { get; set; }      // 단위수
            public string Code { get; set; }      // 학정번호 (SWE2001 등)
            public string Unit { get; set; }  // 단위 수
            public string Name { get; set; }      // 과목명
            public int Credit { get; set; }       // 학점
        }

        private void button1_Click(object sender, EventArgs e)
        {


            string input = textBox1.Text; // 사용자가 붙여넣은 텍스트
            var subjects = new List<Subject>();
           

            // 한 줄씩 나누기
            string[] lines = input.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            // 현재 학년과 학기를 저장할 변수 (빈 줄 대비)
            string lastYear = "";
            string lastSemester = "";

            foreach (string line in lines)
            {
                // 패턴 설명 (그룹 번호 업데이트):
                // Group 1: 순번 (^(\d+))
                // Group 2: 학년 (([\d\s]*))
                // Group 3: 학기 (([\d,]*))
                // Group 4: 종별 ((전필|전선))
                // Group 5: 학정번호 (([A-Z]{3}\d{4}))
                // Group 6: 단위수 ((\d{4}))  <-- 추가된 부분
                // Group 7: 과목명 (([가-힣...]+?))
                // Group 8: 학점 ((\d+))
                var match = Regex.Match(line, @"^(\d+)\s+([\d\s]*)\s+([\d,]*)\s+(전필|전선)\s+([A-Z]{3}\d{4})\s+(\d{4})\s+([가-힣A-Z0-9\(\)\s]+?)\s+(\d+)");

                if (match.Success)
                {
                    subjects.Add(new Subject
                    {
                        No = match.Groups[1].Value,
                        Grade = match.Groups[2].Value.Trim(),
                        Semester = match.Groups[3].Value.Trim(),
                        Type = match.Groups[4].Value,
                        Code = match.Groups[5].Value,
                        Unit = match.Groups[6].Value, 
                        Name = match.Groups[7].Value.Trim(),
                        Credit = int.Parse(match.Groups[8].Value)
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
