using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace fileRunner
{
    public partial class Form1 : Form
    {
        List<string> processes;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
          
            processes = IsProcessRunning();
            //listBox1.DataSource = processes;
        }

        public List<string> IsProcessRunning()//string processName)
        {
            // 1. 현재 실행 중인 모든 프로세스의 목록을 가져옵니다.
            // Process.GetProcesses()는 시스템의 모든 활성 프로세스 배열을 반환합니다.
            Process[] runningProcesses = Process.GetProcesses();

            // 2. LINQ를 사용하여 목록에서 특정 이름의 프로세스를 찾습니다.
            // Process.ProcessName 속성은 실행 파일 이름에서 확장자를 제외한 이름을 반환합니다.
            //bool isRunning = runningProcesses.Any(p => p.ProcessName.Equals(processName, StringComparison.OrdinalIgnoreCase));
            var result = runningProcesses.Select(p => p.ProcessName).ToList();
            result.Sort();
            return result;

            
        }

        public bool createUserControl()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "실행할 파일 선택";
            openFileDialog.Filter = "실행 파일 (*.exe)|*.exe|모든 파일 (*.*)|*.*";   
            openFileDialog.Multiselect = false;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // 파일이 성공적으로 선택되었을 경우

                // --- 4. 파일 경로 및 이름 정보 얻기 ---

                // 1) 전체 파일 경로 (Full Path)
                string fullFilePath = openFileDialog.FileName;

                // 2) 프로세스 이름 (실행 파일 이름)
                // Path.GetFileName() 메서드를 사용하여 경로에서 파일 이름(확장자 포함)만 추출합니다.
                string processNameWithExtension = Path.GetFileName(fullFilePath);

                // Process.Start()를 사용할 경우, 보통 확장자를 제외한 파일 이름이 필요할 수 있습니다.
                string processNameWithoutExtension = Path.GetFileNameWithoutExtension(fullFilePath);




                // --- 5. 정보 표시 (예시) ---
                Debug.Write(
                    $"선택된 파일 경로: {fullFilePath}\n" +
                    $"파일 이름 (확장자 포함): {processNameWithExtension}\n" +
                    $"파일 이름 (확장자 제외): {processNameWithoutExtension}",
                    "파일 정보"
                );

                // --- 6. (선택 사항) 프로세스 시작 예시 ---
                // 파일이 실행 파일(.exe)인 경우, Process.Start()로 해당 파일을 실행할 수 있습니다.
                try
                {
                    // Process.Start(fullFilePath);
                    // MessageBox.Show("프로세스 시작 요청 완료", "정보");
                }
                catch (Exception ex)
                {
                    // MessageBox.Show($"프로세스 시작 오류: {ex.Message}", "오류");
                }
            }
            else
            {
                // 사용자가 취소 버튼을 누르거나 대화 상자를 닫았을 경우
                // MessageBox.Show("파일 선택이 취소되었습니다.", "알림");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox1.Text))
            {
                if (processes.Where(s => s.Equals(textBox1.Text,StringComparison.OrdinalIgnoreCase)).ToList().Count > 0)
                {
                    btnFind.BackColor = Color.Green;
                }
                else
                {
                    btnFind.BackColor = Color.Red;
                }
                int count = 0;
                Timer setTime = new Timer();
                setTime.Interval = 1000;
                setTime.Tick += (s, ev) =>
                {
                    if (count++ > 2)
                    {
                        btnFind.BackColor = Color.White;
                        setTime.Stop();
                    }

                };

                setTime.Start();
            }
        }
    }
}
